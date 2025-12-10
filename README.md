# Proyecto TalentoPlus

Este proyecto es una solución que incluye una aplicación web administrativa (`TalentoAdmin.Web`) y una API (`TalentoPlusAPI`) para la gestión de empleados y departamentos, con funcionalidades de autenticación JWT, envío de correos electrónicos y generación de documentos PDF.

## Estructura del Proyecto

La solución `TalentoPlus.sln` contiene los siguientes proyectos:

*   **`TalentoAdmin.Web`**: Aplicación web ASP.NET Core MVC para la administración.
*   **`TalentoPlusAPI`**: API RESTful ASP.NET Core para la gestión de empleados, departamentos, autenticación y funcionalidades adicionales.
*   **`Models`**: Contiene modelos de datos compartidos (aunque en esta iteración, los modelos de la API y Web son independientes).

## Características Implementadas (Hasta Ahora)

### TalentoAdmin.Web
*   **Patrón de Repositorio**: Implementado para `Employee`, `Department` y `Admin` para una mejor separación de preocupaciones y testabilidad.
    *   `IGenericRepository<T>` y `GenericRepository<T>`
    *   Repositorios específicos: `IEmployeeRepository`, `IDepartmentRepository`, `IAdminRepository` y sus implementaciones.
*   **Inyección de Dependencias**: Los repositorios están registrados en el contenedor de DI.
*   **Refactorización de Controladores y Servicios**:
    *   `CrudEmpleoyerController`: Usa `IEmployeeRepository` y `IDepartmentRepository` con carga ansiosa (eager loading) para departamentos.
    *   `AdminController`: Usa `IEmployeeRepository` para estadísticas.
    *   `ExportController`: Usa `IEmployeeRepository` para generar PDFs de CV.
    *   `ExcelImportService`: Usa `IEmployeeRepository` y `IDepartmentRepository` para la importación de datos.
    *   `AccountController`: Usa `IAdminRepository` para la gestión de administradores.
*   **Manejo de Nulabilidad**: Se han corregido advertencias de nulabilidad en los repositorios y servicios.

### TalentoPlusAPI
*   **Patrón de Repositorio**: Implementado para `Empleado` y `Departamento`.
    *   `IGenericRepository<T>` y `GenericRepository<T>`
    *   Repositorios específicos: `IEmpleadoRepository`, `IDepartamentoRepository` y sus implementaciones.
*   **Modelos de Datos**: `Empleado` y `Departamento`.
*   **DbContext**: `AppDbContext` configurado para PostgreSQL.
*   **DTOs**: `RegistroDto` y `LoginDto` para la transferencia de datos.
*   **Servicios**:
    *   `EmailService`: Para el envío de correos de bienvenida, configurado para leer credenciales SMTP desde `appsettings.json`. Incluye manejo de errores y limpieza de contraseñas.
    *   `JwtService`: Para la generación de JSON Web Tokens (JWT), configurado para leer la clave secreta desde `appsettings.json`.
*   **Controlador de Empleados (`EmpleadosController`)**:
    *   **Endpoints Públicos**:
        *   `GET /api/Empleados/departamentos`: Lista todos los departamentos.
        *   `POST /api/Empleados/registro`: Permite el auto-registro de empleados, hashea la contraseña, guarda en DB y envía correo de bienvenida.
        *   `POST /api/Empleados/login`: Autentica al empleado y devuelve un JWT.
    *   **Endpoints Protegidos (requieren JWT)**:
        *   `GET /api/Empleados/mi-informacion`: Devuelve la información del empleado autenticado.
        *   `GET /api/Empleados/mi-hoja-vida`: Genera y descarga un PDF con la hoja de vida del empleado autenticado.
*   **Autenticación JWT**: Configurada en `Program.cs` para validar tokens.
*   **Inyección de Dependencias**: Todos los repositorios y servicios están registrados.
*   **Data Seeding**: `Program.cs` incluye lógica para crear departamentos por defecto si la tabla está vacía.
*   **Swagger UI**: Configurado para ser la página de inicio en desarrollo y para soportar autorización JWT.

