# Reglas de competición

Este documento concentra las reglas deportivas recibidas para la primera versión. Se distingue entre **regla aprobada**, **propuesta preliminar** y **detalle pendiente**. Ninguna regla aquí está implementada todavía. Las decisiones abiertas se registran también en [DECISIONS.md](DECISIONS.md).

## Formatos y configuración

Cada categoría tendrá su propia configuración y admitirá tres formatos iniciales:

1. Fase de grupos seguida de eliminatorias.
2. Eliminación directa.
3. Liga o todos contra todos.

La configuración deportiva concreta de cada categoría se definirá durante el diseño funcional.

## Grupos y partidos

- Se generarán grupos automáticamente mediante distribución aleatoria y equilibrada. La diferencia inicial de tamaño entre grupos será de **como máximo un participante**. El organizador podrá hacer ajustes manuales.
- Se generarán automáticamente partidos de todos contra todos dentro de cada grupo. Una vuelta será la configuración inicial; podrán configurarse más vueltas.
- La cantidad de clasificados por grupo será configurable. Si los grupos tienen distintos tamaños, se mantendrá la **misma cantidad** de clasificados por grupo conforme a la configuración aprobada.
- No habrá inicialmente una clasificación de mejores terceros entre grupos.

## Resultados, puntos y penales

| Resultado en fase con puntuación | Puntos |
| --- | --- |
| Victoria | 3 para el ganador |
| Derrota | 0 para el perdedor |
| Empate permitido y mantenido | 1 para cada participante |

En fase de grupos se podrá configurar, **antes de comenzar la competición**, si un empate se mantiene o se resuelve mediante penales. La regla elegida se aplicará de modo consistente. Si hay penales, el ganador obtendrá 3 puntos y el perdedor 0; los goles de la tanda **no** se sumarán a los goles a favor ni a los goles en contra del partido. En eliminatorias, los empates se resolverán mediante penales.

Está pendiente precisar la aplicación exacta de esta configuración al formato liga y su alcance definitivo. Los goles del partido y la tanda deben conservar su distinción en el diseño posterior.

## Clasificaciones y desempates

Las posiciones se calcularán automáticamente a partir de los resultados e incluirán partidos jugados, victorias, empates, derrotas, goles a favor, goles en contra, diferencia de goles y puntos. Se actualizarán al registrar resultados.

El **orden aprobado** de criterios para ordenar posiciones es:

1. Puntos.
2. Diferencia de goles.
3. Goles a favor.
4. Enfrentamiento directo.
5. Partido adicional excepcional si persiste la igualdad.

Para empates múltiples se aprobó conceptualmente una clasificación reducida entre los participantes empatados. El algoritmo exacto, incluidos empates parciales y recálculos, **debe formalizarse antes de implementar** el motor.

Durante los grupos se identificarán visualmente las posiciones que otorgarían clasificación. Serán **provisionales** hasta que el organizador confirme el cierre de la fase. La determinación matemática anticipada de clasificados o eliminados queda fuera del alcance inicial.

## Ausencias y abandonos

**Ausencia puntual:** cuando un participante no se presente a un partido, el rival obtendrá un resultado administrativo **3-0**. El ganador recibirá 3 puntos cuando la fase utilice puntuación. Los tres goles administrativos cuentan en las estadísticas de goles. Una ausencia puntual no implica necesariamente abandono definitivo.

**Abandono:** se conservarán los resultados ya disputados. Cada partido pendiente se resolverá como derrota administrativa **0-3** del participante retirado. Permanecerá visible en la clasificación, identificado como retirado, y no podrá clasificarse a la siguiente fase. Su lugar corresponderá al siguiente participante elegible. Queda pendiente el criterio exacto para decidir cuándo varias ausencias constituyen abandono definitivo.

## Incorporaciones tardías

El organizador podrá incorporar participantes excepcionalmente y de forma **manual**, con controles de consistencia. No se abrirán inscripciones públicas durante una competición ya iniciada para este fin. Antes de implementar esta función habrá que definir cómo regenerar partidos o ajustar competiciones parcialmente disputadas.

## Eliminatorias y cruces

- Tras confirmar el cierre de grupos, se generarán automáticamente cruces a partir de los resultados y clasificados. Antes de ese cierre, la clasificación es provisional.
- Los cruces normales serán **predeterminados entre grupos**. Como ejemplo conceptual: A1 contra B2 y B1 contra A2. El principio es enfrentar mejores posiciones de un grupo con posiciones inferiores de otro según el esquema correspondiente.
- No se incluirán inicialmente sorteos libres, sorteos condicionados ni edición manual arbitraria de cruces.
- Faltan los esquemas para cantidades impares de grupos, configuraciones excepcionales y la siembra de eliminación directa. No se infiere un esquema universal del ejemplo anterior.
- Los ganadores avanzarán automáticamente; los resultados determinarán finalistas y campeón.

### Pases directos

Cuando la cantidad de clasificados no sea potencia de dos se contemplarán pases directos a la ronda siguiente. Por ejemplo, con seis clasificados, dos pasarían a semifinales y cuatro disputarían una ronda previa.

Se aprobó asignar los pases según rendimiento deportivo de los mejores clasificados, priorizando la posición obtenida en el grupo. Si los grupos tienen distintos tamaños se requerirán criterios comparables para no favorecer automáticamente a quienes jugaron más partidos. **Puntos por partido, diferencia de goles por partido y goles a favor por partido son una propuesta de formalización**; la fórmula exacta y sus desempates están pendientes de confirmación. Estas comparaciones entre grupos no modificarán los cruces normales predeterminados.

### Tercer puesto

La configuración contemplará tres modalidades:

1. Partido por el tercer puesto.
2. Tercer puesto para el semifinalista derrotado por quien finalmente sea campeón.
3. Sin tercer puesto.

## Correcciones y trazabilidad

El organizador podrá corregir resultados. Toda corrección actualizará clasificaciones, avances y demás cálculos derivados según corresponda, y conservará **autor, momento, valor anterior y valor nuevo**. Si afecta una eliminatoria ya generada, el sistema advertirá sus consecuencias.

El procedimiento para correcciones que afecten partidos eliminatorios **ya disputados** sigue abierto. No se ha aprobado eliminar, regenerar o invalidar automáticamente resultados existentes.

## Formalizaciones pendientes antes de programar reglas sensibles

- Alcance de la opción empate/penales en la liga.
- Algoritmo de clasificación reducida para empates múltiples y parciales.
- Criterio para convertir ausencias reiteradas en abandono.
- Ajustes de grupos y partidos tras incorporaciones tardías.
- Esquemas de cruces excepcionales y siembra en eliminación directa ([GK-P08](DECISIONS.md#pendientes-identificados-en-planificación)).
- Fórmula y desempates de rendimiento para pases directos con grupos de distinto tamaño.
- Consecuencias de corregir resultados cuando ya se disputaron eliminatorias ([GK-P05](DECISIONS.md#pendientes-identificados-en-planificación)).
