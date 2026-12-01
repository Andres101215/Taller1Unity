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
- **T10** (S1..S7) Revisión visual en el Editor: recolectar un cristal, correr, saltar, ver el suelo y el encuadre. Route: usuario. Status: pending.
- **T11** Commit de work unit y push a `feature/taller-final`. Route: inline. Status: done — `486007b` (fixes de código y assets) y `72f3b11` (clips humanoides), subidos a `origin/feature/taller-final`. `main` sigue en `481714e`.

## Log

- **L1** (2026-11-30) El usuario reporta 4 síntomas en Play: personaje cortado, suelo borroso, sin animaciones y cristales que no se recolectan.
- **L2** (2026-11-30) Diagnóstico: los cristales son instancias del FBX crudo (arreglado en el commit anterior); los triggers miden 50 m porque el contenedor "Cristales" escala 165,17 y la raíz del laberinto 0,3027; `Walk`/`Run`/`Jump` son clips genéricos sobre avatar humanoide; `Idle` y `Jump` no tienen motion en el controller; el suelo usa tileSize 2 sobre textura 8K.
- **L3** (2026-11-30) T1-T7 aplicados como ediciones de texto (no requieren Unity): el Editor abierto los recompila y reimporta solo.
- **L4** (2026-11-30) T8 requiere el Editor cerrado porque el reimport de los FBX con un avatar propio solo lo hace Unity, y el batch mode no puede abrir un proyecto bloqueado por el Editor.
- **L5** (2026-11-30) T8 ejecutado con cuatro intentos. Errores de API: `ModelImporterClipAnimation` no tiene constructor de copia, ni de 2 argumentos, ni `internalID`; `AnimatorController.LoadAssetAtPath` no existe (es `AssetDatabase.LoadAssetAtPath`); `machine.states` devuelve `ChildAnimatorState[]`. Errores de lógica: el FBX de la carrera es `Untitled@Fast Run.fbx`; y los FBX no importan ningún clip mientras el avatar sea "Copy From Other" sin avatar, asi que hace falta una primera pasada que solo asigna el avatar y una segunda que nombra y loopea el clip.
- **L6** (2026-11-30) Estado final: `Walk`/`Run`/`Jump` con `isHumanMotion=True`; los tres FBX con `avatarSetup: 1` y `humanDescription` generado (889 lineas, igual que `Idle.fbx`); el controller con motion en `Idle` y `Jump` y el blend tree solo con clips humanoides. `Walk.anim.meta` estaba roto (`mainObjectFileID: 0`) y Unity lo regenero.
- **L7** (2026-11-30) Assessment nativo del rango `486007b..72f3b11`: `risk=medium`, `review_due=false` (`under_budget`) → sin revisión. Push a `origin/feature/taller-final` (`db184c3..72f3b11`); `main` sin tocar.
- **L8** (2026-11-30) Pendiente del usuario (T10): abrir Unity y confirmar en Play que el personaje se ve completo, que camine animado, que el cristal se recolecte y que el suelo se lea. Es lo único que no se puede verificar sin renderizar.
