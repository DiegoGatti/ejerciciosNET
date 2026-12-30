# Temario — Senior .NET Backend Developer

Guía de preparación para entrevistas técnicas de nivel senior. El objetivo es poder explicar los conceptos, implementarlos en C#, evaluar alternativas y defender decisiones técnicas en producción.

## Cómo utilizar este temario

- **Alta:** conocimientos que conviene dominar antes de una entrevista Senior .NET.
- **Media:** temas frecuentes según el proyecto y la arquitectura.
- Identificadores `T01`–`T19`: corresponden a los bloques de ejercicios de [ROADMAP.md](ROADMAP.md).
- Cada ejercicio tendrá su propia solución (.sln / .slnx) o proyecto (.csproj).
- No basta con definir un concepto: poder explicar cuándo aplicarlo, sus limitaciones, cómo probarlo y cómo diagnosticar problemas.

## T01 — C# y runtime de .NET (Alta)

- Value types vs. reference types; semántica de copia y paso de parámetros (`ref`, `out`, `in`).
- Stack, heap, boxing/unboxing y asignaciones de memoria.
- Clases, structs, records, igualdad por valor y por referencia.
- Modificadores de acceso, clases abstractas e interfaces.
- Generics, constraints y varianza.
- Delegates, events, Func, Action, Predicate, closures.
- Extension methods, pattern matching, nullable reference types e inmutabilidad.
- LINQ, deferred execution, materialización y múltiples enumeraciones.
- IEnumerable, IQueryable, ICollection, IList y expresiones LINQ.
- Manejo de excepciones, propagación y conservación del stack trace.
- IDisposable, IAsyncDisposable, using y ownership de recursos.
- CLR, IL, JIT, código administrado y no administrado.
- Garbage Collector, generaciones, Large Object Heap y memory leaks.

## T02 — OOP, SOLID y patrones de diseño (Alta)

- Encapsulamiento, abstracción, herencia y polimorfismo.
- SOLID: identificar violaciones y refactorizar código.
- Cohesión y acoplamiento; composición vs. herencia.
- Dependency Inversion, Dependency Injection e Inversion of Control.
- DRY, KISS, YAGNI y Separation of Concerns.
- Code smells, refactoring y extensibilidad.
- Strategy, Factory, Singleton, Adapter y Decorator.
- Observer, State, Mediator y Specification.
- Repository y Unit of Work; cuándo aportan valor y cuándo son redundantes.

## T03 — Asincronía, concurrencia y paralelismo (Alta)

- async/await, state machine, Task, Thread y Thread Pool.
- Trabajo I/O-bound vs. CPU-bound; concurrencia vs. paralelismo.
- Task.WhenAll, Task.WhenAny, Task.Run y Parallel.ForEachAsync.
- CancellationToken, cancelación cooperativa y timeouts.
- ConfigureAwait, ValueTask e IAsyncEnumerable.
- Race conditions, deadlocks y Thread Pool starvation.
- lock, SemaphoreSlim, Mutex, Interlocked y operaciones atómicas.
- ConcurrentDictionary, thread safety y estado compartido.
- Channels, producer-consumer, backpressure y concurrencia acotada.
- Consecuencias de .Result, .Wait() y async void.
- Propagación de excepciones y cancelación al combinar tareas.

## T04 — ASP.NET Core y Web APIs (Alta)

- Ciclo de vida de una request, Kestrel y middleware pipeline.
- Custom middleware, routing, model binding y validación.
- Controllers vs. Minimal APIs; filtros y orden de ejecución.
- DI container: Singleton, Scoped, Transient y captive dependencies.
- Creación manual de scopes y composición de dependencias.
- Configuration, Options Pattern, IOptions, IOptionsSnapshot, IOptionsMonitor.
- HttpClient, IHttpClientFactory y gestión de conexiones.
- IHostedService, BackgroundService y graceful shutdown.
- Manejo global de errores y ProblemDetails.
- Health checks, rate limiting, versionado, Swagger/OpenAPI.
- Configuración por ambiente, secretos y logging.

## T05 — Diseño de APIs REST (Alta)

