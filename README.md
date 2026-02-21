TechnicalTest API

API REST desarrollada en .NET siguiendo principios de Clean
Architecture. Utiliza Entity Framework Core con SQLite, validaciones con
FluentValidation y seguridad mediante API Key.

------------------------------------------------------------------------

Tecnologías Utilizadas

-   .NET 10
-   ASP.NET Core Minimal API
-   Entity Framework Core
-   SQLite
-   FluentValidation
-   Microsoft.Extensions.Identity.Core (PasswordHasher)
-   Swagger (Swashbuckle)

------------------------------------------------------------------------

Arquitectura

La solución está organizada en las siguientes capas:

-   TechnicalTest.Domain
-   TechnicalTest.Application
-   TechnicalTest.Infrastructure
-   TechnicalTest.Api

Se aplica separación de responsabilidades siguiendo principios de Clean
Architecture.

------------------------------------------------------------------------

Cómo ejecutar el proyecto

Opción 1 – Visual Studio

1.  Abrir la solución TechnicalTest.sln
2.  Establecer TechnicalTest.Api como Startup Project
3.  Ejecutar con F5
4.  Acceder a Swagger en: https://localhost:/swagger

El puerto se muestra en la consola al ejecutar el proyecto.

Opción 2 – dotnet CLI

Desde la carpeta raíz:

dotnet restore dotnet build dotnet run –project TechnicalTest.Api

------------------------------------------------------------------------

Configuración (appsettings.json)

{ “ApiKey”: “super-secret-key”, “ConnectionStrings”: { “Default”: “Data
Source=app.db” } }

-   ApiKey: Clave requerida en todos los endpoints.
-   Default: Conexión a base SQLite.

------------------------------------------------------------------------

API Key

Todos los endpoints requieren el header:

X-API-KEY: super-secret-key

Ejemplo de headers:

X-API-KEY: super-secret-key Content-Type: application/json

------------------------------------------------------------------------

Base de Datos (SQLite)

Se utiliza SQLite mediante EF Core. La base se crea mediante
migraciones. El archivo app.db se genera automáticamente al aplicar las
migraciones.

------------------------------------------------------------------------

Cómo crear / aplicar migraciones

Desde Visual Studio (Package Manager Console):

Add-Migration InitialCreate -Project TechnicalTest.Infrastructure
-StartupProject TechnicalTest.Api Update-Database -Project
TechnicalTest.Infrastructure -StartupProject TechnicalTest.Api

Esto genera las migraciones en la capa Infrastructure y crea/actualiza
la base de datos.

------------------------------------------------------------------------

Modelo de Datos

Tabla Users - Id (int, PK, autoincrement) - Name (string, requerido) -
Email (string, requerido, único) - IsActive (bool, por defecto true) -
Password (almacenado hasheado)

Tabla Addresses - Relación 1:N con Users

Tabla Currencies - Code (único) - Name - RateToBase (> 0)

------------------------------------------------------------------------

Password

El password se almacena hasheado utilizando PasswordHasher de
Microsoft.Extensions.Identity.Core. Nunca se guarda en texto plano ni se
devuelve en los responses.

------------------------------------------------------------------------

Endpoints Implementados

Health GET /health

Users POST /users GET /users GET /users/{id} PUT /users/{id} DELETE
/users/{id}

Addresses POST /users/{userId}/addresses GET /users/{userId}/addresses
PUT /addresses/{id} DELETE /addresses/{id}

Currencies GET /currencies POST /currencies

Currency Conversion POST /currency/convert

------------------------------------------------------------------------

Validaciones Implementadas

-   Email requerido y único
-   Password obligatorio
-   RateToBase > 0
-   Amount > 0 en conversiones
-   Usuario debe existir para crear dirección
-   API Key requerida en todos los endpoints

------------------------------------------------------------------------

Testing

Todos los endpoints fueron probados manualmente con Postman. La
evidencia con capturas se encuentra en la carpeta:

/evidence

Incluye: - Casos 200 / 201 - Casos 400 (validaciones) - Casos 401 (API
Key) - Casos 404 (not found) - Evidencia de password hasheado en base de
datos

------------------------------------------------------------------------

Implementado

-   Clean Architecture
-   EF Core + SQLite
-   Migraciones
-   API Key Middleware
-   FluentValidation
-   Password hasheado
-   CRUD completo de Users
-   CRUD completo de Addresses
-   Gestión de Currencies
-   Conversión de monedas
-   Swagger

------------------------------------------------------------------------


Estado Final

El proyecto compila correctamente. La base de datos se crea mediante
migraciones. Cumple todos los requerimientos especificados en la prueba
técnica.
