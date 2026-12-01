# TestSCI - Prueba técnica Desarrollador Senior .NET

API REST construida con **ASP.NET Core (.NET 10)** y **SQL Server** que incluye:

1. **CRUD de productos** implementado exclusivamente con **procedimientos almacenados**, aplicando el **patrón Repository**.
2. **Consumo de una API pública**: clima actual de una ciudad usando [Open-Meteo](https://open-meteo.com) (no requiere API key).

## Tecnologias

- C# / .NET 10 - ASP.NET Core Web API (controladores)
- SQL Server 2019/2022 
- ADO.NET (`Microsoft.Data.SqlClient`)
- Swagger UI (`Swashbuckle.AspNetCore`)



## Requisitos previos

- [.NET SDK 10]
- SQL Server 
- Conexión a internet (para el endpoint de clima)

## Instrucciones de configuración

### 1. Crear la base de datos

Abre `sql/scriptSQL` copiar el codigo y pegarlo en la instancia de sql server 22

El script es **idempotente** (se puede ejecutar varias veces) y crea:

- La base de datos `ProductsDb`
- La tabla `dbo.Products`
- Los procedimientos almacenados:
  `usp_Product_Create`, `usp_Product_GetAll`, `usp_Product_GetById`, `usp_Product_Update`, `usp_Product_Delete`

### 2. Configurar la cadena de conexión

Edita `/appsettings.json` y ajusta `Server` según tu instancia:

| Instancia                   | Valor de `Server`          |
|-----------------------------|----------------------------|
| SQL Server predeterminada   | `localhost`                |
| SQL Server Express          | `.\\SQLEXPRESS`            |
| LocalDB (Visual Studio)     | `(localdb)\\MSSQLLocalDB`  |

> En JSON la barra invertida se escribe doble (`\\`).

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ProductsDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Si usas autenticación SQL en lugar de Windows:

```
Server=localhost;Database=ProductsDb;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;
```

### 3. Ejecutar el proyecto

**Desde Visual Studio:** abre `TestSCI.sln` y presiona **F5**.



Se abrirá Swagger UI en `http://localhost:<puerto>/swagger` (el puerto aparece en la consola y en `Properties/launchSettings.json`).

## Endpoints

| Método | Ruta                      | Descripción                          | Respuestas        |
|--------|---------------------------|--------------------------------------|-------------------|
| GET    | `/api/products`           | Lista todos los productos            | 200               |
| GET    | `/api/products/{id}`      | Obtiene un producto por Id           | 200, 404          |
| POST   | `/api/products`           | Crea un producto                     | 201, 400          |
| PUT    | `/api/products/{id}`      | Actualiza un producto                | 204, 400, 404     |
| DELETE | `/api/products/{id}`      | Elimina un producto                  | 204, 404          |
| GET    | `/api/weather?city=Cali`  | Clima actual de una ciudad           | 200, 400, 404, 502|

Ejemplo de body para `POST` / `PUT`:

```json
{
  "name": "Laptop Pro 14",
  "description": "16GB RAM, 512GB SSD",
  "price": 3499.90
}
```

Ejemplo de respuesta de `GET /api/weather?city=Cali`:

```json
{
  "city": "Cali",
  "country": "Colombia",
  "latitude": 3.43722,
  "longitude": -76.5225,
  "temperatureCelsius": 27.4,
  "humidityPercent": 68,
  "windSpeedKmh": 8.2,
  "condition": "Parcialmente nublado",
  "observedAt": "2026-12-01T15:00:00"
}
```

## Decisiones de diseño

- **Patrón Repository:** los controladores dependen de las interfaces `IProductRepository` e `IWeatherService`, no de las implementaciones. Esto desacopla la API del acceso a datos y facilita las pruebas con mocks.
- **ADO.NET con stored procedures:** cumple el requisito de que todas las operaciones de datos pasen por procedimientos almacenados, con parámetros tipados explícitamente (`decimal(18,2)`, `nvarchar(n)`).
- **DTOs de entrada:** el cliente no puede enviar `Id` ni `CreatedDate` (los genera la base de datos), evitando *over-posting*. La validación se hace con DataAnnotations.
- **`UPDATE` / `DELETE` devuelven `@@ROWCOUNT`:** la API distingue "no existe" y responde `404`.
- **`SCOPE_IDENTITY()`** para obtener el Id generado en el `INSERT`.
- **`CreatedDate` con `GETUTCDATE()`** asignado por la base de datos.
- **Typed `HttpClient` con `IHttpClientFactory`** y timeout de 10 segundos para el consumo de la API externa.
- **Errores del proveedor externo** se traducen a `502 Bad Gateway`.
- **Coordenadas con cultura invariante** para evitar fallos por separador decimal según la configuración regional.
- **`CancellationToken`** propagado hasta la base de datos y las llamadas HTTP.

## Posibles mejoras

- Pruebas unitarias (xUnit + Moq) para repositorio y servicio de clima
- Paginación y filtros en `GET /api/products`
- Caché del clima (`IMemoryCache`)
- Capa de servicios si crece la lógica de negocio
- Docker Compose con SQL Server


DEVELOPED BY Ing-Cristian Tascón
Si lo puedes imaginar se puede programar
