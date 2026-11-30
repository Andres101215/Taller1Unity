# Restaurar la integracion de la escena (Taller Final)

Objetivo: dejar MainScene jugable de punta a punta (humanoide animado + UI con valores en vivo + puntaje + portal) antes de la entrega del martes 2026-12-01.
Rama: `feature/taller-final` | Entrega: commits por unidad de trabajo, push y PR los decide Sebastian | Verificacion: compilacion con el Roslyn de Unity 6000.5.8f1 contra las DLLs reales del proyecto + menu "Taller Final" en el Editor.

## Specs

- **S1** — El prefab del jugador debe volver a estar en la escena con `CharacterController` (1.8 / 0.35 / center 0.9), `PlayerController`, `GroundChecker` y el humanoide de Mixamo como hijo `Model`. Sin esto no hay movimiento, ni salto, ni camara que siga al jugador.
- **S2** — El Animator Controller debe tener los parametros `Speed` (float), `Grounded` (bool) y `Jump` (trigger), los estados `Idle`, `Locomotion` (blend tree 1D) y `Jump` con sus transiciones, y el diagrama Mermaid debe generarse desde ese controller.
- **S3** — Los clips se nombran exactamente `Idle`, `Walk`, `Run` y `Jump` (contrato de nombres del plan, seccion 3.3). `Run` debe loopear (`m_LoopTime: 1`); `Jump` no.
- **S4** — El humanoide vive en `Assets/Models/Player/` (T-A3 del plan). `Assets/Models/Player/` debe contener el `.fbx` importado como Humanoid.
- **S5** — La escena debe tener: `GameManager` con `totalCrystals = 5`, `GoalZone` sobre el `Portal` con los dos materiales (`Portal_Sellado` / `Portal_Activo`) y su luz, cinco cristales con el script `Collectible`, collider trigger y tag `Cristal`, y el `Player` con la `CameraOrbit` apuntando a el.
- **S6** — La UI debe existir con las tres pantallas (pantalla inicial, HUD con puntaje/cristales/tiempo/impactos en vivo, pantalla final) y la fuente TMP debe estar resuelta (GATE 1).
- **S7** — El cielo y la niebla deben estar activos: skybox asignado y niebla linear con color coherente (criterio 1 del enunciado).
- **S8** — El laberinto debe estar a escala coherente con un humanoide de 1.8 m: el ancho de corridor medido debe quedar cerca de 2.6 m.
- **S9** — Hoy es GATE 2 (feature freeze, domingo 2026-11-29). Solo correcciones: nada de features nuevas.
- **S10** — "Si el gate no se cumple, se recorta alcance, no se recorta tiempo." Nunca se recortan humanoide + animaciones, diagrama del Animator, UI/puntaje ni el control con saltar/correr/mouse.

## Tasks

| ID | Spec | Tarea | Ruta | Commit |
|---|---|---|---|---|
| T1 | S3, S4 | Normalizar los assets de Andres al contrato: `.fbx` a `Assets/Models/Player/`, clips renombrados a `Walk`/`Run`, loop activado en `Run`, controller vacio eliminado | inline | A1 |
| T2 | S6 | Importar las TMP Essential Resources desde el paquete ugui (fuente SDF + TMP Settings) para que la UI renderice | inline | A2 |
| T3 | S1, S2 | Arreglar `TallerFinalSetup.cs`: el path del prefab era `Assets/Prefabs/Player/Player.prefab` y el prefab real vive en `Assets/Prefabs/Player.prefab` (el menu 1 nunca funciono); borrar la malla de la esfera; aliases de clips | inline | A3 |
| T4 | S5, S8 | Escribir `TallerFinalSceneBuilder.cs`: medir el laberinto con fisica, escalarlo a 1 unidad = 1 metro, colocar jugador / cristales / portal sobre suelo verificado, cablear camara, GameManager y entorno | inline | A3 |
| T5 | S6 | Escribir `TallerFinalUIBuilder.cs`: prefab de UI con las tres pantallas y valores en vivo | inline | A3 |
| T6 | S1-S9 | Compilar los tres scripts de Editor con el Roslyn de Unity contra las DLLs reales del proyecto: 0 errores | inline | A3 |
| T7 | S1-S9 | Verificar la integracion completa en batch mode sobre una copia del proyecto, y despues correr `Taller Final > 6. Integrar escena completa` en el Editor del usuario | inline + usuario | A4 |
| T8 | S10 | Cerrar: PDF de entrega, commit final, push y PR a `main` | usuario | - |

## Log

