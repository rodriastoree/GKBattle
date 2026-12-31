# Arquitectura

## Stack aprobado

| Área | Tecnología o decisión aprobada |
| --- | --- |
| Frontend | React, Vite, TypeScript |
| Backend | C#, .NET 10, ASP.NET Core Web API, Entity Framework Core 10, ASP.NET Core Identity, JWT, SignalR |
| Persistencia | PostgreSQL en Supabase, Npgsql, migraciones Entity Framework Core |
| Archivos | Supabase Storage |
| Trabajo | Git, GitHub, Codex, Bruno, Node.js, npm |

Las versiones específicas de paquetes se comprobarán durante la inicialización. ASP.NET Core Identity será el mecanismo de identidad; incorporar Supabase Auth como segundo sistema requeriría una nueva decisión arquitectónica. PostgreSQL local no es requisito.

## Modelo conceptual

Se utilizará un **monolito modular por capas** en un único repositorio para frontend, backend, documentación y recursos de desarrollo. La separación expresa responsabilidades aprobadas. En R02-D3 ya se crearon la solución y los proyectos base; las capacidades funcionales de las capas todavía no están implementadas.

| Capa | Responsabilidad conceptual |
| --- | --- |
| API | Endpoints, autenticación y autorización, recepción de solicitudes y comunicación SignalR. |
| BusinessLogic | Casos de uso, coordinación de operaciones y aplicación de procesos. |
| Domain | Entidades, invariantes y reglas deportivas independientes de infraestructura. |
| DataAccess | Persistencia con EF Core, repositorios cuando correspondan e integraciones de infraestructura. |
| Shared | Contratos y componentes compartidos solo cuando exista necesidad justificada. |
| Tests | Pruebas unitarias, de integración y otras necesarias según el alcance. |

El backend será la autoridad para resultados, clasificaciones, reglas deportivas, permisos y operaciones sensibles. El frontend presentará información e iniciará operaciones, pero no decidirá el resultado definitivo. El diseño deberá preservar integridad, aislamiento entre organizadores y consistencia transaccional. Las actualizaciones en tiempo real se comunicarán **después** de persistir los cambios; tras desconexión, el cliente recuperará el estado desde el backend.

<a id="estructura-preliminar-no-creada"></a>
<a id="estructura-implementada-en-r02-d3"></a>

## Estructura base implementada

```text
GKBattle/
├── frontend/
├── backend/
│   ├── GKBattle.slnx
│   ├── GKBattle.API/
│   ├── GKBattle.BusinessLogic/
│   ├── GKBattle.Domain/
│   ├── GKBattle.DataAccess/
│   ├── GKBattle.Shared/
│   └── tests/
│       ├── GKBattle.UnitTests/
│       └── GKBattle.IntegrationTests/
├── bruno/
├── docs/
├── AGENTS.md
├── README.md
├── .gitignore
├── .gitattributes
└── .editorconfig
```

La solución `.slnx` contiene los cinco proyectos principales y los dos proyectos de pruebas, todos con destino `net10.0` y Nullable habilitado. `bruno/` se incorporó en R02-D4 para consultar la API inicial. Las bibliotecas no tienen clases funcionales creadas en esta etapa.

| Proyecto | Referencias efectivas | Estado inicial |
| --- | --- | --- |
| API | BusinessLogic, DataAccess | Controladores, endpoint de salud y OpenAPI en desarrollo; punto de composición. |
| BusinessLogic | Domain | Biblioteca disponible para casos de uso y contratos, aún sin implementación funcional. |
| Domain | Ninguna | Independiente de infraestructura. |
| DataAccess | BusinessLogic, Domain | Contiene el `GKBattleDbContext` base y las dependencias EF Core/PostgreSQL; aún sin modelo ni acceso funcional a datos. |
| Shared | Ninguna | Biblioteca disponible solo para necesidades compartidas justificadas. |
| UnitTests | Domain, BusinessLogic | Proyecto xUnit sin pruebas funcionales todavía. |
| IntegrationTests | API | Proyecto xUnit con seis pruebas iniciales, cinco pruebas locales de configuración de persistencia y dos pruebas optativas de Supabase DEV: Npgsql directo y EF Core mediante el contexto registrado. |

