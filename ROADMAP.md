# Roadmap práctico — Senior .NET

El objetivo es crear un repositorio de ejercicios independientes, resolverlos uno por uno y practicar la defensa técnica de cada solución. No se presupone una implementación específica salvo cuando sea parte del tema.

## Organización del repositorio

```text
ejerciciosNET/
├── TEMARIO.md
├── ROADMAP.md
├── 01-fundamentos/
│   ├── E01-generics-cache/
│   │   ├── README.md
│   │   ├── GenericsCache.sln
│   │   ├── src/
│   │   └── tests/
│   └── E02-linq-orders/
│       └── LinqOrders.csproj
├── 02-asincronia-aspnet/
├── 03-persistencia-apis/
├── 04-arquitectura-distribuidos/
├── 05-produccion/
└── 06-system-design-entrevistas/
```

Los nombres y extensiones son una propuesta. Cada ejercicio puede ser una solución independiente (.sln o .slnx) cuando tenga múltiples proyectos, o un único .csproj para ejercicios pequeños. Los directorios se agregarán cuando corresponda; inicialmente basta con los dos Markdown.

## Reglas para cada ejercicio

1. Recibir una consigna con escenario realista, requisitos, restricciones y criterios de aceptación.
2. Crear un directorio con ID estable y definir la versión de .NET y paquetes según el SDK de trabajo.
3. Intentar resolverlo antes de consultar la solución sugerida.
4. Agregar pruebas de comportamiento normal, bordes y fallos relevantes.
5. Compilar y ejecutar las pruebas; documentar cómo reproducirlas.
6. Revisar el código, justificar decisiones, alternativas y límites; practicar preguntas de entrevista.
7. Actualizar el estado del ejercicio en este roadmap.

**Estados:** `[ ]` pendiente · `[x]` completado. Marcar un ejercicio solo después de la revisión y verificación prácticas. Si queda trabajo pendiente, anotarlo en su README.

**Ritmo sugerido:** uno o dos ejercicios por sesión, adaptado a la dificultad. No hay plazo obligatorio; priorizar comprensión y práctica deliberada.

## Etapa 1 — Fundamentos de C# y diseño

Bloques: T01, T02, T17. Empezar por estos temas antes de proyectos web complejos.

- [ ] **E01 — Generic cache tipada (T01):** diseñar una API genérica con constraints, tipos incompatibles, expiración y reglas de ownership.
- [ ] **E02 — Procesamiento de órdenes con LINQ (T01):** diferenciar ejecución diferida, materialización, agrupaciones, proyecciones y múltiples enumeraciones.
- [ ] **E03 — Value/reference types y records (T01):** reproducir mutaciones, copias, igualdad, boxing y efectos sobre colecciones.
- [ ] **E04 — Recursos y excepciones (T01):** administrar recursos síncronos/asíncronos, limpieza en errores y propagación de excepciones.
- [ ] **E05 — Motor de tarifas extensible (T02):** refactorizar un switch complejo aplicando SOLID, Strategy y Factory.
- [ ] **E06 — Notificaciones multicanal (T02):** aplicar interfaces, composición, Adapter y Decorator sin acoplar el negocio a proveedores.
- [ ] **E07 — Máquina de estados de órdenes (T02):** restricciones de transiciones, invariantes, estados terminales y eventos.
- [ ] **E08 — Estructuras y complejidad (T17):** resolver búsquedas, deduplicación, top-K y ventanas deslizantes, explicar Big O y comparar alternativas.

**Checkpoint:** explicar CLR/GC, SOLID, LINQ y complejidad; reconocer problemas de diseño en código existente.

## Etapa 2 — Asincronía, concurrencia y ASP.NET Core

Bloques: T03, T04.

