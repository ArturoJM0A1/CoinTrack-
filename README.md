# CoinTrack

Aplicación web de finanzas personales construida con ASP.NET Core MVC, .NET 10, Entity Framework Core y SQLite.

## Requisitos

- .NET SDK 10.0
- Git

## Ejecutar

```bash
git clone https://github.com/ArturoJM0A1/CoinTrack-.git
cd CoinTrack-
dotnet restore
dotnet run --project src/CoinTrack.Web
```

La aplicación crea el archivo SQLite `cointrack.db` en el directorio de datos de la aplicación al iniciar. Abre la URL que muestra ASP.NET Core en la consola.

## Pruebas

```bash
dotnet test
```

## Estructura

- `src/CoinTrack.Web/Models`: entidades y modelos de entrada.
- `src/CoinTrack.Web/Interfaces`: contratos de servicios.
- `src/CoinTrack.Web/Services`: reglas de negocio, operaciones financieras y proyecciones.
- `src/CoinTrack.Web/Data`: DbContext, configuración de persistencia e inicialización.
- `src/CoinTrack.Web/Validators`: validaciones de dominio.
- `src/CoinTrack.Web/Controllers` y `Views`: presentación MVC.
- `tests/CoinTrack.Tests`: pruebas unitarias e integración ligera de reglas financieras.

## Reglas financieras

- Los importes monetarios se representan con `decimal`; la persistencia SQLite serializa los importes como texto decimal invariante para evitar conversiones a punto flotante binario.
- Depósitos, retiros y aportaciones se guardan en un historial inmutable de movimientos.
- Retiros y aportaciones se ejecutan en una transacción SQLite; si cualquier validación falla, no se persiste ningún cambio.
- Cada envío de movimiento incluye una clave de idempotencia única para rechazar reintentos duplicados.
- El saldo de la cuenta se actualiza dentro de la misma transacción que registra el movimiento.
- Las metas no admiten objetivos no positivos. Los excedentes se permiten solo si la meta tiene habilitada esa opción.

## Base de datos y migraciones

La aplicación usa SQLite por defecto. El esquema inicial se crea de forma automática al iniciar mediante EF Core. Para administrar migraciones explícitas, instala la herramienta y ejecuta:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/CoinTrack.Web --startup-project src/CoinTrack.Web
dotnet ef database update --project src/CoinTrack.Web --startup-project src/CoinTrack.Web
```

El archivo de base de datos es local y está excluido del control de versiones. Conserva una copia de seguridad antes de actualizar el esquema en instalaciones con datos reales.

## Notas

La solución es un punto de partida funcional para un usuario local. No incluye autenticación multiusuario, sincronización en la nube ni integración bancaria. No introduzcas credenciales ni datos bancarios reales en el repositorio.
