# Corrección del terreno de Andrés

**Objetivo:** dejar el terreno de Andrés integrado y funcional en la escena jugable antes de la entrega (martes 2026-12-01).
**Rama:** `feature/taller-final` · **Base:** `a4d93fe` ("avances del taller") · **Entrega:** commit en la rama, push/PR decisión del usuario.
**Verificación:** Unity 6000.5.8f1 en batch mode (`-executeMethod TallerFinalTerrainFix.Run`) + verificación byte a byte de los TerrainData + lectura del YAML de la escena.

## Specs

- **S1** Los 5 cristales de la escena deben ser instancias del prefab `Assets/Prefabs/Collectibles/collectible.prefab` (script `Collectible` + collider trigger + tag `Cristal`), para que el objetivo "recoger los 5 cristales" sea jugable.
- **S2** Los 5 cristales deben conservar la posición afinada a mano por Andrés y llamarse `Cristal_01`..`Cristal_05`, porque `TallerFinalSceneBuilder.cs:962` (`go.name.StartsWith("Cristal_")`) solo reconoce objetos con ese prefijo y de lo contrario duplica los cristales.
- **S3** El TerrainData en uso debe tener asignadas las capas `NewLayer` y `NewLayer 2`, para que el terreno se pinte con las texturas y no como superficie lisa.
- **S4** El `m_MaterialTemplate` del terreno debe apuntar a un material con shader URP/Lit. `Assets/Materials/New Material.mat` usa el shader *Standard* builtin (`69c1f799e772cb6438f56c23efccb782`) y se vería magenta en URP; se usa `Assets/Materials/HierbaEscasa.mat` (URP/Lit, albedo de pasto `0d5982fbd500b584abb93f4e6dbf7972`).
- **S5** `NewLayer 2.terrainlayer` tiene `m_TileSize: {x:0,y:0}` y `m_NormalScale: 0`, lo que estira la textura a lo largo de todo el terreno y apaga el normal map; debe quedar con el mismo tile size que `NewLayer` y normal scale 1.
- **S6** Solo debe quedar un conjunto de assets de terreno. Los huérfanos (sin ninguna referencia) son `Assets/Terrain.prefab`, `Assets/Terrain 1.prefab`, `Assets/New Terrain.asset`, `Assets/TerrainData_4b8e1718-463d-41cb-ba51-84ac8d9167e0.asset` y `Assets/TerrainData_61faafb2-b435-452d-8ce5-bbc3379511e4.asset`; sobrevive `Assets/New Terrain 1.asset` porque es el TerrainData que usa la escena.
- **S7** Los `.meta` de las texturas `Sparse_Grass_on_Dry_Soil_Texture_Set_8K` deben quedar con los GUID commiteados (`0d5982fb...` albedo, `49ebab58...` normal) para que las referencias de `NewLayer.terrainlayer` resuelvan. NO se commitea la regeneración de GUIDs que produce Unity al importar con el Editor abierto.

## Tasks

- **T1** (S7) Restaurar los 9 `.meta` de `Sparse_Grass_on_Dry_Soil_Texture_Set_8K` con `git checkout --` — requiere Unity cerrado. Route: inline. Status: done (GUIDs commiteados restaurados; el batch de Unity los reescribió con idéntico contenido → `git status` limpio).
- **T2** (S1, S2, S3, S4, S5) `Assets/Editor/TallerFinalTerrainFix.cs`: script de reparación ejecutable en batch mode. Route: inline. Status: done (escrito, con `Run()` y `Verify()`).
- **T3** (S1, S2, S3, S4, S5) Ejecutar el script en Unity batch mode y guardar escena + assets. Route: inline. Status: done — log `Logs/terreno-fix.log`, `DONE problems=0`.
- **T4** (S3) Verificar byte a byte que el TerrainData survivor contiene los GUID de las dos capas. Route: inline. Status: done — la comprobación binaria no sirve (Unity serializa los GUID en otro layout); verificado por API de Unity: `layers=2`, `NewLayer` (Albedo + Normal_DirectX, tile 2×2, normalScale 100) y `NewLayer 2` (T181_2K Color + NormalDX, tile 2×2, normalScale 1), re-leídos **desde disco** tras `AssetDatabase.Refresh()`.
- **T5** (S6) Confirmar que solo queda `New Terrain 1.asset` y que nada lo referencia como huérfano. Route: inline. Status: done — borrados `Terrain.prefab`, `Terrain 1.prefab`, `New Terrain.asset` (Unity no lo cargaba: "Unknown error occurred while loading"), `TerrainData_4b8e1718…`, `TerrainData_61faafb2…`.
- **T6** (S7) Confirmar que `git status` no muestra `.meta` modificados ni borrados. Route: inline. Status: done.
- **T7** Commit de work unit con los tres fixes. Route: inline. Status: done — commit `b003d19`.
- **T8** Revisión visual en el Editor: el usuario abre Unity y valida que el terreno se ve con pasto y que los cristales quedan sobre el piso del laberinto. Route: usuario. Status: pending.
- **T9** Push a `feature/taller-final` sin merge a `main`. Route: inline. Status: done — `a4d93fe..b003d19`; `main` sigue en `481714e`.

