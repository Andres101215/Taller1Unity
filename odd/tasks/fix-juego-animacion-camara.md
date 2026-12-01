# Arreglos de juego: cristales, animaciones, cámara y suelo

**Objetivo:** que la entrega del martes 2026-12-01 tenga el objetivo jugable (recolectar 5 cristales y abrir el portal), el personaje animado, encuadrado y con suelo legible.
**Rama:** `feature/taller-final` · **Base:** `db184c3` · **Entrega:** commit en la rama; push/PR decisión del usuario.
**Verificación:** Unity 6000.5.8f1 en batch mode (`TallerFinalAnimationFix.Run`) + lectura de assets + verificación visual en el Editor (T10).

## Specs

- **S1** Los cristales se deben recolectar al tocarlos. Hoy el trigger es una esfera de **50 m de radio** (radio local 1 × escala 50 del contenedor "Cristales"), y el jugador aparece dentro de los cinco: el `OnTriggerEnter` se dispara en el frame 1 durante el estado Intro, `Collectible.cs` lo descarta porque `!game.IsPlaying`, y nunca vuelve a dispararse. El HUD queda en `0 / 5` para siempre.
- **S2** La recolección no debe depender de un único evento de entrada: se evalúa también mientras el solapamiento dura.
- **S3** Las animaciones de movimiento deben ejecutarse. `Walk.anim`, `Run.anim` y `Jump.anim` son clips **genéricos** (curvas ligadas a `mixamorig:Hips`) y el avatar es humanoide: Unity descarta esas curvas (warning `m_WarningMessage` en `Player.prefab`). Además los estados `Idle` y `Jump` del controller tienen `m_Motion: {fileID: 0}`, o sea que en reposo el personaje está en T-pose.
- **S4** Los FBX de origen (`Untitled@Walking`, `Untitled@Run`, `Untitled@Jump`) se importan con `avatarSetup: 2` (Copy From Other Avatar) sin avatar asignado, por eso salen clips genéricos. Deben importarse como humanoides con su propio avatar.
- **S5** El personaje debe verse completo, no cortado por la mitad. El encuadre de `CameraOrbit` está calibrado para un humano de 1,8 m y el modelo del jugador no lo es.
- **S6** El suelo no debe verse borroso. `NewLayer.terrainlayer` tiene `m_TileSize: 2` sobre una textura 8K (4096 texeles por metro → minificación extrema → mush) y `m_NormalScale: 100`.
- **S7** El modelo debe rotar hacia la dirección de marcha: `Player.prefab` deja `modelRoot: {fileID: 0}` y `PlayerController` nunca lo resuelve.

## Tasks

