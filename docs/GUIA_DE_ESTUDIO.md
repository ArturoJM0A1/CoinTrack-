# Guía de estudio de CoinTrack

Esta guía explica cómo recorrer CoinTrack para comprender su arquitectura y seguir una operación desde que el usuario la solicita hasta que queda guardada en SQLite.

La idea es aprender primero la estructura general, después las reglas financieras y finalmente la persistencia y la interfaz. Los comentarios XML y los comentarios dentro de los métodos del proyecto están escritos en español para facilitar esta lectura.

---

## 1. Preparar el entorno

Antes de estudiar el código:

1. Instala .NET SDK 10.
2. Clona el repositorio.
3. Ejecuta `dotnet restore CoinTrack.sln).
4. Ejecuta `dotnet test CoinTrack.sln) para verificar que el entorno funciona.
5. Inicia CoinTrack con `dotnet run --project src/CoinTrack.Web).

No necesitas datos reales. Para experimentar, crea una cuenta de prueba con importes ficticios.

## 2. Orden recomendado de lectura

### Etapa A. Cómo arranca la aplicación

Empieza por:

- `src/CoinTrack.Web/Program.cs`
- `src/CoinTrack.Web/appsettings.json`

En `Program.cs` observa cuatro responsabilidades:

1. Registrar MVC.
2. Registrar el contexto de base de datos.
3. Registrar interfaces y sus implementaciones en el contenedor de inyección de dependencias.
4. Configurar el pipeline HTTP y aplicar migraciones al iniciar.

**Concepto clave: inyección de dependencias.** Un controlador recibe una interfaz, por ejemplo `IAccountService`, y el contenedor proporciona `AccountService`. Así el controlador no necesita construir el servicio por sí mismo.

### Etapa B. Entender el modelo financiero

Lee estos archivos:

- `Models/Account.cs`
- `Models/Goal.cs`
- `Models/Transaction.cs`
- `Models/TransactionType.cs`

Preguntas para comprobar tu comprensión:

- ¿Qué representa cada entidad?
- ¿Por qué `Account` contiene una lista de movimientos y metas?
- ¿Por qué `GoalId` puede ser nulo en un movimiento?
- ¿Por qué los importes usan `decimal`?
- ¿Qué diferencia hay entre `Id` e `IdempotencyKey`?

Las tres entidades son el centro del dominio. Una cuenta representa dinero disponible; una meta representa dinero reservado como ahorro; un movimiento explica una operación que cambió esos valores.

### Etapa C. Validación y contratos

Continúa con:

- `Validators/FinancialValidator.cs`
- `Models/Commands.cs`
- `Models/FormModels.cs`
- `Interfaces/`

Distingue estos conceptos:

- **FormModel:** datos que llegan desde un formulario web y sus reglas de validación de entrada.
- **Command:** instrucción que un controlador entrega a un servicio para ejecutar una operación.
- **Interface:** contrato que describe métodos disponibles sin revelar cómo se implementan.
- **Exception de dominio:** error controlado que comunica que una operación viola una regla financiera.

Separar estos tipos permite que la misma regla se aplique aunque en el futuro se cree otra interfaz, por ejemplo una aplicación móvil o una API.

### Etapa D. Comprender la base de datos

Lee:

- `Data/AppDbContext.cs`
- `Data/MigrationModelBuilder.cs`
- `Data/DbInitializer.cs`
- `Data/Migrations/InitialCreate.cs`
- `Data/Migrations/AppDbContextModelSnapshot.cs`

Conceptos importantes:

- **DbContext:** unidad de trabajo de Entity Framework Core para consultar y guardar entidades.
- **Clave primaria:** identificador único de una fila.
- **Clave foránea:** vínculo que impide asociar un movimiento o meta a una cuenta inexistente.
- **Migración:** cambio versionado del esquema de la base de datos.
- **ValueConverter:** transformación entre el tipo de C# y el tipo almacenado por el proveedor.

SQLite no tiene un tipo decimal nativo que preserve exactamente la semántica de `decimal`. Por eso este proyecto convierte el importe a texto con cultura invariante y lo reconstruye como `decimal` al leerlo. En el modelo y en las operaciones de C# el importe continúa siendo `decimal`.

### Etapa E. Seguir los servicios

Lee los servicios en este orden:

1. `Services/AccountService.cs`
2. `Services/GoalService.cs`
3. `Services/TransactionService.cs`
4. `Services/SummaryService.cs`
5. `Services/SavingsProjectionService.cs`

Pon especial atención en `TransactionService`. Es el centro de las reglas financieras.

#### Flujo de un depósito

1. El servicio valida que el importe sea mayor que cero.
2. Comprueba que la clave de idempotencia no se haya usado.
3. Busca la cuenta.
4. Incrementa el saldo.
5. Crea una entidad `Transaction`.
6. Guarda el saldo y el historial dentro de una transacción de base de datos.
7. Confirma la transacción.

#### Flujo de un retiro

Es parecido al depósito, pero antes de restar compara el importe con el saldo disponible. Si no hay saldo suficiente, la operación falla y no se guarda un movimiento parcial.

#### Flujo de una aportación a una meta

1. Comprueba que exista una cuenta y una meta asociada a esa misma cuenta.
2. Comprueba que el saldo cubra la aportación.
3. Comprueba el dinero pendiente de la meta, salvo que `AllowExcess` esté activado.
4. Resta el importe de la cuenta.
5. Suma el importe al acumulado de la meta.
6. Registra el movimiento y confirma los cambios juntos.

**Concepto clave: atomicidad.** La transacción de base de datos hace que todas las escrituras se confirmen o se reviertan juntas.

### Etapa F. Entender la interfaz

Por último, revisa:

- `Controllers/`
- `Views/`
- `wwwroot/css/site.css`

Un controlador recibe una solicitud HTTP, valida el modelo de entrada, llama al servicio y decide qué vista o redirección devolver. La vista presenta la información; no debe contener reglas que modifiquen saldos.

Ejemplo: `TransactionsController` recibe el formulario, crea un `CreateTransactionCommand` y delega el movimiento a `TransactionService`.

---

## 3. Recorrido completo de una operación

Este es el recorrido de una aportación a una meta:

```text
Usuario
  |
  v
