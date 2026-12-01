# Diagrama de animaciones — El Laberinto de la Gárgola

> Este diagrama se genera automáticamente desde `Assets/Animations/Player.controller`.
> Regenerarlo con **Taller Final → 5. Generar diagrama de animaciones**.
> Los estados, parámetros y condiciones son exactamente los del Animator Controller.

## Parámetros

| Parámetro | Tipo | Uso |
|---|---|---|
| `Speed` | Float | Velocidad horizontal. Alimenta el Blend Tree de Locomotion. |
| `Grounded` | Bool | `true` cuando el personaje está apoyado en el suelo. |
| `Jump` | Trigger | Se dispara en el frame en que el personaje deja el suelo. |

## Estados

- **Idle** — estado por defecto. Animación de reposo.
- **Locomotion** — Blend Tree 1D sobre `Speed`: `Idle` (0), `Walk` (0.1), `Run` (3.5).
- **Jump** — animación de salto. Se entra con el trigger `Jump` y se sale al volver al suelo.

## Transiciones

| Desde | Hacia | Condición | Exit Time |
|---|---|---|---|
| Any State | Jump | `Jump` == true | — |
| Idle | Locomotion | `Speed` > 0.1 | — |
| Locomotion | Idle | `Speed` < 0.1 | 0.9 |
| Locomotion | Jump | `Jump` == true | — |
| Jump | Locomotion | `Grounded` == true | — |

## Diagrama

```mermaid
stateDiagram-v2
    [*] --> Idle
    state "Any State" as AnyState
    AnyState --> Jump : Jump == true
    Idle --> Locomotion : Speed > 0.1
    Locomotion --> Idle : Speed < 0.1
    Locomotion --> Jump : Jump == true
    Jump --> Locomotion : Grounded == true
```