## Prerrequisitos

Antes de ejecutar el proyecto, asegúrate de tener instalado:

*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [PostgreSQL](https://www.postgresql.org/download/) (y un servidor PostgreSQL en ejecución)
*   Una herramienta para gestionar tu base de datos PostgreSQL (ej. pgAdmin, DBeaver).

## Configuración Inicial

1.  **Clonar el Repositorio**:
    ```bash
    git clone <URL_DEL_REPOSITORIO>
    cd TalentoPlus
    ```

2.  **Configurar `appsettings.json` para `TalentoPlusAPI`**:
    Navega a la carpeta de la API:
    ```bash
    cd TalentoPlusAPI
    ```
    Abre el archivo `appsettings.json` y actualiza las siguientes secciones:

    *   **`ConnectionStrings:DefaultConnection`**:
        Asegúrate de que la cadena de conexión apunte a tu servidor PostgreSQL y que la contraseña sea correcta.
        ```json
        "ConnectionStrings": {
          "DefaultConnection": "Host=127.0.0.1;Port=5433;Database=TalentoPlusDb;Username=postgres;Password=TU_CONTRASEÑA_POSTGRES;SSL Mode=Disable"
        },
        ```
        **Importante**: Asegúrate de que tu servidor PostgreSQL esté corriendo en el puerto especificado (ej. `5433`) y que la base de datos `TalentoPlusDb` exista o pueda ser creada por el usuario `postgres`.

    *   **`Jwt:Key`**:
        Reemplaza el placeholder con una clave secreta **larga y segura** (al menos 32 caracteres para HS256).
        ```json
        "Jwt": {
          "Key": "TU_CLAVE_SECRETA_JWT_MUY_LARGA_Y_SEGURA_AQUI"
        },
        ```

    *   **`Smtp`**:
        Configura los detalles de tu servidor SMTP real para el envío de correos.
        ```json
        "Smtp": {
          "Server": "smtp.tuproveedor.com", // Ej: smtp.gmail.com
          "Port": 587,
          "User": "tu_correo@dominio.com",
          "Pass": "TU_CONTRASEÑA_SMTP_O_DE_APLICACION",
          "FromEmail": "tu_correo@dominio.com",
          "FromName": "TalentoPlus"
        }
        ```
        **Nota para Gmail**: Si usas Gmail y tienes la verificación en dos pasos, necesitarás generar una "contraseña de aplicación" en la configuración de seguridad de tu cuenta de Google para usarla como `Pass`.

3.  **Aplicar Migraciones de Entity Framework Core (para `TalentoPlusAPI`)**:
    Desde la carpeta `TalentoPlusAPI`:
    ```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```
    Esto creará las tablas `Empleados` y `Departamentos` en tu base de datos PostgreSQL.

## Cómo Ejecutar la API (`TalentoPlusAPI`)

Desde la carpeta `TalentoPlusAPI`:

```bash
dotnet run
```

La API se iniciará y te indicará la URL donde está escuchando (ej. `http://localhost:5016`).

## Cómo Testear la API (Usando Swagger UI)

Una vez que la API esté corriendo, abre tu navegador y ve a `http://localhost:5016/`. Deberías ser redirigido automáticamente a la interfaz de Swagger UI.

### 1. Listar Departamentos (Endpoint Público)

1.  Expande `GET /api/Empleados/departamentos`.
2.  Haz clic en "Try it out" y luego en "Execute".
3.  Verifica la respuesta (`Code: 200`). Deberías ver los departamentos por defecto que se crearon al iniciar la API. Anota algunos `id` de departamento.

### 2. Registrar un Empleado (Endpoint Público)

1.  Expande `POST /api/Empleados/registro`.
2.  Haz clic en "Try it out".
3.  En "Request body", introduce los datos del empleado. **Asegúrate de usar un `departamentoId` válido** de los que obtuviste en el paso anterior.
    ```json
    {
      "nombre": "Tu Nombre",
      "documento": "TuDocumentoID",
      "correo": "tu.correo@ejemplo.com",
      "password": "TuPasswordSeguro123",
      "departamentoId": 1 
    }
    ```
4.  Haz clic en "Execute".
5.  Verifica la respuesta (`Code: 200`). Deberías recibir el mensaje "Registro exitoso, revisa tu correo." y, si tu configuración SMTP es correcta, un correo de bienvenida.

### 3. Iniciar Sesión y Obtener Token (Endpoint Público)

1.  Expande `POST /api/Empleados/login`.
2.  Haz clic en "Try it out".
3.  En "Request body", introduce las credenciales del empleado que acabas de registrar.
    ```json
    {
      "correo": "tu.correo@ejemplo.com",
      "documento": "TuDocumentoID",
      "password": "TuPasswordSeguro123"
    }
    ```
4.  Haz clic en "Execute".
5.  Verifica la respuesta (`Code: 200`). Copia el valor completo del `token` que se muestra en el "Response body".

### 4. Autorizar Solicitudes en Swagger UI

1.  Haz clic en el botón **"Authorize"** (o el icono del candado) en la parte superior de la página de Swagger UI.
2.  En el campo de texto "Value", pega el token que copiaste, **precedido por `Bearer ` y un espacio**.
    ```
    Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ...[tu token largo aquí]...
    ```
3.  Haz clic en "Authorize" y luego en "Close".

### 5. Consultar Mi Información (Endpoint Protegido)

1.  Expande `GET /api/Empleados/mi-informacion`.
2.  Haz clic en "Try it out" y luego en "Execute".
3.  Verifica la respuesta (`Code: 200`). Deberías ver la información del empleado asociado al token.

### 6. Descargar Mi Hoja de Vida (Endpoint Protegido)

1.  Expande `GET /api/Empleados/mi-hoja-vida`.
2.  Haz clic en "Try it out" y luego en "Execute".
3.  Verifica la respuesta (`Code: 200`). Deberías ver un botón "Download file" en el "Response body". Haz clic para descargar tu CV en PDF.

---

## Solución de Problemas Comunes

*   **`Failed to connect to 127.0.0.1:5433` / `Connection refused`**: Tu servidor PostgreSQL no está corriendo o no está escuchando en el puerto y dirección IP especificados en `appsettings.json`. Asegúrate de que PostgreSQL esté activo y que el puerto coincida.
*   **`no existe la relación «Empleados»`**: Las tablas de la base de datos no se han creado. Ejecuta `dotnet ef migrations add InitialCreate` y `dotnet ef database update` desde la carpeta `TalentoPlusAPI`.
*   **`viola la llave foránea «FK_Empleados_Departamentos_DepartamentoId»`**: Estás intentando registrar un empleado con un `DepartamentoId` que no existe en la tabla `Departamentos`. Usa `GET /api/Empleados/departamentos` para ver los IDs válidos.
*   **`Name or service not known` (Error de EmailService)**: La configuración `Smtp` en `appsettings.json` es incorrecta. El `Server` no es un nombre de host válido o no se puede resolver.
*   **`Error enviando correo: Authentication unsuccessful`**: Las credenciales (`User`, `Pass`) en la sección `Smtp` de `appsettings.json` son incorrectas o tu proveedor de correo requiere una "contraseña de aplicación" (ej. Gmail con 2FA).
*   **`invalid token` después de autorizar**:
    *   La clave `Jwt:Key` en `appsettings.json` no es la misma que se usó para generar el token. Asegúrate de que sea una clave larga y segura, y que sea idéntica en `appsettings.json`.
    *   Después de cambiar la clave en `appsettings.json`, siempre debes `dotnet clean`, `dotnet build`, `dotnet run`, y luego **generar un NUEVO token** iniciando sesión nuevamente.

---
