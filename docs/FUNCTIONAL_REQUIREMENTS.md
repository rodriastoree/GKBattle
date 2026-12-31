# Requisitos funcionales

Estas definiciones describen el alcance aprobado para la primera versión; **no indican implementación existente**. Las reglas deportivas detalladas tienen su fuente principal en [COMPETITION_RULES.md](COMPETITION_RULES.md). Las decisiones sin cerrar se registran en [DECISIONS.md](DECISIONS.md).

## 1. Usuarios y seguridad

- Habrá superadministrador, organizador, usuario registrado y visitante público. El superadministrador administrará permisos y otorgará el rol de organizador; un usuario no podrá autoasignárselo.
- El organizador gestionará sus propios eventos. Las operaciones administrativas de otro organizador requerirán autorización.
- Los usuarios podrán crear una cuenta, iniciar sesión, solicitar inscripciones y consultar la información relacionada con ellas. Podrán inscribirse a sí mismos o gestionar la inscripción de otra persona cuando corresponda; la relación segura de una cuenta con perfiles deportivos existentes aún debe definirse.
- La consulta de información pública autorizada no exigirá iniciar sesión. El backend validará permisos y protegerá datos privados, incluidos DNI, fecha de nacimiento, teléfono y comprobantes.

## 2. Torneos y categorías

- Cada evento podrá contener varias categorías; cada categoría será una competición con configuración deportiva propia. Ejemplo conceptual: Torneo CEFA 2027 con categorías Sub-10, Sub-15 y Sub-20.
- Se contemplarán nombre, descripción, fechas, ubicación, reglamento, contacto, información de pago, categorías, formato, configuración deportiva, canchas, personalización y patrocinadores.
- El organizador podrá preparar un torneo de forma privada antes de publicarlo. El cierre de inscripciones públicas no impedirá necesariamente el registro manual por el organizador.
- Los estados y transiciones exactos del torneo se definirán en diseño funcional. Borrador, publicado, inscripciones abiertas o cerradas, en curso, finalizado y cancelado son una propuesta preliminar, no una máquina de estados aprobada.

## 3. Arqueros y perfiles deportivos

- Los perfiles deportivos persistirán entre competiciones y años. Nombre y apellido, DNI, fecha de nacimiento y teléfono serán obligatorios; club y fotografía, opcionales. DNI, fecha de nacimiento y teléfono serán privados. La fotografía estará sujeta a autorización.
- La categoría de participación será obligatoria para la inscripción deportiva, pero no un atributo permanente e invariable del perfil. Las categorías podrán establecer edad mínima y máxima. La edad se calculará, como criterio general, a la fecha de inicio del evento; podrá configurarse otra fecha cuando corresponda.
- El DNI ayudará a identificar participantes y evitar duplicados sin publicarse. La vinculación segura de un perfil existente con una cuenta está pendiente.
- El historial incluirá torneos, resultados, estadísticas y logros derivados de resultados registrados, evitando cargas manuales duplicadas. Partidos, victorias, derrotas, empates, goles, diferencia, porcentaje de victorias, promedios y podios son métricas preliminares, no un conjunto definitivo.
- La publicación de nombres, datos y fotografías de menores dependerá de las reglas de privacidad y autorización que se definan antes de implementarla.

## 4. Inscripciones

**En línea:** (1) crear cuenta, (2) iniciar sesión, (3) elegir torneo y categoría, (4) solicitar inscripción, (5) completar datos del participante, (6) consultar datos de transferencia del organizador, (7) pagar fuera de la plataforma, (8) adjuntar comprobante privado, (9) revisión manual por el organizador y (10) aprobación o rechazo. No habrá pasarela automática de pagos inicialmente.

**Manual:** el organizador podrá registrar participantes sin cuenta, pagos en efectivo, incorporaciones excepcionales o gestiones directas. No se exigirá comprobante de transferencia para todas las inscripciones manuales. Pendiente, correcciones requeridas, aprobada, rechazada y cancelada son estados preliminares; sus transiciones exactas siguen abiertas.

