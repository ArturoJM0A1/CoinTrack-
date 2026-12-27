# CoinTrack

Aplicación web de finanzas personales construida con ASP.NET Core MVC, C# .NET 10 LTS, Entity Framework Core 10 y SQLite.

## Requisitos

- .NET SDK 10.0
- Git

## Ejecutar localmente

```bash
git clone https://github.com/ArturoJM0A1/CoinTrack-.git
cd CoinTrack-
dotnet restore CoinTrack.sln
dotnet run --project src/CoinTrack.Web
```

Abre la dirección local que ASP.NET Core muestra en la consola. La base de datos `cointrack.db` se crea y migra automáticamente al iniciar; el archivo se mantiene en el directorio de trabajo y está excluido de Git.

## Pruebas

```bash
dotnet test CoinTrack.sln --configuration Release
```

Las pruebas usan SQLite en memoria y ejercitan depósitos, retiros, aportaciones, reglas de saldo, idempotencia y proyecciones mensuales.

## Estructura

- `Models`: entidades `Account`, `Goal`, `Transaction`, comandos, formularios y modelos de resumen.
- `Interfaces`: contratos de los servicios.
- `Services`: operaciones financieras, resumen y proyección de ahorro.
- `Data`: `AppDbContext`, inicializador y migraciones EF Core.
- `Validators`: validaciones de dominio.
- `Controllers` y `Views`: endpoints MVC y pantallas web.
- `wwwroot/css`: estilos de interfaz.
- `tests/CoinTrack.Tests`: pruebas automatizadas.

## Reglas e integridad monetaria

- Todo importe se representa en C# con `decimal`. SQLite almacena los importes serializados como texto decimal invariante mediante un `ValueConverter`, evitando aproximaciones binarias de `REAL`.
- Cada depósito, retiro o aportación genera un registro en el historial.
- Retiros y aportaciones actualizan la cuenta y, en su caso, la meta dentro de una transacción de base de datos.
- El número de versión de la cuenta actúa como token de concurrencia. La clave de idempotencia tiene un índice único para rechazar envíos duplicados.
- Las metas requieren un objetivo positivo. No aceptan excedentes salvo que se active explícitamente esa opción.
- La primera cuenta determina la moneda base de la instalación. Las cuentas posteriores deben usar esa moneda para evitar sumar importes incompatibles; no se realiza conversión cambiaria.

## Migraciones

La migración inicial está incluida y se aplica automáticamente al arrancar con `Database.Migrate()`. Para crear una migración adicional después de modificar los modelos:

```bash
dotnet tool restore
dotnet ef migrations add NombreDelCambio --project src/CoinTrack.Web --startup-project src/CoinTrack.Web
dotnet ef database update --project src/CoinTrack.Web --startup-project src/CoinTrack.Web
```

La herramienta local `dotnet-ef` está fijada a la versión 10.0.16 para coincidir con EF Core del proyecto. Antes de aplicar cambios de esquema en una instalación con datos, haz una copia de seguridad de `cointrack.db`.

## Alcance

CoinTrack es una aplicación local de un usuario. Esta primera versión no incluye autenticación, sincronización en la nube ni conexión con instituciones bancarias. No almacenes contraseñas ni credenciales financieras en el repositorio.
