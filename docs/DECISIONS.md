# Decisiones y asuntos pendientes

Este registro separa **decisiones aprobadas**, **propuestas preliminares** y **asuntos abiertos**. Documentar una decisión no equivale a implementarla. Los detalles funcionales y deportivos tienen su fuente principal en [FUNCTIONAL_REQUIREMENTS.md](FUNCTIONAL_REQUIREMENTS.md) y [COMPETITION_RULES.md](COMPETITION_RULES.md).

## Decisiones aprobadas

| Tema | Decisión y fundamento disponible | Referencia |
| --- | --- | --- |
| Identidad | GKBattle será independiente y reutilizable por múltiples organizadores; CEFA será el inicial. | [Contexto](PROJECT_CONTEXT.md) |
| Acceso | Cuatro perfiles: superadministrador, organizador, usuario registrado y visitante. El rol de organizador lo otorga el superadministrador; no hay autoasignación. La información pública autorizada no exige sesión. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#1-usuarios-y-seguridad) |
| Aislamiento | Cada organizador administra sus eventos, sin modificar datos administrativos ajenos salvo autorización. | [Arquitectura](ARCHITECTURE.md) |
| Inscripciones y pagos | Transferencia fuera de la plataforma, comprobante privado y revisión manual; también registro manual sin comprobante obligatorio en todos los casos. No habrá pasarela automática inicialmente. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#4-inscripciones) |
| Perfiles | Cuenta y perfil deportivo son conceptos distintos; los perfiles persisten entre torneos. DNI privado ayuda a evitar duplicados; categoría depende de la participación. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#3-arqueros-y-perfiles-deportivos) |
| Formatos | Grupos con eliminatorias, eliminación directa y liga; configuración por categoría. | [Reglas](COMPETITION_RULES.md#formatos-y-configuración) |
| Grupos | Distribución inicialmente equilibrada, diferencia máxima de una persona; partidos todos contra todos, una vuelta inicial y más configurables. Misma cantidad de clasificados por grupo. | [Reglas](COMPETITION_RULES.md#grupos-y-partidos) |
| Puntuación | Victoria 3, derrota 0 y empate permitido 1 para cada participante; opción de penales en grupos con 3/0 y tanda excluida de los goles del partido. | [Reglas](COMPETITION_RULES.md#resultados-puntos-y-penales) |
| Orden de desempate | Puntos, diferencia de goles, goles a favor, enfrentamiento directo y partido adicional excepcional. | [Reglas](COMPETITION_RULES.md#clasificaciones-y-desempates) |
| Incomparecencia y retiro | Ausencia 3-0; retiro conserva resultados y resuelve pendientes 0-3, permanece visible y no clasifica. | [Reglas](COMPETITION_RULES.md#ausencias-y-abandonos) |
| Eliminatorias | Cierre de grupos confirmado antes de generar cruces definitivos; cruces normales predeterminados entre grupos, avance automático y tres opciones de tercer puesto. | [Reglas](COMPETITION_RULES.md#eliminatorias-y-cruces) |
| Trazabilidad | Correcciones con autor, momento, valor anterior y nuevo; advertencia si afectan eliminatorias generadas. | [Reglas](COMPETITION_RULES.md#correcciones-y-trazabilidad) |
| Tecnología | React/Vite/TypeScript; C#/.NET 10/ASP.NET Core/EF Core 10/Identity/JWT/SignalR; PostgreSQL y Storage en Supabase. | [Arquitectura](ARCHITECTURE.md) |
| Identidad técnica | ASP.NET Core Identity será el sistema de identidad; agregar Supabase Auth exigiría una nueva decisión. | [Arquitectura](ARCHITECTURE.md) |
| Arquitectura | Monolito modular por capas; backend como autoridad de reglas, resultados y permisos. | [Arquitectura](ARCHITECTURE.md) |
| Entornos y esquema | DEV y PROD separados, con proyectos Supabase independientes; migraciones EF Core para el esquema. | [Infraestructura](INFRASTRUCTURE.md) |
| Credenciales | User Secrets en desarrollo, variables de entorno o mecanismo seguro en producción; ningún secreto en GitHub o frontend. | [Infraestructura](INFRASTRUCTURE.md#credenciales-y-respaldos) |
| Operación | Primera versión en línea, con recuperación tras desconexión y sin modo completo sin conexión. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#9-conectividad-y-operación) |

Los fundamentos explícitos del encargo incluyen reducir carga manual, mantener información actualizada, evitar duplicados, preservar privacidad, impedir ventajas por distinto número de partidos y asegurar consistencia. No se atribuyen fundamentos adicionales a decisiones cuya motivación no se documentó.

## Propuestas preliminares; no aprobadas como especificación definitiva

| Propuesta | Pendiente de decisión | Referencia |
| --- | --- | --- |
| Estados de torneo: borrador, publicado, inscripciones abiertas/cerradas, en curso, finalizado, cancelado. | Estados y transiciones exactos. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#2-torneos-y-categorías) |
| Estados de inscripción: pendiente, correcciones requeridas, aprobada, rechazada, cancelada. | Estados y transiciones exactos. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#4-inscripciones) |
| Métricas de historial: partidos, resultados, goles, porcentajes, promedios y podios. | Conjunto definitivo de métricas. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#3-arqueros-y-perfiles-deportivos) |
| Puntos, diferencia de goles y goles a favor **por partido** para comparar grupos de distinto tamaño. | Fórmula y desempates para pases directos. | [Reglas](COMPETITION_RULES.md#pases-directos) |
| Buckets `tournament-assets`, `sponsor-assets`, `player-avatars`, `payment-receipts`. | Nombres y políticas definitivas de almacenamiento. | [Infraestructura](INFRASTRUCTURE.md#archivos-y-permisos) |
| Patrocinador: nombre, logo, enlace y orden. | Campos definitivos. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#8-personalización-y-patrocinadores) |
| Estructura de carpetas y proyectos indicada en arquitectura. | Nombres, referencias y organización interna en R02-D. | [Arquitectura](ARCHITECTURE.md#estructura-base-implementada) |
| Vercel y Render como candidatos de alojamiento; Railway como posible alternativa. | Validación técnica y económica; selección y contratación. | [Infraestructura](INFRASTRUCTURE.md#proveedores-y-estado-de-decisión) |

## Pendientes identificados en planificación

| ID | Asunto y estado | Referencia principal |
| --- | --- | --- |
| GK-P01 | Verificar precios y condiciones de alojamiento. | [Infraestructura](INFRASTRUCTURE.md#costos-orientativos-no-cotizaciones) |
| GK-P02 | **Cerrado en planificación para Supabase DEV desde la PC** tras R02-E2.4: Session pooler, apertura Npgsql con `VerifyFull`, autenticación inferida de la apertura y `SELECT 1` con resultado 1. | [Infraestructura](INFRASTRUCTURE.md#base-de-datos-y-migraciones) |
| GK-P03 | Definir protección de datos y autorización de menores. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#3-arqueros-y-perfiles-deportivos) |
| GK-P04 | Definir vinculación segura de cuentas con perfiles deportivos existentes. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#1-usuarios-y-seguridad) |
| GK-P05 | Resolver correcciones que afecten eliminatorias ya disputadas. | [Reglas](COMPETITION_RULES.md#correcciones-y-trazabilidad) |
| GK-P06 | Confirmar disponibilidad de internet durante el torneo. | [Requisitos](FUNCTIONAL_REQUIREMENTS.md#9-conectividad-y-operación) |
| GK-P07 | Conocer requisitos de la página institucional de CEFA. No bloquea GKBattle. | [Contexto](PROJECT_CONTEXT.md#plataforma-y-relación-con-cefa) |
| GK-P08 | Precisar cruces excepcionales y siembra en eliminación directa. | [Reglas](COMPETITION_RULES.md#eliminatorias-y-cruces) |

El cierre de GK-P02 conserva su identificador original y **no certifica conectividad desde la notebook ni infraestructura PROD**. La apertura con `VerifyFull` respalda conjuntamente conectividad TCP, validación TLS de identidad y autenticación; no se midieron esas fases por separado. La evidencia técnica fue registrada en R02-E2.4 y el alcance del cierre fue aprobado para esta PC y DEV durante la planificación de R02-E2.5. GK-P01 y GK-P03 a GK-P08 permanecen abiertos. Ninguno bloquea esta consolidación documental. Las propuestas de la tabla anterior no resuelven los pendientes restantes.

## Otras formalizaciones abiertas detectadas en este encargo

- Ciclo de vida de torneos e inscripciones; definición final de métricas deportivas y campos de patrocinadores.
- Aplicación de empate/penales a liga y alcance definitivo de la configuración; algoritmo para desempates múltiples, parciales y recálculos.
- Criterio que convierte ausencias reiteradas en abandono; controles y ajuste de partidos ante incorporaciones tardías.
- Fórmula de pases directos, comparabilidad entre grupos y desempates. Se relaciona con eliminatorias, sin sustituir GK-P08.
- Política para correcciones que afectan eliminatorias ya disputadas (GK-P05), sin asumir eliminación o regeneración automática.
- Estrategia concreta de respaldo y restauración, capacidades de proveedores, nombres definitivos de dominios y almacenamiento.
- Denominación completa de CEFA y requisitos de su página institucional (GK-P07).

## Hallazgos heredados de R02-A

| ID | Estado tras R02-B |
| --- | --- |
| GK-R02A-001 | Falta de documentación persistente y componentes. La documentación se atiende en R02-B; los componentes siguen pendientes. No bloqueante. |
| GK-R02A-002 | Falta de `.gitignore`. Se atenderá en R02-D. No bloqueante. |

La tabla anterior conserva el estado observado tras R02-B. R02-D1 incorporó `.gitignore` y atendió GK-R02A-002; la referencia temporal GK-R02C-001 del README también se atendió en D1. GK-R02A-001 quedó parcialmente atendido por la documentación y las bases iniciales, sin convertir las funciones futuras en defectos de R02. Véase [estado actual](CURRENT_STATUS.md#hallazgos-y-pendientes).

## Hallazgos de R02-F1

R02-F1 fue aprobada en planificación con dictamen **APTO CON OBSERVACIONES**. R02-F2 documentó el tratamiento autorizado y fue aprobada posteriormente en planificación. R02-F3 verificó localmente la corrección; su propia revisión sigue pendiente.

| ID | Severidad y asunto | Tratamiento y estado vigente |
| --- | --- | --- |
| GK-R02F-001 | **MEDIA.** El roadmap y el estado actual todavía presentaban R02-E3.3 como pendiente de revisión y R02-E3 como pendiente de cierre, pese a su aprobación y cierre posteriores en planificación. | Corregido documentalmente en R02-F2, aprobado y **cerrado en planificación**. La corrección se verificó localmente en R02-F3. |
| GK-R02F-002 | **BAJA.** La pantalla inicial muestra «Base de datos: Sin configurar» como etiqueta fija, aunque la configuración y conexión DEV se comprobaron desde esta PC. | **Abierto y no bloqueante para R02 ni GitHub**. Diferido al diseño funcional y visual de R03; si exige un mecanismo técnico adicional, se planificará en la etapa de implementación correspondiente. No se modifica la pantalla ni se infiere disponibilidad de PostgreSQL a partir de `/api/health`, que solo informa el estado de la API. |

Las verificaciones DEV de R02-F1 no amplían el cierre de GK-P02 a la notebook o PROD. RLS automático también sigue pendiente de verificación; GK-P01 y GK-P03 a GK-P08 conservan sus estados abiertos.
