# Plan de trabajo — Taller Final (Laberinto 3D)

**Proyecto:** `Taller1Unity` · **Entregable:** `Taller_Final.md` · **Base:** avance 1 (commit `481714e`)

---

## 0. Cómo leer este documento

1. La **sección 1** es el diagnóstico: qué del avance 1 ya sirve y qué falta.
2. La **sección 2** son las **tres decisiones bloqueantes**. Hay que cerrarlas JUNTOS antes de escribir código. Son de 30 minutos y evitan semanas de retrabajo.
3. La **sección 3** es el **contrato de equipo**: los nombres, rutas y APIs que cada uno asume del otro. Sin esto, cada script se inventa sus propias referencias.
4. Las **secciones 4 y 5** son el plan de trabajo de cada uno, tarea por tarea, con el paso a paso.
5. La **sección 6** es la **secuencia**: qué bloquea a qué.
6. La **sección 7** es el checklist de integración y pruebas.
7. La **sección 8** es el checklist de entrega.

> **Convención de idioma (decidida):** código, nombres de clase/método/campo, nombres de prefab, parámetros de Animator y nombres de GameObjects nuevos → **inglés**. La documentación y los comentarios → **español**. **No renombrar los GameObjects existentes** (`Piedras`, `Laberinto`, `Piso`, `Contornos`, `Gargolas`): son referencias de escena y renombrarlos rompe la jerarquía sin ganar nada.

---

## 1. Diagnóstico: cobertura del avance 1

### 1.1 Matriz por sección del taller

| § | Requisito | Estado | Evidencia en el repo |
|---|---|---|---|
| **1** | Escenario construido | 🟢 | `MainScene.unity`: 105 GameObjects, 73 MeshRenderers, 26 MeshColliders, 23 instancias de prefab de modelo |
| 1 | **Terrain configurado y modificado** | 🔴 | 0 objetos Terrain. Todo el suelo es geometría importada plana |
| 1 | **Cambios de altura / relieve** | 🔴 | Escena 100 % plana, sin elevación |
| 1 | Materiales/texturas aplicados | 🔴 | Hay 7 materiales buenos (`t140`, `t181`, `t183`, `t184`, `ConcretePavers`, `MetalCorroded`, `skybox4`) pero **no hay terreno al que aplicarlos** |
| 1 | Objetos 3D distribuidos | 🟢 | 23 prefabs: arco romano, fuente rústica, rocas (Poliigon), gárgolas, musgo |
| 1 | Intención artística reconocible | 🟢 | Gárgola + arco romano + musgo + cielo propio → tema "ruinas incursadas" coherente |
| 1 | **Skybox no predeterminado** | 🟢 | `skybox4.mat` asignado en `RenderSettings`, cubemap de 6 caras (`Assets/Textures/skybox3/`) |
| 1 | Iluminación coherente | 🟡 | 1 Directional Light cálido (intensidad 1). Ambiente desde skybox (`m_AmbientMode: 0`). Sin luces de acento ni sombras urbanas |
| 1 | **Fog / niebla configurada** | 🔴 | `m_Fog: 0` → **apagada**. El modo y el color ya están seteados (mode 3, Exponential Squared): hay que encenderla y ajustar |
| **2** | **Personaje humanoide** | 🔴 | Es una **esfera**. Hay que conseguir/crear el modelo |
| 2 | Desplazarse | 🟢 | `AddForce` en `PlayerController.cs` |
| 2 | Responder a entradas | 🟢 | WASD + flechas vía `Keyboard.current` |
| 2 | Contacto con el terreno | 🟡 | Gravedad + Rigidbody, sin control explícito de suelo |
| 2 | Interactuar con colisiones | 🟢 | `OnCollisionEnter` con tag `Muro` |
| 2 | **Varias animaciones (Idle→Walk→Run→Jump)** | 🔴 | 0 AnimationClip, 0 Animator |
| **3** | **Diagrama de estados == Animator** | 🔴 | No existe ninguno de los dos |
| **4** | Adelante / atrás | 🟢 | `W/S` + flechas |
| 4 | Lateral (desplazamiento o rotación) | 🟢 | `A/D` |
| 4 | **Rotación de cámara/personaje** | 🔴 | La cámara *persigue* la posición del jugador; **no hay mouse look** |
| 4 | **Acción adicional** (saltar / correr / interactuar) | 🔴 | Ninguna |
| 4 | **El movimiento se detiene al soltar** | 🟡 | `m_LinearDamping: 0` + `AddForce` sin tope → la esfera no frena |
| **5** | Collider | 🟢 | 69 BoxCollider + 26 MeshCollider, ajustados a la geometría |
| 5 | Trigger | 🟡 | 4 triggers de meta correctamente configurados, **pero el tag `Meta` no existe** (bug heredado) |
| 5 | Rigidbody o Character Controller | 🟢 | Rigidbody en el Player |
| 5 | **Detección de suelo** | 🔴 | No hay raycast ni check de suelo. Sin salto no se puede hacer |
| **6** | Objetivo identificable y verificable | 🟡 | "Llegar a la meta" existe pero **no se ejecuta** (tag roto) |
| 6 | **"No debe limitarse a caminar libremente"** | 🟡 | Recorrido libre hasta un destino → **justo en el borde** del criterio |
| 6 | Condición de finalización | 🟡 | En código (`isKinematic = true` + log), sin ejecutar |
| **7** | **Indicador de progreso permanente** | 🔴 | No hay HUD. Solo `Debug.Log` con "Puntaje: 1000" hardcodeado |
| **7** | El puntaje refleja la lógica | 🟡 | El contador de impactos sí es real, pero no se muestra |
| **8** | **Pantalla inicial** (nombre, objetivo, controles) | 🔴 | 0 Canvas, 0 RectTransform, 0 TextMeshPro en todo el proyecto |
| 8 | HUD de progreso durante la ejecución | 🔴 | — |
| 8 | **Pantalla final** + bloquear puntuación posterior | 🔴 | — |
| **9** | **Sonido ambiental o música** | 🔴 | 0 AudioSource en la escena |
| 9 | **Dos sonidos de evento** | 🔴 | — |
| 9 | Volumen sin saturación | 🔴 | — |
| **Rúbrica** | Organización y calidad | 🟡 | Carpetas planas (`Assets/Scripts/` sin subcarpetas), `Taller_Final.md` y `Documento_Entrega.pdf` sin trackear, `CameraFollow.cs` contiene una clase llamada `ThirdPersonFollow`, 0 tests |

### 1.2 Puntaje estimado actual: **~40 / 100**

| Criterio | Peso | Est. actual | Est. con el plan |
|---|---|---|---|
| Escenario, Terrain, ambientación | 10 % | 5 % | 9 % |
| Estilo artístico y composición | 10 % | 6 % | 9 % |
| Modelos 3D y construcción | 10 % | 7 % | 9 % |
| Humanoide y animaciones | 10 % | **0 %** | 9 % |
| Diagrama y Animator Controller | 10 % | **0 %** | 9 % |
| Movimiento y entradas | 10 % | 5 % | 9 % |
| Colliders, triggers y física | 10 % | 7 % | 9 % |
| Objetivo, lógica y funcionalidad | 10 % | 3 % | 9 % |
| UI, puntaje e información | 8 % | **0 %** | 7 % |
| Sonido | 5 % | **0 %** | 4 % |
| Organización y calidad | 7 % | 4 % | 6 % |
| **Total** | **100 %** | **~37 %** | **~89 %** |

> Estimación propia, leída contra la rúbrica, no una nota del profesor. Sirve para priorizar, no como promesa.

### 1.3 Hallazgo transversal: la arquitectura de control hay que cambiarla

El avance 1 usa **Rigidbody + `AddForce` sobre una esfera**. Un humanoide con animaciones no funciona con eso: la animación sería cosmética sobre un cuerpo que resbala, y la rúbrica pide *"mantener contacto adecuado con el terreno"* y *"detección de suelo"*.

**Recomendación: migrar a `CharacterController`.** Es el estándar de Unity para third-person, la rúbrica lo admite explícitamente (*"Rigidbody o Character Controller"*), y habilita de una sola vez: salto con ground-check, frenado correcto, cámara orbital y Animator con parámetros limpios.

> ✅ **Decisión tomada (D3, 2026-11-24): la esfera se descarta y se reemplaza por el humanoide de Mixamo.** El `Player.prefab` se reconstruye con esta jerarquía:
>
> ```
> Player            [tag: Jugador]   ← CharacterController + PlayerController
>  │                                  + GroundChecker + PlayerAnimationDriver
>  └── Model        [tag: Untagged]  ← malla del humanoide + Animator
> ```
>
> El `Animator` va en el **hijo** `Model` (es lo que se anima); el `CharacterController` va en la **raíz** (es lo que mueve). Si se pone el Animator en la raíz, el humanoid se anima pero el controlador lo teletransporta; si se pone el CharacterController en el hijo, el personaje atraviesa el suelo.
>
> **El Rigidbody se elimina del jugador.** Poner un Rigidbody y un CharacterController en el mismo GameObject es el clásico conflicto: los dos se pelean por la posición y el personaje vibra o atraviesa los muros. Los Rigidbody quedan solo donde hagan falta (props con física, si los hay).
>
> **La detección de impactos con muros hay que migrarla.** El avance 1 usa `OnCollisionEnter`, que es un callback de Rigidbody. `CharacterController` **no** dispara `OnCollisionEnter`: dispara `OnControllerColliderHit` (*"called when the controller hits a collider while performing a Move"*). Sin este cambio, el contador de impactos y el `SFX_Impacto` dejan de funcionar en silencio.
>
> Los **triggers no se ven afectados**: `OnTriggerEnter` requiere que ambos objetos tengan collider y que al menos uno sea trigger y al menos uno sea *physics body collider* — el `CharacterController` cumple ese rol, así que los triggers de cristal y de portal siguen disparando normalmente.

---

## 2. Decisiones bloqueantes (cerrar JUNTOS, 30 min)

> Estas tres decisiones cambian qué código se escribe y qué assets se download. **No arrancar tareas hasta cerrarlas.**
>
> ✅ **Cerradas el 2026-11-24** (D1 → A, D2 → A, D3 → A + reemplazo de la esfera). Ver "Resultado de las decisiones" más abajo. Quedan abiertas D5, D6, D7 y D9.

### D1 — Mecánica de objetivo: ¿qué se recoge?

| Opción | Descripción | Valoración |
|---|---|---|
| **A. Cristales + portal** ⭐ | 5 cristales dispersos por el laberinto + llegar al portal de salida con los 5 | **Es el ejemplo textual del enunciado** ("Encuentra los cinco cristales ocultos y llega al portal de salida", "Cristales encontrados: 5 / 5"). Resuelve §6, §7 y §8 de un solo golpe con el mismo dato. |
| B. Solo llegar al portal | Mantener el avance 1 | El rubric penaliza *"limitarse a caminar libremente"*. Riesgo alto en §6. |
| C. Activar puntos de interés | N puntos que se encienden al acercarse | Más trabajo de escena y menos claro que A. |

**→ Recomendación: A.** Modo de juego final: *"es Exploración del Laberinto: reuní los 5 cristales ocultos y llegá al portal"*.

### D2 — ¿Terrain de Unity o terreno de geometría?

| Opción | Descripción | Valoración |
|---|---|---|
| **A. Unity Terrain** ⭐ | Un Terrain real, esculpido con hills/valleys, con material "Suelo Rocoso" (`t140`) | Cumple literal *"un terreno configurado y modificado"* + *"cambios de altura perceptibles"*. Además, Unity lo exige para el criterio 1. |
| B. Geometría de modelos + escalonado de pisos | Reinterpretar la rúbrica como "combinación justificada de terreno y geometría" | Se puede argumentar, pero "cambios de altura perceptibles" queda flojo y el profesor lo evalúa mal. |