- **T1** (S1) `collectible.prefab`: trigger de radio 1 local (50 m mundo) a radio 0,02 local (1 m mundo) y centro 0,01 local (0,5 m mundo). Route: inline. Status: done.
- **T2** (S2) `Collectible.cs`: `OnTriggerStay` + `TryCollect` para no perder el evento de entrada. Route: inline. Status: done.
- **T3** (S3, S4) `Assets/Editor/TallerFinalAnimationFix.cs`: reimporta los tres FBX como humanoides, extrae los clips a `Walk.anim`/`Run.anim`/`Jump.anim` y rewirea el controller con la API de `AnimatorController`. Route: inline. Status: done (script escrito); **ejecución pendiente de T5**.
- **T4** (S6) `NewLayer.terrainlayer`: tileSize 2 → 16 y normalScale 100 → 1. `NewLayer 2.terrainlayer`: tileSize 2 → 16. Route: inline. Status: done.
- **T5** (S5) `CameraOrbit.cs`: encuadre automático derivado de la altura visual real del jugador (distancia 3,5×h, pivot 0,5×h, altura 1×h), con `autoFrame` para volver a los valores manuales. Route: inline. Status: done.
- **T6** (S7) `PlayerController.cs`: resolver `modelRoot` con `transform.Find("Model")` cuando el prefab no lo serializa. Route: inline. Status: done.
- **T7** (S3) `TallerFinalSetup.cs`: el generador asigna motion a los estados `Idle` y `Jump`, `FindClip` prioriza clips humanoides y `AddClip` descarta clips genéricos con un warning explícito. Route: inline. Status: done.
- **T8** (S3, S4) Ejecutar `TallerFinalAnimationFix.Run` en batch mode. Route: inline. Status: done — `Logs/animation-fix6.log`, exit 0, `DONE problems=0`. Tres fallos de compilación previos (API inexistentes) y luego dos de lógica: el FBX de run se llama `Untitled@Fast Run.fbx` (no `Untitled@Run.fbx`) y los FBX no importaban ningún clip mientras no tuvieran avatar propio (hizo falta una primera pasada que solo asigna el avatar).
- **T9** (S1..S7) Verificar: log del batch con `isHumanMotion=true` en cada clip y cada motion del controller. Route: inline. Status: done — `Walk`/`Run`/`Jump` con `humanoid=True`; `Idle motion=Idle (humanoid=True)`, `Jump motion=Jump (humanoid=True)`, blend `thr=0 → Idle`, `thr=0.1 → Walk`, `thr=3.5 → Run`. Comprobación binaria: el `Walk.anim` nuevo tiene 0 referencias a `mixamorig:` (son curvas de músculo) y dura 1,0333 s contra 1,0167 s del clip genérico original → es la misma animación, no la preview.
- **T10** (S1..S7) Revisión visual en el Editor: recolectar un cristal, correr, saltar, ver el suelo y el encuadre. Route: usuario. Status: **parcial** — el usuario verificó en Play que **las animaciones de caminar funcionan** ✅ y que **los cristales se recolectan** (el portal se pone verde al reunir los 5) ✅. Quedan pendientes el encuadre y el suelo.
- **T11** Commit de work unit y push a `feature/taller-final`. Route: inline. Status: done — `486007b` (fixes de código y assets) y `72f3b11` (clips humanoides), subidos a `origin/feature/taller-final`. `main` sigue en `481714e`.
- **T12** (S6) Diagnóstico del suelo con `TallerFinalDiagnostics` (menu de solo lectura). Route: inline. Status: done — ver "Diagnóstico del suelo" más abajo.
- **T13** (S6) Extender el diagnóstico para mapear la altura del terreno en toda la zona del laberinto y en cada cristal y en el portal, y correrlo **en Play** con el personaje donde se hunde. Route: inline + usuario. Status: pending.
- **T14** (S6) Corregir el nivel: aplanar el terreno bajo el laberinto (Terrain → Shape → Flatten) y ajustar el Y del Player, de los 5 cristales y del portal para que descansen sobre el piso. Route: usuario. Status: pending.

## Diagnóstico del suelo (ejecutado en el Editor, `Taller Final > 9`)

```
player=Player worldPos=(91.04, -1.04, -130.04) layer=Default
characterController height=1.8 radius=0.35 stepOffset=0.3 slopeLimit=45 isGrounded=False
        bottomWorld=(91.04, -1.04, -130.04) topWorld=(91.04, 0.76, -130.04)
modelo: render mas bajo='CHR_R_redBetsu' pieEnY=-1.037214 cabezaEnY=1.070947
        alturaVisual=2.108161 huecoSobreElOrigen=0
rayo desde el origen -> Terrain  puntoImpacto=(91.04, -0.90, -130.04) normal=(0,1,0)
terrain pos=(-583.00, -0.90, -760.00) size(local)=(1000.00, 4.36, 1000.00)
        boundsMundo min=(-583.00, -0.90, -760.00) max=(417.00, 3.46, 240.00)
        superficieEnElPlayer=-0.9  playerDentroDelTerreno=True
colliders cerca del player: solo Cube (N) tag=Muro (muros). No hay piso.
```

**Conclusiones (medidas, no estimadas):**

1. **El suelo es el Terrain de Andrés**, de **1000 × 1000 m** con **4,36 m de relieve** (±2,18 alrededor de su Y). Cubre por completo el laberinto (x 54..85, z -146..-115) y **el laberinto no tiene piso propio**: los únicos colliders cercanos son los muros con tag `Muro`.
2. **El personaje nace 14 cm dentro del terreno**: su origen está en y = -1,04 y la superficie en y = -0,90. El CharacterController tiene que depenetrar en el primer frame, de ahí el "aparece arriba" y el "desciende" al moverse.
3. **El modelo está bien alineado** al CharacterController: el render más bajo está en y = -1,037, o sea en el origen (`huecoSobreElOrigen=0`). La flotación visual no viene del offset del modelo sino del terreno.
4. **El modelo mide 2,11 m y el CharacterController 1,8 m**: el modelo sobresale 0,31 m por arriba de la cápsula.
5. Para mover el Player, **+0,14 m en el mundo son +0,4624 en el campo local**, porque es hijo de la raíz del laberinto (escala 0,3027).

**Plan de la corrección (pendiente, para mañana):** aplanar el terreno bajo el laberinto con Shape → Flatten, y después ajustar el Y del Player, de los 5 cristales y del portal. El paso previo es extender el diagnóstico (T13) para conocer la altura del terreno en cada punto y dar los números exactos en lugar de estimarlos a ojo.


