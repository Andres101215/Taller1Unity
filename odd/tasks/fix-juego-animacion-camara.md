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
- **T8** (S3, S4) Ejecutar `TallerFinalAnimationFix.Run` en batch mode. Route: inline. Status: pending — requiere el Editor de Unity cerrado.
- **T9** (S1..S7) Verificar: log del batch con `isHumanMotion=true` en cada clip y cada motion del controller. Route: inline. Status: pending.
- **T10** (S1..S7) Revisión visual en el Editor: recolectar un cristal, correr, saltar, ver el suelo y el encuadre. Route: usuario. Status: pending.
- **T11** Commit de work unit y push a `feature/taller-final`. Route: inline. Status: pending.

## Log

- **L1** (2026-11-30) El usuario reporta 4 síntomas en Play: personaje cortado, suelo borroso, sin animaciones y cristales que no se recolectan.
- **L2** (2026-11-30) Diagnóstico: los cristales son instancias del FBX crudo (arreglado en el commit anterior); los triggers miden 50 m porque el contenedor "Cristales" escala 165,17 y la raíz del laberinto 0,3027; `Walk`/`Run`/`Jump` son clips genéricos sobre avatar humanoide; `Idle` y `Jump` no tienen motion en el controller; el suelo usa tileSize 2 sobre textura 8K.
- **L3** (2026-11-30) T1-T7 aplicados como ediciones de texto (no requieren Unity): el Editor abierto los recompila y reimporta solo.
- **L4** (2026-11-30) T8 requiere el Editor cerrado porque el reimport de los FBX con un avatar propio solo lo hace Unity, y el batch mode no puede abrir un proyecto bloqueado por el Editor.
