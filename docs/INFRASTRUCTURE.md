# Infraestructura y entornos

## Proveedores y estado de decisión

| Servicio | Estado |
| --- | --- |
| Supabase PostgreSQL y Storage | PostgreSQL DEV creado manualmente por Rodrigo; Storage no configurado y PROD no creado. |
| Vercel para frontend | Candidato aprobado para evaluación; contratación y configuración no decididas. |
| Render para backend | Candidato aprobado para evaluación; contratación y configuración no decididas. |
| Railway para backend | Alternativa que podrá evaluarse si es necesario. |
| GitHub | Repositorio y posible base de automatización futura de despliegues. |

## DEV y PROD

Se utilizarán entornos separados: **DEV** para desarrollo y pruebas con datos ficticios; **PROD** para usuarios, inscripciones y competiciones reales. La estrategia aprobada contempla proyectos Supabase independientes. DEV podrá compartirse entre PC y notebook, sin asumir que los repositorios locales de ambos equipos estén sincronizados. Siempre que sea posible se usarán datos ficticios en pruebas.

## Integración local verificada en R02-D4

| Componente | Configuración local efectiva |
| --- | --- |
| Frontend Vite | `http://127.0.0.1:5173/`, puerto estricto y escucha local. |
| Backend HTTP | `http://127.0.0.1:5141/` mediante el perfil `http` en Development. |
| Salud | `GET http://127.0.0.1:5141/api/health`; no comprueba servicios externos. |
| OpenAPI | `http://127.0.0.1:5141/openapi/v1.json`, solo en Development. |
| Bruno | `bruno/`, entorno compartido `development` con `apiBaseUrl=http://127.0.0.1:5141`. |

El frontend lee `VITE_API_BASE_URL` de `frontend/.env.local`, creado a partir del `frontend/.env.example` versionable. `.env.local` está excluido de Git. La variable contiene solo el origen de la API; las variables `VITE_` son accesibles desde el código del navegador y no deben contener credenciales. Una configuración ausente o inválida se informa en la pantalla; no se supone una dirección local para Production.

En Development, GKBattle.API permite CORS únicamente desde `http://127.0.0.1:5173` y `http://localhost:5173`, para `GET`, sin credenciales ni encabezados de solicitud personalizados. El preflight `OPTIONS` de `GET` sin encabezados personalizados respondió 204 con el origen y método permitidos. Un origen no autorizado no recibió `Access-Control-Allow-Origin`. En una ejecución local Production en `127.0.0.1:5142`, la salud respondió 200, los orígenes locales no recibieron permiso CORS y OpenAPI respondió 404. No hay orígenes de producción configurados ni despliegue.

La colección Bruno utiliza archivos `.bru` y `bruno.json` sin secretos, abiertos y ejecutados en Bruno 4.2.1. Su entorno `development` es compartible; no contiene claves ni tokens. La ejecución local requiere que cada equipo ajuste sus propias herramientas y configuración si difieren sus puertos; la notebook aún no se verificó.

## Base de datos y migraciones

