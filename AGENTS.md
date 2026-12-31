# Instrucciones persistentes para GKBattle

## Propósito y fuentes

GKBattle es una plataforma web para gestionar competiciones de batallas de arqueros. CEFA será el organizador inicial, pero la plataforma debe seguir siendo independiente y reutilizable por múltiples organizadores. [README.md](README.md) presenta el proyecto; [docs/PROJECT_CONTEXT.md](docs/PROJECT_CONTEXT.md) contiene su contexto y objetivo completos.

## Recuperación del contexto antes de trabajar

Antes de una actividad relevante:

1. Identificá el equipo, la ruta de trabajo y la raíz efectiva del repositorio; no supongas que la ruta de la PC sirve en la notebook.
2. Comprobá la rama y el estado Git, y leé este `AGENTS.md` y cualquier otra instrucción aplicable.
3. Consultá [docs/CURRENT_STATUS.md](docs/CURRENT_STATUS.md) y [docs/ROADMAP.md](docs/ROADMAP.md).
4. Identificá en [docs/DECISIONS.md](docs/DECISIONS.md) las decisiones y pendientes relevantes para el encargo.
5. Leé los documentos específicos de la tarea según el mapa siguiente y contrastá el encargo con el contexto documentado.

La lectura debe bastar para entender el alcance y evitar contradicciones; una tarea pequeña no exige releer todos los documentos si no son pertinentes. Comprobá el estado real del repositorio: la documentación puede describir una etapa anterior.

## Mapa documental

| Fuente | Uso principal |
| --- | --- |
| [README.md](README.md) | Presentación y navegación. |
| [docs/PROJECT_CONTEXT.md](docs/PROJECT_CONTEXT.md) | Identidad, motivación, usuarios y relación con CEFA. |
| [docs/FUNCTIONAL_REQUIREMENTS.md](docs/FUNCTIONAL_REQUIREMENTS.md) | Módulos, alcance, flujos y exclusiones. |
| [docs/COMPETITION_RULES.md](docs/COMPETITION_RULES.md) | Reglas deportivas, excepciones y formalizaciones pendientes. |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Stack, capas, responsabilidades y estructura preliminar. |
| [docs/INFRASTRUCTURE.md](docs/INFRASTRUCTURE.md) | Entornos, datos, almacenamiento, credenciales, proveedores y costos orientativos. |
| [docs/DECISIONS.md](docs/DECISIONS.md) | Decisiones aprobadas, propuestas, pendientes e identificadores. |
| [docs/ROADMAP.md](docs/ROADMAP.md) | Etapas, estados y dependencias. |
| [docs/CURRENT_STATUS.md](docs/CURRENT_STATUS.md) | Estado observado, hallazgos y continuidad. |

Para trabajo funcional, consultá requisitos y contexto; para reglas o resultados, reglas de competición y decisiones; para código, arquitectura y documentos del módulo; para servicios o despliegue, infraestructura y decisiones. Consultá siempre las fuentes adicionales que afecte el encargo.

## Método y alcance de cada actividad

- ChatGPT centraliza la planificación y revisión; Codex ejecuta los encargos autorizados. El usuario traslada prompts y devoluciones entre conversaciones. Cada actividad tiene identificador de etapa y alcance propio.
- Ejecutá únicamente la etapa encargada. Un diagnóstico de solo lectura no autoriza cambios; una tarea de implementación tampoco autoriza cambios ajenos a su alcance. No avances a etapas posteriores sin el encargo correspondiente.
- Resolvé decisiones técnicas rutinarias dentro del alcance aprobado e informá las relevantes. Si falta una decisión funcional, deportiva o arquitectónica que afecta el trabajo, solicitá definición antes de fijar ese comportamiento. Evitá pedir confirmación para operaciones rutinarias ya autorizadas.
- Distinguí requisitos y decisiones aprobados, propuestas, pendientes, antecedentes históricos, implementación existente y resultados realmente verificados. No conviertas una propuesta en requisito ni una descripción documental en capacidad implementada.
- Si un nuevo encargo contradice una decisión documentada, señalá la contradicción y pedí aclaración cuando afecte la ejecución. Una decisión posterior explícitamente aprobada puede sustituir una anterior; conservá su trazabilidad en la documentación autorizada.

