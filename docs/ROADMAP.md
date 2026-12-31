# Roadmap

Los estados describen **planificación y ejecución**, no porcentajes de implementación. R02-B, R02-C, R02-D1 a R02-D4, R02-E1, R02-E2.1 a E2.5 y R02-E3.1 a E3.3 fueron ejecutadas o completadas manualmente y aprobadas en planificación; R02-E2 y R02-E3 están cerradas. R02-F1, F2 y F3 fueron aprobadas; R02-F quedó cerrada formalmente en planificación y GK-R02F-001 quedó cerrado. R02-G está en curso: G1 fue aprobada con observaciones, G2 está en ejecución y G3 sigue pendiente. Este estado se registra antes del commit y la publicación de G2; R02 permanece abierta. La comunicación inicial entre frontend y backend existe; los módulos funcionales todavía no están implementados.

| Etapa | Objetivo o contenido | Estado |
| --- | --- | --- |
| R00 — Definición funcional | Definir el alcance funcional inicial. | Aprobada en planificación. |
| R01 — Definición tecnológica y arquitectura | Seleccionar stack, arquitectura, datos, almacenamiento e infraestructura candidata. | Completada en planificación; proveedores candidatos y precios siguen sujetos a verificación. |
| R02 — Inicialización del proyecto | Reconocer entorno, consolidar contexto e iniciar el proyecto por subetapas. | En curso: E2, E3 y F cerradas; G1 aprobada con observaciones; G2 en ejecución; G3 pendiente. |
| R03 — Diseño funcional y visual | Formalizar el diseño funcional y visual. | Pendiente. |
| R04 — Modelo de datos | Diseñar el modelo de datos. | Pendiente. |
| R05 — Usuarios, autenticación y permisos | Desarrollar las capacidades indicadas. | Pendiente. |
| R06 — Gestión de torneos y categorías | Desarrollar las capacidades indicadas. | Pendiente. |
| R07 — Arqueros e inscripciones | Desarrollar las capacidades indicadas. | Pendiente. |
| R08 — Motor de competición | Desarrollar las capacidades indicadas. | Pendiente. |
| R09 — Resultados y clasificaciones | Desarrollar las capacidades indicadas. | Pendiente. |
| R10 — Motor de eliminatorias | Desarrollar las capacidades indicadas. | Pendiente. |
| R11 — Canchas y cronograma | Desarrollar las capacidades indicadas. | Pendiente. |
| R12 — Portal público y perfiles deportivos | Desarrollar las capacidades indicadas. | Pendiente. |
| R13 — Personalización y patrocinadores | Desarrollar las capacidades indicadas. | Pendiente. |
| R14 — Integración y pruebas | Integrar y verificar los módulos. | Pendiente. |
| R15 — Despliegue y validación real | Desplegar y validar la operación real. | Pendiente. |
| R16 — Cierre de la primera versión | Cerrar la primera versión. | Pendiente. |

## Subetapas de R01

R01-A — Selección de tecnologías; R01-B — Definición de arquitectura; R01-C — Base de datos y almacenamiento; R01-D — Alojamiento, infraestructura y costos; R01-E — Consolidación tecnológica. Todas se completaron en planificación. Esa finalización no convierte a Vercel y Render en proveedores definitivos ni a los presupuestos orientativos en cotizaciones.

## Subetapas de R02