## Log

- **L1** (2026-11-30) El usuario reporta 4 síntomas en Play: personaje cortado, suelo borroso, sin animaciones y cristales que no se recolectan.
- **L2** (2026-11-30) Diagnóstico: los cristales son instancias del FBX crudo (arreglado en el commit anterior); los triggers miden 50 m porque el contenedor "Cristales" escala 165,17 y la raíz del laberinto 0,3027; `Walk`/`Run`/`Jump` son clips genéricos sobre avatar humanoide; `Idle` y `Jump` no tienen motion en el controller; el suelo usa tileSize 2 sobre textura 8K.
- **L3** (2026-11-30) T1-T7 aplicados como ediciones de texto (no requieren Unity): el Editor abierto los recompila y reimporta solo.
- **L4** (2026-11-30) T8 requiere el Editor cerrado porque el reimport de los FBX con un avatar propio solo lo hace Unity, y el batch mode no puede abrir un proyecto bloqueado por el Editor.
- **L5** (2026-11-30) T8 ejecutado con cuatro intentos. Errores de API: `ModelImporterClipAnimation` no tiene constructor de copia, ni de 2 argumentos, ni `internalID`; `AnimatorController.LoadAssetAtPath` no existe (es `AssetDatabase.LoadAssetAtPath`); `machine.states` devuelve `ChildAnimatorState[]`. Errores de lógica: el FBX de la carrera es `Untitled@Fast Run.fbx`; y los FBX no importan ningún clip mientras el avatar sea "Copy From Other" sin avatar, asi que hace falta una primera pasada que solo asigna el avatar y una segunda que nombra y loopea el clip.
- **L6** (2026-11-30) Estado final: `Walk`/`Run`/`Jump` con `isHumanMotion=True`; los tres FBX con `avatarSetup: 1` y `humanDescription` generado (889 lineas, igual que `Idle.fbx`); el controller con motion en `Idle` y `Jump` y el blend tree solo con clips humanoides. `Walk.anim.meta` estaba roto (`mainObjectFileID: 0`) y Unity lo regenero.
- **L7** (2026-11-30) Assessment nativo del rango `486007b..72f3b11`: `risk=medium`, `review_due=false` (`under_budget`) → sin revisión. Push a `origin/feature/taller-final` (`db184c3..72f3b11`); `main` sin tocar.
- **L8** (2026-11-30) Pendiente del usuario (T10): abrir Unity y confirmar en Play que el personaje se ve completo, que camine animado, que el cristal se recolecte y que el suelo se lea. Es lo único que no se puede verificar sin renderizar.
- **L9** (2026-12-01) El usuario verificó en Play: **las animaciones de caminar funcionan** y **los cristales se recolectan** (el portal se pone verde). El **HUD no se actualizaba** (quedaba en Puntaje 0 / Cristales 0/5 / Tiempo 00:00). Causa: `HUDController` se suscribía en `OnEnable`, que puede correr antes del `Awake` del `GameManager`, así que `Instance` daba null y la suscripción nunca ocurría — sin suscripción no llegan el puntaje ni los cristales, y el `Update` también salía temprano. Corregido en `237b274` reintentando la suscripción en cada frame.
- **L10** (2026-12-01) El usuario cerró Unity y al reabrir **desapareció la pestaña "Taller Final"**. Causa: `float.MinHeight` no existe (es `float.MinValue`) en `TallerFinalDiagnostics.cs`, y **un solo error de compilación en `Assets/Editor/` tumba todo el assembly de Editor y con él todos los `[MenuItem]` del proyecto**. Corregido y verificado compilando con el compilador de Unity (`exitcode=0`). Lección: compilar los scripts de Editor antes de pedirle acción al usuario.
- **L11** (2026-12-01) Las build settings apuntaban a `Assets/Scenes/SampleScene.unity`, que **no existe** en el repo (la escena se renombró a `MainScene` en un commit temprano). El build de la entrega fallaría. Corregido en `a643b2f`.
- **L12** (2026-12-01) Diagnóstico del suelo ejecutado: el suelo es el Terrain de Andrés (1000×1000 m) y el laberinto no tiene piso propio; el personaje nace 14 cm dentro del terreno. Ver la sección "Diagnóstico del suelo". El usuario decidió **aplazar las correcciones de nivel para mañana** y subirlos primero al remoto.
- **L13** (2026-12-01) Para leer la consola no hace falta copiarla: `Debug.Log` del Editor queda en `Logs/Editor.log` y se lee desde ahí.