- [ ] **E09 — Agregador de precios asíncrono (T03):** llamadas independientes, fallas parciales, timeouts y cancelación.
- [ ] **E10 — Inventario compartido (T03):** reproducir race conditions y diseñar una reserva thread-safe con invariantes.
- [ ] **E11 — Importador concurrente (T03):** limitar paralelismo, preservar resultados y controlar errores/cancelación.
- [ ] **E12 — Pipeline producer-consumer (T03):** usar una cola acotada, backpressure y cierre ordenado.
- [ ] **E13 — API de órdenes (T04):** middleware de errores, validación, ProblemDetails, logging y OpenAPI.
- [ ] **E14 — Lifetimes y background workers (T04):** reproducir dependencia cautiva y resolver uso de servicios scoped desde un singleton.
- [ ] **E15 — HTTP client configurable (T04):** integrar un servicio externo, opciones por ambiente, propagación de cancelación y gestión de conexiones.
- [ ] **E16 — Diagnóstico async (T03/T04):** detectar bloqueo sync-over-async, starvation y errores en tareas concurrentes.

**Checkpoint:** defender cuándo usar Task, qué ocurre con async/await y cómo interactúan DI, middleware y requests concurrentes.

## Etapa 3 — Persistencia y diseño de APIs

Bloques: T05, T06, T07, T13.

- [ ] **E17 — API REST de catálogo (T05):** contratos, status codes, filtros, paginación y compatibilidad.
- [ ] **E18 — Creación idempotente de órdenes (T05):** duplicados, conflictos de payload, concurrencia y persistencia de respuestas.
- [ ] **E19 — Consultas SQL y optimización (T06):** modelar datos, diseñar índices, analizar execution plans y medir diferencias.
- [ ] **E20 — Transferencia transaccional (T06):** rollback, aislamiento, deadlocks y actualización concurrente.
- [ ] **E21 — Órdenes con EF Core (T07):** mapping, relaciones, tracking, migrations, proyecciones y eliminación de N+1.
- [ ] **E22 — Actualizaciones concurrentes con EF Core (T07/T05):** concurrency token, ETag y resolución de conflictos.
- [ ] **E23 — Migración de acceso a datos legacy (T07):** comparar ADO.NET, Dapper y EF Core; evaluar Repository y Unit of Work.
- [ ] **E24 — Suite de integración de API (T13):** usar una base real de pruebas, WebApplicationFactory y casos positivos/negativos.

**Checkpoint:** explicar SQL generado, transacciones, aislamiento, rendimiento e idempotencia respaldada por persistencia.

## Etapa 4 — Arquitectura y sistemas distribuidos

Bloques: T08, T09, T10.

- [ ] **E25 — API hexagonal de compras (T08):** casos de uso, ports/adapters, DI, separación de dependencias y testabilidad.
- [ ] **E26 — Dominio de inventario y órdenes (T08):** Value Objects, aggregates, invariantes, eventos de dominio y servicios.
- [ ] **E27 — Monolito modular (T08):** separar módulos, definir ownership y evitar dependencias circulares.
- [ ] **E28 — CQRS para pedidos (T08):** separar comandos/consultas y evaluar cuándo conviene usar modelos distintos.
- [ ] **E29 — Saga de checkout (T09):** coordinar servicios de pagos, inventario y órdenes, compensaciones y fallas parciales.
- [ ] **E30 — Transactional Outbox e Inbox (T09):** consistencia entre escritura y publicación, reintentos y consumidores idempotentes.
- [ ] **E31 — Procesamiento de eventos (T10):** particionado, orden, consumidores, retry, DLQ y recuperación ante mensajes duplicados.
- [ ] **E32 — Evolución de contratos (T09/T10):** compatibilidad entre versiones de APIs/eventos y contract testing.

**Checkpoint:** justificar por qué elegir un monolito o microservicios, cómo conservar consistencia y qué sucede ante fallos parciales.

## Etapa 5 — Calidad, seguridad y operación en producción

Bloques: T11–T16. Aplicar a ejercicios anteriores o crear un proyecto independiente según la consigna.