| Subetapa | Objetivo | Estado y dependencia relevante |
| --- | --- | --- |
| R02-A — Reconocimiento inicial | Diagnosticar repositorio y PC sin cambios. | Completada y revisada; permitió continuar a R02-B. |
| R02-B — Consolidación documental | Trasladar decisiones y pendientes aprobados a documentos persistentes. | Ejecutada localmente y revisada en planificación; resultado suficiente para continuar. |
| R02-C — Instrucciones persistentes | Establecer instrucciones de trabajo persistentes. | Ejecutada localmente y revisada en planificación; resultado suficiente para continuar. |
| R02-D — Inicialización del código | Preparar el repositorio e inicializar los componentes por subactividades. | D1 a D4 ejecutadas localmente y revisadas en planificación; resultado suficiente para continuar. |
| R02-D1 — Estructura base y configuración del repositorio | Crear configuraciones generales y actualizar el seguimiento. | Ejecutada localmente y revisada en planificación; resultado suficiente para continuar. |
| R02-D2 — Inicialización del frontend | Inicializar el frontend según su encargo. | Ejecutada localmente y revisada en planificación; resultado suficiente para continuar. |
| R02-D3 — Inicialización del backend | Inicializar el backend según su encargo. | Ejecutada localmente y revisada en planificación; resultado suficiente para continuar. |
| R02-D4 — Integración y verificación inicial | Integrar y verificar lo inicializado según su encargo. | Ejecutada localmente y revisada en planificación; resultado suficiente para continuar. Revisión visual detallada pendiente para R03. |
| R02-E — Configuración de Supabase DEV | Preparar, conectar e inicializar el acceso a Supabase DEV por subactividades. | E2 y E3 cerradas en planificación; la conexión comprobada corresponde a Supabase DEV desde esta PC. No implica persistencia funcional. |
| R02-E1 — Preparación del proyecto Supabase | Diagnosticar persistencia y herramientas; proponer versiones, conexión, seguridad y planes de E2/E3. | Ejecutada localmente y revisada en planificación; resultado suficiente para continuar. |
| R02-E2 — Creación y conexión de Supabase DEV | Crear o identificar el proyecto con el usuario, configurar credenciales privadas y verificar una conexión PostgreSQL real. | Cerrada en planificación tras aprobar E2.5. GK-P02 cerrado para DEV desde la PC, sin extenderlo a notebook o PROD. |
| R02-E2.1 — Verificación de conectividad | Evaluar DNS, IPv4/IPv6 y TCP desde la PC. | Ejecutada, revisada y aprobada en planificación; Session pooler seleccionado para esta PC. |
| R02-E2.2 — Preparación de conexión segura | Inicializar User Secrets en API y preparar configuración privada, TLS y siguiente prueba. | Ejecutada, revisada y aprobada en planificación. |
| R02-E2.3 — Configuración privada | Completar User Secrets y SSL Enforcement desde la cuenta y el equipo del usuario. | Completada manualmente por Rodrigo con asistencia de ChatGPT y aprobada en planificación; sin contraseña compartida. |
| R02-E2.4 — Verificación real de PostgreSQL DEV | Comprobar carga privada, conexión Npgsql con `VerifyFull`, autenticación y `SELECT 1` de solo lectura. | Ejecutada, revisada y aprobada en planificación: prueba optativa aprobada fuera del sandbox. |
| R02-E2.5 — Cierre documental | Consolidar evidencia y alcance de E2, registrar el cierre aprobado de GK-P02 para DEV desde la PC y preparar E3. | Ejecutada, revisada y aprobada en planificación; R02-E2 cerrada. |
| R02-E3 — Inicialización de la persistencia | Incorporar dependencias, proveedor, `DbContext`, configuración e integración por subactividades. | E3.1 a E3.3 ejecutadas y aprobadas; E3 cerrada en planificación. No incluye entidades, migraciones ni persistencia funcional del modelo de R04. |
| R02-E3.1 — Dependencias y DbContext | Incorporar EF Core/PostgreSQL y crear el contexto base en DataAccess, sin conexión ni modelo funcional. | Ejecutada, revisada y aprobada en planificación. |
| R02-E3.2 — Configuración e inyección de dependencias | Configurar e integrar el contexto con la API y verificarlo localmente sin conexión PostgreSQL. | Ejecutada, revisada y aprobada en planificación. |
| R02-E3.3 — Verificación y cierre de persistencia | Comprobar la conexión real mediante el contexto registrado y consolidar la evidencia. | Ejecutada y aprobada en planificación; su aprobación permitió el cierre formal de E3. |
| R02-F — Verificación del entorno | Auditar, resolver hallazgos autorizados y verificar el cierre del entorno inicializado. | Cerrada formalmente en planificación tras aprobar F3 con observaciones. |
| R02-F1 — Auditoría integral del entorno | Auditar el estado técnico, documental y de seguridad sin modificar archivos versionables. | Ejecutada y aprobada en planificación con dictamen APTO CON OBSERVACIONES: 35 criterios cumplidos; hallazgos GK-R02F-001 y GK-R02F-002. |
| R02-F2 — Resolución de hallazgos | Corregir documentalmente GK-R02F-001 y registrar el tratamiento de GK-R02F-002. | Ejecutada y aprobada en planificación; GK-R02F-001 cerrada en planificación. GK-R02F-002 permanece abierta y diferida a R03. |
| R02-F3 — Verificación final y cierre | Verificar el resultado de F2 y evaluar el cierre de R02-F. | Ejecutada y aprobada en planificación con observaciones; compilaciones y suite habitual aprobadas, con dos pruebas externas omitidas. Permitió cerrar F. |
| R02-G — Control de versiones | Incorporar y sincronizar el trabajo según el encargo de cada subetapa. | En curso: G1 aprobada con observaciones; G2 en ejecución; G3 pendiente. Al preparar esta documentación todavía no había commit ni publicación. |
| R02-G1 — Preparación y revisión del staging | Verificar remoto, candidatos y seguridad; crear rama local y preparar los archivos revisados. | Ejecutada y aprobada en planificación con observaciones; rama `chore/project-initialization` creada desde el HEAD original y 52 archivos preparados. |
| R02-G2 — Commit y publicación | Consolidar en un único commit y publicar solo la rama de consolidación; crear un Pull Request hacia `main`. | En ejecución: revisión final de privacidad y documentación previa al commit. Resultados de commit, push y Pull Request pendientes de informar y registrar en G3. |
| R02-G3 — Integración y cierre oficial | Integrar y evaluar el cierre de R02-G según su encargo específico. | Pendiente; no se ejecutó en G1. |

## Dependencias y límites

- R02-E3.3 fue aprobada y R02-E3 cerrada en planificación. R02-F1, F2 y F3 fueron aprobadas, y R02-F quedó cerrada formalmente. G1 fue aprobada con observaciones; G2 está en ejecución con un único commit y publicación exclusiva de `chore/project-initialization` autorizados. G3, R02 y R03 permanecen pendientes; los resultados de publicación de G2 se consolidarán documentalmente en G3.
- GK-R02F-001 quedó cerrado en planificación tras la corrección documental de F2. GK-R02F-002 permanece abierto, no bloquea R02 ni GitHub y se difiere al diseño funcional y visual de R03. `GET /api/health` no verifica PostgreSQL.
- Las reglas deportivas que permanecen abiertas en [DECISIONS.md](DECISIONS.md) deberán formalizarse antes de implementar los algoritmos afectados, especialmente el motor de competición y las eliminatorias.
- La protección de datos de menores y los permisos de archivos deberán definirse antes de publicar esa información.
- Precios, restricciones y compatibilidad de proveedores deben verificarse antes de elegir y contratar alojamiento; véase [INFRASTRUCTURE.md](INFRASTRUCTURE.md).
- No se asignan fechas, porcentajes ni estimaciones de esfuerzo a etapas futuras.
