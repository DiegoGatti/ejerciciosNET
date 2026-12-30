# E01 — Generic Cache Service

**Nivel:** Senior  
**Temario:** T01 — C# y runtime de .NET  
**Conceptos evaluados:** Generics, type safety, generic constraints, boxing/unboxing, encapsulamiento y manejo de excepciones.

## Contexto

Un sistema de e-commerce realiza consultas frecuentes a bases de datos y servicios externos para obtener productos, clientes y configuraciones.

El equipo necesita implementar un servicio de caché en memoria reutilizable que permita almacenar y recuperar diferentes tipos de datos sin perder seguridad de tipos.

El servicio deberá ser independiente del dominio y podrá ser utilizado por distintos componentes de la aplicación.

## Requerimientos funcionales

### 1. Almacenamiento

El servicio debe permitir:

- Almacenar valores de diferentes tipos mediante una clave de tipo `string`.
- Actualizar el valor asociado a una clave existente.
- Almacenar tanto value types como reference types.
- Configurar opcionalmente un tiempo de expiración (TTL) para cada entrada.

### 2. Recuperación

El servicio debe permitir:

- Recuperar un valor indicando su tipo esperado.
- Distinguir entre una clave inexistente y un valor incompatible con el tipo solicitado.
- Recuperar valores sin lanzar excepciones cuando la clave no existe.
- Evitar devolver entradas expiradas.

### 3. Eliminación

El servicio debe permitir:

- Eliminar una entrada por su clave.
- Verificar si existe una entrada vigente.
- Eliminar todas las entradas.
- Eliminar todas las entradas expiradas.

### 4. Estadísticas

El servicio debe proporcionar las siguientes métricas:

- Cantidad de entradas vigentes.
- Cantidad de cache hits.
- Cantidad de cache misses.
- Cantidad de entradas expiradas detectadas.
- Hit rate.

## Contrato esperado

Las siguientes operaciones representan el contrato mínimo que deberá implementar el servicio:

```csharp
public interface ICacheService
{
    void Set<T>(string key, T value, TimeSpan? ttl = null);

    T Get<T>(string key);

    bool TryGet<T>(string key, out T value);

    bool Remove(string key);

    bool Contains(string key);

    void Clear();

    int RemoveExpired();

    CacheStatistics GetStatistics();
}
```

Se podrán modificar las firmas si existe una alternativa mejor, siempre que se justifique la decisión.

## Ejemplo de utilización

```csharp
cache.Set("product:1", new Product(1, "Notebook", 1500m));

cache.Set("max-retries", 3);

cache.Set(
    "exchange-rate",
    1250.50m,
    TimeSpan.FromMinutes(5)
);

var product = cache.Get<Product>("product:1");

if (cache.TryGet<int>("max-retries", out var retries))
{
    Console.WriteLine(retries);
}
```

### Incompatibilidad de tipos

```csharp
cache.Set("max-retries", 3);

var value = cache.Get<string>("max-retries");
```

El servicio debe manejar explícitamente esta situación. No debe realizar conversiones implícitas entre tipos incompatibles.

## Requerimientos técnicos

- Utilizar C# y .NET.
- Implementar el almacenamiento sin utilizar `IMemoryCache`, Redis ni otras bibliotecas de caching.
- Utilizar generics para las operaciones de almacenamiento y recuperación.
- Habilitar nullable reference types.
- Encapsular la estructura interna de almacenamiento.
- Evitar exponer detalles de implementación a los consumidores.
- Permitir probar la expiración de entradas de manera determinista, sin depender de `Thread.Sleep` ni `Task.Delay`.
- Definir y documentar el comportamiento ante valores `null`.
- Definir y documentar si almacenar un objeto mutable implica compartir su referencia o realizar una copia.

> La implementación thread-safe queda fuera del alcance obligatorio de este ejercicio. La concurrencia se abordará específicamente en ejercicios posteriores.

## Casos de prueba

| Caso | Comportamiento esperado |
|---|---|
| Almacenar y recuperar un `int` | Devuelve el valor original. |
| Almacenar y recuperar un objeto | Devuelve un objeto del tipo esperado. |
| Almacenar una clave existente | Actualiza su valor y expiración. |
| Recuperar una clave inexistente con `Get` | Error controlado y descriptivo. |
| Recuperar una clave inexistente con `TryGet` | Devuelve `false`. |
| Solicitar un tipo incompatible | No realiza conversiones implícitas. |
| Recuperar una entrada expirada | Se comporta como una entrada inexistente. |
| Recuperar una entrada sin TTL | La entrada permanece disponible. |
| Eliminar una entrada existente | Devuelve `true`. |
| Eliminar una entrada inexistente | Devuelve `false`. |
| Eliminar entradas expiradas | No afecta las entradas vigentes. |
| Vaciar la caché | Elimina todas las entradas. |
| Consultar estadísticas | Refleja correctamente las operaciones realizadas. |
| Utilizar claves vacías o nulas | Aplica la política de validación definida. |
| Configurar un TTL negativo o cero | Aplica la política de validación definida. |

## Criterios de aceptación

- [ ] El servicio permite almacenar y recuperar múltiples tipos de datos.
- [ ] Las operaciones genéricas mantienen la seguridad de tipos.
- [ ] Las incompatibilidades de tipos se manejan explícitamente.
- [ ] Las entradas pueden expirar individualmente.
- [ ] Las estadísticas son consistentes con las operaciones realizadas.
- [ ] La implementación está correctamente encapsulada.
- [ ] Los casos de prueba principales están automatizados.
- [ ] Las pruebas de expiración son deterministas.
- [ ] La solución compila sin advertencias.
- [ ] Las decisiones de diseño están justificadas.

## Preguntas de entrevista

Una vez finalizada la implementación, se deberá poder responder las siguientes preguntas:

1. ¿Por qué utilizar métodos genéricos en lugar de recibir y devolver `object`?
2. ¿Qué diferencia habría entre implementar `ICacheService` e `ICacheService<T>`?
3. ¿En qué partes de la implementación podría producirse boxing o unboxing?
4. ¿Qué diferencia existe entre utilizar un cast explícito, `as` y pattern matching?
5. ¿Qué generic constraints podrían aplicarse? ¿Serían convenientes en este caso?
6. ¿Qué sucede si un consumidor modifica un objeto mutable que recuperó de la caché?
7. ¿Qué ocurre cuando se almacena un `struct` en lugar de una clase?
8. ¿Por qué ofrecer tanto `Get<T>` como `TryGet<T>`?
9. ¿Qué complejidad temporal tienen las operaciones principales?
10. ¿Las entradas expiradas continúan ocupando memoria?
11. ¿Cómo se puede probar la expiración sin depender del reloj real?
12. ¿Cómo afectaría el Garbage Collector al funcionamiento de este servicio?
13. ¿Qué problemas tendría esta implementación si se registrara como Singleton en ASP.NET Core?
14. ¿Qué sucedería si la aplicación tuviera múltiples instancias?
15. ¿En qué circunstancias se reemplazaría esta implementación por `IMemoryCache` o Redis?

## Desafíos opcionales

- [ ] Implementar una capacidad máxima de almacenamiento.
- [ ] Incorporar una política de eliminación LRU (Least Recently Used).
- [ ] Soportar expiración absoluta y deslizante (sliding expiration).
- [ ] Incorporar una operación `GetOrCreate<T>` que reciba un `Func<T>` para generar valores inexistentes.
- [ ] Comparar el rendimiento de diferentes representaciones internas mediante benchmarks.