**→ Recomendación: A**, y **conservar el laberinto de cubos encima** (ese laberinto es el activo más valioso que tienen). El Terrain es el suelo y el relieve; el laberinto queda como geometría construida sobre él.

### D3 — ¿De dónde sale el humanoide y sus animaciones?

| Opción | Descripción | Valoración |
|---|---|---|
| **A. Mixamo** ⭐ | Descargar de mixamo.com (Adobe, cuenta gratis): modelo + Idle/Walk/Run/Jump | Legal, gratis, calidad y variedad de clips estandarizados. Es el atajo real. |
| B. Mixamo + rig propio | Personaje propio, rig y clips a mano | Se va de las horas; sólo si el curso ya pasa por rigs |
| C. humanoid genérico (Unity Starter Assets / mannequin) | Ya viene con rig y animaciones de ejemplo | Rápido, pero se ve "Unity demo". Riesgo en *"estilo artístico y composición"* (10 %) |

**→ Recomendación: A** (Mixamo). **Andres** lo descarga y lo deja importado con las opciones correctas (ver T-A3).

> ✅ **Decisión tomada (2026-11-24): opción A — Mixamo.** Modelo + clips `Idle`, `Walk`, `Run`, `Jump`.
> **Además: la esfera actual se reemplaza por el humanoide** (ver §1.3). El `Player.prefab` se reconstruye; la esfera no se conserva en el juego.

### Resultado de las decisiones

| Decisión | Elegido | Fecha | Consecuencia principal |
|---|---|---|---|
| **D1** Mecánica de objetivo | **A — 5 cristales + portal** | 2026-11-24 | El objetivo obliga a explorar (§6). Un solo contador alimenta el objetivo, el HUD y el puntaje (§7, §8). T-A5 y T-S6 |
| **D2** Terreno | **A — Unity Terrain** | 2026-11-24 | Cumple "terreno modificado" + "relieve perceptible". **Implica reescalar el laberinto** (T-A2) antes del tuning de movimiento (T-S3 Fase 2) |
| **D3** Origen del humanoide | **A — Mixamo**, y la esfera se reemplaza | 2026-11-24 | El `Player.prefab` se reconstruye con `CharacterController` + hijo `Model` con `Animator`. El `Rigidbody` del jugador desaparece (§1.3) |
| **D4** ¿Se conserva el laberinto de cubos? | **Sí** (implícito en D2-A) | 2026-11-24 | Se conserva como geometría construida sobre el Terrain. Es el activo más valioso del avance 1 |
| **D8** ¿Se usa la esfera en algún momento? | **No** (implícito en D3) | 2026-11-24 | La esfera se elimina del proyecto. `Player.prefab` viejo queda como referencia hasta que T-S3 lo reemplace |
| **D5** Regla de puntaje | **A — `+100`/cristal, `+1`/seg, `−10`/impacto, clamp a 0** | 2026-11-24 | La colisión (§5) queda visible en el puntaje (§7). Bloquea el HUD y el `GameManager` |
| **D6** ¿Enemigo o hazard? | **No — ninguno** | 2026-11-24 | Evita +1 IA, +1 animación y una condición de derrota ambigua. Los muros del laberinto ya cubren "superar obstáculos" |
| **D7** Nombre de la experiencia | **"El Laberinto de la Gárgola"** | 2026-11-24 | Ata al asset más distintivo de la escena → juega a favor del 10 % de coherencia artística |
| **D1b** ¿El portal exige los 5 cristales? | **A — bloqueado hasta juntarlos** | 2026-11-24 | El portal se enciende al recoger el último → señal visible desde lejos. **Andres debe modelar dos estados visuales** (T-A5) |

### Decisiones que siguen abiertas

**Ninguna.** Las 10 están cerradas (D1–D9 + D1b).

| # | Decisión | Elegido | Fecha |
|---|---|---|---|
| **D9** | Fecha de entrega | **martes 1 de diciembre de 2026** | 2026-11-24 |

> Con D9 cerrada, el plan tiene su cronograma con gates y orden de recorte (§6). **5 días naturales, 3 hábiles.** Es ajustadísimo: por eso T-A2 (escala) se resuelve en el Día 4 y no más tarde (§11).

---

## 3. Contrato de equipo

> La mitad de los conflictos de un trabajo en dos surge de que cada uno **[asumió]** una referencia que el otro no creó. Esta sección es la lista explícita de esas suposiciones.

### 3.1 Quién toca qué (superficies de edición)

| Zona | Sebastian (código) | Andres (modelos / ambientación) |
|---|---|---|
| `Assets/Scripts/**` | ✅ exclusivo | ❌ |
| `Assets/Scenes/**` — scripts, UI, Animator, prefabs de gameplay | ✅ exclusivo | ❌ |
| `Assets/Animations/**` | solo el `.controller` | ✅ clips + modelo |
| `Assets/Models/**`, `Assets/Materials/**`, `Assets/Textures/**` | ❌ | ✅ exclusivo |
| `Assets/Terrain/**` | ❌ | ✅ exclusivo |
| `Assets/Audio/**` | ✅ *scripting* de reproducción | ✅ *clips* |
| `Assets/Prefabs/Player/**`, `Assets/Prefabs/UI/**` | ✅ | ❌ |
| `Assets/Prefabs/Collectibles/**`, `Assets/Prefabs/Environment/**` | ❌ | ✅ |

**Regla dura:** si un cambio del otro te rompe, no lo parchees en tu zona. Avisá.

### 3.2 Estructura de carpetas objetivo

```
Assets/
├── Scenes/
│   ├── MainScene.unity
│   └── MainScene_UI.unity          (opcional: UI en escena aparte)
├── Scripts/
│   ├── Player/      PlayerController.cs, PlayerAnimationDriver.cs, GroundChecker.cs
│   ├── Camera/      CameraOrbit.cs
│   ├── Game/        GameManager.cs, Collectible.cs, GoalZone.cs
│   ├── UI/          StartScreen.cs, HUDController.cs, EndScreen.cs
│   └── Audio/       AudioDirector.cs
├── Prefabs/
│   ├── Player/      Player.prefab
│   ├── Collectibles/Collectible.prefab
│   ├── Environment/Portal.prefab
│   └── UI/           GameHUD.prefab
├── Models/          (ya existe)
├── Materials/       (ya existe)
├── Textures/        (ya existe)
├── Terrain/         ← NUEVO
├── Animations/      ← NUEVO  (clips)
└── Audio/           ← NUEVO
    ├── Music/
    └── SFX/
```

### 3.3 Contrato de nomenclatura y referencias

**Tags requeridos** (en `ProjectSettings/TagManager.asset`):

| Tag | Quién lo crea | Para qué |
|---|---|---|
| `Jugador` | Sebastian | identificar al humanoide |
| `Cristal` | Sebastian | coleccionables |
| `Meta` | Sebastian | portal de salida — **además de arreglar el bug heredado** (ver T-S10) |
| `Muro` | ya existe | no tocar |

**Layers requeridos:**

| Layer | Quién | Para qué |
|---|---|---|
| `Jugador` | Sebastian | que el raycast de suelo no se golpee a sí mismo |
| `Suelo` | Sebastian | ground-check: sólo `Suelo` y `Default` cuentan como piso |
| `Muro` | Sebastian | distinguir paredes (opcional, para sonido de impacto) |
| `Entorno` | Sebastian | props decorativos |

**Nombres de GameObjects que el código de Sebastian va a buscar** — si Andres no los respeta, el código no los encuentra:

| GameObject | Quién lo crea | Requisito |
|---|---|---|
| `Player` (raíz del humanoide) | Sebastian (prefab) / Andres (modelo) | Tag `Jugador`. Lleva `CharacterController` + `PlayerController` + `GroundChecker` + `PlayerAnimationDriver` |
| `Model` (hijo de `Player`) | Sebastian (prefab) / Andres (modelo) | Malla del humanoide + `Animator`. Es lo que se anima; la raíz es lo que se mueve |
| `Camara` | Sebastian | La cámara principal, con el script de órbita |
| `Cristal_01` … `Cristal_05` | Andres | Tag `Cristal`, collider tipo **Trigger** |
| `Portal` | Andres | Tag `Meta`, collider tipo **Trigger**, con los **dos materiales** (`Portal_Sellado` / `Portal_Activo`) y una luz child apagada por defecto |
| `PuntoInicio` | Sebastian | Empty con posición de spawn del jugador |
| `Terrain` | Andres | Nombre exacto (Unity lo exige) |

> **Ojo:** el objeto `Meta` que ya existe en la escena es un **padre vacío** que agrupa los 4 triggers del avance 1. Con la mecánica D1-A ese grupo se reemplaza por el `Portal` único. Decidir quién lo borra (recomendación: Sebastian, cuando integre el portal).

**Contrato de Animator** (lo implementa Sebastian, los clips los entrega Andres):

| Parámetro | Tipo | Uso |
|---|---|---|
| `Speed` | float | 0 = idle, > 0.1 = walk, > 3.5 = run (blend tree) |
| `Grounded` | bool | Airborne ↔ Grounded |
| `Jump` | trigger | dispara la transición a Jump |
| `Interact` | trigger | transición a la animación de interacción |

**Contrato de clips (nombres que Sebastian espera en el Animator):**

| Clip | Estado | Origen |
|---|---|---|
| `Idle` | estado Idle | Mixamo |
| `Walk` | sub-state de Locomotion | Mixamo |
| `Run` | sub-state de Locomotion | Mixamo |
| `Jump` | estado Jump (Airborne) | Mixamo |
| `Interact` *(opcional)* | estado Interact | Mixamo |

> **Andres entrega los clips con esos nombres exactos** (o avisa la diferencia y Sebastian ajusta el Animator). Con `Import Settings → Loop Time` activo sólo en `Idle` / `Walk` / `Run`.

**Contrato de sonido (contrapartida de los 2 eventos del rubric):**

| Clip | Evento | Quién lo dispara |
|---|---|---|
| `Ambient_Bosque` / `Ambient_Ruinas` | loop de fondo | Sebastian (`AudioDirector`) |
| `SFX_Recoger` | al recoger un cristal | Sebastian |
| `SFX_LlegarMeta` | al completar | Sebastian |
| `SFX_Salto` *(opcional)* | al saltar | Sebastian |
| `SFX_Impacto` *(opcional)* | choque con muro | Sebastian |

**Contrato de UI (textos que Sebastian renderiza, arte que aporta Andres):**

- Sebastian define: `StartScreen` (título, objetivo, controles, "Presione una tecla"), `HUD` (puntaje, `Cristales: X / 5`, tiempo), `EndScreen` (completado, puntaje final, tiempo).
- Andres aporta: **paleta de color y tipografía** de la escena, para que la UI no desentone (criterio "estilo artístico" incluye la interfaz, 10 %).

### 3.4 Restricción del proyecto que hay que respetar

`ProjectSettings/ProjectSettings.asset` → `activeInputHandler: 1` = **solo Input System Package (New)**.

> ⛔ `Input.GetAxis`, `Input.GetKey` y `Input.mousePosition` **no funcionan** en este proyecto. Todo tiene que ir por `Keyboard.current`, `Mouse.current` o un `InputAction`. Si alguien escribe código con la API vieja, no compila el input (falla en runtime, no en el editor) y se pierde tiempo depurando.

---

## 4. Plan de trabajo — Sebastian (código)

> Orden interno sugerido: **T-S1 → T-S2 → T-S3 → T-S4 → T-S5 → T-S6 → T-S7 → T-S8 → T-S9 → T-S10**.
> T-S3, T-S4 y T-S7 **no se pueden terminar** hasta que Andes entregue terreno (T-A1/T-A2) y modelo (T-A3). Para no bloquearse, esas tareas tienen una **Fase 1 con assets provisorios**.

### T-S1 — Cerrar decisiones y fijar el contrato de la API 🟢 Bloqueante

**Objetivo:** que ninguna tarea posterior dependa de una suposición.