- Recursos, rutas, métodos HTTP y status codes.
- Semántica HTTP: métodos seguros e idempotentes.
- Idempotency keys, validación, DTOs, contratos y errores.
- Paginación por offset/cursor, filtrado y ordenamiento.
- Versionado y backward compatibility.
- HTTP caching, ETags, If-Match y control de concurrencia.
- REST vs. gRPC vs. GraphQL.
- Operaciones de larga duración y procesamiento asíncrono (202 Accepted).

## T06 — Bases de datos y SQL (Alta)

- Modelado relacional, normalización y desnormalización.
- Primary/foreign keys, constraints y JOINs.
- Índices simples, compuestos, clustered/no clustered según motor.
- Execution plans, selectividad y optimización de consultas.
- Transacciones, ACID e isolation levels.
- Dirty reads, non-repeatable reads, phantom reads y anomalías de actualización.
- Locking, deadlocks y concurrencia optimista/pesimista.
- Connection pooling, stored procedures y vistas.
- Replicación, particionamiento y sharding.
- SQL vs. NoSQL: criterios de elección y trade-offs.

## T07 — Entity Framework Core (Alta)

- DbContext, DbSet, ciclo de vida y limitaciones de concurrencia.
- Change Tracker, tracking vs. AsNoTracking e identity resolution.
- Eager, lazy y explicit loading; problema N+1.
- LINQ traducido a SQL, proyecciones y análisis de consultas.
- Mapping, Fluent API, relaciones y migrations.
- Transacciones, SaveChanges y concurrencia optimista.
- Actualizaciones masivas, batching y optimización de escrituras.
- Repository y Unit of Work sobre EF Core: ventajas y costos.
- EF Core vs. Dapper vs. ADO.NET; coexistencia y migración de legacy.

## T08 — Arquitectura y DDD (Alta)

- Layered, Clean, Hexagonal, Onion y Vertical Slice Architecture.
- Modular monolith, microservicios y arquitectura orientada a eventos.
- Dirección de dependencias y separación Domain/Application/Infrastructure.
- Ports and Adapters, Composition Root y casos de uso.
- Entidades, Value Objects, Aggregates y Aggregate Roots.
- Domain Services vs. Application Services.
- Domain Events, Bounded Contexts y lenguaje ubicuo.
- Anemic vs. Rich Domain Model.
- CQRS y Event Sourcing (no son equivalentes ni requieren usarse juntos).
- Trade-offs, reglas de negocio, extensibilidad y arquitectura evolutiva.

## T09 — Microservicios y sistemas distribuidos (Alta)

- Cuándo separar un monolito; límites de servicio y ownership de datos.
- Comunicación síncrona/asíncrona, service discovery y API Gateway.
- Database per Service y transacciones distribuidas.
- Consistencia eventual, CAP y particiones de red.
- Saga (orquestación/coreografía), Transactional Outbox e Inbox.
- Idempotent consumers, deduplicación y distributed locking con sus riesgos.
- Errores parciales, cascading failures, backpressure y aislamiento.
- Correlation IDs, distributed tracing, contratos y compatibilidad.
- Service Mesh y comunicación entre servicios.

## T10 — Mensajería y procesamiento de eventos (Media)

- Kafka, RabbitMQ y AWS SQS/SNS: casos de uso y diferencias.
- Queue vs. Pub/Sub, topics, partitions, consumer groups y offsets.
- Orden de mensajes y paralelismo.
- At-most-once, at-least-once y límites de exactly-once.
- Retry, dead letter queues, poison messages y deduplicación.
- Consumer lag, rebalanceo y backpressure.
- Schema Registry, Protobuf, Avro y JSON.
- Evolución de esquemas y contratos compatibles.

## T11 — Resiliencia y tolerancia a fallas (Alta)

- Timeout, retry, exponential backoff, jitter y presupuesto de reintentos.
- Circuit Breaker, Bulkhead, Rate Limiting y limitación de concurrencia.
- Fallback, load shedding y graceful degradation.
- Polly y pipelines de resiliencia HTTP.
- Fallas transitorias vs. permanentes e idempotencia.
- Retry storms, fallas en cascada y orden de políticas.
- Graceful shutdown y propagación de cancelación.

## T12 — Seguridad (Alta)

