# Banking System API

Este es un proyecto backend construido con .NET para gestionar un sistema bancario básico. Permite manejar identidades de usuarios, apertura de cuentas, depósitos, transferencias y consultas de saldo.
 
 **URL del repositorio:** [https://github.com/mejia-jose/banking-system-backend](https://github.com/mejia-jose/banking-system-backend)
 **Rama:** `master`

## Estructura del Proyecto

El proyecto está diseñado siguiendo principios de Arquitectura Limpia y se divide en varios módulos principales:

- **BankingSystem.Api**: El punto de entrada principal (API REST), configurado con Swagger y autenticación JWT.
- **BankingSystem.Identity**: Módulo encargado de la gestión de usuarios, registro y login (Generación de Tokens).
- **BankingSystem.Accounts**: Módulo responsable de gestionar las cuentas bancarias, depósitos, transferencias y el historial de transacciones.
- **BankingSystem.Shared**: Módulo contenedor para lógica y componentes compartidos entre el resto de proyectos.

## Tecnologías y Paquetes

El proyecto hace uso de las siguientes tecnologías principales y librerías (NuGet packages):

- **Framework**: [.NET 8.0](https://dotnet.microsoft.com/)
- **Base de Datos & ORM**:
  - `Microsoft.EntityFrameworkCore` (v8.0.4) - Entity Framework Core.
  - `Npgsql.EntityFrameworkCore.PostgreSQL` (v8.0.4) - Provider de PostgreSQL para EF Core.
  - `EFCore.NamingConventions` (v8.0.3) - Convenciones de nombres tipo snake_case para la DB.
- **Seguridad & Autenticación**:
  - `Microsoft.AspNetCore.Authentication.JwtBearer` - Manejo de autenticación basada en JWT.
  - `System.IdentityModel.Tokens.Jwt` - Generación y validación de tokens JWT.
  - `BCrypt.Net-Next` - Hasheo seguro de contraseñas.
- **Documentación de API y Versionado**:
  - `Swashbuckle.AspNetCore` - Generación de Swagger UI.
  - `Asp.Versioning.Mvc` y `Asp.Versioning.Mvc.ApiExplorer` - Manejo del versionado de la API (ej. /api/v1/...).

## Decisiones Técnicas y Arquitectura

El diseño de esta solución se basó en varias decisiones clave para asegurar escalabilidad, mantenibilidad y un bajo acoplamiento:

1. **Diseño Modular**:
   - Se ha dividido la aplicación en **Módulos Independientes** (`BankingSystem.Identity` y `BankingSystem.Accounts`). Esto permite que cada dominio maneje sus propias reglas de negocio, base de datos (incluso si comparten el mismo motor) e inyección de dependencias. A futuro, esta separación facilita la migración hacia una arquitectura de microservicios si fuese necesario.

2. **Arquitectura Hexagonal (Puertos y Adaptadores)**:
   - Se implementó para aislar el núcleo de la aplicación (Dominio y Casos de Uso) de los detalles de infraestructura (Bases de datos, Controladores API). 
   - El Dominio define **Puertos** (Interfaces como `IAccountRepository`), mientras que la Infraestructura provee los **Adaptadores** (su implementación utilizando Entity Framework). Esta abstracción permite cambiar la tecnología de persistencia sin afectar la lógica de negocio.

3. **Estructuración por Funcionalidades (Feature-Based Folder Structure)**:
   - Dentro de la capa de Aplicación, el código está agrupado por **Casos de Uso** (ej. `Deposit`, `Transfer`, `LoginUser`) en lugar de agrupar todo por tipo técnicos (todas las interfaces juntas, todos los DTOs juntos). Esto mejora significativamente la cohesión, ya que si un desarrollador necesita modificar la transferencia, encontrará el comando, el resultado y la lógica agrupados en un solo lugar.

4. **Base de Datos - PostgreSQL**:
   - Se eligió **PostgreSQL** por ser un motor relacional de código abierto robusto, altamente compatible con .NET, que ofrece un excelente rendimiento, fuerte cumplimiento ACID (vital para transacciones bancarias) y soporte avanzado para tipos de datos Json (si se requiere a futuro). Además, es ideal tanto para entornos locales usando contenedores como para despliegues en la nube.

## Endpoints
 
 La API está organizada en dos módulos principales. Todos los endpoints de cuentas requieren un token JWT válido en el encabezado `Authorization`.
 
 ### Módulo de Identidad (`/api/v1/users`)
 - `POST /register`: Registra un nuevo usuario y crea automáticamente su primera cuenta bancaria.
 - `POST /login`: Autentica al usuario y devuelve un token JWT junto con sus datos básicos.
 
 ### Módulo de Cuentas (`/api/v1/accounts`)
 *Todos estos endpoints requieren autenticación.*
 - `GET /balance`: Obtiene el saldo actual del usuario autenticado.
 - `GET /history`: Recupera el historial de transacciones (depósitos y transferencias).
 - `GET /details`: Obtiene información detallada de la cuenta, incluyendo número de cuenta, tipo y moneda, historial de transacciones.
 - `POST /transfer`: Realiza una transferencia de fondos a otra cuenta.
 - `POST /deposit`: Realiza un depósito en la cuenta del usuario.
 
 ## Seguridad
 
 El sistema implementa múltiples capas de seguridad para garantizar la integridad de los datos y la protección de los recursos:
 
 1.  **Autenticación JWT (JSON Web Tokens)**:
     - Se utiliza para la identificación y gestión de sesiones de usuario.
     - El módulo `BankingSystem.Identity` incluye un `JwtProvider` que genera tokens firmados tras un inicio de sesión exitoso.
     - Los tokens contienen información esencial (*Claims*) como el ID del usuario y su correo electrónico.
 
 2.  **Autorización Basada en Atributos**:
     - Los endpoints sensibles están protegidos mediante el atributo `[Authorize]`.
     - Se utilizan filtros personalizados como `RequireJwtUserId` para asegurar que las operaciones (ej. transferencias o depósitos) solo puedan ser realizadas por el propietario legítimo de la cuenta, validando el ID del usuario contra el token JWT.
 
 3.  **Validaciones de Dominio (DDD)**:
     - Siguiendo los principios de Diseño Dirigido por el Dominio, las reglas de negocio se validan directamente en las entidades.
     - Clases como `IdentityUserValidator`, `AccountValidator` y `TransactionValidator` encapsulan la lógica de validación antes de permitir cambios en el estado del sistema.
 
 4.  **Manejo de Errores con el Patrón Result**:
     - Se utiliza un objeto `Result` (o `Result<T>`) para comunicar el éxito o fracaso de las operaciones de negocio.
     - Esto evita el uso de excepciones para el flujo normal del programa y permite que la API retorne respuestas claras y consistentes (ej. Errores de validación, fondos insuficientes).
 
 ## Requisitos previos

- [.NET SDK](https://dotnet.microsoft.com/download)
- Base de datos relacional (Entity Framework Core)

## Configuración y ejecución
 
 1. **Clonar el Repositorio**: 
    ```bash
    git clone https://github.com/mejia-jose/banking-system-backend.git
    ```
 2. **Restaurar Paquetes**: Ubicarse en la raíz del proyecto y ejecutar:
    ```bash
    dotnet restore
    ```
 3. **Configurar el archivo appsettings.json**: Configurar la cadena de conexión en `src/BankingSystem.Api/appsettings.json`:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Host=localhost;Database=banking_system;Username=tu_usuario;Password=tu_contraseña"
    }
    ```
 4. **Ejecutar Migraciones**: Ejecuta los siguientes comandos para aplicar las migraciones de los contextos de Identity y Accounts:
    ```bash
    dotnet ef database update --context IdentityDbContext --project src/BankingSystem.Identity --startup-project src/BankingSystem.Api
    dotnet ef database update --context AccountsDbContext --project src/BankingSystem.Accounts --startup-project src/BankingSystem.Api
    ```
 5. **Ejecutar API**:
    ```bash
    dotnet run --project src/BankingSystem.Api
    ```
 
 Una vez en ejecución, la documentación de la API se encontrará disponible mediante Swagger.
