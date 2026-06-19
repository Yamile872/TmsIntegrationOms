using System.Text.Json;
using System.Text.Json.Serialization;
using TmsIntegrationOms.TmsIntegrationOms.Api.Workers;
using TmsIntegrationOms.Application.Interfaces;
using TmsIntegrationOms.Application.Services;
using TmsIntegrationOms.Domain.Dtos;
using TmsIntegrationOms.Infrastructure.Idempotency;
using TmsIntegrationOms.Infrastructure.Notifications;
using TmsIntegrationOms.Infrastructure.Queue;
using TmsIntegrationOms.Infrastructure.Repositories;
using TmsIntegrationOms.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Repositorios en memoria
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IOrderHistoryRepository, InMemoryOrderHistoryRepository>();
builder.Services.AddSingleton<IDeadLetterRepository, InMemoryDeadLetterRepository>();
builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();

// Cola de eventos
builder.Services.AddSingleton<IEventQueue, ChannelEventQueue>();

// Storage y notificaciones
builder.Services.AddSingleton<IEvidenceStorageService, MockEvidenceStorageService>();
builder.Services.AddSingleton<INotificationDispatcher, MockNotificationDispatcher>();

// Servicios de negocio
builder.Services.AddSingleton<OrderStatusStateMachine>();
builder.Services.AddSingleton(new VisitCounterPolicy(threshold: 3));
builder.Services.AddSingleton<TmsWebhookValidator>();
builder.Services.AddSingleton<EventProcessingService>();

// Worker
builder.Services.AddHostedService<TmsEventConsumerWorker>();

var app = builder.Build();

// POST /api/webhooks/tms
app.MapPost("/api/webhooks/tms", async (
    HttpRequest request,
    TmsWebhookValidator validator,
    IIdempotencyStore idempotencyStore,
    IEventQueue eventQueue,
    ILogger<Program> logger,
    CancellationToken ct) =>
{
    string rawJson;
    using (var reader = new StreamReader(request.Body))
        rawJson = await reader.ReadToEndAsync(ct);

    TmsEventPayload? payload;
    try
    {
        payload = JsonSerializer.Deserialize<TmsEventPayload>(rawJson,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter(), new FlexibleDateTimeConverter() }
            });
    }
    catch (JsonException ex)
    {
        return Results.BadRequest(new { error = $"JSON inválido: {ex.Message}" });
    }

    try
    {
        validator.Validate(payload);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }

    var idempotencyKey = 
        $"{payload!.Details.TrackingNumber}|{payload.Status}|{payload.SubStatus}|{payload.EventDate:O}";
    
    var isNew = await idempotencyStore.TryMarkProcessedAsync(idempotencyKey);
    if (!isNew)
    {
        logger.LogInformation("Evento duplicado ignorado (key={Key}).", idempotencyKey);
        return Results.Ok(new { status = "duplicate-ignored" });
    }

    var envelope = new TmsEventEnvelope
    {
        Payload = payload,
        RawJson = rawJson,
        Source = "TMS"
    };

    await eventQueue.EnqueueAsync(envelope, ct);

    return Results.Accepted(value: new { status = "queued", eventId = envelope.EventId });
});

// GET /api/orders/{orderNumber}
app.MapGet("/api/orders/{orderNumber}", async (
    string orderNumber, IOrderRepository orderRepository) =>
{
    var order = await orderRepository.GetByOrderNumberAsync(orderNumber);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

// GET /api/orders/{orderNumber}/history
app.MapGet("/api/orders/{orderNumber}/history", async (
    string orderNumber, IOrderHistoryRepository historyRepository) =>
{
    var history = await historyRepository.GetByOrderNumberAsync(orderNumber);
    return Results.Ok(history);
});

// GET /api/deadletter
app.MapGet("/api/deadletter", async (IDeadLetterRepository deadLetterRepository) =>
{
    var entries = await deadLetterRepository.GetAllAsync();
    return Results.Ok(entries);
});

// POST /api/deadletter/{id}/replay
app.MapPost("/api/deadletter/{id:guid}/replay", async (
    Guid id,
    IDeadLetterRepository deadLetterRepository,
    IEventQueue eventQueue,
    CancellationToken ct) =>
{
    var entry = await deadLetterRepository.GetAsync(id);
    if (entry is null) return Results.NotFound();

    var payload = JsonSerializer.Deserialize<TmsEventPayload>(entry.PayloadJson,
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter(), new FlexibleDateTimeConverter() }
        });

    if (payload is null)
        return Results.BadRequest(new { error = "No se pudo reconstruir el payload." });

    var envelope = new TmsEventEnvelope
    {
        Payload = payload,
        RawJson = entry.PayloadJson,
        Source = "TMS_REPLAY",
        Attempt = 1
    };

    await eventQueue.EnqueueAsync(envelope, ct);
    await deadLetterRepository.RemoveAsync(id);

    return Results.Ok(new { status = "requeued", eventId = envelope.EventId });
});

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();