No hay referencias circulares. API contiene `Microsoft.AspNetCore.OpenApi` 10.0.11 y un `UserSecretsId` para configuración privada en Development; IntegrationTests contiene `Microsoft.AspNetCore.Mvc.Testing` 10.0.11, los paquetes xUnit y **Npgsql 10.0.4 como referencia directa para la prueba optativa**. DataAccess declara directamente EF Core y EF Core Relational 10.0.16, más `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4; Npgsql 10.0.4 se resuelve allí transitivamente. API e IntegrationTests reciben EF Core y el proveedor transitivamente por su referencia de proyecto a DataAccess. Domain, BusinessLogic y Shared no declaran ni reciben paquetes de persistencia. No existe repositorio de persistencia, migración o entidad deportiva. Identity, JWT, Supabase Storage y SignalR funcional siguen previstos, sin implementación. La arquitectura aprobada sigue siendo el marco para R02-E3 y etapas posteriores.

## Comunicación inicial en R02-D4

El frontend utiliza `fetch` mediante un cliente mínimo en `frontend/src/services/health.ts`. `frontend/src/config/api.ts` lee `VITE_API_BASE_URL` y exige un origen HTTP o HTTPS explícito, sin credenciales ni ruta adicional. No existe dirección local implícita si falta la configuración. El cliente consulta `GET /api/health`, comprueba HTTP 200, tipo JSON y los valores del contrato, y controla errores de comunicación, formato y tiempo de espera de cinco segundos. Las consultas se cancelan al desmontar la pantalla y sus respuestas obsoletas no actualizan el estado; el reintento es manual.

La API mantiene la autoridad sobre los datos y reglas futuras. El frontend no accede directamente a PostgreSQL ni a Supabase y la pantalla provisional solo muestra disponibilidad de la API. La política CORS explícita de la API admite los dos orígenes locales previstos únicamente en Development; no configura orígenes de Production. La colección `bruno/` comparte una solicitud de salud y un entorno de desarrollo sin secretos. Ninguna de estas piezas implica que la base de datos o los servicios externos estén operativos.

## Estado técnico tras R02-E2.4

La prueba optativa de IntegrationTests carga la configuración Development de API, abre PostgreSQL DEV desde la PC a través del Session pooler con `VerifyFull`, ejecuta únicamente `SELECT 1` y cierra la conexión. Está omitida por defecto; la suite habitual no depende de Supabase ni de Internet. La apertura comprobada no equivale a persistencia implementada en DataAccess ni cambia el significado de `GET /api/health`. La notebook y PROD no se verificaron. Véase [infraestructura](INFRASTRUCTURE.md#prueba-optativa-de-postgresql-dev-en-r02-e24) para activación y evidencia.

## Estado técnico de R02-E3.1

`GKBattle.DataAccess/Persistence/GKBattleDbContext.cs` define un `DbContext` mínimo con `DbContextOptions<GKBattleDbContext>` recibidas por constructor. No contiene `DbSet`, configuración de entidades ni cadena de conexión. Al finalizar E3.1, la solución restauró y compiló en Debug sin advertencias; las seis pruebas habituales aprobaron y la prueba externa se omitió. En ese momento `Program.cs` y los archivos de configuración de API no se habían modificado y el contexto aún no estaba registrado. Las entidades, migraciones y el acceso funcional corresponden a actividades posteriores; el modelo de datos funcional se definirá en R04.

## Estado técnico de R02-E3.2

`GKBattle.DataAccess/DependencyInjection.cs` centraliza `AddDataAccess(IServiceCollection, IConfiguration)`. Registra `GKBattleDbContext` con `AddDbContext` y el proveedor `UseNpgsql`, con ciclo de vida Scoped predeterminado. `Program.cs` llama a ese método como punto de composición. La configuración se consulta mediante `IConfiguration` al iniciar el host: se comprueba la presencia y el formato de `ConnectionStrings:DefaultConnection` con mensajes que no contienen la cadena. La validación de inicio permite que `WebApplicationFactory` sustituya antes las fuentes de configuración. No se abre una conexión ni se ejecuta SQL al registrar o iniciar la API. El contexto aún no tiene modelo funcional ni operaciones de persistencia.

Las pruebas habituales usan `LocalApiFactory`, que descarta las fuentes normales de configuración y aporta una cadena ficticia a un dominio reservado. Comprueban resolución del contexto desde la API, proveedor Npgsql, cadena de prueba, ciclo Scoped y errores por configuración ausente o mal formada. Las seis pruebas anteriores mantienen sus comprobaciones; la prueba externa existente de Supabase conserva su carácter optativo y se omite por defecto. `GET /api/health` mantiene su contrato y no comprueba PostgreSQL.

## Estado técnico de R02-E3.3

`SupabaseDevPersistenceTests` construye el host real de API en Development, sin `LocalApiFactory`, y resuelve `GKBattleDbContext` desde el contenedor registrado por `Program.cs` y `AddDataAccess`. Antes de conectar comprueba el destino Supabase DEV, `VerifyFull`, presencia de contraseña, proveedor Npgsql y ausencia de entidades funcionales. Abre mediante EF Core, ejecuta solo `SELECT 1`, comprueba el escalar 1, cierra lógicamente la conexión y libera scope y host. La prueba directa de Npgsql permanece separada. Ambas pruebas son optativas y se omiten en la suite habitual, que aprobó 11 casos sin Supabase; las dos pruebas externas aprobaron desde esta PC fuera del entorno de red restringida. La apertura con `VerifyFull` respalda conjuntamente transporte, validación de identidad TLS y autenticación; no son mediciones independientes. Tampoco se identificó la fuente efectiva de confianza CA ni se verificaron notebook o PROD. No se implementaron entidades, migraciones ni persistencia funcional.

## Seguridad, calidad y consistencia

El desarrollo deberá contemplar autenticación, autorización en backend, separación entre organizadores, protección de datos personales, validación, integridad transaccional, credenciales seguras, trazabilidad de resultados, manejo de errores, prevención de duplicados y recuperación ante fallos. Se prevén pruebas unitarias para el motor deportivo, de integración y funcionales, además de pruebas de carga antes de competiciones reales. Son necesidades de diseño y verificación, **no capacidades ya implementadas**.

Las reglas deportivas detalladas están en [COMPETITION_RULES.md](COMPETITION_RULES.md); el tratamiento de datos y servicios, en [INFRASTRUCTURE.md](INFRASTRUCTURE.md). La vinculación de cuentas y perfiles y algunos algoritmos deportivos siguen pendientes en [DECISIONS.md](DECISIONS.md). La entrada de ese registro sobre estructura refleja una propuesta previa: los nombres y referencias iniciales ya se materializaron en R02-D3; la organización interna funcional se definirá cuando se implementen los módulos.