PostgreSQL DEV está alojado en Supabase; DataAccess ya dispone de las dependencias EF Core/PostgreSQL y un `DbContext` base registrado desde la API, pero aún no realiza persistencia funcional. Las migraciones de Entity Framework Core serán el mecanismo principal para versionar cambios de esquema. Se evitarán cambios manuales de esquema que no queden reflejados en código versionado. No se exige instalar PostgreSQL localmente. El acceso TCP al Session pooler desde la PC se comprobó en R02-E2.1. En R02-E2.4 una prueba optativa abrió una conexión Npgsql con `VerifyFull`, ejecutó `SELECT 1` con resultado 1 y la cerró. La planificación aprobó el cierre de [GK-P02](DECISIONS.md#pendientes-identificados-en-planificación) **solo respecto de Supabase DEV desde esta PC**; notebook y PROD no fueron verificados.

### Preparación R02-E1: estado comprobado y dependencias propuestas

Al ejecutar R02-E1 en la PC, la solución `backend/GKBattle.slnx` ya contenía API, BusinessLogic, Domain, DataAccess, Shared, UnitTests e IntegrationTests, todos con `net10.0`. API referenciaba BusinessLogic y DataAccess; DataAccess, BusinessLogic y Domain. Los paquetes directos en ese momento eran `Microsoft.AspNetCore.OpenApi` 10.0.11 en API y, para pruebas, `Microsoft.AspNetCore.Mvc.Testing` 10.0.11, xUnit 2.9.3, xUnit runner 3.1.4 y `Microsoft.NET.Test.Sdk` 17.14.1. **En E1** no había referencias EF Core o Npgsql, `DbContext`, migraciones, `UserSecretsId` ni clave `ConnectionStrings` en los archivos de configuración de la API. `dotnet-ef` 10.0.11 estaba instalado globalmente en esta PC; no se detectó herramienta local ni manifiesto. La notebook no se comprobó.

La propuesta registrada en R02-E1 usaba las siguientes versiones, entonces **verificadas en metadatos de NuGet, no restauradas ni compiladas en GKBattle**. Las dependencias incorporadas se revalidaron en E3.1; Design y la herramienta de migraciones siguen como propuestas futuras:

| Componente | Versión propuesta | Destino y necesidad |
| --- | --- | --- |
| [`Npgsql.EntityFrameworkCore.PostgreSQL`](https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL/10.0.4) | 10.0.4 | Referencia directa necesaria en DataAccess para EF Core/PostgreSQL. Incluye como dependencias EF Core, EF Core Relational y Npgsql. |
| [`Microsoft.EntityFrameworkCore`](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/10.0.16) | 10.0.16 | DataAccess, referencia directa solo si se desea declarar y fijar explícitamente el uso de tipos EF Core; el proveedor ya la aporta transitivamente. |
| [`Microsoft.EntityFrameworkCore.Design`](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.Design/10.0.16) | 10.0.16 | API como proyecto de inicio cuando se utilicen comandos de diseño/migraciones, con `PrivateAssets=all`; diferir hasta que haya un modelo real. |
| [`dotnet-ef`](https://www.nuget.org/packages/dotnet-ef/10.0.16) | 10.0.16 | Herramienta local propuesta para reproducibilidad futura, no paquete de los proyectos. La global 10.0.11 observada no fija la versión del repositorio. |

El proveedor 10.0.4 declara `net10.0`, EF Core y EF Core Relational `>=10.0.15 <11.0.0`, y Npgsql `>=10.0.4`; EF Core 10.0.16 entra en ese intervalo. En E1 aún no se habían restaurado ni compilado EF Core y su proveedor en GKBattle. La referencia directa a Npgsql agregada después en IntegrationTests responde a la prueba concreta E2.4. La selección efectiva de E3.1 figura a continuación. [Metadatos del proveedor](https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL/10.0.4) · [Herramientas EF Core](https://learn.microsoft.com/en-us/ef/core/cli/dotnet).

### Dependencias de persistencia incorporadas en R02-E3.1

DataAccess declara `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4, la versión estable más reciente de la serie 10 al ejecutar esta actividad. Declara también `Microsoft.EntityFrameworkCore` y `Microsoft.EntityFrameworkCore.Relational` 10.0.16 para fijar el mismo parche de los componentes Microsoft: el contexto usa directamente `DbContext`, y la referencia relacional evita resolver una versión anterior junto al núcleo 10.0.16. El proveedor admite ambas versiones por su rango `>=10.0.15 <11.0.0`. `Npgsql` 10.0.4 se resuelve transitivamente en DataAccess y coincide con la referencia directa ya existente en IntegrationTests. No se incorporaron paquetes de persistencia a Domain, BusinessLogic o Shared, ni Design, Identity o herramientas de migración. La restauración y compilación Debug de la solución terminaron sin advertencias; `dotnet package list --include-transitive` confirmó las versiones resueltas. [EF Core 10.0.16](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/10.0.16) · [EF Core Relational 10.0.16](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.Relational/10.0.16) · [Proveedor PostgreSQL 10.0.4](https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL/10.0.4).

Al finalizar E3.1, la API recibía esas dependencias transitivamente por la referencia de proyecto, pero todavía no registraba el contexto ni abría conexiones. Las migraciones y la persistencia funcional siguen pendientes. En ese momento la suite habitual aprobó seis pruebas, omitió la externa y no descubrió pruebas en UnitTests. La consulta de avisos de NuGet para paquetes directos y transitivos no informó vulnerabilidades en los orígenes disponibles durante E3.1; no garantiza ausencia de avisos futuros. RLS automático de Supabase continúa pendiente de verificación.

### Configuración del contexto incorporada en R02-E3.2

`Program.cs` llama a `AddDataAccess` de DataAccess. El registro toma `ConnectionStrings:DefaultConnection` de `IConfiguration`, registra `GKBattleDbContext` con `AddDbContext` y `UseNpgsql`, y conserva el ciclo Scoped predeterminado. La validación ocurre al iniciar el host, después de aplicar las fuentes de configuración: si la clave falta o está vacía, el inicio falla con un mensaje fijo; si el formato no es reconocido por Npgsql, falla con otro mensaje fijo. Ninguno incluye el valor de la cadena. Solo se analiza la cadena y se construyen opciones; no se abre PostgreSQL al arrancar. Un formato aceptado no acredita TLS, autenticación ni conectividad real mediante EF Core.

En Development, la fuente privada prevista es User Secrets de API, configurada por Rodrigo. La cadena DEV existente conserva `SSL Mode=VerifyFull` y el certificado fuera del repositorio; E3.2 no cambió esos valores. En una futura Production, `ConnectionStrings:DefaultConnection` deberá llegar mediante configuración segura del alojamiento, por ejemplo la variable `ConnectionStrings__DefaultConnection`; PROD no se configuró. No hay cadena de respaldo en código ni en `appsettings`, ni un modo que omita silenciosamente la exigencia de configuración.

La suite habitual utiliza `LocalApiFactory`: reemplaza las fuentes normales de configuración por una fuente en memoria con una cadena ficticia dirigida a un dominio reservado. Así las pruebas de salud, CORS y registro de persistencia se ejecutan sin User Secrets, Internet o Supabase. Cinco pruebas nuevas comprueban proveedor, resolución, configuración ficticia, ciclo Scoped y errores de configuración. Las seis pruebas anteriores se preservaron y la prueba externa continúa omitida por defecto. La suite se ejecutó con salida de red restringida: 11 aprobadas, una omitida y ninguna prueba descubierta en UnitTests. RLS automático permanece pendiente de verificación.

### Verificación externa de EF Core en R02-E3.3

`SupabaseDevPersistenceTests` usa el mismo `SupabaseDevFactAttribute` de activación explícita que `SupabaseDevConnectionTests`, pero crea un host real de API en Development, sin `LocalApiFactory`. Antes de conectar comprueba que la configuración privada corresponde al Session pooler de Supabase DEV aprobado, puerto, base, usuario, presencia de contraseña, `SSL Mode=VerifyFull`, ausencia de `Trust Server Certificate=true` y existencia de la ruta CA cuando está configurada. Comprueba también que el contexto resuelto desde un scope utiliza Npgsql, la misma configuración validada y ningún tipo de entidad funcional. No se imprimen valores de la cadena. Un destino distinto detiene la prueba antes de abrir la conexión.

Desde la raíz del repositorio, tras compilar Debug y con la configuración privada Development ya presente, este comando ejecuta **solo las dos pruebas externas DEV** y restituye el estado previo de la marca de activación:

```powershell
$previousFlag = [Environment]::GetEnvironmentVariable('GKBATTLE_RUN_SUPABASE_DEV', 'Process')
try {
    $env:GKBATTLE_RUN_SUPABASE_DEV = '1'
    dotnet test backend/tests/GKBattle.IntegrationTests/GKBattle.IntegrationTests.csproj --no-restore -c Debug --no-build --filter 'FullyQualifiedName~SupabaseDevConnectionTests|FullyQualifiedName~SupabaseDevPersistenceTests'
    $testExit = $LASTEXITCODE
} finally {
    if ($null -eq $previousFlag) { Remove-Item Env:GKBATTLE_RUN_SUPABASE_DEV -ErrorAction SilentlyContinue }
    else { $env:GKBATTLE_RUN_SUPABASE_DEV = $previousFlag }
}
if ($testExit -ne 0) { throw 'Las pruebas optativas de Supabase DEV fallaron.' }
```

La prueba directa de E2.4 abre con Npgsql y ejecuta `SELECT 1;`. La nueva prueba abre mediante `GKBattleDbContext.Database.OpenConnectionAsync`, ejecuta `Database.SqlQueryRaw<int>("SELECT 1")`, verifica el resultado 1 y usa `CloseConnectionAsync` para comprobar estado `Closed`. El cierre es **lógico**: con pooling puede persistir un socket físico reutilizable. Scope, contexto y host se liberan aun ante un error. No se ejecutan escrituras, cambios de esquema ni consultas de tablas funcionales.

En E3.3, la suite habitual aprobó 11 pruebas y omitió las dos externas con salida de red restringida. La ejecución externa inicial dentro de ese entorno falló durante la apertura por la restricción de red; la directa se clasificó como transporte y la de EF Core no identificó la causa interna por su excepción envolvente. Repetidas con acceso de red, **ambas aprobaron** con código 0 y EF Core registró únicamente `SELECT 1`. La apertura con `VerifyFull` y la consulta satisfactoria respaldan conjuntamente transporte, validación de identidad TLS y autenticación; no se midieron por separado. La salida no identifica si la confianza provino del archivo CA configurado o del sistema. Esto verifica Supabase DEV desde esta PC; notebook, PROD, RLS automático y persistencia de entidades siguen sin verificar. La suite habitual volvió a aprobar 11 pruebas con dos externas omitidas después de la ejecución controlada.

### Estado de Supabase DEV y alcance de R02-E2

Rodrigo creó manualmente, desde su cuenta, la organización **GKBattle** y el proyecto **gkbattle-dev**. Según los datos que confirmó del panel: plan Free, estado Healthy, región South America (São Paulo) `sa-east-1`, compute Nano, Data API desactivada, SSL Enforcement activado manualmente y GitHub sin repositorio conectado. No se informó ninguna migración. RLS automático sigue sin verificar. Codex no accedió al panel ni modificó el proyecto. PROD y Storage permanecen sin configurar.

En R02-E2.1, las consultas DNS mostraron que el host directo tiene respuesta AAAA, sin A; el Session pooler tiene respuestas A, sin AAAA. La PC no tenía dirección IPv6 global ni ruta IPv6 predeterminada. Una prueba fuera del sandbox confirmó TCP 5432 al Session pooler; la conexión directa no resultó viable. Por ello se seleccionó **Session pooler para esta PC**. TCP no acredita TLS, autenticación ni capacidad de ejecutar SQL. La notebook y un futuro alojamiento deberán comprobarse por separado.

Parámetros no secretos confirmados para DEV: host `aws-0-sa-east-1.pooler.supabase.com`, puerto `5432`, base `postgres`, usuario `postgres.jnylegqzadbzvuxrtlte`. La contraseña permanece únicamente en la configuración privada creada por Rodrigo. Estos valores no deben exponerse junto con una contraseña en código, documentación, frontend, Bruno o Git. [Conexiones Supabase](https://supabase.com/docs/guides/database/connecting-to-postgres).

### Modalidades de conexión PostgreSQL

| Modalidad | Uso pertinente | Consideraciones para GKBattle |
| --- | --- | --- |
| Directa | Adecuada en principio para API persistente y futuras migraciones, pero **no viable desde esta PC** en E2.1 por falta de IPv6 global y ruta IPv6. | Reconsiderar desde otra red o alojamiento con IPv6, sin asumir el mismo resultado de esta PC. |
| Shared Session pooler | **Modalidad seleccionada para DEV desde esta PC** tras verificar DNS y TCP en E2.1. | E2.4 comprobó apertura Npgsql con `VerifyFull`, `SELECT 1` igual a 1 y cierre. Revisar límites junto al pool de cliente al implementar persistencia. |
| Shared Transaction pooler | Orientado a funciones serverless/edge con conexiones breves; no es elección inicial. | El pooler compartido en modo transacción no admite sentencias preparadas ni ciertas funciones de estado de sesión; requiere comprobar compatibilidad de cliente y migraciones antes de considerarlo. |

La guía actual muestra los puertos **genéricos** 5432 para directa y Session pooler, y 6543 para Transaction pooler; los parámetros reales de DEV se obtuvieron en **Connect**. [Guía de conexiones](https://supabase.com/docs/guides/database/connecting-to-postgres) · [Pooling y límites](https://supabase.com/docs/guides/database/connecting-to-postgres/pooling-and-limits). Npgsql también usa un pool de cliente; se dimensionará junto con los límites reales del proyecto, sin establecer cifras ahora.

La conexión deberá exigir TLS y verificar certificado y nombre del servidor (`VerifyFull` en Npgsql cuando se disponga de la CA requerida). `Require` cifra, pero no autentica el servidor; no se deshabilitará la validación para superar fallos. Revisar el certificado CA y la configuración de SSL del proyecto. [SSL de Supabase](https://supabase.com/docs/guides/platform/ssl-enforcement) · [TLS de Npgsql](https://www.npgsql.org/doc/security.html). Si se establecen restricciones de red, comprobar las direcciones de salida IPv4/IPv6 de cada entorno; estas restricciones afectan PostgreSQL y poolers, **no** sustituyen los controles de Data API. [Restricciones de red](https://supabase.com/docs/guides/platform/network-restrictions).

### Configuración privada de DEV

En R02-E2.2 se ejecutó `dotnet user-secrets init --project backend/GKBattle.API/GKBattle.API.csproj`: `GKBattle.API.csproj` contiene un `UserSecretsId` versionable, sin credenciales. `Program.cs` usa `WebApplication.CreateBuilder(args)`, que incluye User Secrets en la configuración predeterminada de Development cuando existe ese identificador. En R02-E2.3 Rodrigo guardó privadamente `ConnectionStrings:DefaultConnection` mediante **Manage User Secrets** de Visual Studio; Codex no leyó directamente `secrets.json` ni mostró la cadena. Cada equipo requiere su propia configuración local. La prueba E2.4 cargó la clave programáticamente desde la configuración Development de API; desde E3.2 `AddDataAccess` obtiene esa clave mediante `IConfiguration` y valida presencia y formato al iniciar el host. [User Secrets en ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0).

Plantilla **para el editor privado de User Secrets**, no para archivos del repositorio ni para introducir valores en esta actividad:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=aws-0-sa-east-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.jnylegqzadbzvuxrtlte;Password=\"<CONTRASEÑA_PRIVADA>\";SSL Mode=VerifyFull;Root Certificate=<RUTA_CA_LOCAL>"
  }
}
```

La plantilla usa el formato `clave=valor;` de Npgsql, no una URI. Si la contraseña contiene `;` u otros caracteres especiales, conservar las comillas dobles que delimitan el valor de `Password`. Una comilla doble **dentro** de la contraseña se duplica en la cadena de conexión; cada una de esas comillas se escribe como `\"` en JSON. Las barras inversas también se escriben duplicadas en JSON. Aplicar el mismo escape JSON a una ruta Windows o usar una ruta que el editor acepte con `/`. No pegar la contraseña en una terminal, argumentos de proceso, chat, captura o archivo versionable. La prueba optativa E2.4 interpretó la configuración privada con Npgsql sin imprimirla. [Parámetros Npgsql](https://www.npgsql.org/doc/connection-string-parameters.html).

Rodrigo confirmó en R02-E2.3 que activó **SSL Enforcement** en Supabase DEV. El certificado CA local para esta **PC**, no portable a la notebook, está en `<RUTA_CA_LOCAL>`, fuera del repositorio; el marcador representa una ubicación privada que varía por equipo. En E2.4 se comprobó que el archivo de esta PC existía y podía abrirse, sin incorporar su contenido. Npgsql puede usar la confianza del sistema si la CA ya está instalada; si no, `Root Certificate` apunta al certificado CA. La prueba E2.4 exigió `SSL Mode=VerifyFull`, verificó la existencia de la ruta CA cuando estaba configurada y rechazó una activación de `Trust Server Certificate`. La apertura satisfactoria implica que las comprobaciones TLS y del nombre del host requeridas por `VerifyFull` terminaron bien, aunque no se capturó una negociación TLS independiente ni se identificó en la salida qué fuente de confianza se utilizó. No rebajar el modo TLS para resolver fallos. [SSL de Supabase](https://supabase.com/docs/guides/platform/ssl-enforcement) · [Seguridad TLS de Npgsql](https://www.npgsql.org/doc/security.html).

En PROD, usar una variable de entorno `ConnectionStrings__DefaultConnection` o un almacén seguro del proveedor, con credenciales distintas de DEV y acceso limitado al backend. No poner secretos en `appsettings.json`, `appsettings.Development.json`, archivos Bruno compartidos, `VITE_`, código o Git. User Secrets separa el valor del árbol del repositorio, pero **no lo cifra** ni reemplaza un almacén de producción. Las variables de entorno también pueden ser visibles para procesos o administradores del entorno. [User Secrets y configuración de ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0).

### Seguridad de datos y verificación futura

El acceso PostgreSQL funcional de GKBattle se hará desde la API, con credenciales de ejecución limitadas y credenciales administrativas separadas cuando el esquema y las operaciones estén definidos. Rodrigo confirmó **Data API desactivada** en DEV; Npgsql por sí solo no controla esa exposición. RLS automático sigue sin verificar. Antes de crear tablas funcionales o habilitar esquemas expuestos se revisarán privilegios y políticas aplicables. RLS de Data API y restricciones de red PostgreSQL protegen superficies distintas. No se crearon roles, políticas, esquemas, tablas ni datos personales reales en E2. [Seguridad de Data API](https://supabase.com/docs/guides/api/securing-your-api) · [RLS](https://supabase.com/docs/guides/database/postgres/row-level-security).

### Prueba optativa de PostgreSQL DEV en R02-E2.4

`GKBattle.IntegrationTests` referencia `Npgsql` 10.0.4; API, Domain y DataAccess no recibieron el paquete. La prueba `SupabaseDevConnectionTests` queda **omitida por defecto**. Para activarla explícitamente en PowerShell, desde la raíz del repositorio y con la configuración privada ya presente:

```powershell
$env:GKBATTLE_RUN_SUPABASE_DEV='1'
try {
    dotnet test backend/tests/GKBattle.IntegrationTests/GKBattle.IntegrationTests.csproj --no-restore -c Debug --filter 'FullyQualifiedName~SupabaseDevConnectionTests' --logger 'console;verbosity=detailed'
    $testExit = $LASTEXITCODE
} finally {
    Remove-Item Env:GKBATTLE_RUN_SUPABASE_DEV -ErrorAction SilentlyContinue
}
if ($testExit -ne 0) { throw 'La prueba optativa de Supabase DEV falló.' }
```

La marca de activación no es una credencial. La prueba carga la configuración Development de API, comprueba presencia y analiza la cadena con `NpgsqlConnectionStringBuilder` sin imprimirla; valida host, puerto, base, usuario, `VerifyFull`, presencia de contraseña y ruta CA cuando esté configurada. Los errores se clasifican sin exponer detalles de la cadena. Limita tiempos de espera, desactiva el pool de cliente para esta comprobación, ejecuta solo `SELECT 1;` y cierra la conexión. No incorpora endpoint público; `GET /api/health` conserva su significado actual. La ejecución de E2.4 dentro del sandbox falló por transporte de red; cuando corresponda repetirla, requerirá autorización para salir del sandbox si persiste esa restricción. Fuera del sandbox, **1 de 1 prueba optativa aprobó**: configuración validada, apertura con `VerifyFull`, resultado SQL 1 y estado `Closed`. La apertura respalda conjuntamente conectividad, validación TLS y autenticación, sin atribuir mediciones independientes a cada fase. La suite habitual aprobó 6 pruebas de integración y omitió la externa, por lo que no depende de Supabase ni de Internet; UnitTests no descubrió pruebas. La revisión de avisos NuGet no informó vulnerabilidades en las fuentes disponibles. [Npgsql 10.0.4](https://www.nuget.org/packages/Npgsql/10.0.4) · [Conexión Supabase](https://supabase.com/docs/guides/database/connecting-to-postgres).

En **R02-E3.1** se incorporaron y restauraron EF Core 10 y el proveedor `Npgsql.EntityFrameworkCore.PostgreSQL` en DataAccess, y se creó el `DbContext` base. Npgsql 10.0.4 sigue siendo referencia directa solo en IntegrationTests y se resuelve transitivamente en DataAccess. En **R02-E3.2** la API registró el contexto y la lectura de configuración privada con validación al inicio; la suite local sigue independiente de Supabase y las verificaciones DEV son optativas. Antes de incorporar datos funcionales se revisarán RLS, privilegios, roles de ejecución y las definiciones de privacidad aplicables; la conectividad de notebook y PROD requiere comprobaciones propias. No hay entidades deportivas, migraciones, esquemas ni tablas creados. El modelo funcional corresponde a R04.

## Archivos y permisos

Los nombres de buckets siguientes son **preliminares**:

| Bucket propuesto | Uso y acceso previsto |
| --- | --- |
| `tournament-assets` | Logos y portadas públicas. |
| `sponsor-assets` | Imágenes públicas de patrocinadores. |
| `player-avatars` | Fotografías; acceso sujeto a autorización. |
| `payment-receipts` | Comprobantes privados. |

Los comprobantes no tendrán enlaces públicos permanentes. El backend verificará permisos antes de permitir acceso a recursos privados; podrán emplearse enlaces temporales autorizados cuando corresponda. Las fotografías de menores no se publicarán sin la autorización aplicable, cuyas reglas aún deben definirse ([GK-P03](DECISIONS.md#pendientes-identificados-en-planificación)).

## Credenciales y respaldos

- Desarrollo en PC y notebook: .NET User Secrets.
- Producción: variables de entorno o mecanismos seguros del proveedor.
- GitHub: código y configuración sin secretos. No se expondrán credenciales PostgreSQL ni claves administrativas Supabase al frontend.

Se definirá una estrategia de respaldo y restauración tanto para base de datos como para archivos. Mecanismos, frecuencia, retención y capacidades del proveedor siguen pendientes de definición y verificación.

## Despliegue y operación

Se contempla automatizar despliegues desde GitHub cuando exista una versión funcional. Los cambios de producción estarán sujetos a pruebas y controles; durante competiciones reales se evitarán modificaciones innecesarias o no verificadas. La primera versión estará orientada a operación en línea y no tendrá funcionamiento completo sin conexión. Los dominios propios y sus nombres definitivos no están establecidos.

## Costos orientativos, no cotizaciones

Se priorizará el desarrollo gratuito cuando sea viable y se evitará contratar servicios pagos durante la inicialización. En planificación se plantearon objetivos **no verificados como precios vigentes**: desarrollo USD 0/mes, publicación inicial USD 0–15/mes y competición real USD 15–40/mes. Pueden excluir dominio, impuestos y excedentes. Para competiciones oficiales podrá requerirse infraestructura de mayor disponibilidad.

Antes de contratar o desplegar deben verificarse precios actuales, condiciones comerciales, límites, suspensión por inactividad, compatibilidad con .NET y SignalR, conexiones PostgreSQL, almacenamiento, respaldos, rendimiento bajo carga y disponibilidad de dominios. Véase [GK-P01](DECISIONS.md#pendientes-identificados-en-planificación). No se realizó esa verificación durante R02-B.