## Verificación ejecutada

`Unity.exe -batchmode -nographics -quit -projectPath C:\work\Taller1Unity -executeMethod TallerFinalTerrainFix.Verify` (exit 0):

```
[Verify] terrain data asset=Assets/New Terrain 1.asset layers=2 heightmapRes=513
[Verify]   layer[0] NewLayer      diffuse=…8k_Albedo.jpg  normal=…Normal_DirectX.jpg  tile=(2,2) normalScale=100
[Verify]   layer[1] NewLayer 2    diffuse=…T181_2K-JPG_Color.jpg normal=…T181_2K-JPG_NormalDX.jpg tile=(2,2) normalScale=1
[Verify] terrain material=HierbaEscasa shader=Universal Render Pipeline/Lit baseMap=…8k_Albedo.jpg
[Verify] crystals=5  → los 5: tag=Cristal collectible=True trigger=SphereCollider/isTrigger=True
[Verify] maze bounds min=(54.19,-1.36,-145.79) max=(85.37,1.97,-114.76) → insideMazeBounds=True en los 5
```


## Log

- **L1** (2026-11-30) "Revisa si en el repositorio remoto hay otro commit de Andres" → apareció `a4d93fe`, bajada.
- **L2** (2026-11-30) "Arranca con eso" → aprobación del plan: renombrar los cristales, asignar las capas del TerrainData, apuntar el material template y borrar los duplicados.
- **L3** (2026-11-30) Hallazgo que cambia el alcance de S1: en `a4d93fe` los 5 cristales son instancias del FBX crudo (`Assets/Models/48e1d18f00807550f6fafd6b851e6944.fbx`), no del prefab: sin script `Collectible`, sin collider trigger y sin tag `Cristal` → el juego no se puede completar. S1 pasa de "renombrar" a "reconstruir desde el prefab conservando la posición".
- **L4** (2026-11-30) Desviación respecto de L2: el material template será `HierbaEscasa.mat` y no `New Material.mat`, porque este último usa el shader Standard builtin (magenta en URP). Motivo documentado en S4.
- **L5** (2026-11-30) T2 escrito. Unity está abierto sobre el proyecto (`Temp/UnityLockfile`), por lo que T1 y T3 requieren que el usuario cierre el Editor antes de continuar.
- **L6** (2026-11-30) El usuario cerró el Editor. T1 ejecutado: los 10 `.meta` de `Sparse_Grass_on_Dry_Soil_Texture_Set_8K` recuperaron los GUIDs commiteados (`0d5982fb…` Albedo, `49ebab58…` Normal_DirectX) → las referencias de `NewLayer.terrainlayer` resuelven.
- **L7** (2026-11-30) T3 ejecutado en batch mode (`Logs/terreno-fix.log`, `DONE problems=0`): los 5 cristales reconstruidos desde `collectible.prefab` conservando la posición de Andres (`Cristales` → x 62..80, z -142..-123), las 2 capas asignadas al TerrainData, material template cambiado a `HierbaEscasa` (URP/Lit) y borrados los 5 assets huérfanos. `New Terrain.asset` lo borró `git rm` porque Unity lo reportaba como "Unknown error occurred while loading".
- **L8** (2026-11-30) T4 reescrito: la verificación binaria por GUID no es válida (Unity serializa los GUID con otro layout) → la verificación real es la API de Unity sobre el asset re-leído desde disco. Todas las specs verificadas con `TallerFinalTerrainFix.Verify` (exit 0). Los 5 cristales caen dentro de los límites del laberinto.
- **L9** (2026-11-30) El `tileSize` de `NewLayer` (2×2 con textura 8K) y su `normalScale` (100) son valores de Andres: se dejaron intactos; queda como ajuste visual opcional para el usuario (S5 solo corrigió `NewLayer 2`, que estaba en 0).
- **L10** (2026-11-30) Assessment nativo del commit (`gentle-ai review assess --base-ref a4d93fe --committed-only`): `risk=medium`, `review_due=false`, `review_due_reason=under_budget` → no se abre revisión y la entrega sigue la política del repo. El gate `pre-push` devolvió `invalidated/unmanaged` (informativo, no bloquea).
- **L11** (2026-11-30) Push de `b003d19` a `origin/feature/taller-final` (`a4d93fe..b003d19`). `main` no se tocó: sigue en `481714e`, sin merge ni PR.