- [ ] **E33 — Integración resiliente con Polly (T11):** timeout, retry con jitter, circuit breaker, fallas permanentes y presupuesto de latencia.
- [ ] **E34 — Protección ante picos de tráfico (T11):** rate limiting, concurrencia limitada, load shedding y respuesta 429/503.
- [ ] **E35 — API con OAuth/OIDC (T12):** JWT, validación de tokens, roles, scopes, policies y 401/403.
- [ ] **E36 — Autorización por recurso (T12):** impedir accesos cruzados entre usuarios/tenants; probar rutas y fallos de autorización.
- [ ] **E37 — Testing de un sistema concurrente (T13):** fakes, integración, pruebas deterministas de cancelación y carreras.
- [ ] **E38 — Profiling y optimización (T14):** reproducir un cuello de botella, medir con herramientas, corregir y comparar benchmarks.
- [ ] **E39 — Cache distribuida (T14):** TTL, invalidación, cache-aside, stampede y degradación si Redis no está disponible.
- [ ] **E40 — API instrumentada (T15):** logs estructurados, métricas y trazas con OpenTelemetry; health checks y correlación.
- [ ] **E41 — Incidente simulado (T15):** investigar latencia p95/p99, errores y saturación; redactar RCA con acciones preventivas.
- [ ] **E42 — Containerización y CI (T16):** Dockerfile, Compose, build/test en GitHub Actions y artefactos versionados.
- [ ] **E43 — Deployment seguro (T16):** Kubernetes, probes, recursos, rollout/rollback y estrategia canary; considerar migrations compatibles.
- [ ] **E44 — Escalabilidad cloud (T16):** diseñar una arquitectura con load balancer, autoscaling, Terraform y promoción de versiones. Simular localmente cuando sea posible.

**Checkpoint:** diagnosticar incidentes a partir de evidencia, defender decisiones de resiliencia y explicar cómo se entrega y opera el servicio.

## Etapa 6 — System Design y simulacros

Bloques: T18, T19. No es obligatorio desplegar infraestructura real. Usar diagramas, ADR, prototipos y documentación cuando sea más útil que una implementación completa.

- [ ] **E45 — Diseño de e-commerce para Black Friday (T18):** carga, inventario, concurrencia, picos, resiliencia y costos.
- [ ] **E46 — Diseño de pagos idempotentes (T18):** duplicación, timeouts ambiguos, reconciliación y seguridad.
- [ ] **E47 — Plataforma de notificaciones (T18):** procesamiento asíncrono, prioridades, entrega, retries y escalabilidad.
- [ ] **E48 — Migración de legacy (T18/T19):** plan incremental, riesgos, rollback, deuda técnica y estrategias de convivencia.
- [ ] **E49 — Code review senior (T19):** detectar problemas de concurrencia, DI, SQL, seguridad y diseño; priorizarlos.
- [ ] **E50 — Entrevista técnica integral (T01–T19):** preguntas de teoría, live coding, revisión de código, system design y casos reales del CV.

**Checkpoint final:** poder defender una solución de punta a punta, explicando límites, alternativas, costo operativo y decisiones bajo restricciones de negocio.

## Plantilla sugerida para el README de cada ejercicio

```markdown
# E00 — Nombre del ejercicio

## Consigna
Escenario, objetivos, requisitos funcionales y no funcionales.

## Criterios de aceptación
- [ ] Caso funcional principal.
- [ ] Casos borde y fallos relevantes.
- [ ] Pruebas automatizadas.
- [ ] Justificación técnica.

## Restricciones y supuestos

## Diseño y decisiones

## Cómo ejecutar
SDK, dependencias, comandos de compilación y ejecución.

## Cómo probar
Comandos, escenarios y resultados esperados.

## Trade-offs y mejoras pendientes

## Preguntas de entrevista
```

## Comandos habituales (desde la carpeta de un ejercicio)

Para una solución con varios proyectos (ejemplo; adaptar nombres y versión del SDK):

```powershell
dotnet new sln -n Exercise
dotnet new classlib -n Exercise.Core -o src/Exercise.Core
dotnet new xunit -n Exercise.Tests -o tests/Exercise.Tests
dotnet sln add src/Exercise.Core/Exercise.Core.csproj
dotnet sln add tests/Exercise.Tests/Exercise.Tests.csproj
dotnet add tests/Exercise.Tests/Exercise.Tests.csproj reference src/Exercise.Core/Exercise.Core.csproj
dotnet build
dotnet test
```

Para un ejercicio simple:

```powershell
dotnet new console -n Exercise -o .
dotnet run
```

## Próximo paso

Comenzar por E01. Al pedir un ejercicio, indicar su ID (por ejemplo: **"Armame la consigna de E01, nivel senior, sin solución inicialmente"**). Se puede alterar el orden si una entrevista próxima requiere priorizar otro bloque.