## Arquitectura y reglas deportivas

Stack aprobado: React, Vite y TypeScript; ASP.NET Core Web API con .NET 10, Entity Framework Core 10, ASP.NET Core Identity y JWT, SignalR; PostgreSQL en Supabase mediante Npgsql y Supabase Storage. Git, GitHub y Bruno son herramientas previstas. Véase [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

Aplicá una arquitectura monolítica modular por capas, con responsabilidades separadas y dominio deportivo independiente de infraestructura. El backend es autoridad para reglas de negocio, resultados, clasificaciones, permisos y operaciones sensibles; el frontend no decide su resultado definitivo. Preservá integridad transaccional y aislamiento entre organizadores. Evitá dependencias innecesarias y tecnologías no aprobadas sin justificación. La estructura de proyectos documentada es preliminar y **no representa código existente**.

Antes de modificar formatos, grupos, partidos, puntuación, penales, clasificaciones, desempates, ausencias, abandonos, incorporaciones tardías, eliminatorias, pases directos, tercer puesto o correcciones, leé [docs/COMPETITION_RULES.md](docs/COMPETITION_RULES.md) y los pendientes relacionados. No agregues reglas implícitas: formalizá las abiertas antes de implementar el comportamiento afectado.

## Seguridad, datos y entornos

- Validá datos, autenticación y autorización en el backend; impedí acceso administrativo entre organizadores sin autorización.
- Protegé datos personales y comprobantes de pago. La publicación de información y fotografías de menores requiere las definiciones de privacidad y autorización aún pendientes; no supongas que existe consentimiento.
- Mantené secretos fuera del repositorio y de los ejemplos. No expongas credenciales de PostgreSQL ni claves administrativas de Supabase al frontend. Consultá [docs/INFRASTRUCTURE.md](docs/INFRASTRUCTURE.md) para el manejo previsto de credenciales.
- Separá DEV y PROD y usá datos ficticios durante desarrollo cuando sea posible. No ejecutes migraciones de producción ni modifiques datos reales sin autorización específica. Evitá operaciones destructivas no autorizadas.

## Git, PC y notebook

- Comprobá rama y estado Git antes de editar. Preservá cambios existentes y nunca descartes trabajo del usuario. Limitá los cambios al encargo e informá qué archivos modificaste.
- Respetá la estrategia de ramas cuando se apruebe; aún no hay una definitiva. No hagas commits, pushes, merges ni publicaciones sin autorización aplicable. Si se piden mensajes de commit, escribí `Summary` y `Description` en español, salvo instrucción distinta.
- PC y notebook tienen entornos y rutas locales propios. Verificá herramientas y versiones cuando corresponda; no asumas que están sincronizados. GitHub sincroniza archivos versionados, no necesariamente credenciales o herramientas. Mantené credenciales locales fuera del repositorio. Supabase DEV podrá compartirse entre equipos según la configuración aprobada.

## Verificación, documentación y devolución

- Hacé verificaciones proporcionales al encargo. Cuando corresponda, compilá componentes modificados, ejecutá pruebas relevantes, verificá reglas deportivas e integridad, e informá comandos, resultados y limitaciones. Distinguí pruebas ejecutadas de propuestas; no inventes resultados. No fijes comandos de ejecución o compilación como definitivos antes de comprobarlos en el código futuro.
- Actualizá, cuando esté autorizado y sea necesario, las fuentes principales afectadas: requisitos, reglas, arquitectura, decisiones, infraestructura, estado, roadmap o instrucciones de ejecución. Evitá duplicaciones y conservá identificadores de pendientes y hallazgos. Si una actualización necesaria queda fuera del alcance, informala como pendiente; no edites otros documentos solo por estilo.
- Adaptá la devolución al encargo. Incluí, cuando corresponda, resumen, actividad, entorno, fuentes y archivos consultados, cambios, decisiones, comandos, pruebas, hallazgos, bloqueos, limitaciones, estado Git, criterios de aceptación y próximo paso. Una actividad ejecutada por Codex no queda aprobada automáticamente por el usuario.