Formulario Views/Transactions/Create.cshtml
  |
  v
TransactionsController
  |  valida el FormModel
  |  convierte el formulario en CreateTransactionCommand
  v
ITransactionService
  |
  v
TransactionService
  |  valida importe, saldo, meta e idempotencia
  |  inicia transacción SQLite
  |  actualiza Account y Goal
  |  agrega Transaction al historial
  v
AppDbContext / Entity Framework Core
  |
  v
SQLite
  |  confirma todos los cambios juntos
  v
El controlador redirige al historial
```

Este patrón es importante: la vista no actualiza saldos y el controlador no implementa las reglas monetarias. El servicio es responsable de la operación.

## 4. Conceptos de ingeniería que conviene dominar

| Concepto | Qué significa en CoinTrack |
|---|---|
| MVC | Separación entre modelos, controladores y vistas. |
| Inyección de dependencias | Los servicios se proporcionan mediante interfaces registradas en `Program.cs`. |
| Repository/Service boundary | Los servicios concentran los casos de uso y reglas del dominio. |
| DTO / Command | Tipos específicos para transportar datos entre capas. |
| ORM | EF Core traduce operaciones de objetos C# a consultas SQL. |
| Migración | Historial de cambios del esquema. |
| Atomicidad | Varias escrituras se confirman o revierten como una sola operación. |
| Idempotencia | Repetir la misma petición no duplica un movimiento. |
| Concurrencia optimista | El campo `Version` ayuda a detectar actualizaciones simultáneas. |
| `decimal` | Tipo numérico recomendado para importes monetarios. |

## 5. Ejercicios para practicar

Realiza un cambio pequeño cada vez y añade una prueba antes de considerar terminado el cambio.

1. **Agregar una categoría de movimiento.** Añade la propiedad al modelo, configuración de EF Core, una migración, formulario, servicio y pruebas.
2. **Agregar filtros al historial.** Permite filtrar por tipo de movimiento y rango de fechas. Mantén las consultas en un servicio o capa de consulta.
3. **Agregar una meta con prioridad.** Añade un campo y úsalo para ordenar las metas. Practica migraciones y validaciones.
4. **Exportar un resumen CSV.** Crea un servicio que transforme el resumen en un archivo sin modificar datos financieros.
5. **Agregar autenticación.** Antes de permitir varios usuarios, incorpora identidad y asocia cada cuenta a un usuario. No basta con ocultar enlaces en la interfaz.

No implementes conversión cambiaria sumando monedas. Una conversión real debe definir como mínimo moneda de origen, moneda de destino, tipo de cambio y fecha del tipo de cambio.

## 6. Cómo leer y escribir los comentarios

Los comentarios XML sobre clases e interfaces describen su propósito y aparecen como ayuda contextual en el IDE. Los comentarios dentro de los métodos explican decisiones que no son evidentes, como por qué se abre una transacción o por qué un importe se convierte a texto al guardarse en SQLite.

Al añadir código, procura comentar el motivo de una decisión y no repetir literalmente lo que ya expresa el nombre de una variable o método. El objetivo es que puedas reconstruir el razonamiento del diseño cuando vuelvas a estudiar el proyecto.
