## Requisitos
- .NET 10 SDK
- Git

## Cómo ejecutar

1. Clonar el repositorio:
   git clone https://github.com/Yamile872/TmsIntegrationOms.git

2. Entrar a la carpeta:
   cd TmsIntegrationOms

3. Ejecutar la API:
   dotnet run --project TmsIntegrationOms.Api

La API levanta en http://localhost:5274
Los 3 Workers consumidores inician automáticamente.

## Endpoints
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | /api/webhooks/tms | Punto de entrada del TMS. Recibe, valida y encola el evento |
| GET | /api/orders/{orderNumber} | Detalle y estado actual del pedido |
| GET | /api/orders/{orderNumber}/history | Historial completo de eventos del pedido |
| GET | /api/deadletter | Lista de eventos que agotaron sus reintentos |
| POST | /api/deadletter/{id}/replay | Reencola un evento de la Dead Letter Queue para reprocesarlo |
| GET | /health | Verificación de que la API está corriendo |

## Patrones de integración

### Asynchronous Messaging (Cola de mensajes asíncrona)
El Webhook Receiver no procesa el evento directamente sino que lo encola en el 
Message Broker y responde 202 Accepted de inmediato. 

### Idempotent Receiver
Las integraciones por webhook son at-least-once: el TMS puede reenviar el mismo 
evento si no recibe confirmación a tiempo. El Idempotency Store registra una clave 
única por evento (trackingNumber + status + eventDate) y descarta duplicados antes 
de encolarlos, evitando inconsistencias como incrementar el contador de visitas dos 
veces por el mismo intento de entrega.

### Competing Consumers
Múltiples instancias del Worker leen la misma cola en paralelo, cada una tomando 
un evento distinto. Esto permite escalar el procesamiento horizontalmente ante 
altos volúmenes de eventos sin modificar ningún otro componente del sistema.

### Retry con Backoff Exponencial + Dead Letter Channel
Si el procesamiento de un evento falla por un error transitorio, el Worker lo 
reintenta automáticamente con esperas crecientes (200ms, 400ms, 800ms, 1600ms).
Si se agotan los 5 intentos configurados, el evento se mueve a la Dead Letter Queue 
en vez de descartarse, preservando la información para inspección y reproceso manual 
a través del endpoint POST /api/deadletter/{id}/replay.

### Strategy (Notificaciones por cliente)
Cada cliente puede tener su propia estructura y canal de notificación. En vez de 
acumular condiciones if/switch, se define una estrategia por cliente que encapsula 
su lógica particular. Agregar un nuevo cliente es tan simple como crear una nueva 
implementación de INotificationDispatcher sin modificar el resto del sistema.

## Patrones de diseño en el código

### Repository Pattern
El acceso a datos (pedidos, historial, dead letter) se abstrae detrás de interfaces
(IOrderRepository, IOrderHistoryRepository, IDeadLetterRepository). Esto permite 
reemplazar los repositorios en memoria por implementaciones reales de base de datos 
sin tocar la lógica de negocio.

### Clean Architecture
La solución se divide en 4 capas con dependencias que solo apuntan hacia adentro:
- Domain: entidades y enums sin dependencias externas
- Application: lógica de negocio e interfaces
- Infrastructure: implementaciones en memoria (mocks)
- Api: punto de entrada y registro de dependencias
