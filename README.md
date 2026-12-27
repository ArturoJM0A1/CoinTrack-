# CoinTrack

**CoinTrack** es una aplicación web local para administrar finanzas personales con C#, ASP.NET Core MVC, Entity Framework Core y SQLite.

Permite administrar cuentas, registrar depósitos y retiros, crear metas de ahorro, aportar dinero a esas metas, consultar un resumen financiero y calcular proyecciones de cumplimiento.

> **Tipo de aplicación:** web local. CoinTrack se ejecuta en tu computadora y se utiliza desde el navegador mediante una dirección local, por ejemplo `http://localhost:5080`. Esta versión no es todavía un instalador nativo MSI/DMG ni una aplicación publicada en internet.

---

## 1. Requisitos de instalación

### Obligatorios

1. **.NET SDK 10.0**. Instala el SDK, no solamente el runtime, porque también se utiliza para compilar.
   - Descarga: https://dotnet.microsoft.com/download/dotnet/10.0
   - Comprueba la instalación:
     ```bash
     dotnet --version
     dotnet --list-sdks
     ```
     La versión mostrada debe comenzar por `10.0`.

2. **Git**, para clonar el repositorio.
   - Descarga: https://git-scm.com/downloads
   - Comprueba la instalación:
     ```bash
     git --version
     ```

### Opcionales para estudiar o modificar el código

- Visual Studio 2022 con la carga de trabajo de desarrollo de ASP.NET y web.
- Visual Studio Code con la extensión C# Dev Kit.
- JetBrains Rider con soporte para .NET.

No necesitas SQL Server: la aplicación utiliza SQLite y crea su archivo de base de datos al arrancar por primera vez.

## 2. Instalar desde el código fuente

Estos pasos funcionan en Windows, macOS y Linux. Ejecuta los comandos en PowerShell, Terminal o la terminal de tu distribución.

### Paso 1. Clonar el repositorio

```bash
git clone https://github.com/ArturoJM0A1/CoinTrack-.git
cd CoinTrack-
```

### Paso 2. Restaurar dependencias

```bash
dotnet restore CoinTrack.sln
```

Este comando descarga los paquetes NuGet declarados por los proyectos.

### Paso 3. Compilar la solución

```bash
dotnet build CoinTrack.sln --configuration Release
```

La solución contiene la aplicación web y el proyecto de pruebas. La compilación debe terminar sin errores.

### Paso 4. Ejecutar CoinTrack

```bash
dotnet run --project src/CoinTrack.Web
```

La terminal mostrará la dirección local donde está escuchando ASP.NET Core. Ábrela en tu navegador.

Para utilizar siempre el puerto 5080:

**Windows PowerShell**
```powershell
$env:ASPNETCORE_URLS = "http://localhost:5080"
dotnet run --project src/CoinTrack.Web
```

**macOS o Linux**
```bash
ASPNETCORE_URLS=http://localhost:5080 dotnet run --project src/CoinTrack.Web
```

Abre http://localhost:5080.

Para detener el servidor, vuelve a la terminal y presiona `Ctrl+C`.

### Paso 5. Configuración inicial

1. Abre la sección **Cuentas**.
2. Crea tu primera cuenta y elige su código de moneda, por ejemplo `MXN`, `USD` o `EUR`.
3. Introduce un saldo inicial si quieres registrar dinero que ya tenías disponible.
4. Crea una o varias metas de ahorro.
5. Registra depósitos, retiros o aportaciones a metas.

La primera cuenta determina la moneda base de esa instalación. Las cuentas posteriores deben utilizar la misma moneda. No se suman importes de monedas distintas porque esta versión todavía no implementa conversión de divisas.

## 3. Ejecutar desde Visual Studio o VS Code

### Visual Studio

1. Instala Visual Studio 2022 con la carga de trabajo **ASP.NET y desarrollo web**.
2. Clona el repositorio con Git o descarga el ZIP desde GitHub.
3. Abre `CoinTrack.sln`.
4. Espera a que Visual Studio restaure los paquetes NuGet.
5. Selecciona `CoinTrack.Web` como proyecto de inicio si no aparece seleccionado.
6. Ejecuta el proyecto y abre la dirección local que muestre la salida.

### Visual Studio Code

1. Abre la carpeta del repositorio.
2. Instala C# Dev Kit.
3. Abre una terminal integrada.
4. Ejecuta:
   ```bash
   dotnet restore CoinTrack.sln
   dotnet run --project src/CoinTrack.Web
   ```

## 4. Publicar una versión compilada

Esta opción prepara una carpeta de publicación para ejecutar CoinTrack sin abrir el código en un IDE.

### Publicación dependiente del runtime

Esta variante requiere que la computadora de destino tenga instalado el runtime de ASP.NET Core 10.

```bash
dotnet publish src/CoinTrack.Web/CoinTrack.Web.csproj --configuration Release --output ./artifacts/publish
```

En la computadora de destino, abre una terminal dentro de la carpeta de publicación y ejecuta:

```bash
dotnet CoinTrack.Web.dll
```

### Publicación autónoma para Windows x64

Esta variante incluye el runtime de .NET para Windows de 64 bits:

```bash
dotnet publish src/CoinTrack.Web/CoinTrack.Web.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true --output ./artifacts/publish/win-x64
```

Para ejecutarla desde PowerShell:

```powershell
cd .\artifacts\publish\win-x64
$env:ASPNETCORE_URLS = "http://localhost:5080"
.\CoinTrack.Web.exe
```

Abre http://localhost:5080 en el navegador.

### Publicación autónoma para otros sistemas

Sustituye el identificador de plataforma en el comando de publicación:

| Sistema de destino | Identificador |
|---|---|
| Windows x64 | `win-x64` |
| Linux x64 | `linux-x64` |
| macOS con Apple Silicon | `osx-arm64` |
| macOS Intel | `osx-x64` |

Ejemplo para Linux x64:

```bash
dotnet publish src/CoinTrack.Web/CoinTrack.Web.csproj --configuration Release --runtime linux-x64 --self-contained true -p:PublishSingleFile=true --output ./artifacts/publish/linux-x64
```

Después:

```bash
cd artifacts/publish/linux-x64
chmod +x CoinTrack.Web
ASPNETCORE_URLS=http://localhost:5080 ./CoinTrack.Web
```

**Importante:** distribuye y conserva la carpeta de publicación completa, no únicamente el ejecutable. Allí también se encuentran la configuración y los archivos estáticos de la interfaz. La publicación autónoma es una carpeta ejecutable, no un instalador gráfico del sistema operativo.

## 5. Base de datos y conservación de información

CoinTrack utiliza **SQLite**. La cadena de conexión está en `src/CoinTrack.Web/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "CoinTrack": "Data Source=cointrack.db;Cache=Shared;Foreign Keys=True"
  }
}
```

El nombre `cointrack.db` es una ruta relativa al directorio de trabajo del proceso. Por eso:

- Cuando ejecutas desde el código fuente, el archivo se crea en el directorio de trabajo usado para iniciar la aplicación.
- Cuando ejecutas la publicación, inicia el ejecutable desde su carpeta de publicación para mantener el archivo de datos allí.
- El archivo está excluido de Git mediante `.gitignore`.

**Copia de seguridad:** detén CoinTrack y copia `cointrack.db` a una ubicación segura. No subas una base de datos con tus datos personales al repositorio.

Al iniciar, CoinTrack aplica las migraciones pendientes de Entity Framework Core. Esto permite actualizar el esquema sin eliminar los registros existentes.

## 6. Ejecutar las pruebas

Desde la raíz del repositorio:

```bash
dotnet test CoinTrack.sln --configuration Release
```

Las pruebas utilizan SQLite en memoria para comprobar reglas de negocio sin escribir datos en tu base local.

Se prueban depósitos, retiros, saldos insuficientes, aportaciones, excedentes, movimientos duplicados, monedas incompatibles, metas completadas y proyecciones mensuales.

## 7. Migraciones de Entity Framework Core

La herramienta local `dotnet-ef` está fijada a la versión 10.0.16 mediante `.config/dotnet-tools.json`.

Restaura la herramienta:

```bash
dotnet tool restore
```

Después de modificar una entidad o el modelo de datos, crea una migración:

```bash
dotnet ef migrations add NombreDelCambio --project src/CoinTrack.Web --startup-project src/CoinTrack.Web
```

Para aplicar la migración manualmente:

```bash
dotnet ef database update --project src/CoinTrack.Web --startup-project src/CoinTrack.Web
```

La aplicación también aplica las migraciones automáticamente al iniciar. Antes de actualizar una instalación que ya contiene datos, haz una copia de seguridad.

## 8. Arquitectura del proyecto

| Carpeta | Responsabilidad |
|---|---|
| `Models` | Entidades, comandos y modelos de entrada/salida. |
| `Interfaces` | Contratos que definen lo que cada servicio ofrece. |
| `Services` | Reglas de negocio, movimientos, resúmenes y proyecciones. |
| `Data` | Contexto de EF Core, relaciones, conversores e inicialización. |
| `Data/Migrations` | Versiones del esquema de la base de datos. |
| `Validators` | Reglas reutilizables de validación financiera. |
| `Controllers` | Reciben solicitudes HTTP y coordinan los servicios. |
| `Views` | Interfaz Razor que presenta formularios y resultados. |
| `wwwroot` | CSS y recursos estáticos. |
| `tests` | Pruebas automatizadas de las reglas del dominio. |

Para estudiar el código paso a paso, continúa con **[docs/GUIA_DE_ESTUDIO.md](docs/GUIA_DE_ESTUDIO.md)**.

## 9. Solución de problemas frecuentes

**El comando `dotnet` no existe**

Instala el SDK .NET 10 y abre una terminal nueva. Comprueba con `dotnet --list-sdks`.

**El puerto ya está ocupado**

Usa otro puerto, por ejemplo `http://localhost:5081`, cambiando el valor de `ASPNETCORE_URLS`.

**La aplicación no puede escribir la base de datos**

Comprueba que el usuario tenga permisos de escritura en el directorio de trabajo y que el archivo no esté bloqueado por otro proceso.

**Cambiaste el modelo y falla la actualización de la base**

Comprueba si falta una migración. Ejecuta `dotnet tool restore`, crea la migración correspondiente y vuelve a iniciar la aplicación.

## 10. Alcance y seguridad

Esta versión está pensada para uso local de una persona. Todavía no incluye autenticación, perfiles de varios usuarios, sincronización en la nube, conexión bancaria ni conversión de divisas. No expongas el servidor a internet ni almacenes contraseñas, credenciales bancarias o secretos en este repositorio.