- Authentication vs. Authorization; HTTP 401 vs. 403.
- OAuth 2.0, OpenID Connect y JWT.
- Access Token, ID Token, Refresh Token; validación de firma, issuer, audience y expiración.
- Authorization Code + PKCE y Client Credentials.
- Scopes, claims, roles y policy-based authorization.
- Autorización por recurso, aislamiento entre tenants y menor privilegio.
- CORS, CSRF, XSS, SQL Injection y OWASP Top 10.
- HTTPS/TLS, gestión y rotación de secretos.
- Seguridad entre microservicios y manejo seguro de información en logs.

## T13 — Testing (Alta)

- Unit, integration, end-to-end, contract, load y stress testing.
- Test pyramid, Arrange/Act/Assert y pruebas deterministas.
- Mocks, stubs y fakes; cuándo evitar mocking excesivo.
- xUnit, NUnit, MSTest; Moq y NSubstitute.
- WebApplicationFactory y Testcontainers.
- Testing de código asíncrono, concurrencia y cancelación.
- TDD, coverage, regresiones y qué no conviene testear.
- Integración de pruebas en CI.

## T14 — Performance y caching (Media)

- Asignaciones, GC, memory leaks y Thread Pool starvation.
- Profiling; BenchmarkDotNet, dotnet-counters, dotnet-trace y dotnet-dump.
- Span<T>, Memory<T> y reducción de copias.
- IMemoryCache, IDistributedCache y Redis.
- Cache-aside, invalidación, TTL y cache stampede.
- Consistencia, datos obsoletos, response caching y output caching.
- Connection pooling, serialización y throughput.
- Medición antes/después; evitar optimizaciones prematuras.

## T15 — Observabilidad y troubleshooting (Alta)

- Logs estructurados, ILogger, Serilog y niveles de logging.
- Logs, métricas y traces; OpenTelemetry, Prometheus y Grafana.
- Correlation ID, Trace ID y context propagation.
- Latencia p50/p95/p99, throughput, error rate y saturación.
- Cardinalidad de métricas y protección de información sensible.
- Liveness, readiness y startup probes.
- SLI, SLO, SLA, alertas y error budgets.
- Root Cause Analysis, incident management y postmortems.

## T16 — Cloud, Docker, Kubernetes y CI/CD (Media)

- Docker images, containers, Dockerfile, multi-stage builds, networking, volumes y Compose.
- Kubernetes: Pods, Deployments, Services, Ingress, ConfigMaps y Secrets.
- Resource requests/limits, HPA, health probes y escalabilidad.
- Rolling update, canary, blue-green y rollback.
- Terraform, GitHub Actions, GitOps y Argo CD.
- Build/test/deploy, versionado de artefactos, migrations y promoción entre ambientes.
- AWS/Azure, load balancers, serverless, escalabilidad horizontal/vertical.
- Seguridad de pipelines y credenciales de corto plazo.

## T17 — Algoritmos y estructuras de datos (Media)

- Big O: complejidad temporal y espacial; casos promedio y peor caso.
- Arrays, listas, dictionaries/hash tables, sets, stacks y queues.
- Linked lists, árboles, heaps y grafos.
- Sorting, searching, binary search y recursión.
- Two pointers, sliding window y procesamiento de streams.
- Selección de estructuras según requisitos y memoria.
- Resolución con LINQ y sin LINQ, explicando complejidad.

## T18 — System Design (Alta)

- Requerimientos funcionales/no funcionales y estimación de carga.
- API, modelado de datos, diseño de componentes y límites arquitectónicos.
- Escalabilidad, alta disponibilidad y single points of failure.
- Consistencia, seguridad, resiliencia, backpressure y observabilidad.
- Capacidad, latencia, costos y trade-offs.
- Diseños de órdenes, pagos idempotentes, inventario, notificaciones, procesamiento de archivos y Black Friday.
- Migración incremental de monolito a microservicios.

## T19 — Liderazgo técnico y experiencia profesional (Alta)

- Decisiones arquitectónicas, ADR y comunicación de trade-offs.
- Code reviews, mentoring y desacuerdos.
- Deuda técnica, refactoring y migración de aplicaciones legacy.
- Gestión de incidentes y postmortems.
- Estimación, coordinación, priorización y comunicación con stakeholders.
- Relatar experiencias usando Situación, Tarea, Acción y Resultado (STAR).
- Distinguir contribución personal, decisión de equipo y resultados verificables.