1. Reunirse 30 min con Andres y cerrar D1, D2, D3 (§2).
2. Completar la tabla "Resultado de las decisiones".
3. Escribir en este documento (sección 3.3) los valores finales: cantidad de cristales, tags, layers, nombres.
4. Crear la rama de trabajo: `git switch -c feature/taller-final` (no trabajar sobre `main`).
5. Commitear el material que hoy está suelto:
   - `git add Taller_Final.md Documento_Entrega.pdf`
   - `git commit -m "docs: add final workshop brief and delivery document"`

**Entregable:** este documento con D1/D2/D3 resueltas y la rama creada.

---

### T-S2 — Saneamiento del proyecto 🟢 Desbloquea a ambos

**Objetivo:** que el proyecto esté ordenado antes de que empiece a crecer.

1. Crear la estructura de carpetas de §3.2 (vacías con `.meta`generated por Unity).
2. Mover `Assets/Scripts/PlayerController.cs` → `Assets/Scripts/Player/PlayerController.cs`.
3. Mover `Assets/Scripts/CameraFollow.cs` → `Assets/Scripts/Camera/CameraOrbit.cs`, **renombrando la clase `ThirdPersonFollow` → `CameraOrbit`** (unificar nombre de archivo y de clase; hoy no coinciden).
4. Crear en `ProjectSettings/TagManager.asset` los tags `Jugador`, `Cristal`, `Meta` y las layers `Jugador`, `Suelo`, `Muro`, `Entorno`.
5. Instalar el paquete de **TextMeshPro** si no está: `Window → Package Manager → Unity Registry → "TextMeshPro" → Install`. (En Unity 6 suele venir incluido en `com.unity.ugui`; verificar que `TMP Essential Resources` esté importado: `Window → TextMeshPro → Import TMP Essential Resources`).
6. Verificar que `Assets/TutorialInfo/` (restos del template URP: `Readme.cs`, `URP.png`, `Layout.wlt`) no estorbe → se puede borrar, pero **solo con el visto bueno de Andres**, porque es el andamiaje de la presentación de Unity.

**Entregable:** proyecto con carpetas ordenadas, tags/layers declarados y TMP operativo.

---

### T-S3 — `PlayerController` v2: humanoide con `CharacterController` 🔴 Alto

**Objetivo:** reemplazar la esfera por el control de un humanoide con salto, carrera y frenado correctos.

**Fase 0 — reconstruir el prefab (antes de todo lo demás):**
1. Crear el prefab `Assets/Prefabs/Player/Player.prefab` con esta jerarquía exacta (§1.3):
   ```
   Player   [tag: Jugador]
    │        CharacterController (height 1.8, radius 0.35, center y 0.9, slopeLimit 50, stepOffset 0.3)
    │        PlayerController
    │        GroundChecker
    │        PlayerAnimationDriver
    └── Model
             malla del humanoide (hijo de Andres)
             Animator  ← va AQUÍ, no en la raíz
   ```
2. **Quitar el `Rigidbody` y el `SphereCollider` de la esfera.** No se arrastran: Rigidbody + CharacterController en el mismo objeto se pelean.
3. Verificar que el `Model` es hijo de la raíz y que su pivote está **en los pies** (si Mixamo lo deja en el centro, corregirlo en el prefab con un offset, no en el `.fbx`).

**Fase 1 — con assets provisorios** (para no esperar a Andres):
4. Implementar el movimiento con **velocity** en vez de `AddForce`:
   ```csharp
   void Update() {
       Vector3 dir = DireccionEntrada();                 // relativo a cámara
       Vector3 vel = characterController.velocity;
       vel.x = dir.x * velocidadActual;
       vel.z = dir.z * velocidadActual;
       vel.y = vel.y;                                     // conservar gravedad
       characterController.Move(vel * Time.deltaTime);
   }
   ```
   > Con `CharacterController` no se aplica `AddForce`: se asigna `velocity` y se llama `Move()`. Es la diferencia clave respecto al avance 1.
5. Implementar **correr**: `Shift` held → `velocidadActual = velocidadRun` (6–7 m/s) en vez de `velocidadWalk` (2.5–3 m/s).
6. Implementar **saltar**: `Espacio` → si `GroundChecker.EstaEnSuelo()` → `velocidad.y = velocidadSalto` (5 m/s) y disparar `Jump` al Animator.
7. Implementar **frenado**: al soltar las teclas, `velocity` en X/Z → 0 directo. **Nunca** con `linearDamping` (el avance 1 usa Rigidbody; este controlador no usa Rigidbody).
8. Dejar el input en el **Input System**: `Keyboard.current.wKey.isPressed`, etc. — **nada de `Input.GetKey`**.

**Migración obligatoria — la detección de impactos:**
9. El avance 1 cuenta impactos con `OnCollisionEnter`, que es un callback de **Rigidbody**. `CharacterController` **no** lo dispara. Reescribirlo como:
   ```csharp
   void OnControllerColliderHit(ControllerColliderHit hit) {
       if (hit.collider.CompareTag("Muro")) {
           cantidadImpactos++;
           Debug.Log("Impacto registrado. Total: " + cantidadImpactos);
       }
   }
   ```
   > Sin este paso el contador de impactos y el `SFX_Impacto` quedan **mudos**: no tiran error, simplemente nunca se disparan.
10. Borrar del script viejo el `OnCollisionEnter`, el `OnTriggerEnter` de meta y el `rb.isKinematic = true` (esa lógica pasa al `GameManager` + `GoalZone`, ver T-S6).

**Fase 2 — con el modelo real de Andres:**
11. Meter el humanoide de Andres como hijo `Model` del prefab.
12. Ajustar `altura`/`radio` del `CharacterController` a la escala real del modelo (si Mixamo mide 1.8 m de alto y viene en escala 1.0, esos valores funcionan directo).
13. Si el `Model` quedó más chico o más grande que 1.8 m, ajustar **el CharacterController, no la escala del modelo** — deformar el rig rompe la animación.

**Entregable:** `Player.prefab` con humanoide, `CharacterController`, salto, carrera, frenado e impactos migrados a `OnControllerColliderHit`.

---

### T-S4 — `GroundChecker` y `CameraOrbit` con mouse look 🔴 Alto

**Objetivo:** detección de suelo fiable + cámara orbital con mouse.

1. Crear `Assets/Scripts/Player/GroundChecker.cs`:
   - `Raycast` hacia abajo desde el centro del `CharacterController`, longitud = `groundCheckDistance` (0.6) + radio.
   - Filtrar por layer `Suelo`/`Default` usando `~LayerMask` (excluir la layer `Jugador`).
   - Exponer `public bool EstaEnSuelo { get; private set; }` y `public Vector3 NormalSuelo`.
   - Usar `SphereCast` en vez de `Raycast` para no perder el contacto en escalones.
2. Crear `Assets/Scripts/Camera/CameraOrbit.cs`:
   - `Mouse.current` → deltas X/Y (usar `Mouse.current.delta.ReadValue()`).
   - `yaw` y `pitch` acumulados, con `pitch` clampeado a [-60°, +25°].
   - Rotar el **holder** de la cámara en Y y la cámara en X (o usar `transform.Rotate`).
   - **Cursor lock**: `Cursor.lockState = CursorLockMode.Locked` + `Cursor.visible = false` al iniciar el juego; liberar con `Esc` (en Unity 6, `Input System → UI Input Module` no lo fuerza; se setea a mano).
   - Mantener el **offset** (altura/distancia) y el suavizado, pero cambiar el Lerp a **decaimiento exponencial**:
     ```csharp
     float t = 1f - Mathf.Exp(-suavizado * Time.deltaTime);
     transform.position = Vector3.Lerp(transform.position, posicionDeseada, t);
     ```
     El Lerp con `suavizado * deltaTime` del avance 1 es dependiente del framerate.
3. **Reconciliar con el movimiento relativo a cámara:** como ahora la cámara rota con el mouse, `PlayerController` sigue tomando `Camera.main.transform.forward/right` aplanados. Verificar que `up` no contamine (el avance 1 ya lo aplana: `camForward.y = 0` → mantenerlo).
4. **Eliminar el feedback loop** del avance 1 (la cámara seguía la *dirección de la velocidad* y eso rotaba la cámara al stafejar). Con cámara orbital por mouse, la cámara ya no depende de la velocidad → el loop desaparece por diseño. Borrar `ultimaDireccion` y el bloque de `linearVelocity` del script viejo.

**Entregable:** salto condicionado a suelo real + cámara que responde al mouse sin arrastrar el movimiento.

---

### T-S5 — Animator Controller + diagrama 🟡 Medio

**Objetivo:** que el humanoide se anime y que el diagrama coincida **exactamente** con lo implementado (10 % de la nota, y es fácil de perder si no se hace en tandem).

1. Recibir los clips de Andres (T-A4) e importarlos con:
   - `Rig` = **Humanoid**, `Avatar` = **Create From This Model** (ya lo hizo en T-A3).
   - `Animation Type` = Humanoid.
   - `Loop Time` ✅ sólo en `Idle`, `Walk`, `Run`. ❌ en `Jump`.
2. Crear `Assets/Animations/Player.controller`:
   - **Parámetros:** `Speed` (float), `Grounded` (bool), `Jump` (trigger), `Interact` (trigger, opcional).
   - **Estados:** `Idle`, `Locomotion` (sub-state machine), `Jump`.
   - **Locomotion:** `Blend Tree` en Y sobre `Speed` con umbrales `0` (Idle), `0.1` (Walk), `3.5` (Run).
   - **Transiciones:**
     | Desde | Hacia | Condición |
     |---|---|---|
     | Idle | Locomotion | `Speed > 0.1` |
     | Locomotion | Idle | `Speed < 0.1` |
     | Locomotion | Jump | `Jump` (trigger) |
     | Jump | Locomotion | `Grounded == true` |
   - **Exit Time** en las transiciones a `Idle` para que no se corte la animación.
3. Crear `Assets/Scripts/Player/PlayerAnimationDriver.cs`:
   - Actualizar `Speed` = `characterController.velocity.magnitude` (o la velocidad horizontal).
   - Actualizar `Grounded` desde `GroundChecker.EstaEnSuelo`.
   - Detectar el salto → `SetTrigger("Jump")`.
   - Opcional: `Animator.SetFloat` con damping para que la blend no sea nerviosa.
4. **Dibujar el diagrama** que documente ese Controller:
   - Formato: **Mermaid** en `Docs/Diagrama_Animaciones.md` (versionable, texto, revisable en el repo) **+** una imagen PNG exportada para el PDF de entrega.
   - El diagrama debe mostrar: estados, parámetros, condiciones y transiciones **idénticas** a las del paso 2.
   - Ejemplo Mermaid:
     ```mermaid
     stateDiagram-v2
         [*] --> Idle
         Idle --> Locomotion : Speed > 0.1
         Locomotion --> Idle : Speed < 0.1
         Locomotion --> Jump : Jump [trigger]
         Jump --> Locomotion : Grounded == true
     ```
5. **Verificar correspondencia con Andres:** que él mire el diagrama y el Controller y confirme que coinciden.

**Entregable:** `Player.controller` funcionando + `Diagrama_Animaciones.md` que lo describe exactamente.

---

### T-S6 — `GameManager` + objetivo + puntaje 🟡 Medio

**Objetivo:** una fuente de verdad del estado del juego, y que §6 deje de ser "caminar hasta un destino".