- **L1** (2026-11-29, Sebastian): "Mi compañero Andrés subió cambios al repo, revisalos y dime que debo hacer ahora?"
- **L2** (2026-11-29, revision): Andres subio 2 commits (`5e38138` modelo + clips, `9e26385` cristales + portal). Ningun commit toca codigo C#. Se borro la instancia del Player de la escena y se sustituyo por el humanoide suelto (`CHR_R_redBetsu`) en `(296, -2.9, -5)`, escala 2, con un MeshCollider vacio (`m_Mesh: {fileID: 0}`) y sin `CharacterController` / `PlayerController` / `GroundChecker` / `PlayerAnimationDriver`. `CameraOrbit.player` quedo en `null`.
- **L3** (2026-11-29, revision): el `New Animator Controller.controller` de Andres tiene `m_AnimatorParameters: []`, un solo estado y cero transiciones; duplica y contradice `Assets/Animations/Player.controller`.
- **L4** (2026-11-29, revision): no hay cristales ni portal en la escena (0 instancias del prefab), `Assets/Prefabs/Environment/` esta vacio, y `collectible.prefab` no tiene el script `Collectible` ni collider trigger. Ademas se borro el skybox (`m_SkyboxMaterial` -> `{fileID: 0}`) y la niebla sigue apagada (`m_Fog: 0`).
- **L5** (2026-11-29, revision): la escala del laberinto subio de 10.3 a 30.3 sin validar contra el humanoide de 1.8 m. Medido sobre el YAML: los corredores quedaron en ~10 u y los muros en 9 u de alto, o sea el personaje es una mota. Sin `PuntoInicio` ni recalibracion de niebla.
- **L6** (2026-11-29, revision): la escena entera tiene 3 MonoBehaviours. No hay `GameManager`, ni HUD, ni `GoalZone`, ni `Collectible`, ni prefab de UI, ni TMP essentials, ni clips de audio. La integracion E4/E5 del plan nunca se ejecuto.
- **L7** (2026-11-29, Sebastian): "Sí, procede"
- **L8** (2026-11-29, decision): el humanoide se importa en `Assets/Models/Player/` y no en la escena, como manda el contrato T-A3. Los clips se renombran a los nombres canonicos. El controller vacio de Andres se elimina y lo regenera el menu 2.
- **L9** (2026-11-29, decision): la escala del laberinto NO se toma a ojo: el script la mide con fisica real (ancho de corredor entre muros paralelos) y aplica un factor uniforme sobre la raiz comun de los muros, con verificacion posterior y rollback automatico si el resultado queda fuera de rango.
- **L10** (2026-11-29, decision): el Portal se construye con un cilindro y los dos materiales del contrato, mas una luz puntual. El arco romano del repo se puede cambiar a mano despues; el mecanismo de los dos estados es lo que se entrega.
- **L11** (2026-11-29, blocked): Unity 6000.5.8f1 tiene el proyecto abierto, asi que no se puede correr batch mode sobre el mismo proyecto. El paso T7 lo ejecuta Sebastian con un clic en el menu `Taller Final`.
- **L12** (2026-11-29, falla): la primera corrida en el Editor de Sebastian corta en `RemoveLeftovers` con `MissingReferenceException`. El stack trace se leyo de `Logs/Editor.log` (Unity 6 mueve el log al proyecto). Causa: se destruia el humanoide suelto mientras se recorria una instantanea que todavia contenia a sus hijos ya destruidos. En la misma consola aparecio el aviso de la transicion `Idle->Locomotion` sin condicion.
- **L13** (2026-11-29, correccion): tres bugs. (1) Se recolectan los objetos a destruir y se destruyen despues, en `RemoveLeftovers`, en los cristales duplicados y en los HUD duplicados. (2) `TMP_Text` es abstracta: `AddComponent` falla en silencio, hay que usar `TextMeshProUGUI`. (3) `AddTransition` no pasaba el parametro, asi que la transicion Idle->Locomotion quedaba sin condicion (Unity la ignora y el personaje nunca sale de Idle) y la de Locomotion->Jump usaba `IfNot` sobre un trigger (nunca se dispara). Ahora el modo de condicion se pasa de forma explicita.
- **L14** (2026-11-29, verificacion): la integracion se verifica en batch mode sobre una copia del proyecto (`%TEMP%/opencode/Taller1Verify`), sin depender del Editor abierto. Resultado: 67 muros, corredor medido 9.91 u, factor 0.303, corredor final 3.00 u, suelo detectado en y = -1.0 con 1197 muestras, spawn con 2.10 u de holgura, 5 cristales, portal al extremo opuesto, `GameManager` con 5 cristales, prefab de UI construido con la fuente asignada, skybox restaurado y niebla linear de 37.8 a 121.1 u. Cero excepciones. Una segunda corrida aplica factor 1.000: la integracion es idempotente.
- **L15** (2026-11-29, entrega): con estos tres bugs corregidos, Sebastian corre `Taller Final > 6. Integrar escena completa` en su Editor y la escena queda jugable. Lo que falta es de Andres: las 5 posiciones de cristal afinadas a mano, el prefab del Portal con el arco romano y el `PuntoInicio`.
- **L16** (2026-11-29, correccion visual): la primera partida jugable mostro al personaje cortado a la mitad y fuera de la entrada. Tres causas: (1) el modelo de Mixamo no tiene los pies en el origen (su punto mas bajo queda 0.11 u por debajo de la raiz, donde arranca la capsula), (2) el spawn se elegia por el borde del area muestreada y caia en un descampado, (3) el Player y el Portal ya existentes se reutilizaban sin recolocarse. Correcciones: el modelo se levanta con un movimiento RELATIVO (un valor absoluto reseteaba el prefab en cada reconstruccion y la segunda corrida lo volvia a hundir), el spawn va al marcador `Entrada` y el portal al marcador `Salida` (ambos ya existen en la escena), y Player y Portal existentes se recolocan.
- **L17** (2026-11-29, verificacion): el reporte imprime ahora la capsula, el modelo, el suelo bajo el jugador y el terreno en las cuatro direcciones, y renderiza la vista de juego a un PNG del temp. La captura confirma al personaje de pie, completo, dentro del laberinto, con los muros a 2.72 u y el personaje a 2.11 u. Dos corridas seguidas: la segunda eleva 0.00 u y el factor de escala sigue en 1.000.
- **L18** (2026-11-29, pendiente de Andres): el material del piso se ve muy reflectante (parece agua) y las texturas de los muros quedaron estiradas verticalmente por el reescalado. Son ajustes de material (T-A6), no de codigo.
