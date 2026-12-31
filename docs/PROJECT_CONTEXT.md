# Contexto del proyecto

## Identidad y motivación

GKBattle será una aplicación web para gestionar competiciones de batallas de arqueros: torneos, participantes, inscripciones, resultados, clasificaciones, eliminatorias y consulta pública. Su objetivo es reducir las tareas manuales del organizador y mantener informados a participantes y espectadores.

En términos generales, una batalla enfrenta a dos arqueros situados en arcos enfrentados, cada uno intentando convertir goles al contrario. El torneo que motivó el proyecto utilizó arcos de fútbol de once, una distancia aproximada de 10 a 15 metros, áreas reducidas y partidos de dos tiempos de un minuto y treinta segundos. Es un **antecedente**, no una regla universal de GKBattle.

## Plataforma y relación con CEFA

GKBattle será independiente, reutilizable y personalizable por múltiples organizadores. CEFA, un centro de entrenamiento de arqueros, será el organizador inicial. La expansión de la sigla CEFA aún no está confirmada.

La futura página institucional de CEFA será otro proyecto. La integración inicial propuesta y aceptada consiste en enlazar desde esa página a los torneos de CEFA dentro de GKBattle. Los requisitos de la página no están definidos y no bloquean este proyecto. Subdominios, integración mediante API, resultados incrustados y autenticación compartida son alternativas futuras, sin compromiso de implementación.

## Perfiles de uso

| Perfil | Responsabilidad o acceso |
| --- | --- |
| Superadministrador | Administra la plataforma y otorga permisos de organizador. Inicialmente será el desarrollador responsable. |
| Organizador | Configura y administra sus propios torneos, participantes, inscripciones, resultados, canchas, cronogramas y personalización. No puede modificar datos administrativos de otros organizadores sin autorización. |
| Usuario registrado | Crea cuenta, inicia sesión y gestiona solicitudes de inscripción propias o de otra persona cuando corresponda. Una cuenta no equivale necesariamente a un perfil deportivo: un padre o responsable puede gestionar varios participantes. |
| Visitante público | Consulta eventos publicados e información deportiva autorizada sin iniciar sesión. |

El registro público no permite otorgarse el rol de organizador. Las operaciones privadas y la inscripción en línea requieren autenticación. Los datos personales y comprobantes de pago son privados; la publicación de datos o fotografías de menores queda sujeta a reglas de autorización aún por definir.

## Alcance general

La primera versión contempla usuarios y seguridad; torneos y categorías; inscripciones; perfiles deportivos; motor de competición; resultados, clasificaciones e historial; eliminatorias; canchas y cronograma; portal público; personalización y patrocinadores. El detalle funcional está en [requisitos funcionales](FUNCTIONAL_REQUIREMENTS.md) y las reglas deportivas en [reglas de competición](COMPETITION_RULES.md).

El [roadmap](ROADMAP.md) distingue la definición aprobada del trabajo aún no implementado. Las propuestas futuras no forman parte de un compromiso de entrega.