1. Crear `Assets/Scripts/Game/GameManager.cs` con una máquina de estados simple:
   ```csharp
   public enum GameState { Intro, Playing, Finished }
   public GameState Estado { get; private set; }
   public int CristalesRecogidos { get; private set; }
   public int Puntaje { get; private set; }
   public float TiempoTranscurrido { get; private set; }
   ```
   - `Awake()`: `Estado = Intro` (bloquea el movimiento hasta que se pulse una tecla).
   - `Update()`: si `Estado == Playing` → acumula tiempo.
   - Eventos (C# `event Action`) para que la UI se suscriba: `OnCristalRecogido`, `OnPuntajeCambiado`, `OnJuegoFinalizado`.
   - **Puntaje real** (decisión D5, cerrada), no el "1000" hardcodeado del avance 1:
     | Regla | Valor | Nota |
     |---|---|---|
     | Cristal recogido | `+100` | 5 cristales = 500 base |
     | Segundo sin impactos | `+1` | Se acumula en `Update()` mientras `Estado == Playing` |
     | Impacto con muro | `−10` | Alimentado por `OnControllerColliderHit` (T-S3, paso 9) |
     | **Clamp** | `Puntaje = Mathf.Max(0, Puntaje)` | Imprescindible: sin esto el puntaje puede dar negativo y se ve roto en la pantalla final |
   - Rango esperado: ~600–900 en una partida normal, que calza con el ejemplo del enunciado (*"Puntaje final: 850"*).
   - Esta regla **conecta dos criterios**: la detección de colisiones (§5) queda visible en el puntaje (§7). El enunciado lo exige literal: *"El puntaje no puede ser únicamente decorativo; debe cambiar como consecuencia de la lógica implementada"*.
2. Crear `Assets/Scripts/Game/Collectible.cs`:
   - `OnTriggerEnter` → si `other.CompareTag("Jugador")` → avisar al `GameManager`, reproducir `SFX_Recoger`, desactivar el objeto.
   - Al recoger el **quinto** cristal → avisar al `GoalZone` para que active el portal (ver punto 3).
3. Crear `Assets/Scripts/Game/GoalZone.cs` — **el portal está BLOQUEADO hasta juntar los 5** (decisión D1b):
   - `Activo` (bool, arranca en `false`).
   - `OnTriggerEnter` → si `other.CompareTag("Jugador")`:
     - si `Activo` → **finalizar** (llamar a `GameManager.Finalizar()`).
     - si `!Activo` → feedback: *"El portal está sellado — faltan N cristales"*. **No** finalizar.
   - Método `Activar()` → se llama cuando se recoge el quinto cristal: enciende el portal visualmente (luz + material emisivo, ver T-A5) y pone `Activo = true`.
   - **El trigger sigue siempre activo**: el jugador tiene que poder acercarse al portal para leer el mensaje de "faltan N". El bloqueo es lógico y visual, no físico.
4. **Remover** la lógica vieja de meta del `PlayerController` (`isKinematic = true` + log). Ya no aplica: el rigido ahora es `CharacterController`.
5. **Congelar** el juego al finalizar: `Estado = Finished` → el `PlayerController` deja de consumir input (y opcionalmente `Time.timeScale = 0`).

**Entregable:** estado de juego centralizado, puntaje real con la regla D5, portal bloqueado que se activa con el quinto cristal.

---

### T-S7 — UI completa (pantalla inicial, HUD, pantalla final) 🔴 Alto

**Objetivo:** 8 % de la nota y el ítem que más se nota en una demo.

1. Crear el prefab `Assets/Prefabs/UI/GameHUD.prefab` (con el `Canvas` y las tres pantallas como hijos) y una escena `Assets/Scenes/MainScene_UI.unity` si se prefiere separar la UI del gameplay.
   - `Canvas` → `Render Mode: Screen Space - Overlay`, `CanvasScaler` → `Scale With Screen Size`, `Reference Resolution: 1920×1080`.
2. **Pantalla inicial** (`StartScreen.cs`):
   - Título: **"EL LABERINTO DE LA GÁRGOLA"** (decisión D7). Mayúsculas y con tracking amplio para que se lea como título de juego, no como un label.
   - Objetivo: *"Encontrá los cinco cristales ocultos y llevá el portal de salida."*
   - Controles: WASD, Mouse, Shift, Espacio.
   - *"Presione una tecla para comenzar."*
   - Al presionar una tecla → `GameManager.Estado = Playing` + capturar el mouse.
3. **HUD** (`HUDController.cs`), **siempre visible durante la ejecución**:
   - `Puntaje: 350`
   - `Cristales: 4 / 5`
   - `Tiempo: 02:43`
   - Suscrito a los eventos del `GameManager` → **no** hacer polling con `Update()`.
   - Opcional pero recomendado: `Impactos: 7` en un tamaño más chico. Da visibilidad al `−10` por impacto de la regla D5, para que el jugador entienda por qué baja el puntaje.
4. **Pantalla final** (`EndScreen.cs`):
   - `"MISIÓN COMPLETADA"`
   - `Cristales encontrados: 5 / 5`
   - `Puntaje final: 850`
   - `Tiempo: 02:43`
   - Liberar el mouse.
5. **Regla del rubric** (*"el usuario no debería continuar acumulando puntos"*): el `GameManager` bloquea el estado `Playing` al finalizar → el HUD queda congelado y la pantalla final no se puede saltarse.
6. Texto en español, **paleta coherente con la escena** (la que pase Andres, §3.3).

**Entregable:** las tres pantallas, con los valores en vivo desde el `GameManager`.

---

### T-S8 — Sonido 🟡 Medio

**Objetivo:** 5 % de la nota, y es lo más rápido de cerrar.

1. Crear `Assets/Audio/Music/` y `Assets/Audio/SFX/`. Andres deja los clips ahí (§3.3).
2. Crear `Assets/Audio/AudioMixer.ampl` con 3 grupos: `Master`, `Music`, `SFX`.
   - Volúmenes: Master 0 dB, Music **-12 dB**, SFX **-6 dB**.
   - El objetivo es que la música se oiga pero **no tape** los efectos (el rubric lo pide literal: *"sin generar saturación"*).
3. Crear `Assets/Scripts/Audio/AudioDirector.cs`:
   - `AudioSource` de música con `Loop = true`, `Play On Awake`.
   - `AudioSource` de efectos (2–3 instancias con `PlayOneShot`).
   - Métodos: `ReproducirMusica()`, `TocarRecoger()`, `TocarMeta()`, `TocarSalto()`, `TocarImpacto()`.
4. Conectar con el `GameManager`: `SFX_Recoger` al recoger, `SFX_LlegarMeta` al completar.
5. Verificar que los eventos suenan **una sola vez** (no en loop) y que el ambiente es el único loop.

**Entregable:** mixer con 3 grupos + `AudioDirector` conectado a los eventos.

---

### T-S9 — Sonido e iluminación: los "toques" que el rubric no ve pero se sienten 🟢 Bajo

1. **Andres**: activar la niebla y ajustar la iluminación → ver T-A6.
2. **Sebastian**: `SFX_Impacto` al chocar con tag `Muro` (opcional pero suma: usa el `OnCollisionEnter` que ya existe).

---

### T-S10 — Bugs heredados del avance 1 🔴 Alto

**Objetivo:** arreglar lo que ya está roto antes de construir encima.

> Este bug es el más urgente del proyecto: **sin él, la mecánica de meta no se ejecuta**. Está en la lista de "los bugs los dejamos para después", pero **al menos este hay que resolverlo ahora**, porque §6 del taller final exige una condición de finalización que funcione.

1. **Tag `Meta` no declarado** — el tag fue borrado del `TagManager.asset` en el commit `60b91cf` y nunca se restauró, pero 4 objetos de la escena siguen con `m_TagString: Meta`.
   - Con el Input System y la lógica nueva, el tag `Meta` vuelve a ser necesario para el `Portal` (T-S6).
   - Solución: agregarlo en el `TagManager.asset` (ya está en el alcance de T-S2, paso 4).
   - **Verificarlo:** abrir la escena, entrar a un trigger de meta y confirmar que no tira excepción.
2. **`m_LinearDamping: 0`** en el Rigidbody viejo → desaparece con la migración a `CharacterController` (T-S3). Si queda algún Rigidbody, poner damping.
3. **Lerp dependiente del framerate** en el suavizado de cámara → corregido en T-S4.
4. **Sin freno** → corregido en T-S3.
5. **Nombre de archivo ≠ nombre de clase** (`CameraFollow.cs` / `ThirdPersonFollow`) → corregido en T-S2.
6. **Limpieza de repo:** commitear `Taller_Final.md` y `Documento_Entrega.pdf` (T-S1), borrar restos del template (`Assets/TutorialInfo/`) con el visto bueno de Andres, y .gitignorear `Assembly-CSharp*.csproj` y `Taller1Unity.slnx` si no lo están ya.

**Entregable:** los 6 puntos resueltos y verificados en el Editor.

---

## 5. Plan de trabajo — Andres (modelos / ambientación)

> Orden: **T-A1 → T-A2 → T-A3 → T-A4 → T-A5 → T-A6 → T-A7**.
> **T-A1 y T-A2 son la ruta crítica del proyecto**: de ellos depende todo el tuning de movimiento de Sebastian.

### T-A1 — Crear y esculpir el Terrain 🔴 Crítico

**Objetivo:** el terreno que hoy no existe (criterio 1, 10 %).

1. `Assets → Create → 3D Object → Terrain`.
2. Moverlo a `Assets/Terrain/` (arrastrarlo) y renombrarlo **`Terrain`** (nombre exacto que pide Unity).
3. `Terrain → Terrain Settings`:
   - `Heightmap Resolution` = **1024** (buena calidad sinCastigar el peso del repo).
   - `Detail Resolution` = 512.
   - `Size` = **200 × 200 × 40** (metros). Ajustar a la escala del laberinto.
4. **Esculpir** con las herramientas de Paint:
   - `Raise/Lower Terrain` → colinas y una vaguada en el centro.
   - `Smooth Heightmap` → suavizar.
   - `Flatten` → aplanar la meseta donde va el laberinto (para que las paredes no queden flotando).
   - Objetivo: **cambios de altura perceptibles** de 3–8 m en el entorno, y **plano dentro** del laberinto.
5. `Paint Texture` → pintar la textura de grass/rock/soil (o dejar la de por defecto hasta que haya materiales).
6. Asignar material: usar `t140.mat` (*"Suelo Rocoso"*, de arqdecoskp, ya está en el repo) como **terrain layer**:
   - `Terrain → Materials → Edit Terrain Layers → Add Texture Layer` → asignar `t140`.
   - `Tile Size` ajustado al tamaño del terrain.
7. El Terrain trae su `TerrainCollider` automático → **verificar que el humanoide no se hunda ni floté** (depende de T-A2).
8. `Terrain → Settings → Draw Instanced` si el peso del repo molesta (opcional).

**Entregable:** Terrain con relieve esculpido, textura aplicada y collider funcionando.

---

### T-A2 — Escala del laberinto sobre el Terrain 🔴 Crítico — **~1 hora, no un día**

**Objetivo:** unificar la escala. **Este es el punto donde se define el tuning de movimiento de Sebastian**, y con 5 días de plazo es la tarea que más puede hacer fracasar el plan.

> ⚠️ **Leer §11 antes de hacer esta tarea.** El hallazgo clave: **todo el laberinto cuelga de una raíz con escala `(100, 15, 1)`**. Cambiar **dos campos de escala** en **dos raíces** reescala el laberinto entero de forma coherente. **No muevas 105 objetos a mano** — eso era el plan viejo y es lo que rompe el plazo.

1. **Medir (10 min, ver §11.3)**: altura de un muro y ancho de un corredor, en unidades.
2. **Decidir la escala objetivo** con la tabla de §11.3. Preferencia: **1 unidad = 1 metro** (el humanoide a escala 1.0, `CharacterController` height 1.8 / radius 0.35 / center y 0.9).
3. **Aplicar la escala uniforme** en las raíces:
   - `Laberinto`: `localScale` de `(100, 15, 1)` → **valor uniforme nuevo** (ej. `(10, 10, 10)`).
   - `Piso General`: `(50, 50, 50)` → coherente con el nuevo valor.
   - **Esto mata dos pájaros:** fija la escala del juego **y** elimina la distorsión de la escala no uniforme, que hoy deforma muros y colliders.
4. ⚠️ **Recordar:** cambiar la escala de la raíz **reescala también las posiciones** de los hijos (`worldPos = parentPos + parentScale × localPos`). Después de cambiar la escala, **reposicionar la raíz** para que el laberinto quede centrado sobre el Terrain.
5. Crear un empty `PuntoInicio` (hijo de `Laberinto`) en el piso de entrada, con el **pivote en los pies** (y = 0), y otro marker `PuntoPortal` en la salida.
6. Reubicar los 23 prefabs de modelo (arco romano, fuente, gárgolas, rocas) con escala y rotación coherentes con la nueva escala.
7. **Revisar el cielo**: el skybox de 6 caras tiene su propia escala; con la escena reescalada puede desalinearse. Ajustar el material del skybox si hace falta.
8. **Revisar la niebla**: `m_FogDensity: 0.01` estaba calibrado para una cámara a 45 u de altura. Con la cámara a ~2.5 u hay que recalibrarla o el laberinto se ve completamente distinto.
9. Entregar a Sebastian: **la escala raíz definitiva**, la **posición exacta de `PuntoInicio`** y el **recorrido** (2–3 screenshots del editor con gizmos).

**Entregable:** escala uniforme y coherente, punto de spawn definido, y el terreno centrado en el laberinto.

---

### T-A3 — Personaje humanoide (descarga + import correcto) 🔴 Crítico

**Objetivo:** el modelo que hoy no existe. **Este modelo reemplaza la esfera actual** (decisión D3) — no es un extra, es el reemplazo del jugador.

1. Descargar de **mixamo.com** (gratis con cuenta Adobe):
   - Modelo: **"X Bot"** o **"Y Bot"** (personaje completo; Mixamo ofrece variantes con ropa).
   - Animaciones: `Idle`, `Walking`, `Running`, `Jump`.
2. Importar en `Assets/Models/Player/`:
   - Seleccionar el `.fbx` → `Inspector → Rig`:
     - `Animation Type` = **Humanoid**
     - `Avatar Definition` = **Create From This Model**
     - `Optimize Game Objects` = ✅ (optimiza, y da puntos en "optimización de assets")
   - `Model → Scale` = **1.0** (que Mixamo viene en escala correcta).
   - Verificar que el pivote está **en los pies**: si no, en la pestaña `Animation` del modelo, `Configure → Pivot → Feet`.
3. Verificar que las animaciones se reproducen en el Preview del Inspector.
4. **Verificar la altura real del modelo** (de pie, de punta a pies) y comunicarla a Sebastian: define el `height` y el `center.y` del `CharacterController` (T-S3). El estándar de Mixamo es 1.8 m.
5. Entregar a Sebastian: el `.fbx` importado con las opciones ya seteadas (así él no toca el `Rig`).

> **Andres NO toca el prefab del jugador.** Entrega el `.fbx` en `Assets/Models/Player/` y Sebastian arma el prefab `Player` con la jerarquía de §1.3. Si Andres mete el humanoid directo en el prefab, se desincroniza con el `CharacterController`.

**Entregable:** humanoide importado, rig humanoid, avatar listo, altura reportada.

---

### T-A4 — Clips de animación 🟡 Medio

**Objetivo:** los clips que Sebastian mete en el Animator.

1. Descargar de Mixamo: `Idle`, `Walking`, `Running`, `Jump` (+ opcional `Death`, `Interact`).
2. Importar cada uno en `Assets/Animations/`:
   - `Rig` = **Humanoid**, `Avatar Definition` = **Create From This Model** (o el mismo avatar del modelo).
   - En la pestaña `Animation`: `Loop Time` ✅ en `Idle`/`Walk`/`Run`, ❌ en `Jump`.
3. **Renombrar los clips exactamente** como en §3.3: `Idle`, `Walk`, `Run`, `Jump`, `Interact`.
4. Opcional: un `Death`/`Caida` para cuando el personaje sale del nivel.
5. Entregar a Sebastian la lista de clips con sus nombres exactos.

**Entregable:** clips listos, con los nombres del contrato.

---

### T-A5 — Coleccionables y portal 🔴 Crítico

**Objetivo:** los objetos que dan sentido a la mecánica D1-A.

1. **Cristales** (`Cristal_01` … `Cristal_05`):
   - Modelo: un mesh simple (icosaedro / octaedro / un cristal low-poly) — puede ser geometría primitiva con material emisivo.
   - Material: transparente o emisivo (`URP/Lit` con `Emission` activado, o `Universal Render Pipeline/Unlit` con color).
   - Collider: **Trigger** (`Is Trigger` ✅).
   - Tag: **`Cristal`** (Sebastian lo declara en el `TagManager`, §3.3).
   - Nombres EXACTOS: `Cristal_01` … `Cristal_05`.
   - **Visibilidad**: un material emisivo puro es invisible en la niebla/lejos. Usar `emission` + un billboard o un halo. Un punto de luz con baja intensidad ayuda a que se vean desde lejos.
2. **Portal** (`Portal`) — ⚠️ **necesita DOS estados visuales** (decisión D1b: el portal está bloqueado hasta juntar los 5 cristales):
   - Modelo: un arco (puede reutilizarse el **arco romano** que ya está en el repo, escalado) o un mesh simple con material emisivo.
   - Collider: **Trigger** ✅. Tag: **`Meta`**. Nombre EXACTO: `Portal`.
   - **Estado "sellado"** (por defecto): material apagado / gris / sin emisión, y **sin luz** child. Se lee como "cerrado".
   - **Estado "activo"**: material emisivo (verde o del color que combine con los cristales) + una luz child (`Point Light`, `Intensity` ~2–3, alcance corto) que lo hace **visible desde lejos** en la niebla.
   - **Cómo se cambia entre estados:** dos materiales en el prefab y Sebastian los intercambia desde código (`GoalZone.Activar()` cambia el material del renderer y enciende la luz). **Andres deja los dos materiales en `Assets/Materials/` con nombres claros** (`Portal_Sellado.mat` y `Portal_Activo.mat`) y el slot del renderer listo para cambiar.
   - **No hace falta que Andres anime nada**: el cambio de estado es un swap de material + `light.enabled`. Lo hace Sebastian en una línea.
3. **Ubicación:** distribuirlos **dentro del laberinto**, en ramas distintas, para que el jugador tenga que explorar (el rubric: *"obligar al usuario a explorar"*). No todos a la vista.
4. Entregar a Sebastian: los prefabs `Assets/Prefabs/Collectibles/Collectible.prefab` y `Assets/Prefabs/Environment/Portal.prefab` ya con collider y tag.

**Entregable:** 5 cristales + 1 portal con los tags y colliders correctos, y el portal con sus dos estados visuales listos para el swap.

---

### T-A6 — Niebla, iluminación y ambiente 🟡 Medio

**Objetivo:** encender y afinar lo que el avance 1 dejó a medias.

1. **Niebla** — el avance 1 la dejó **configurada pero apagada** (`m_Fog: 0`):
   - `Window → Rendering → Lighting → Environment` → `Other Settings` → `Fog` = **Linear** o **Exponential Squared**.
   - `Fog Color` coherente con el tono del skybox (no gris por default: 0.5/0.5/0.5 desentona).
   - `Fog Density` / `Start` / `End` según el tamaño de la escena (con el terreno de 200 m: Linear de ~60 a ~180).
   - **Verificar que los cristales se sigan viendo con la niebla** (son el objetivo → no pueden desaparecer en la niebla).
2. **Iluminación**:
   - Ajustar la `Directional Light`: `Rotation` coherente con la dirección del sol del skybox, `Intensity` ~1.2–1.5, `Shadows = Soft`.
   - `Environment Lighting` → `Source` = **Skybox** (ya está: `m_AmbientMode: 0`) → el ambiente ya sale del cielo, lo cual da coherencia automática. Verificar que se vea bien.
   - Opcional: 1–2 luces puntuales cálidas en el portal y cerca de la salida, para dar profundidad.
3. **Limpieza de `Assets/Materials/`**: hay 7 materiales. Verificar que **todos** los objetos de la escena usan uno de ellos y que no quedaron materiales default grises. `Assets/Editor` → script de auditoría de materiales huérfanos (o revisión visual).
4. **Coherencia de escala de los materiales**: un `tiling` de textura que en un cubo se ve bien y en otro no → ajustar `tiling` por material según el tamaño real del objeto.

**Entregable:** niebla activa y con color, iluminación afinada, materiales coherentes.

---

### T-A7 — Props y pulido de composición 🟢 Bajo

**Objetivo:** que la escena se vea "armada" y no "suelta".

1. Distribuir props temáticos: vegetación, SETas, escombros, faroles/antorchas,estones, raíces.
   - Reutilizar los modelos ya descargados (rocas de Poliigon, musgo) con **variación de escala y rotación** — no repetir el mismo asset en el mismo ángulo.
2. Poblar el exterior del laberinto: el terreno de 200×200 está vacío alrededor del laberinto y se va a ver.
3. Distribuir los 5 cristales en **puntos que obliguen a explorar** (caminos sin salida, esquinas ocultas, detrás de la gárgola).
4. **Verificar la escala de las texturas** en el terreno: un `tiling` de `t140` que se vea bien en el terrain y mal en los muros es un problema de coherencia (10 % de estilo artístico).

**Entregable:** escena poblada y compuesta, no un laberinto flotando en el vacío.

---

## 6. Cronograma — 5 días hasta la entrega

> **Fecha de entrega: martes 1 de diciembre de 2026** (decisión D9, cerrada).
> **Estado real al jueves 26 de noviembre:** los Días 1 y 2 (24 y 25) **no se trabajaron**. Quedan **5 días naturales: 3 hábiles + el fin de semana**.
> Consecuencia: el plan original de 8 días **no entra**. Se comprimió lo que se puede comprimir (todo el código quedó hecho, §6.0) y **se recortó alcance** (§6.4).

### 6.0 Estado de implementación al 26 de noviembre

**Código: COMPLETO y compilando.** Los 12 scripts de gameplay están escritos y verificados con el compilador de Unity (Roslyn contra las DLLs reales del proyecto → compilación limpia, sin warnings).

| Script | Estado | Qué aporta |
|---|---|---|
| `Scripts/Player/PlayerController.cs` | ✅ | `CharacterController`, correr, saltar, frenar, movimiento relativo a cámara, `OnControllerColliderHit` |
| `Scripts/Player/GroundChecker.cs` | ✅ | Detección de suelo por `SphereCast`, excluye la layer `Jugador` |
| `Scripts/Player/PlayerAnimationDriver.cs` | ✅ | Alimenta `Speed` / `Grounded` / `Jump` del Animator |
| `Scripts/Camera/CameraOrbit.cs` | ✅ | Órbita con mouse, suavizado exponencial, cursor lock |
| `Scripts/Game/GameManager.cs` | ✅ | Estados `Intro/Playing/Finished`, puntaje D5, eventos |
| `Scripts/Game/GoalZone.cs` | ✅ | Portal bloqueado con dos estados visuales |
| `Scripts/Game/Collectible.cs` | ✅ | Recogida de cristales |
| `Scripts/Game/TagUtil.cs` | ✅ | Busca el tag en la jerarquía (muros de modelos importados) |
| `Scripts/UI/StartScreen.cs` | ✅ | Pantalla inicial |
| `Scripts/UI/HUDController.cs` | ✅ | HUD por eventos (puntaje, cristales, tiempo, impactos) |
| `Scripts/UI/EndScreen.cs` | ✅ | Pantalla final |
| `Scripts/Audio/AudioDirector.cs` | ✅ | Música + 5 SFX de evento |
| `TagManager.asset` | ✅ | Tags `Jugador`/`Cristal`/`Meta`/`Muro`; layers `Jugador`/`Suelo`/`Muro`/`Entorno` |
| Estructura de carpetas | ✅ | Las 14 carpetas de §3.2, con sus `.meta` |

**Lo que falta y hay que hacer en el Editor** (§6.6): reconstruir el prefab `Player`, crear el Animator Controller, crear el prefab de UI, importar TMP, y los assets de Andres.

### 6.1 Calendario — 5 días reales

| Día | Fecha | Sebastian (código) | Andres (modelos / ambientación) | **Gate** |
|---|---|---|---|---|
| **3** | **jue 26** *(hoy)* | ✅ **Código completo y compilando** (tabla de arriba). Rebuilder el prefab `Player` en el Editor | **T-A3** Mixamo: descargar + importar humanoid. **T-A4** clips. **T-A1** Terrain + relieve | Assets del humanoide en el repo |
| **4** | vie 27 | Montar el prefab `Player` con el humanoide, `CharacterController` y `Animator`. **T-S5** Animator Controller + **diagrama Mermaid**. **T-S7** prefab de UI con TMP | **T-A2** escala uniforme del laberinto (§11). **T-A5** 5 cristales + portal con 2 estados | 🚦 **GATE 1** — humanoide animado + UI con valores en vivo |
| **5** | sáb 28 | Integración: conectar `GameManager`, `GoalZone`, `Collectible`, UI y audio en la escena. **T-S8** `AudioMixer` + clips | **T-A6** niebla + iluminación + materiales de UI | Primer build jugable de punta a punta |
| **6** | dom 29 | **BÚFER.** Si no hay atraso: pulir, ajustar la cámara, revisar la UI | Igual. **Actualizar el PDF de entrega** | 🚦 **GATE 2** — feature freeze |
| **7** | lun 30 | Pruebas de §7, corregir bugs, preparar build y commit final | Pruebas visuales §7.2. PDF final con capturas | 🚦 **GATE 3** — nada nuevo después de hoy |
| **8** | mar 1 | Entrega: commit, push, PR a `main`, entrega del PDF | Entrega | **Fecha de entrega** |

> **El código está listo, así que el día 26 no se pierde en scripting.** Lo que bloquea ahora es **asset**: sin el modelo de Mixamo de Andres, el 20 % de la rúbrica (humanoide + animaciones + diagrama) queda en cero. **Es la prioridad número uno.**

### 6.2 Diagrama de dependencias (actualizado)

```
        ┌─────────────────────────┐
        │  D1-D9 decisiones ✅     │  ← cerradas 2026-11-24
        └────────────┬────────────┘
                     │
        ┌────────────▼────────────┐
        │  T-S1 / T-S2 / T-S10    │  Día 1
        │  (saneamiento + bugs)   │
        └────────────┬────────────┘
                     │
     ┌───────────────┼───────────────────┐
     │               │                   │
┌────▼─────┐  ┌──────▼───────┐  ┌────────▼───────┐
│ T-A1     │  │ T-A3         │  │ T-A4           │
│ Terrain  │  │ Mixamo       │  │ Clips          │
└────┬─────┘  └──────┬───────┘  └───────┬────────┘
     │               │                  │
┌────▼─────┐        │                  │
│ T-A2     │        │                  │
│ ESCALA   │        │                  │
│ (uniforme│        │                  │
│  ⚠ gate) │        │                  │
└────┬─────┘        │                  │
     │               │                  │
     └───────┬───────┴──────────────────┘
             │  ← recién acá Sebastian cierra el tuning
      ┌──────▼──────────────────────┐
      │  T-S3 Player v2  (Fase 2)   │
      │  T-S4 Ground + CameraOrbit   │
      └──────┬──────────────────────┘
             │
      ┌──────▼────────┐   ┌────────────────┐
      │ T-S5 Animator │◄──┤ T-A4 clips     │
      │  + Diagrama   │   └────────────────┘
      └──────┬────────┘
             │
      ┌──────▼──────────────────────────────────┐
      │ T-S6 GameManager │ T-S7 UI │ T-S8 Sonido│
      └──────┬──────────────────────────────────┘
             │
      ┌──────▼───────────┐   ┌──────────────────┐
      │ T-A6 niebla/luz  │   │ T-A7 props       │
      └──────┬───────────┘   └──────────────────┘
             │
      ┌──────▼──────────────────────────────────┐
      │  INTEGRACIÓN + PRUEBAS (§7)            │
      └─────────────────────────────────────────┘
```

### 6.3 Gates con fecha — reglas de corte

Un gate no es una sugerencia. **Si el gate no se cumple, se recorta alcance, no se recorta tiempo.**

| Gate | Fecha | Condición | Si no se cumple |
|---|---|---|---|
| **GATE 1** | **vie 27 fin de día** | El humanoide se mueve con `CharacterController`, la animación responde (idle/walk/run/jump), y las 3 pantallas de UI existen con valores en vivo | **Se abandona el polish**:Props, transiciones de UI, `Impactos:` en el HUD, sonido de impacto. **Nunca** humanoide, animación, UI ni puntaje |
| **GATE 2** | **dom 29** | Feature freeze: no se agregan features, solo se corrigen bugs | Si hay features a medias, se **deshacen o se docentran** ("próximamente"). Una feature a medio hacer se ve peor que ausente |
| **GATE 3** | **lun 30** | Todo commiteado, build ejecutable, PDF de entrega actualizado, `git status` limpio | Nada nuevo se escribe a partir de este momento. El lunes es de cierre, no de trabajo |

### 6.4 Orden de recorte (si se atrasan)

**Recortar de abajo hacia arriba.** Cada nivel es menos valioso que el anterior:

| Nivel | Qué se cae | % de rúbrica | Horas ahorradas (est.) |
|---|---|---|---|
| 1 | T-A7 props y pulido de composición | ~0 (solo afecta "estilo") | 3–4 h |
| 2 | `SFX_Impacto` y `Impactos:` en el HUD | 0 | 0.5 h |
| 3 | Sonido ambiente (queda solo 1 SFX de evento) | 2 % | 1–2 h |
| 4 | Blur / transiciones entre pantallas de UI | 0 | 1 h |
| 5 | Detalle de niebla y color del skybox | 2 % | 1 h |

> ⛔ **Nunca se recortan** (son 38 % de la nota y son el corazón del taller): humanoide + animaciones (20 %), diagrama del Animator (10 %), UI/puntaje (8 %), y el control con saltar/correr/mouse (10 %).
> ⛔ **Y nunca se recorta la §1** (terreno + fog + iluminación): es 10 % y son 3 horas de trabajo.

### 6.6 Tareas del Editor (no se pueden hacer desde el código)

> **Actualización 2026-11-26: los pasos E2, E3 y parte de E5 se automatizaron.** Hay un script de editor en `Assets/Editor/TallerFinalSetup.cs` con un menú **Taller Final** en la barra de Unity:
>
> | Menú | Qué hace |
> |---|---|
> | **1. Reconstruir prefab Player** | Quita `Rigidbody` y `SphereCollider`, pone el tag `Jugador`, resetea la escala a 1, deja el `CharacterController` en 1.8 / 0.35 / center 0.9, importa el humanoide de `Assets/Models/Player` como hijo **`Model`**, y le pone `Animator` + `PlayerAnimationDriver` |
> | **2. Crear Animator Controller y diagrama** | Crea `Assets/Animations/Player.controller` con los parámetros `Speed` / `Grounded` / `Jump`, los estados `Idle` / `Locomotion` (blend tree) / `Jump` y las transiciones. **Y genera el diagrama Mermaid desde ese controller** |
> | **3. Corregir camara e instancia en escena** | Resetea la escala del jugador a 1, pone el tag, y deja la cámara con `offset (0, 2.5, -5)` apuntando al jugador |
> | **4. Chequeo rapido (reporte)** | Imprime en la consola el estado de todo: prefab, componentes, animator, clips faltantes, escala de la instancia, offset de cámara. **Es el checklist del GATE 1 automatizado** |
> | **5. Generar diagrama de animaciones** | Regenera `Docs/Diagrama_Animaciones.md` desde el controller |
>
> **El diagrama se genera desde el Animator Controller, no se escribe a mano.** Eso garantiza por construcción el *"debe coincidir con la implementación"* que pide la rúbrica (10 %).
>
> Orden recomendado: **1 → 2 → 3 → 4**. Volver a correr **1** cada vez que Andres entregue un asset nuevo (cambia el modelo, cambian los clips).

**E1 — Importar las Essential Resources de TextMeshPro** (una sola vez)
`Window → TextMeshPro → Import TMP Essential Resources` → *Import TMP Essentials* en la carpeta `Assets/TextMesh Pro/`.
> Sin esto, los `TMP_Text` de la UI salen con el sprite de "missing font" y la pantalla queda inservible.

**E2 — Reconstruir el prefab `Player`** ⚠️ **el más importante**
`Assets/Prefabs/Player/Player.prefab`:
1. Arrastrar el humanoide de Mixamo como **hijo** del root `Player`. Nombre del hijo: **`Model`**.
2. En el root `Player`: tag **`Jugador`**.
3. En el root `Player`: **agregar `CharacterController`** → `Height 1.8`, `Radius 0.35`, `Center (0, 0.9, 0)`, `Step Offset 0.3`, `Slope Limit 45`.
4. En el root `Player`: **quitar el `Rigidbody`** y **quitar el `SphereCollider`** de la esfera. *(Un Rigidbody y un CharacterController en el mismo objeto se pelean.)*
5. En el root `Player`: agregar `PlayerController`, `GroundChecker` (ya se auto-agrega por `RequireComponent`).
6. En el hijo `Model`: agregar **`PlayerAnimationDriver`** y asignarle el `Animator` del modelo.
7. En el hijo `Model`: asignar el `Animator` con el `Controller` (E3).
8. Verificar que el pivote del modelo esté **en los pies**. Si el humanoide mide otra cosa que 1.8 m, ajustar `Height`/`Radius`/`Center` del `CharacterController` — **nunca la escala del modelo**.
9. Borrar la malla de esfera y el material viejo.

> ⚠️ **La escala del jugador.** El `CharacterController` **hereda la escala del GameObject**. La instancia del avance 1 tiene `localScale = 2.5`, así que el personaje quedaría con un capsule de **4.5 m** y el humanoide de Mixamo mide **4.5 m** en vez de 1.8. **La escala tiene que quedar en 1,1,1.** El menú item 1 y el 3 lo hacen.

**E3 — Crear el Animator Controller**
`Assets/Animations/Player.controller` (ver T-S5 para los parámetros, estados y transiciones exactos).
Parámetros: `Speed` (float), `Grounded` (bool), `Jump` (trigger).
> Automatizado con el menú item **2**.

**E4 — Crear el prefab de UI**
`Assets/Prefabs/UI/GameHUD.prefab`:
- `Canvas` (Screen Space - Overlay) + `CanvasScaler` (Scale With Screen Size, 1920×1080).
- 3 paneles: `StartScreen` (título *"EL LABERINTO DE LA GÁRGOLA"*, objetivo, controles, *"Presione una tecla para comenzar"*), `HUD` (puntaje, cristales, tiempo, impactos), `EndScreen` (misión completada + resultados).
- Asignar los `TMP_Text` a los campos de `StartScreen` / `HUDController` / `EndScreen`.
- Agregar un `GameManager` vacío a la escena con el `totalCrystals = 5`.

**E5 — Armar la escena**
- Reemplazar el antiguo grupo `Meta` (4 triggers del avance 1) por el `Portal` único.
- Instanciar los 5 `Cristal_01`…`Cristal_05` con el tag `Cristal` y collider Trigger.
- Poner el `GoalZone` en el `Portal` con sus dos materiales y la luz.
- Quitar el script viejo de la cámara y poner `CameraOrbit` con `offset (0, 2.5, -5)`.

**E6 — Cambios de configuración**
- `ProjectSettings → Player → Active Input Handling` = **Input System Package (New)** (ya lo está).
- `Audio → AudioMixer` con grupos `Master` / `Music` (−12 dB) / `SFX` (−6 dB).
- `Window → Rendering → Lighting → Environment → Other Settings → Fog` = **Linear**, con el color del cielo.

---

### 6.7 Regla de trabajo en pareja

- **Sesión diaria de 20 min** (fin del día de trabajo, por videollamada o presencial): cada uno dice en 3 minutos qué salió, qué se bloqueó y qué necesita del otro **antes de mañana**. Es el seguro más barato posible contra el bloqueo de la ruta crítica.
- **El que bloquea, avisa en la sesión diaria, no cuando ya venció.** Un bloqueo de medio día se multiplica por los días que quedan.
- **Commit por tarea, no por día.** Si hay que volver atrás, se pierde una tarea, no una semana.

---

## 7. Checklist de integración y pruebas

> No hay infraestructura de tests automatizados en el proyecto (`com.unity.test-framework` está instalado pero vacío). Para un taller, **una checklist manual bien hecha vale más que un test mal hecho**. Si sobra tiempo al final, agregar un `PlayMode` test para el `GameManager` (ver T-S6).

### 7.1 Pruebas funcionales (Sebastián)

| # | Prueba | Resultado esperado |
|---|---|---|
| F1 | Abrir la escena y darle Play | Sin errores en la consola |
| F2 | Pantalla inicial | Aparece **"EL LABERINTO DE LA GÁRGOLA"**, objetivo y controles |
| F3 | Pulsar una tecla | Arranca el juego, el mouse queda capturado |
| F4 | WASD | El humanoide se mueve en las 4 direcciones |
| F5 | Shift | Corre más rápido que al caminar, y la animación cambia a Run |
| F6 | Espacio en el suelo | Salta, la animación cambia a Jump |
| F7 | Espacio en el aire | **No** salta (ground-check funcionando) |
| F8 | Soltar las teclas | El personaje **se detiene en seco** (sin derrapar) |
| F9 | Mover el mouse | La cámara orbita, sin saltos ni clipping en muros |
| F10 | Correr contra un muro | No lo atraviesa; suelta el `SFX_Impacto` y el puntaje baja 10 |
| F11 | Tocar un cristal | **+100**, `Cristales: X / 5` sube, suena `SFX_Recoger`, el cristal desaparece |
| F12 | **Recoger el 5º cristal** | El portal **se enciende** (material + luz) y se ve desde lejos |
| F13 | Entrar al portal **sin** los 5 cristales | **No** finaliza; avisa cuántos faltan (el trigger está activo pero el portal está sellado) |
| F14 | Entrar al portal **con** los 5 | Pantalla final con puntaje, cristales y tiempo; el juego se congela |
| F15 | Tras finalizar | **No** se puede seguir puntuando ni volver a recoger |
| F16 | Chocar muchas veces | El puntaje **nunca baja de 0** (clamp) |
| F17 | Mirar el HUD | El puntaje sube 1 por segundo mientras se juega; la suma coincide con `+100`/cristal y `−10`/impacto |
| F18 | Recorrer el laberinto | Hay un camino válido de `PuntoInicio` al `Portal` |
| F19 | Mirar los 5 cristales | Se ven desde la distancia (emisión + niebla no los borran) |

### 7.2 Pruebas visuales (Andrés)

| # | Prueba | Resultado esperado |
|---|---|---|
| V1 | Vista general | Se ve terreno con relieve, no una placa plana |
| V2 | Niebla | Activa, con color coherente con el cielo, no gris por default |
| V3 | Skybox | 6 caras, sin costuras ni rompimientos al girar la cámara |
| V4 | Iluminación | Sombras coherentes con la dirección del sol; ningún objeto en negro plano |
| V5 | Materiales | Ningún objeto con material gris por default |
| V6 | Escala | El humanoide, los muros y los props se ven del mismo "mundo" |
| V7 | UI | Los colores de la interfaz combinan con la paleta de la escena |
| V8 | Audio | La música no tapa los efectos; nada satura |
| V9 | **Portal sellado vs. activo** | Sellado: se lee como cerrado. Activo: se ve desde el otro extremo del laberinto, incluso con niebla |
| V10 | **Gárgola** | El asset que da nombre al juego se ve bien y se reconoce desde la entrada del laberinto |

### 7.3 Pruebas de entrega

| # | Prueba | Resultado esperado |
|---|---|---|
| E1 | Build de la escena | Sin errores ni warnings |
| E2 | Build ejecutable (.exe) | Arranca, se juega, llega a la meta |
| E3 | `git status` | Limpio, sin archivos sueltos |
| E4 | Rama | Todo el trabajo en `feature/taller-final`, `main` intacto |
| E5 | Historial | Commits chicos y legibles, no un commit gigante |

---

## 8. Checklist de entrega

### Contenido obligatorio según `Taller_Final.md`

| Requisito | Dónde se cumple | Estado |
|---|---|---|
| Escenario con terrain, relieve, materiales | T-A1, T-A2, T-A6 | ☐ |
| Skybox propio + fog + iluminación | T-A6 (skybox ya está) | ☐ |
| Personaje humanoide con Idle/Walk/Run/Jump | T-A3, T-A4, T-S3, T-S5 | ☐ |
| **Diagrama de animaciones** que coincide con el Animator | T-S5 (`Docs/Diagrama_Animaciones.md`) | ☐ |
| Movimiento + cámara + acción adicional (saltar/correr) | T-S3, T-S4 | ☐ |
| Colliders, triggers, CharacterController, detección de suelo | T-S3, T-S4, T-A5 | ☐ |
| Objetivo verificable | T-S6, T-A5 | ☐ |
| Puntaje real visible | T-S6, T-S7 | ☐ |
| Pantalla inicial + HUD + pantalla final | T-S7 | ☐ |
| Sonido ambiente + 2 SFX de evento | T-S8 | ☐ |
| PDF de entrega con créditos de assets | actual + actualizar | ☐ |

### Organización del proyecto (criterio "Organización y calidad", 7 %)

- ☐ `Assets/` con la estructura de §3.2, sin carpetas vacías ni sueltas.
- ☐ `Assets/Scripts/` con subcarpetas por responsabilidad (§3.2).
- ☐ Cada script tiene **una** responsabilidad y nombre de archivo = nombre de clase.
- ☐ Prefabs en `Assets/Prefabs/` con subcarpetas.
- ☐ `Terrain/`, `Animations/`, `Audio/` con los assets nuevos.
- ☐ Materiales usados por todos los objetos (nada de default gris).
- ☐ Sin objetos "sueltos" en la raíz de la escena: todo colgado de un padre con nombre (`Laberinto`, `Entorno`, `Collectibles`, `UI`).
- ☐ Nombres de objeto descriptivos y consistentes (mismo criterio en todo el proyecto).

### Git

- ☐ Rama `feature/taller-final` creada (T-S1).
- ☐ `Taller_Final.md` y `Documento_Entrega.pdf` commiteados.
- ☐ Commits por unidad de trabajo, no un commit gigante. Mensajes en Conventional Commits:
  `feat(player): switch to CharacterController with jump and run`
  `feat(ui): add start screen, HUD and end screen`
  `feat(terrain): add sculpted terrain with rocky ground material`
- ☐ `.gitignore` cubre `Assembly-CSharp*.csproj`, `*.slnx`, `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `.atl/`.
- ☐ Push a `origin` **sólo cuando los dos revisen el trabajo del otro** (la push y el PR son decisiones del equipo, no automáticas).

---

## 9. Riesgos y mitigaciones

| Riesgo | Impacto | Mitigación |
|---|---|---|
| **El terreno cambia la escala** y rompe el tuning de movimiento | Sebastian tiene que retocar todo | T-A2 se cierra **antes** de T-S3 Fase 2. T-S3 Fase 1 con assets provisorios para no perder tiempo |
| **Andres tarda en entregar el humanoide** | Sebastian queda bloqueado en el Animator | T-S3/T-S4 se pueden hacer con un cápsula como placeholder. El Animator se arma al final |
| **El Animator y el diagrama no coinciden** | Se pierden 10 % + 10 % | El diagrama se dibuja **después** del Controller, no antes. Y se revisan juntos |
| **El avance 1 tiene bugs heredados** | Se arrastran al juego final | T-S10 es explícito. El tag `Meta` es el más urgente |
| **La UI desentona con la escena** | Pierde puntos en "estilo artístico" | §3.3: Andres pasa la paleta antes de que Sebastian maquetear |
| **Se traba la entrega** por exceso de scope | No llega a tiempo | §1.3 ordena por peso en la rúbrica. Si hay que recortar, se recorta de §9 (sonido) antes que de §2/§3 |
| **Falta tiempo para el PDF de entrega** | Entrega incompleta | Actualizar el PDF **en paralelo**, no al final. Que lo escriba quien tenga los créditos de assets (Andres) |

---

## 10. Registro de decisiones

### Cerradas ✅

| # | Decisión | Alternativas | **Elegido** | Quién decide | Fecha |
|---|---|---|---|---|---|
| D1 | Mecánica de objetivo | A) cristales+portal ⭐ B) sólo portal C) puntos de interés | **A — 5 cristales + portal** | ambos | 2026-11-24 |
| D2 | Terreno | A) Unity Terrain ⭐ B) geometría | **A — Unity Terrain** | ambos | 2026-11-24 |
| D3 | Origen del humanoide | A) Mixamo ⭐ B) Mixamo+rig propio C) Starter Assets | **A — Mixamo** | ambos | 2026-11-24 |
| D4 | ¿Se conserva el laberinto de cubos? | A) sí, sobre el terrain ⭐ B) se reemplaza | **A — se conserva** (derivado de D2) | ambos | 2026-11-24 |
| D5 | Regla de puntaje | A) con penalización ⭐ B) sin penalización | **A — `+100`/cristal, `+1`/seg, `−10`/impacto, clamp a 0** | ambos | 2026-11-24 |
| D6 | ¿Enemigo o hazard? | A) no ⭐ B) enemigo con IA C) hazard sin IA | **A — ninguno** | ambos | 2026-11-24 |
| D7 | Nombre de la experiencia | (elegir) | **"El Laberinto de la Gárgola"** | ambos | 2026-11-24 |
| D8 | ¿Se usa el modelo de esfera? | A) no ⭐ B) sí, como bonus | **A — no, se descarta** (derivado de D3) | ambos | 2026-11-24 |
| **D1b** | ¿El portal exige los 5 cristales? | A) bloqueado ⭐ B) siempre abierto | **A — bloqueado hasta juntar los 5**, se enciende al recoger el último | ambos | 2026-11-24 |

### Reglas cerradas en detalle

**D5 — Puntaje**

| Regla | Valor |
|---|---|
| Cristal recogido | `+100` (5 cristales = 500 base) |
| Segundo sin impactos | `+1` |
| Impacto con muro | `−10` |
| Clamp | `Puntaje = Mathf.Max(0, Puntaje)` |

Rango esperado: ~600–900. Conecta dos criterios rúbrica: la colisión (§5) queda visible en el puntaje (§7).

**D6 — Sin enemigos ni hazards.** El laberinto y sus muros ya cubren *"superar obstáculos"* del §6. Si al final sobra tiempo, se puede agregar un hazard simple (obstáculo móvil) — **fuera del alcance planificado**.

**D1b — Portal bloqueado.** Al recoger el quinto cristal, el portal se enciende visualmente (swap de material + luz) y recién ahí finalize la partida. El trigger sigue siempre activo para poder leer *"faltan N cristales"*.

**D7 — "El Laberinto de la Gárgola".** El título ata al asset más distintivo de la escena, lo que juega a favor del 10 % de coherencia artística.

### Abiertas ⬜

**Ninguna.** Las 10 decisiones están cerradas (D1–D9 + D1b).

| # | Decisión | Elegido | Fecha |
|---|---|---|---|
| **D9** | Fecha de entrega | **martes 1 de diciembre de 2026** | 2026-11-24 |

> Con D9 cerrada, el plan tiene su cronograma (§6) con gates y orden de recorte. **5 días naturales, 3 hábiles.** Es ajustadísimo: por eso T-A2 (escala) se resuelve en el Día 4 y no más tarde — bloquea el tuning de movimiento de Sebastian.

---

## 11. Escala y cámara: la corrección que hace viable el plazo

> Esta sección salió de una medición directa del YAML de la escena (no de una inspección visual) y **cambia el plan de la ruta crítica**. Léela antes de empezar el Día 2.

### 11.1 Lo que se midió

| Métrica | Valor | Lectura |
|---|---|---|
| Extensión de la escena | **X 204→346, Z −9→120** (≈ 142 × 130 unidades) | El laberinto mide ~142 × 130 unidades |
| Jugador (avance 1) | Esfera, `SphereCollider` radio 0.5, instancia con `localScale` 2.5 → **radio real 1.25 u** | La bola tiene 2.5 u de diámetro |
| Offset de cámara | **(0, 45, −45)** | La cámara está a **45 u** de distancia y **45 u** de altura |
| Raíz `Laberinto` | `localScale` = **(100, 15, 1)** | ⚠️ **Escala no uniforme** |
| Raíz `Piso General` | `localScale` = **(50, 50, 50)** | Uniforme, ok |
| Raíz `Laberinto` | `localScale` = (100, 15, 1) en un hijo de `Componentes` | ⚠️ Distorsiona a todos sus hijos |

### 11.2 Los dos hallazgos

**A. La cámara del avance 1 está calibrada para una vista aérea, no para un humanoide.**

45 unidades de distancia con una bola de 2.5 u de diámetro = cámara a **18× el diámetro del jugador**. Eso no es una cámara en tercera persona: es una vista de laberinto desde arriba. Es exactamente lo que muestra el screenshot del PDF de entrega, y **funciona** para una bola — pero con un humanoide de 1.8 u sería una cámara a 25× su altura: verías el laberinto entero desde un drone, y la animación del personaje sería microscopicamente ilegible.

> **Consecuencia directa:** el offset de cámara hay que pasarlo de `(0, 45, −45)` a algo como **`(0, 2.5, −5)`**, y `suavizado` a decaimiento exponencial (T-S4). Es un cambio de **una línea en la escena**, no una tarea. Pero si se olvida, el juego se ve como el avance 1 con un muñeco en vez de una bola — y eso rompe el 10 % de "movimiento y entradas" y el de "humanoide".

**B. Las raíces con escala no uniforme son un defecto real, y la buena noticia es que arreglarlo es barato.**

`Laberinto` con `localScale = (100, 15, 1)`:
- Deforma a todos sus hijos (los muros y su `MeshCollider` quedan con proporciones alteradas).
- Hace la física impredecible: los `BoxCollider` y `MeshCollider` heredan esa escala.
- Pero **es también la palanca**: si todo el laberinto cuelga de una raíz, **cambiar la escala de esa raíz reescala todo el laberinto de forma coherente, en un solo campo**, en vez de tocar 105 objetos.

### 11.3 El protocolo de medición (10 minutos, en el Editor, Día 2)

Esto NO se puede decidir desde el YAML con exactitud — hay que medirlo en el Editor, en el orden indicado. **Andres lo hace primero, antes de tocar nada.**

1. Seleccionar un **muro** del laberinto → `Inspector → Box Collider → Size` y `Transform → Scale`.
   - Anotar: **altura del muro** y **ancho del corredor** (distancia entre dos muros opuestos).
2. Seleccionar un **hueco de paso** entre dos muros → medir en unidades.
3. **Decidir la escala objetivo** con esta tabla:

   | Si el corredor mide… | Entonces 1 unidad vale | El humanoide va a escala | `CharacterController` |
   |---|---|---|---|
   | ~3–4 u | 1 m | **1.0** (1.8 u = 1.8 m) | height 1.8, radius 0.35, center y 0.9 |
   | ~30–40 u | 0.1 m | **0.1** | height 0.18, radius 0.035, center y 0.09 |
   | ~8–12 u | 0.25 m | **0.25** | height 0.45, radius 0.09, center y 0.22 |

   > ⚠️ **Preferencia: la primera fila.** Trabajar con `CharacterController` de altura 1.8 y radio 0.35 es lo estándar y lo que uno encuentra en cualquier tutorial. Trabajar con height 0.18 es una pesadilla de depuración.
   >
   > Si el corredor mide 30–40 u, la opción no es achicar el humanoide a 0.1: es **achicar el laberinto**. Y como todo cuelga de `Laberinto` con `localScale = (100, 15, 1)`, eso se hace **poniendo un valor uniforme nuevo en ese campo** — por ejemplo `(10, 10, 10)` en lugar de `(100, 15, 1)`.
   >
   > ⚠️ **Cuidado:** cambiar la escala de la raíz **reescala también la posición** de los hijos (en Unity, `worldPos = parentPos + parentScale × localPos`). Por eso hay que mover la raíz a la posición correcta después, o dejar que el Terrain se centre en el laberinto.

4. **Corregir la escala no uniforme** en el mismo paso: poner `(10, 10, 10)` (o el valor que salga de la tabla) en vez de `(100, 15, 1)`. Esto **de una vez** elimina la distorsión y fija la escala del juego.
5. Recién después, Sebastian ajusta el `CharacterController` con los valores de la tabla, y ambos ajustan el offset de cámara a `(0, 2.5, −5)`.

### 11.4 Lo que cambia en el plan por este hallazgo

- **T-A2 pasa de "reubicar y reescalar 105 objetos a mano" a "cambiar 2 campos de escala en 2 raíces"**. De medio día a **una hora**. Es la diferencia entre que el plan sea viable o no con 5 días.
- **T-S3 Fase 2 deja de depender de un reescalado masivo**: Sebastian solo ajusta el `CharacterController` y la cámara.
- **Se agrega al gate del Día 2**: "escala uniforme + escala objetivo decidida" — es lo que desbloquea todo lo demás.
- La niebla (`m_FogDensity: 0.01`) también hay que revisarla: con la cámara a 45 u la niebla era imperceptible; a 2.5 u de altura hay que ajustarla o la visibilidad del laberinto cambia por completo.

---

## 12. Estado al domingo 29 de noviembre e integración de la escena

### 12.1 Qué entró con los commits de Andres (`5e38138`, `9e26385`)

**Bien resuelto y ya incorporado:**

- El rig del humanoide quedó correcto: `animationType: 3` (Humanoid) y `avatarSetup: 1` (Create From This Model). Es lo más difícil de Mixamo y salió bien.
- Los dos materiales del portal con los nombres exactos del contrato: `Portal_Sellado.mat` y `Portal_Activo.mat`. `GoalZone` los consume por nombre.
- La escala de la raíz del laberinto pasó a uniforme, que era el defecto real de §11.2.

**Corregido en esta tanda:**

| Qué estaba mal | Corrección |
|---|---|
| El `.fbx` estaba en `Assets/Animations/` y `Assets/Models/Player/` vacío | Movido a `Assets/Models/Player/` (T-A3). El menú de setup lo busca ahí. |
| Clips con nombres `Walking` y `Fast Run` | Renombrados a `Walk` y `Run`. `FindClip` los encuentra por alias también. |
| `Fast Run.anim` con `m_LoopTime: 0` | Loop activado. El run stutteraba. |
| `New Animator Controller.controller` sin parámetros ni transiciones | Eliminado. Lo regenera el menú 2 con `Speed` / `Grounded` / `Jump`. |
| Sin fuente TMP en el proyecto | Importadas las TMP Essential Resources desde el paquete ugui. |
| `TallerFinalSetup` apuntaba a `Assets/Prefabs/Player/Player.prefab` | El prefab vive en `Assets/Prefabs/Player.prefab`. **El menú 1 nunca funcionó.** |
| El prefab del jugador conservaba la malla de la esfera | Se borra: era un fantasma junto al humanoide. |
| Se borró el skybox y la niebla seguía apagada | Se restauran en la integración. |

### 12.2 El problema de fondo: la integración nunca se ejecutó

La escena entera tenía **3 MonoBehaviours**. No había `GameManager`, ni HUD, ni `GoalZone`, ni `Collectible`, ni prefab de UI, ni clips de audio. Las tareas E4 y E5 de §6.6 nunca se hicieron. Y el commit de Andres entró sobre el Player (borró la instancia del prefab y puso el humanoide suelto en `(296, −2.9, −5)`, escala 2, con un `MeshCollider` vacío), sobre una escena que ya no estaba integrada.

Por eso la integración **no es un extra**: es lo que faltaba.

### 12.3 El menú que integra todo

`Taller Final` en la barra de Unity:

| Menú | Qué hace |
|---|---|
| **1. Reconstruir prefab Player** | Ya existía. Corregido el path del prefab. |
| **2. Crear Animator Controller y diagrama** | Ya existía. Genera `Player.controller` con los tres parámetros y el diagrama Mermaid desde el controller. |
| **3. Corregir cámara e instancia en escena** | Ya existía. |
| **6. Integrar escena completa** | **Nuevo.** Mide el laberinto, lo escala, y coloca y cablea jugador, cristales, portal, `GameManager`, UI, cielo y niebla. Imprime un reporte con todas las medidas. |
| **7. Solo medir y ajustar la escala del laberinto** | **Nuevo.** Solo la medición y el ajuste de escala, sin tocar nada más. |
| **8. Reconstruir el prefab de UI** | **Nuevo.** Genera `Assets/Prefabs/UI/GameHUD.prefab`. |

**Orden:** `6` hace todo solo (incluye el prefab del jugador, el controller y la UI). Si se quiere ver el ajuste de escala por separado, primero `7` y después `6`.

### 12.4 La escala se mide, no se estima

§11.3 decía: *"esto no se puede decidir desde el YAML con exactitud, hay que medirlo en el Editor"*. Eso es exactamente lo que hace el menú 6:

1. Detecta los muros (cajas largas y delgadas) y su raíz común.
2. Mide el **ancho de corredor** con la distancia típica entre muros paralelos.
3. Calcula el factor uniforme para llegar a **3 m de corredor** (la primera fila de la tabla de §11.3: 1 unidad = 1 metro, humanoide a escala 1, `CharacterController` 1.8 / 0.35 / 0.9).
4. Lo aplica sobre la raíz común, de modo que el suelo y las props lo siguen.
5. **Vuelve a medir**. Si el resultado queda fuera de rango, revierte el cambio y lo dice, en vez de damaging la escena.

La última medición sobre el YAML daba un corredor de **~10 u** y muros de **9 u** de alto: el humanoide de 1.8 m era una mota. Ese es el número que había que corregir, y ahora sale de la física, no de la intuición.

### 12.5 Lo que falta y es de Andres

Tres cosas concretas, en este orden:

1. **Las cinco instancias `Cristal_01` a `Cristal_05` dentro del laberinto**, con collider trigger y tag `Cristal`. El script ya las coloca sobre suelo verificado y reparte; si querés que el recorrido obligue a explorar de verdad, mové las que queden demasiado a la vista.
2. **El prefab `Portal`** con su arco y su luz, si el cilindro que genera el script no te gusta. Los dos materiales y el `GoalZone` ya están.
3. **El `PuntoInicio`**: el spawn lo elige el script como el punto con más holgura junto al borde del laberinto. Si sabés cuál es la entrada de verdad, decilo y se ajusta a mano en un segundo.

También sigue pendiente **T-A6** (niebla, iluminación y materiales coherentes) y **T-A7** (props). Con la entrega del martes, T-A7 es lo primero que se recorta.

---

*Documento generado el 2026-11-24 sobre el commit `481714e` (avance 1). Las 10 decisiones (D1–D9 + D1b) están cerradas. Cronograma comprimido a **5 días** (revisado el 2026-11-26, con el código de gameplay completo y compilando). Rama `feature/taller-final`.*