## 5. Motor de competición

- Se contemplarán grupos seguidos de eliminatorias, eliminación directa y liga o todos contra todos. Cada categoría tendrá configuración propia.
- Habrá generación y ajustes de grupos, partidos, resultados, posiciones y clasificación según [las reglas aprobadas](COMPETITION_RULES.md).
- El organizador podrá registrar y corregir resultados. Los cálculos derivados se actualizarán y se conservará quién cambió qué, cuándo y de qué valor a cuál.
- La clasificación de grupos será provisional hasta que el organizador confirme su cierre. Las correcciones que afecten eliminatorias generadas deberán advertir consecuencias; el tratamiento de partidos ya disputados sigue abierto.

## 6. Canchas y cronograma

- El sistema generará horarios **estimados** según inicio, cantidad y disponibilidad de canchas por categoría, duración estimada de partidos, descanso mínimo por participante, pausas generales y márgenes de transición.
- Contemplará encuentros simultáneos en canchas diferentes, distintas categorías y duraciones, cambios manuales de cancha u orden, reprogramación de pendientes y recálculo ante retrasos.
- Evitará programar al mismo participante en dos partidos simultáneos y respetará los descansos configurados. Una estimación no se presentará como garantía de horario exacto.

## 7. Portal público

- Los eventos publicados mostrarán información general, reglamento, categorías, participantes e información deportiva autorizada, posiciones, partidos, resultados, eliminatorias y resultados finales; habrá filtros por categoría.
- La interfaz se adaptará a computadoras y móviles. Los resultados y posiciones se actualizarán sin depender exclusivamente de recarga manual: SignalR comunicará cambios **después de persistirlos**. Ante desconexión, el cliente recuperará el estado vigente desde el backend.

## 8. Personalización y patrocinadores

Los organizadores podrán configurar nombre, logo, portada, colores, descripción, ubicación, fechas, reglamento, contacto, información de pago y patrocinadores de sus eventos. Nombre, logo, enlace y orden de visualización son campos preliminares de patrocinador; la especificación definitiva está pendiente.

## 9. Conectividad y operación

La primera versión funcionará en línea. Se espera que el organizador cargue resultados principalmente desde una computadora; la disponibilidad de internet en el establecimiento no está confirmada. La aplicación deberá advertir problemas de conexión, manejar errores, recuperar el estado actualizado, prevenir cargas duplicadas y confirmar operaciones persistidas. No se incluirá inicialmente funcionamiento completo sin conexión.

## Alcance y exclusiones

Los módulos iniciales son: (1) usuarios y seguridad; (2) torneos y categorías; (3) inscripciones; (4) arqueros y perfiles deportivos; (5) motor de competición; (6) resultados, clasificaciones e historial; (7) eliminatorias; (8) canchas y cronograma; (9) portal público; (10) personalización y patrocinadores. Las secciones anteriores agrupan algunos módulos relacionados, sin reducir este alcance.

Quedan **excluidos inicialmente** la clasificación de mejores terceros, la determinación matemática anticipada de clasificados o eliminados, la pasarela automática de pagos y el funcionamiento completo sin conexión. Tampoco se prevén inicialmente sorteos libres o condicionados ni edición arbitraria de cruces.

Notificaciones automáticas, exportación PDF o Excel, códigos QR, rankings históricos generales, streaming y otras funciones multimedia son **ideas futuras**, sin compromiso de implementación. La página institucional de CEFA queda fuera del alcance actual.

## Decisiones funcionales abiertas

Persisten, entre otras, las reglas de privacidad y autorización de menores, la vinculación segura de perfiles y cuentas, los estados y transiciones de torneos e inscripciones, el conjunto definitivo de métricas, la aplicación de empates y penales a la liga, los desempates múltiples, los cruces excepcionales y la siembra, la fórmula de pases directos, el tratamiento de correcciones en eliminatorias disputadas, las incorporaciones tardías y la conectividad del evento. Véase el [registro de decisiones y pendientes](DECISIONS.md); ninguna propuesta de este documento cierra esas decisiones.
