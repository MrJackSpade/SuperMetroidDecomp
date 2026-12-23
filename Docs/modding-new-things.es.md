# Añadir cosas al juego

[English](modding-new-things.md) · **Español**

[Cómo se hacen los mods](making-mods.es.md) es por donde se empieza. [Crear mods](modding.es.md) explica qué es un mod, cómo se ponen sus archivos sobre los del juego y cómo se publica. Esta guía
trata de lo que un mod añade: enemigos, objetos, salas, reglas y código. Necesita la versión 2.1.0 del juego o una posterior.

El mod **Example** del proyecto ([`Tests/TestFixtures/example-mod/example/Release`](../Tests/TestFixtures/example-mod/example/Release)), guardado con las comprobaciones del juego y que no
se ofrece a nadie, hace cada una de las cosas de esta guía, con comentarios (en inglés). Su carpeta es el mejor punto de partida.

Casi todo son datos, sin código. Prueba primero con datos: es más corto, y no puede colgarse ni fallar durante el juego.

## Definiciones: qué es una cosa

Una definición es un archivo de datos que dice qué es una cosa. La ruta del archivo es el nombre de la cosa: lo que la coloca,
la suelta o la dispara nombra esa ruta. Un archivo nuevo es una cosa nueva.

Una definición nombra la `scene` del tipo del que está hecha, y da los valores de ese tipo. La forma más corta de crear una es
hacerla a partir de otra y escribir solo lo que cambia:

```json
// enemies/tough_multiviola.json
{
  "made_from": "enemies/multiviola.json",
  "health": 200,
  "contact_damage": 10
}
```

- Lo que está hecho (`made_from`) a partir de otro archivo tiene todo lo que tiene ese, con sus propios valores encima, a
  cualquier profundidad.
- Un valor dado como `null` se quita: el archivo nuevo no lo tiene.
- Cualquier archivo de datos puede hacerse a partir de otro: una sala, un disparo, un bloque.

Las definiciones del juego están en sus recursos (`enemies/`, `bosses/`, `items/`, `objects/`, `blocks/`, ...) y en
[`godot/game/world`](../godot/game/world) del proyecto, que quedan debajo de ellos.

## Objetos y habilidades

Un objeto (`items/<nombre>.json`) da a Samus una pieza de equipo por su nombre. Lo que ese equipo le permite hacer está en
`equipment.json`, como **habilidades**:

```json
// items/my_boots.json
{ "made_from": "items/hi_jump_boots.json", "name": "my_boots", "grants_equipment": "my_boots", "message": "my_boots" }

// equipment.json
{ "equipment": { "my_boots": { "grants": { "high_jump": true, "screw_attack": true } } } }
```

Las palabras del mensaje son `my_boots_title` y `my_boots_description`, en `languages/`. Una palabra que un mod añade se da en
todos los idiomas del juego; el juego avisa si falta en alguno.

[Cada habilidad](mod-api/names.md#abilities), con lo que hace, está en la referencia (en inglés).

## Salas

Una sala es el archivo `rooms/<área>/<sala>.room`. Es JSON: los ajustes de la sala, y `things`, todo lo que hay en ella, cada
cosa con su propio nombre.

```json
{
  "area": "crateria",
  "map_cell": [46, 1],
  "map_cells": [[0, 0]],
  "versions": { "otherwise": { "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json", "screens": [2] } },
  "things": {
    "Terrain": { "kind": "terrain", "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json", "lit_through": ["tiles/clear.png"] },
    "TunnelLength": { "definition": "objects/crateria_tunnel_length.json", "at": [0, 96] },
    "TunnelLength2": { "definition": "objects/crateria_tunnel_length.json", "at": [128, 96] },
    "Guard": { "definition": "enemies/tough_multiviola.json", "at": [176, 120] }
  }
}
```

- El diseño de una sala son sus bloques: qué es sólido, y la imagen de cada uno. Una cosa que está en la sala y solo se ve, como
  los dos tramos de túnel de aquí, una estatua o una lámpara, se coloca aparte, y los bloques donde está muestran la imagen
  transparente, `tiles/clear.png`. Con `lit_through`, la luz cae sobre esos bloques como sobre una cosa y no como sobre roca. Los
  bloques de una cosa de cristal, como el tubo de Maridia, muestran `tiles/clear_glass.png`, igual de transparente, que la sala
  nombra en `light_passes`: la luz los atraviesa. Una sala de un mod que usa el diseño de una del juego coloca también esas
  cosas, como hace el archivo de esa sala.
- El tubo en que está la tapa de una puerta es una de esas cosas, una sola imagen girada hacia donde mira:
  `objects/doorway_left.json`, `doorway_right.json`, `doorway_up.json` y `doorway_down.json`, y `tunnel_doorway_left.json` y
  `tunnel_doorway_right.json` en los extremos de los túneles de Maridia. Se coloca antes que la tapa, para que la tapa se dibuje
  encima. `at` es su esquina superior izquierda si mira a la izquierda o hacia arriba, la superior derecha si mira a la derecha y
  la inferior izquierda si mira hacia abajo. Con `doorway_of`, el nombre de una puerta, desaparece cuando un mundo dispuesto de
  nuevo no lleva esa puerta a ninguna parte y la tapia. Su imagen lleva el nombre de su coloración, como la de una tapa (más
  abajo): `objects/doorway/{colouring:doorway}/doorway.png`, `plain` en todos los conjuntos menos `crocomire`. Una sala de un mod,
  de un conjunto en que ninguna sala del juego tiene ese tubo, da a ese conjunto su coloración de `doorway`. Lo mismo vale para el
  Chozo sentado con un objeto en la mano, `objects/seated_chozo.json` y `seated_chozo_mirrored.json`, cuya coloración es la de
  `seated_chozo`: `brinstar` en los dos conjuntos de Brinstar.
- La máquina en la que se posa la plataforma de un ascensor también es una cosa así, `objects/elevator_frame.json`, cuyos
  chispazos y luces iluminan la sala. `at` es su esquina superior izquierda, 32 píxeles a la izquierda del centro del ascensor y
  a la altura de la parte superior de los bloques de su `rests_on`. Su coloración es la de `elevator_frame`:
  `brinstar_and_tourian` en los dos conjuntos de Brinstar y en `tourian`, y en `heated_norfair`, `unheated_norfair` y
  `sandless_maridia` el nombre del propio conjunto.
- Una cosa está hecha de su `definition`, o es de un `kind` de los que forman una sala: `terrain`, `standard_door`, `entry_point`,
  `trigger`, `backdrop`, `liquid`, `camera_zone`, `scripted_sequence` y los demás. Mira en las salas del juego cómo se usa cada
  uno.
- `at` es su lugar, en píxeles desde la esquina superior izquierda de la sala. Todo lo demás es un ajuste suyo.
- `present_when` es una [condición](#condiciones): la cosa solo está cuando se cumple.
- Algunas cosas ponen otras a su lado, que el archivo de la sala no coloca. Una estación de guardado
  (`objects/save_station.json`) pone el `entry_point` en que se reanuda una partida guardada en ella, con el nombre que da su
  `resumes_at`. Un ascensor (`objects/elevator.json`) pone la `door` de su hueco, con el nombre que da `way_out`, que lleva al
  ascensor que `leads_to_exit` nombra en `leads_to_room`, y el `entry_point` en que empieza el juego sobre él, con el nombre que
  da `begins_at`; sube, o baja con `goes_down`, desde los bloques en que descansa (`rests_on`), y `arrives_at_y` es donde
  empiezan los viajes que entran en la sala. La puerta queda 24 píxeles por encima de esa altura en uno que sube, y 80 en uno
  que baja. Un objeto con `"in_ball": true` pone la bola Chozo en que está, que permanece con él hasta que se recoge, o, si se da
  la condición `ball_when`, solo mientras se cumple y el objeto no se ha recogido.
  Una compuerta (`objects/gate.json`) pone el interruptor que la abre y la cierra, que está mientras está la compuerta:
  `switch_colour` dice su color, `"blue"` si no se da ninguno, `"red"`, `"green"` o `"yellow"`, y `switch_side` el lado de la
  compuerta en que está, `"left"` si no se da ninguno, o `"right"`. Todo interruptor es `objects/gate_switch.json`, cuyo
  `colours` dice de cada color los impactos que lo activan (`damaged_by`, y `damaged_by_on_right` si los del lado derecho son
  otros) y el sonido de uno que rechaza (`refused_sound`).
  Un `room_heat` pone todo el calor de una sala caliente: lo que quema a Samus, el pulso de los colores de la roca y su
  brillo, y el temblor del aire (`heat_shimmer`), todo ello mientras se cumple el `present_when` del propio calor. Un
  `room_liquid` es un `liquid` que pone lo que se le pide: `water_look`, el look propio del juego para el agua (`real_water`);
  `boiling_look`, el de la lava y el ácido (`boiling_liquid`); `waves_backdrop`, la ondulación de lo que hay detrás de la sala;
  `quakes`, el temblor de la sala al moverse la lava o el ácido, `"rumbling"` (se oye) o `"silent"` (no se oye); y `bubbles`,
  el burbujeo de la lava. Cada cosa está mientras está el líquido. La que necesita una condición propia se coloca aparte, por
  su clase.
- Una `standard_door` es una puerta entera, una sola entrada: su salida y la tapa que la cierra. `at` es la esquina superior izquierda
  de su hueco, en el borde de la sala; `facing` es hacia donde mira, hacia dentro de la sala (`"right"` si no se da nada, `"left"`,
  `"up"` o `"down"`); `way_out` da nombre a su salida, a la que lleva otra puerta; y ella lleva a la salida que `leads_to_exit` nombra
  en `leads_to_room`. Sus tapas son sus `parts`, cada una un `door_cap` con su nombre, con su `colour` (`"blue"` si no se da ninguno,
  `"red"`, `"green"`, `"yellow"`, `"grey"` o `"eye"`), la condición que mantiene cerrada una gris hasta que se cumple
  (`held_shut_by`), y el nombre con que se recuerda una vez abierta (`remembered_as`). En una puerta con varias, cada una está
  según su propio `present_when`. Una sin ninguna dice `"no_cap": true`. Cada tapa se cierra detrás de Samus cuando entra por la
  puerta, salvo una con `"closes_behind": false`. Está a un bloque del hueco en una pared
  lateral y a dos en un suelo o un techo, o a los píxeles que dice su `distance`, y va justo detrás de su puerta entre las cosas de
  la sala, o detrás de la que nombra su `after`. Con `"way_out_beside": true`, la salida de la puerta va justo detrás de la puerta, y
  no entre las salidas de la sala según su nombre:

  ```json
  "DoorToMyHall": {
    "kind": "standard_door", "at": [240, 96], "facing": "left", "way_out": "ToMyHall",
    "leads_to_room": "rooms/crateria/my_hall.room", "leads_to_exit": "ToLandingSiteFromHall",
    "parts": { "RedCap": { "kind": "door_cap", "colour": "red", "remembered_as": "my_red_door" } }
  }
  ```

  Las puertas de la estación Ceres son la `ceres_door`, cuyo `sliding_door` da nombre a lo que la cierra. Una salida sin puerta,
  como una caída por la arena, es una `door`: una región de un tamaño (`size`), que se cruza hacia donde dice `travel`.
- La tapa de una puerta, una compuerta, un objeto y la bola en que está un objeto se dibujan con el conjunto
  de gráficos de la sala (el `graphics` de su diseño), y solo tienen imágenes en los conjuntos en que las salas del juego los
  muestran: una tapa, donde una sala del conjunto tiene alguna; una gris, donde una sala del conjunto tiene una gris;
  todos los objetos, en cada conjunto de una sala que tenga alguno. Una tapa está dibujada una vez, mirando a la izquierda, y
  sus líneas de tiempo la muestran girada (`turn`) hacia los demás lados. El interruptor de una compuerta es una imagen
  por cada color (`objects/gate/brinstar/switch_blue.png`), dibujado como está a la izquierda de la compuerta, y se muestra invertido a la derecha.
  Una compuerta es su caja (`housing.png`, y `housing_lit.png` mientras se mueve) y su columna (`objects/gate/column.png`, la
  misma en todos los conjuntos), que se desliza por detrás. La caja llega hasta el interruptor, en el lado que dice `switch_side`.
  `pictures.json`, en los recursos, lista los nombres que hay, como `objects/door_cap/plain/red_closed.png`. Poner una de estas cosas en una sala de cualquier otro
  conjunto es un error que nombra la imagen que falta, salvo que el mod dé [imágenes](modding.es.md#imágenes) a esos
  nombres. También lo es mostrar allí el mensaje de un objeto con MODERN BANNERS activado, que enseña el objeto con él.
  Varios conjuntos dibujan una tapa, la caja de una compuerta o su interruptor con los mismos colores, así que sus
  imágenes están en una carpeta con el nombre de la coloración y no del conjunto. Cada conjunto dice cuál muestra en
  `tiles/<conjunto>/colourings.json`, como `{ "colourings": { "red_cap": "plain" } }`, y una definición nombra esa carpeta por
  la cosa: `objects/door_cap/{colouring:red_cap}/red_closed.png`. Las cosas son `blue_cap`, `red_cap`, `green_cap`,
  `yellow_cap`, `grey_cap`, `open_cap` (el hueco de cualquier tapa abierta), `gate_housing`, `blue_gate_switch`,
  `red_gate_switch`, `green_gate_switch` y `yellow_gate_switch`. Un mod con una de ellas en una sala de otro conjunto da ese
  archivo para el conjunto, con una coloración para cada cosa que se muestre allí: una tapa muestra también `blue_cap` y
  `open_cap`.
- Varios conjuntos dibujan un objeto o una bola con los mismos colores, y muestran una sola imagen, en una
  carpeta con el nombre del colorido: `items/old_crateria/bombs_primary.png`. Una ruta la nombra con la cosa en lugar de la
  carpeta, `items/{colouring:item}/bombs_primary.png`, y cada conjunto dice en `tiles/<conjunto>/colourings.json` qué colorido
  muestra de `item` e `item_shell`, y de `plasma_beam`, `wave_beam`, `ice_beam_primary`,
  `ice_beam_alternate`, `xray_scope_primary` y `xray_scope_alternate`, que algunos conjuntos dibujan de otro modo que los demás
  objetos. Un mod que pone una de estas cosas en una sala de otro conjunto da allí a ese conjunto su colorido. Lo que todos los
  conjuntos dibujan igual no tiene esa carpeta y se ve en cualquiera: las Hi-Jump Boots, la Morph Ball, el estallido de
  una bola y una estación.

**Para cambiar una sala,** da el mismo archivo solo con lo que cambia. Un nombre nuevo añade una cosa, un ajuste la cambia, y
`null` la quita:

```json
// rooms/crateria/landing_site.room
{ "things": {
  "DoorToCrateriaTube": { "leads_to_room": "rooms/crateria/my_hall.room", "leads_to_exit": "ToLandingSiteFromHall" },
  "Guard": { "definition": "enemies/tough_multiviola.json", "at": [1400, 1100] }
} }
```

**Enemigos que ninguna sala coloca.** Un Stoke, un Crocomire en miniatura que el cartucho tiene y nunca usa, está en el juego para
que los mods lo coloquen, y no está en ninguna de sus salas. Se coloca como cualquier otro enemigo, por su definición,
`enemies/stoke.json`:

```json
"Stoke": { "definition": "enemies/stoke.json", "at": [400, 216], "starts_facing": "right", "speed": 0.5 }
```

- Camina a su velocidad (`speed`), en píxeles por actualización, y se da la vuelta en las paredes y donde acaba el suelo. De vez en
  cuando, al azar, se para y escupe una bola de fuego hacia donde mira, que atraviesa las paredes.
- No cae: colócalo de pie sobre bloques enteros, con su centro 8 píxeles por encima de ellos. Una cuesta no es suelo para él, y en ella
  se da la vuelta como en un borde.
- Lo que hace es lo del cartucho, con sus fallos: cuando se da la vuelta y escupe en la misma actualización, primero escupe y sigue
  hacia donde iba, contra la pared o más allá del borde, antes de darse la vuelta.

Un Bang es otro: una esfera flotante que crece con cada disparo que le da, cinco tamaños en total, y luego estalla. Su definición
es `enemies/bang.json`:

```json
"Bang": { "definition": "enemies/bang.json", "at": [400, 120], "maximum_speed": 3.99609375, "acceleration_interval": 5 }
```

- Va flotando hacia donde estaba Samus, a través de las paredes, y vuelve a apuntar cuando ella se aparta mucho de su línea.
  `maximum_speed` es donde deja de ganar velocidad, en píxeles por actualización, de la que avanza casi la mitad; las ocho del
  cartucho son una 256.ª parte de píxel menos que 3, 4, 5 y así hasta 10. Gana velocidad cada `acceleration_interval`
  actualizaciones, de 4 a 16 en el cartucho.
- Con `"chases": false` se queda donde se coloca, y los disparos no lo empujan.
- Ningún disparo le hace daño, y todos se gastan en él. Un disparo que le da mientras aún crece lo lleva directamente al tamaño
  siguiente. Las Power Bombs y el cuerpo de Samus no le hacen nada.
- Al estallar dispara hacia Samus un tiro cargado de los rayos que ella lleva activos, con todo el daño que le hicieron
  los disparos que lo hicieron crecer. El tiro es de ella: ocupa uno de los lugares de sus disparos y le hace daño. Si
  todos esos lugares están ocupados, no dispara.

Un Reflec es un espejo que se queda donde se coloca y desvía los disparos de Samus. Su definición es `enemies/reflec.json`:

```json
"Reflec": { "definition": "enemies/reflec.json", "at": [400, 120], "faces": "up_left" }
```

- `faces`, hacia dónde mira, es `left`, `up_left`, `up`, `up_right`, `right`, `down_right`, `down` o `down_left`. Un rayo, un misil o
  un supermisil sigue como lo manda un espejo puesto a lo largo de su cara, venga del lado que venga: uno que mira hacia `up_left`
  manda recto hacia arriba un disparo horizontal que le llega por la izquierda.
- Un disparo que vuela a lo largo de su cara no hace nada. Nada le hace daño, y Samus lo atraviesa sin daño.
- El estallido de una bomba sale hacia la derecha si mira hacia `up_left` o `down_right`, y hacia abajo si mira hacia `up` o
  `down`. Vuela durante 18 actualizaciones, hace a los enemigos el daño de la bomba y nunca hace daño a Samus. Si mira hacia
  otro lado, no hace nada.
- Después de cada disparo que le llega, los de las diez actualizaciones siguientes pasan de largo.
- Un disparo desviado también hace daño a Samus, aunque un golpe acabe de dejarla a salvo, pero no durante un instante
  después de que ella dispare.

Una criatura boca es una bola flotante que es casi toda boca. El cartucho tiene sus imágenes, entre las de Mother Brain, y nada de
lo que hace, así que todo eso es inventado aquí. Su definición es `enemies/mouth_creature.json`:

```json
"Mouth": { "definition": "enemies/mouth_creature.json", "at": [400, 120] }
```

- Va flotando hacia donde estaba Samus como un Bang, a través de las paredes, y vuelve a apuntar cuando ella se aparta mucho de su línea.
- Tiene la boca entreabierta a menos de 96 píxeles de ella y abierta del todo a menos de 48. Si la toca con la boca abierta del todo
  la muerde, con 40 de daño, y retrocede un poco antes de volver.
- Tiene 200 de salud, y los disparos le hacen daño como a un enemigo corriente.
- Cómo se mueve y cuándo abre la boca son valores de su archivo de datos, como `maximum_speed`, `acceleration_interval`,
  `part_open_within`, `wide_open_within`, `draw_back_speed` y `draw_back_updates`: cámbialos ahí, o en una definición tuya.

Shaktool, que está en una sala del juego, tiene un ataque que nunca hace, como el del cartucho. Una sala puede hacer que lo haga, con
`"attacks": true`:

```json
"Shaktool": { "definition": "enemies/shaktool.json", "at": [400, 120], "attacks": true }
```

- En una de cada 32 actualizaciones mientras su cadena se enrosca, al azar, se para durante 576 actualizaciones, retrocede y dispara
  tres orbes hacia donde apunta su cabeza. El primero hace daño a Samus y desaparece en la primera pared que encuentra; los dos que
  van detrás no hacen daño a nadie y desaparecen con él.
- Para que lo haga el del propio juego, cambia su sala y dale ese ajuste.

**Los nombres son de todo el mundo del juego.** El nombre de un punto de entrada, y aquello como lo que se recuerda una cosa
(`remembered_as`: un objeto cogido, una puerta abierta), son de una sola cosa en todo el mundo. Una salida lleva a otra que
exista.

### Editar salas en Godot

Las salas se abren como escenas en el editor de Godot, donde ves y mueves lo que hay en ellas.

Necesitas:

1. Este repositorio, preparado como dice [su guía](../godot/README.md) (en inglés): Godot 4.7.2 en su versión .NET, el SDK de
   .NET, y los recursos hechos con tu propia ROM.
2. El proyecto abierto en Godot y compilado una vez. El complemento **Rooms** ya está activado.

Después, en el menú **Project > Tools**:

- **Rooms: edit a mod's...** pide la carpeta de tu mod, o la de una de sus opciones. Desde entonces las salas se abren con tu
  mod puesto encima, y guardar una escribe en esa carpeta solo lo que cambia. Una sala que solo tiene tu mod se guarda entera.
- **Rooms: open by name...** abre una sala por su ruta, como `rooms/crateria/landing_site.room`. Una sala nueva empieza como un
  archivo escrito a mano: bastan unas líneas para abrirla.
- **Rooms: edit the game's** vuelve a las salas del juego.

Lo que el archivo de una sala no puede guardar, como una luz propia de Godot, se rechaza al guardar, y se nombra.

## Condiciones

Las condiciones dicen cuándo se cumple algo: cuándo está una cosa, cuándo actúa una regla, cuándo se responde una decisión.

```json
{ "fact_recorded": "zebes_awake" }
{ "all": [ { "player_collected": "bombs" }, { "none": [ { "room_has_no_enemies": true } ] } ] }
```

[Cada condición](mod-api/names.md#conditions), con cuándo se cumple, está en la referencia (en inglés). A la que no trata de nada con nombre
se le da `true`, y a `all`, `any` y `none` una lista de condiciones.

## Decisiones: reglas del juego

El juego se hace algunas preguntas sobre sus reglas, cada una con su nombre, y responde que no salvo que un mod responda.
`decisions.json` las responde:

```json
{
  "quick_morph": true,
  "landing_holds_still": { "when": { "player_collected": "gravity_suit" }, "answer": true },
  "backflip": { "code": "code/backflip.luau" }
}
```

[Cada decisión](mod-api/names.md#decisions), con lo que quiere decir que sí, está en la referencia (en inglés).

## Momentos: qué sigue a algo

Una regla dice qué sigue cuando pasa algo. `rules.json` tiene reglas para todas las salas, cada una con su nombre; el archivo de
una sala tiene las de esa sala, en `rules`.

```json
{
  "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" }
}
```

Una regla da a qué responde, `on`: [un momento](mod-api/names.md#moments); de quién ha de ser, `by`, y cuándo, `when`, si importa; y lo
que sigue. [Todo lo que puede dar una regla](mod-api/rooms.md#momentrule) está en la referencia (en inglés).

Una regla hace cada cosa que da, en este orden, al momento.

El código puede responder a los momentos de todas las salas sin ninguna regla:
[Código que responde a momentos](#código-que-responde-a-momentos).

## Dónde empieza una partida nueva

`menus/new_game.json` dice dónde empieza una partida nueva: la sala, `room`, y su punto de entrada, `entry_point`; si antes se
ve la introducción, `opening`; y si se guarda primero, `saved_first`, y se muestra el mapa de dónde se guardó antes de jugar
nada, para un punto de entrada que ese mapa marque. Un mod con un mundo propio empieza en él:

```json
{ "opening": false, "room": "rooms/crateria/my_hall.room", "entry_point": "InMyHall" }
```

## Cifras, y paneles propios en la página del equipo

Las palabras de la pantalla de pausa pueden escribir [las cifras](mod-api/names.md#figures) de la partida hasta entonces, cada
una por su nombre entre llaves: `"my_time": "{play_hours}:{play_minutes}"`, en `languages/`. También las del tiempo del final,
cuyas palabras nombra `cinematics/ending.json`.

Un panel es una imagen, si la quieres, y palabras, puestas en la página del equipo con un nombre tuyo. Los paneles de otros
mods se ponen a su lado:

```json
// pause/pause.json
{ "equipment": { "panels": { "my_time": {
  "x": 160, "y": 47, "picture": "pause/my_box.png",
  "words": [{ "x": 16, "y": 8, "words": "my_time", "lettering": "pause/equipment_figures.json", "centred": false }]
} } } }
```

`lettering` es el archivo de datos de las letras con que se escriben las palabras. `pause/equipment_figures.json` tiene las cifras y `.`,
`:` y `%`, y ninguna letra; los títulos de la página usan `lettering/cut_13.json`. Para tener letras propias, da un archivo de fuente y un
archivo de datos que lo nombre:

```json
// pause/my_letters.json
{ "font": "pause/my_letters.ttf", "size": 8, "colours": ["ffffff"], "cell": { "width": 8, "height": 8 } }
```

[Crear mods](modding.es.md#fuentes) dice qué es cada valor, y cómo reemplaza un mod las fuentes del propio juego.

Los controles de la página, `controls`, van cada uno por el equipo que activa, así que un mod mueve uno por su nombre.

## Código

Lo que los datos no pueden decir, lo puede el código. El código es [Luau](https://luau.org/getstarted), en archivos que acaban en
`.luau`. Un mod que lo tiene dice en su manifiesto para qué versión de lo que el juego ofrece está escrito: `"api": 1`.

Un archivo de código devuelve una tabla de funciones. El juego llama a cada una por su nombre, y la que falte hace lo que hace el
juego:

```lua
--!strict
local Boss = {}

function Boss.on_enter_room(self)
	self.rest = 0
	self:play("flying")
end

function Boss.behave(self)
	if self:move_across(if self:facing() == "left" then -1.5 else 1.5) then
		self:turn_round()
	end
	self.rest += 1
	if self.rest == 90 then
		self.rest = 0
		local x, y = self:position()
		self:fire("flame", x, y, 0, 2)
	end
end

return Boss
```

- `self` es la cosa. Lo que el juego ofrece de ella se llama con dos puntos, `self:position()`. Lo tuyo lo guardas en sus campos,
  `self.rest`.
- Una cosa del juego, como la sala (`self:room()`) o Samus (`self:room():player()`), es siempre la misma cuando la pides otra vez.
  Usar una que ya no está, como un enemigo muerto, es un error.
- El toque de un enemigo hace el `contact_damage` de sus datos, salvo que su código dé `on_touching_player`: entonces hace lo que
  este diga, como `self:strike_player(20)` solo mientras salta.
- `poses` en una definición son formas con nombre, cada una con los `colliders` de esa forma. `self:take_pose("curled")` toma una.
- Un golpe dice de dónde vino: `on_hurt(self, damage, kinds, from_x, from_y, part)`. Ambos son nil si no vino de ningún lugar.
- Lo que dispara tu enemigo nunca se rechaza. Los enemigos del juego comparten 18 lugares en una sala para lo que lanzan; los tuyos
  no ocupan ninguno.
- Las distancias van en píxeles y los tiempos en actualizaciones, sesenta por segundo. Hacia la derecha y hacia abajo es más.

**[La referencia](mod-api/README.md)** (en inglés) tiene cada función que el juego ofrece y pide, cada archivo y valor, y cada nombre. Para un editor que
compruebe Luau, sus tipos están en [`mod-api/mods.d.luau`](mod-api/mods.d.luau).

### Dónde va el código

| Para hacer | Da |
| --- | --- |
| un enemigo, un jefe | una definición con `"scene": "res://engine/mods/scripted_enemy.tscn"` y `"code"`; su energía, reacciones, lo que suelta, animaciones, colisiones y disparos son datos, como los de cualquier enemigo |
| un disparo | `"code"` en el disparo, en lugar de `"scene"` |
| una cosa de una sala | una definición con `"scene": "res://engine/mods/scripted_object.tscn"` y `"code"` |
| una secuencia de una sala | una cosa de `"kind": "scripted_sequence"` con `"code_file"`, a la que un disparador, una regla u otro código dice `start` |
| un estado de Samus | un archivo de código, en el que otro código la pone: `player:enter_state("code/lifted.luau")` |
| una respuesta a una decisión | `{ "code": "..." }` en `decisions.json`: la función con el nombre de la decisión recibe la sala y la respuesta que habría tenido, y devuelve true o false |
| una respuesta a un momento | `"runs"` en una regla: la función `on_` y el nombre del momento recibe la sala y de quién fue |
| respuestas a los momentos de todas las salas | `code/events.luau`, que nada nombra. [Código que responde a momentos](#código-que-responde-a-momentos) |
| una forma de jugar | `modes/<nombre>.json`, `{ "name", "description", "code" }`: se ofrece al empezar una partida, tras la dificultad. [Una forma de jugar](#una-forma-de-jugar) |
| una página propia | `pages/<nombre>.json`, `{ "name", "code" }`: se abre desde la página de tu mod |
| una forma de usar los controles | `controls/<nombre>.json` y su código al lado: [Controles](#controles) |

Los `"numbers"` de una definición son para su código: `self:number("speed")` da uno, y así otra definición puede usar el mismo
código con otros números.

### Código que responde a momentos

Desde la versión 2.2.0 del juego, el archivo `code/events.luau` se ejecuta porque tu mod, o la opción que lo tiene, está activado.
Cada vez que ocurre [un momento](mod-api/names.md#moments), en cualquier sala, su función `on_` y el nombre del momento recibe la
sala, y después cada nombre que una regla podría dar en `by`:

```lua
--!strict
local Events = {}

function Events.on_item_collected(room, name, definition)
	if name == "my_hall_boots" then
		room:tell("MyGate", "open")
	end
end

function Events.on_trigger_entered(room, name)
	if name == "MyThreshold" and not room:has_fact("my_mod_warned") then
		room:record_fact("my_mod_warned")
		room:tell("MyWarning", "start")
	end
end

return Events
```

- Se llama a la función de cada mod, y la última es la del mod puesto sobre los demás: ninguna ocupa el lugar de otra. También se
  avisa de los objetos y disparadores del propio juego. Así que mira primero si el nombre es uno de los tuyos, y da a los tuyos
  nombres que no use ningún otro mod.
- Un objeto viene con el nombre con que se recuerda su lugar (`remembered_as`), y después con su definición. Un disparador, con su
  nombre en la sala.
- `on_trigger_entered` se llama una vez cada vez que Samus entra en un disparador, si se cumple su `only_when`, cuando lo tiene. No
  se vuelve a llamar hasta que ha salido y ha vuelto a entrar.

Para marcar una zona, coloca un `trigger` con un `size` y sin `target`. En una sala del juego, da solo eso:

```json
// rooms/crateria/landing_site.room
{ "things": { "MyThreshold": { "kind": "trigger", "at": [1200, 1100], "size": [32, 96] } } }
```

### Una forma de jugar

Una forma de jugar tiene la pantalla desde que se elige hasta que empieza una partida. Su código puede escribir en una pantalla
negra (`self:write`), o añadir filas con el aspecto de los menús del juego como lo hace una página tuya (`self:add_row`,
`self:set_value`, `self:say`, y se le devuelven `on_chosen` y `on_moved_to`), con BACK debajo; `self:words("menu_back")` da las
palabras del juego, o las de tu mod de su carpeta `languages`, en el idioma del jugador.

Puede leer los archivos de datos del contenido como tablas (`self:read_data("mi_forma/ajustes.json")`), el mundo como lo dan sus
salas (`self:world()`: sus salas, salidas, lugares de objetos y tipos de objeto) y el azar de una semilla
(`self:random(semilla):below(6)`). Un trabajo largo es una tarea, que corre fuera del hilo del juego:
`self:run_job(Module.make, ajustes)` ejecuta `Module.make(worker, ajustes)` en un estado del código propio, donde `worker` lee
datos, el mundo y el azar como la forma de jugar, y dice cuánto ha trabajado la tarea (`worker:seconds_spent()`); la forma de
jugar pregunta `job:is_done()` en sus actualizaciones y toma `job:result()`. El juego sigue mientras una tarea trabaja, y salir
de la forma de jugar detiene sus tareas. La función de una tarea es una que su archivo devuelve. Números, booleanos, texto y tablas de ellos pasan a ella y de vuelta.

Empieza su partida con `self:begin_game(room, entry_point, layout)`. La disposición, que puede faltar, dispone el mundo de nuevo:
adónde lleva cada salida, qué hay en cada lugar donde hay un objeto, dónde está cada sala en los mapas, y qué hay en las
salidas, los objetivos y la huida. Es todo lo que el juego lee de ella: el juego nunca llama al código. `self:begin_new_game()`
empieza en cambio el juego mismo, con su introducción. El mod Randomizer del propio proyecto es una.

### Controles

Un esquema de control convierte lo que el jugador pulsa en lo que quiere hacer. Se ofrece junto a CLASSIC y MODERN como STYLE en
AJUSTES, CONTROLS, o, para una pantalla táctil, como SCHEME. Sus datos, `controls/<nombre>.json`, dicen qué entradas tiene, que es a
lo que el jugador asigna botones:

```json
{
  "name": "AIM LOCK",
  "for": "physical",
  "code": "controls/aim_lock.luau",
  "inputs": {
    "left": { "name": "mapping_left" },
    "right": { "name": "mapping_right" },
    "up": { "name": "mapping_up" },
    "aim_lock": { "name": "AIM LOCK", "buttons": ["key:F", "pad:9"] }
  }
}
```

Su código da una función, `step`, que se llama una vez por actualización con lo que hace cada entrada, Samus tal como está, y los
ajustes de los controles del jugador. Devuelve [intenciones](mod-api/names.md#intents):

```lua
--!strict
local Scheme = {}

function Scheme.step(self, inputs, situation, configuration)
	return {
		left = inputs.left,
		right = inputs.right,
		up = inputs.up,
		stand_still = inputs.aim_lock,
	}
end

return Scheme
```

- `inputs.left.held` dice si está pulsada, e `inputs.left.pressed` si se pulsó en esta actualización. Pasa una entrada tal cual, o
  da `true` o `false`. Una intención que no das no se pide.
- `situation` es Samus tal como está: su estado, `state` (`"standing"`, `"crouching"`, `"spin_jumping"` y los demás), `form`, `aim`,
  `facing`, si está en el suelo (`on_ground`), en manos de otro (`in_anothers_hands`) o en carrera a toda velocidad (`boosting`), si
  puede gatear (`may_crawl`), el objeto en la mano (`in_hand`), si gira hacia una pared a su alcance (`spins_toward_wall`), y si el
  juego va como el cartucho (`held_to_cartridge`). `configuration` son los ajustes de los controles del jugador: `control_style`,
  `auto_run`, `moonwalk` y los demás. Di lo que el jugador quiere; el juego lo convierte en lo que hace Samus como hace con sus
  propios esquemas, y ella lo hace.
- Algunas intenciones dicen cómo se juega y no piden nada por sí mismas, como `auto_run`, con la que corre sin pulsar ningún botón,
  y `no_moonwalk`. Da `true` mientras deba ser así. Una que no das es la del jugador: AUTO RUN y MOONWALK.
- Una entrada con el nombre de una del juego (`left`, `jump`, `missile`) empieza en los botones que el jugador tiene para ella. Un
  `name` puede ser el nombre de unas palabras del juego, que están en todos los idiomas, o las palabras mismas.
- Para una pantalla táctil, `"for": "touch"`, no des `buttons`, sino dónde va cada entrada, en `screen`:
  `"jump": { "corner": "bottom_right", "at": { "x": 34, "y": 52 }, "size": 66 }`. Una de `"kind": "stick"` dice cuánto se inclina,
  `inputs.move.x` y `.y`, de -1 a 1. Ahí está cada una al principio: el jugador puede moverla y cambiar su tamaño, en DISPOSICIÓN, en
  la página TÁCTIL.
- Un esquema con entradas llamadas `menu_up`, `menu_down`, `menu_left`, `menu_right`, `confirm` y `cancel`, todas ellas, maneja
  también los menús. Uno sin ninguna deja los menús al juego.
- Las palabras `<objeto>_controls_<nombre>`, como `missile_tank_controls_aim_lock`, dicen en el mensaje de un objeto cómo se usa con
  tu esquema.
- Todo lo de un esquema va en `controls/`, que nada más de tu mod puede usar. No cambia el juego, y TAS SYNC se juega
  con CLASSIC.

El mod GBA del propio proyecto ([`Mods/gba`](../Mods/gba)) es uno completo.

### Sonidos propios

Un sonido es un archivo Ogg Vorbis, `sounds/<nombre>.ogg`, y el código lo hace sonar por ese nombre: `self:sound("my_jump")`. Tus
sonidos distintos suenan a la vez, y el mismo pedido otra vez empieza de nuevo. Callan al pasar una puerta, al pausar el juego o al
mostrarse un mensaje.

Un nombre que empieza por `samus_`, `enemy_` o `room_` es de una de las tres bibliotecas del juego, de cada una de las cuales suena
un solo sonido a la vez, como en el cartucho: uno nuevo corta el anterior.

### Lo que el código no puede hacer

- No llega a archivos, ni a la red, ni al reloj, ni a otro mod. Un archivo puede hacer `require` de otro archivo del código
  de tu mod por su ruta, `require("code/shared.luau")`, que se ejecuta una vez y da a cada archivo que lo pide la misma
  tabla; las cosas del juego trabajan juntas con las palabras que se dicen (`room:tell("Gate", "open")`) y con los hechos.
- El azar es el del juego: `room:random_below(6)`. No está el `math.random` de Luau, para que una grabación repetida sea igual.
- Nada detiene un código que no acaba. Al cabo de un segundo el juego dice qué mod es, y el jugador lo detiene con Escape, el
  Start de un mando o un toque en la pantalla.

## Looks: gráficos propios

Un look es una forma nueva de verse algo, dibujada sobre el juego sin cambiar nada de él. Es una carpeta de tu mod,
`looks/<nombre>/`, que guarda `look.json`, sus shaders y, donde lo necesite, su código:

```json
// looks/mist/look.json
{
  "of": "rooms",
  "areas": ["crateria"],
  "display": { "effects_3d": true, "reduced_motion": false },
  "pens": {
    "mist": { "depth": "overlay", "shader": "looks/mist/mist.gdshader", "covers": "view", "values": { "colour": [0.3, 0.6, 1.0] } }
  },
  "code": "looks/mist/mist.luau"
}
```

- `of` dice de qué es un look: `hud` para [un estilo del HUD](#un-estilo-del-hud), o `rooms`: las salas que nombra `rooms` por sus
  archivos, o todas las salas de las `areas` que nombra, o, si no nombra ninguna de las dos, todas las salas.
- `display` dice cómo debe estar [la pantalla](mod-api/names.md#display-conditions) para que se muestre. Un look que destella puede
  preguntar por `soft_flashes`, que se cumple mientras el jugador tiene FLASH SUAVE activado, con lo que cada luz del juego cambia
  como mucho una quinta parte de su máximo por actualización; tu código lo pregunta también, con `self:shows("soft_flashes")`.
- De `pens`, `passes` y `code` se habla más abajo.

**Un pincel** (`pens`) dibuja a una de [las profundidades de la sala](mod-api/names.md#look-depths), justo delante de lo que hay
allí. Puede cubrir con su shader cada fotograma la parte de la sala que muestra la pantalla (`"covers": "view"`) o la sala entera,
y dibuja lo que tu código dibuje con él.

- Lo que entra más tarde en la sala se dibuja sobre lo que ya estaba a la misma profundidad: un disparo se dibuja sobre tu pincel en
  `launched`.
- Algunas profundidades están para leer desde ellas o para dibujar sobre lo demás: `mid_ground`, delante del plano medio de la sala y
  detrás de sus baldosas de pared; `behind_tiles_in_front`, delante de todo lo que está en pie y lo lanzado en la sala y detrás de
  sus baldosas de delante; `in_front_of_room`, sobre lo que un enemigo deja para recoger, que está delante de todas las baldosas; y
  `over_room`, delante de todo lo que dibuja la sala, su niebla y las tapas de sus zonas ocultas también, y detrás de todo lo que no
  es de la sala.
- Sobre lo que dibuja cae la luz propia de la sala. `lit_by` dice otra cosa y nombra [los tipos de
  luz](mod-api/names.md#look-light-kinds) que caen: `["room", "glows", "behind_front"]` para todos los que caen sobre la lluvia del
  juego, también el brillo de una nave y la luz del visor de Samus, y `[]` para ninguno, como ninguno cae sobre el dibujo de detrás
  de la sala.
- `reads_beneath` da a su shader la imagen que tiene debajo, copiada para él a su profundidad: en `mid_ground`, todo lo que hay detrás
  de las baldosas de pared, el dibujo de detrás de la sala entre ello.
- `reads_beneath_at` le da, en su lugar, la imagen tal como está a una profundidad que se dibuja antes que la suya, copiada allí para
  él: un pincel sobre las baldosas de delante con `"reads_beneath_at": "behind_tiles_in_front"` lee la sala sin ellas. Los pinceles
  de un look que leen una misma profundidad comparten su copia.
- `reads_solid` le da dónde es sólida la sala (`look:solid`, más abajo).

El juego guarda una sola copia de la imagen de debajo, que cada shader lee tal como se copió la última vez. Así que ningún pincel de un
look mostrado puede copiarla después de la copia de una profundidad nombrada y antes del pincel que lee esa: donde uno lo haría, el
juego se detiene y nombra los dos pinceles, sus looks y sus profundidades. Un shader que toma `look:beneath` sin ninguno de los dos en
los datos de su pincel lee la imagen tal como se copió la última vez.

**Un shader** es un archivo del [lenguaje de shaders de Godot](https://docs.godotengine.org/en/stable/tutorials/shaders/shader_reference/index.html),
un `.gdshader` en la carpeta del look. Dibuja con uno todo lo que puedas: es mucho más rápido que el código. Los vértices de lo que
dibuja un pincel están en píxeles de la sala. Recibe cada uno de estos donde tenga un uniform de ese nombre:

| Uniform | Qué es |
| --- | --- |
| `view` | la parte de la sala en pantalla, como x, y, ancho y alto |
| `room_size` | el ancho y el alto de la sala |
| `player_body`, `player_speed` | su cuerpo, como x, y, ancho y alto, y lo rápido que se mueve, en píxeles por actualización |
| `liquid_surface` | a qué altura de la sala está la superficie de su líquido, -1 donde no hay |
| `light_left`, `light_shining` | cuánta luz deja la oscuridad del mundo, y el color que la deshace |

Donde declare `global uniform float light_given;` recibe cuánto de su fuerza da cada luz y cada brillo del juego según la oscuridad
elegida, nada con ninguna. Y puede tomar estas partes, cada una con una línea como `#include "look:time"`:

- `look:time`: el reloj de los looks, `game_time`, en segundos.
- `look:noise`: un ruido suave, `noise(at)`.
- `look:beneath`: la imagen de debajo, leída por píxeles enteros y ya iluminada: lo que la vuelve a dibujar la multiplica por
  `light_shining`.
- `look:liquid_bend`: cómo dobla un líquido lo que hay detrás de él.
- `look:solid`, para un pincel o una pasada cuyos datos tienen `"reads_solid": true`: dónde es sólida la sala, un texel por baldosa
  (`look_solid`, con baldosas de `look_tile_size` píxeles de ancho). `solid_tile_at(at)` dice si la baldosa en que está un punto de la
  sala es sólida en cualquiera de sus píxeles, como `solid_at` se lo dice a tu código, así que una rampa cuenta como su baldosa, y
  fuera de los bordes de la sala es sólida. Se hace para la sala en cuanto un look lo pide, la comparten todos los que lo piden, y
  solo se vuelve a escribir cuando un bloque se rompe o vuelve a crecer.
- `look:tiles`, para una pasada cuyos datos tienen `"reads_tiles": true`: las baldosas de la sala, y la imagen puesta detrás de la sala
  que se desplaza con ella, tal como las dibuja el juego, cada píxel como lo tiene su archivo antes de que caigan sobre él la luz de la
  sala y sus cambios de color. `tile_picture_at(at)` es el píxel en que está un punto de la sala, en la imagen con que se dibujó por
  última vez su baldosa, y `tile_front_at(at)` en la parte de esa imagen dibujada delante de las cosas de la sala; `backdrop_at(at)` y
  `backdrop_front_at(at)` son lo mismo de la imagen de detrás de la sala. Cada uno es del todo transparente donde no hay. No se dibuja
  nada de nuevo para ello, y lo que guarda solo se vuelve a escribir cuando cambia lo que muestra una baldosa.

El juego ofrece además partes propias, el mismo código con que se dibujan sus líquidos, para un look que dibuja el líquido de la
sala en su lugar. Cada una toma las partes que necesita, y tiene uniforms que tu código pone con `pen:set`, nombrados y explicados
en la parte:

- `look:liquid`: lo que comparten los líquidos: dónde está la superficie (`surface`, `surfaced`), REDUCED MOTION (`steady`), el
  cuerpo de Samus (`player`), un hash y un ruido de números enteros iguales en cualquier tarjeta gráfica (`whole_hash(at)`,
  `whole_noise(at)`), y cómo se lee por píxeles enteros lo que hay detrás (`pixel_read`) y cómo se dobla
  (`liquid_bend(at, time, below)`).
- `look:liquid_splash`: las salpicaduras y la espuma: `splash_at(at, row)` es cuánto brilla lo lanzado a tantas filas sobre la
  superficie, y `foam_at(at, below)` la espuma bajo ella, según las salpicaduras que recibe (`splash0` a `splash15`, `crossing0` a
  `crossing15`, `rings_until`).
- `look:water_body`: el agua bajo su superficie: `water_body` es el agua en un píxel, `water_stirred` pone encima la espuma y las
  burbujas de Samus, `water_thrown` da color a una salpicadura, y `wake_bend(at)` la dobla tras ella, según su camino (`trail0` a
  `trail31`, `trail_until`) y los colores del agua (`shallow`, `deep`).
- `look:hot_liquid`, para un pincel que también tiene `"reads_solid": true`: la lava y el ácido en un punto de la sala, `lava_at` y
  `acid_at`, con la superficie `raised` píxeles enteros por encima de donde está, en los colores del líquido (`body`, `hot`).

Todas leen la imagen de debajo, para un pincel con `"reads_beneath": true`. Un shader que toma una no da a nada suyo un nombre que tenga la parte.

**El código** (`code`), que un look solo necesita para lo que sus shaders no pueden hacer, da `step(self)`, llamado una vez por cada
actualización de juego, y `draw(self)`, llamado una vez por cada fotograma que se muestra, después de jugar sus actualizaciones.

- `self:pen("mist")` es un pincel, que empieza de cero al llamarse `draw`. Dibuja `rect`, `picture`, `picture_part` y `words`, hace luces
  con `light` (más abajo) y da valores a su shader con `set`.
- `pen:carry("middle", x, y)` da a lo siguiente que dibuja un valor propio, solo para ese dibujo, que su shader toma como un
  `instance uniform` de ese nombre. Un dibujo que no recibe ninguno tiene cada uno como lo pone el shader.
- `self:make_picture(width, height, pixels)` hace una imagen propia de tu look con colores que tu código calculó, fila a fila, que
  `pen:picture_made(picture, x, y)` dibuja y su shader lee como cualquier imagen que dibuja, un texel por píxel
  (`texelFetch(TEXTURE, ...)`): tantos números de los que parte tu shader, cada canal guardado como uno de los 256 pasos de una
  imagen. Se escribe una vez, al hacerse, y se va con tu look.
- `pen:glyph("A", "looks/runes/runes.ttf", x, y, size, scale)` dibuja un carácter con un archivo de fuente propio de tu look, un `.ttf` o un
  `.otf`, apoyado en la línea que está en `y`, con el tinte puesto, y responde si la fuente lo tiene. Sus bordes son duros: da el tamaño
  con el que un píxel de la cuadrícula de la fuente es un píxel, y `scale` para lo grande que se muestra. `pen:glyph_width("A", "looks/runes/runes.ttf", size)` es a
  qué distancia hace empezar la fuente el carácter siguiente, también tras un espacio, y nil si la fuente no lo tiene: coloca con ella una
  línea como lo haría la fuente.
- `self:room()` es la sala tal como la ve un look: su jugador, sus enemigos, su líquido, su vista.

Un look ve el juego y nunca lo cambia. A su código no se le ofrece nada que cambie el juego, no requiere código fuera de
`looks/` y tiene un azar propio (`self:random()`, el mismo cada vez en la misma sala), y su reloj, el de los looks, se
detiene mientras se detiene el juego. Así, todo lo que hay en `looks/` es solo imagen y sigue activo con TAS SYNC.

Lo que tu look recibe de una cosa, como un disparo, puede guardarse y preguntarse de nuevo en fotogramas posteriores, hasta
que la cosa ya no está: entonces preguntarle cualquier cosa detiene el mod, salvo si ya no está, `shot:gone()`, que responde
toda cosa que ve un look. Un look que guarda un disparo para dibujarlo pregunta eso primero en cada fotograma, y deja de
dibujarlo en cuanto ya no está.

Un shader que no compila detiene el juego al colocarse el mod, diciendo qué archivo y qué línea. El `looks/landing_mist`
del mod Example es un look del Landing Site, con comentarios.

### Pasadas: lo que cambia con el tiempo

Una **pasada** (`passes`) es una imagen propia del look, de tantas celdas de ancho y de alto, que su shader vuelve a
dibujar cada fotograma en que el juego ha avanzado, a partir de lo que dibujó antes. Así calcula un look un rastro, las olas
de una superficie o un brillo que se extiende, rápido, en lugar de un bucle en código:

```json
"passes": { "trail": { "shader": "looks/landing_mist/trail.gdshader", "width": 96, "height": 56, "covers": "view", "precise": true } }
```

Su shader lee lo que dibujó antes como `last`, las actualizaciones desde entonces como `steps`, la parte de la sala que
cubre como `pass_area` y la que cubría antes como `last_area`, con `"reads_solid": true`, dónde es sólida la sala, y con
`"reads_tiles": true`, las baldosas de la sala tal como se dibujan (`look:tiles`, más arriba), como el de un pincel. El shader de cada pincel del look la lee como `pass_trail`
y `pass_trail_area`. `precise` da a cada celda más de 8 bits por color. El código da valores a su shader con
`self:pass("trail"):set(...)`.

Una simulación que necesita varios pasos para asentarse, como la presión de un fluido, pide `"rounds": 16`: la pasada se
dibuja entonces tantas veces por cada actualización del juego, cada vuelta a partir de la imagen que dibujó la anterior, y su
shader sabe qué vuelta del fotograma es como `pass_round`, desde cero, y cuántas dibuja el fotograma como `pass_rounds` (más
donde el fotograma jugó más de una actualización). Una pasada lee otra pasada de su look con `"reads": ["velocity"]`, como
`pass_velocity` y `pass_velocity_area`, igual que un pincel: las pasadas se dibujan en el orden que dan tus datos, así que una
anterior se lee tal como se dibujó en este fotograma, y una posterior tal como se dibujó en el anterior.

Los números que tu código calcula una vez, como aquello con lo que empieza una simulación, se dan a una pasada como una imagen
que hizo tu look (`self:make_picture`, más arriba): `self:pass("flow"):set_picture("start", imagen)` la da al
`uniform sampler2D start` de su shader, que la lee un téxel por píxel, cada canal uno de 256 pasos; dos canales de un píxel
guardan un número con la finura de 16 bits.

Una pasada que solo necesitan algunas salas de tu look las nombra, `"rooms": ["rooms/maridia/glass_tunnel.room"]`, como un
look nombra las suyas: en cualquier otra sala no se crea ni se dibuja, no cuesta nada, y tu código no debe pedirla allí. Una
pasada que lee otra que no se crea en una sala se rechaza allí.

### Partículas

`self:throw("dust", x, y, speed_x, speed_y)` lanza una partícula del tipo `bits/dust.json` de la carpeta del look. El juego
la mueve desde entonces, una vez por actualización de juego, y la hace chocar con el terreno de la sala:

```json
{ "palette": [[0.75, 0.7, 0.6, 0.9], [0.6, 0.55, 0.5, 0.0]], "cooling": 40, "size": 1, "depth": "things",
  "gravity": 0.06, "drag": 0.96, "strike": "rest" }
```

Se enfría por los colores de su `palette` durante `cooling` actualizaciones y desaparece: pasando de un color a otro
mezclándolos o, con `step`, manteniendo cada color esas actualizaciones y apagándose en sus últimas; con `step`, `tail`
dibuja tantos píxeles detrás de ella a lo largo de su camino, cada uno un paso más frío, como los de una chispa. `strike` dice qué hace
donde choca con el terreno (`rest`, `gone`, o `pass` a través), `lit: false` la dibuja como algo que da su propia luz, fuera
de la oscuridad de la sala, `lit_by` nombra los tipos de luz que caen sobre una que no la da, como el de un pincel, y `below` la hace desaparecer al volver a caer bajo el líquido de la sala o la línea desde la que
se lanzó. [Cada valor](mod-api/world.md#bitkinddata) está en la referencia. Un lanzamiento puede dar una tabla de lo que esa
partícula tiene de propio, y lo que falte es como lo tiene su tipo: `self:throw("dust", x, y, speed_x, speed_y,
{ colours = self:room():colours_at(x, y + 2), size = 2, life = 30, wait = 4, sway = 1 })`. Una etiqueta (`tag`) que elijas
(`{ tag = "death3" }`) deja que tu look recupere sus partículas más tarde, como las de una muerte se vuelven lo que deja:
`self:take_back("death3")` te da cada partícula lanzada con ella que ya se lanzó y no ha desaparecido, quieta o en vuelo, cada
una con dónde está (`x`, `y`, un píxel entero), su color (`colour`) y cuánto de ella se dibuja (`alpha`) tal como se ha
enfriado, y desde entonces desaparecen de las partículas del juego; una que aún espera a lanzarse se queda.

### La luz de un look

`pen:light(x, y, reach, strength, red, green, blue, options)` hace brillar una luz donde se pide, durante el fotograma en que
se pide: pídela otra vez en cada fotograma en que deba brillar, como se dibuja un rectángulo. Ilumina la sala como las
lámparas del propio juego, la roca, a Samus y lo que hay a su alrededor: `reach` es hasta dónde llega desde su centro, en
píxeles, y `strength` es tan fuerte como lo son las luces del juego (el cuerpo de Samus cuando brilla es 1.5, una lámpara
sobre la lava 0.62). `options` puede dar `{ down = 40, shadows = true, air = true }`, y lo que falte no lo tiene: con `down`
es un óvalo plano, igual de brillante casi hasta su borde, `reach` de ancho y `down` hacia abajo, y si no, redonda, más
brillante en su centro; con `shadows` los bloques de la sala proyectan sombras en ella; con `air` se ve en el aire de la sala,
como el haz de una lámpara. Se apaga con LIGHTING desactivado, se da como la oscuridad da cada luz, y con SOFT FLASHES activado
se mueve como mucho una quinta parte de su máximo por actualización y se apaga poco a poco cuando ya no se pide, sin que tu
código pida nada: cada luz conserva su lugar por el orden en que se pide en un fotograma. Una luz no tiene profundidad, así
que no le importa qué pincel la hace. Para poner una luz apartada de la roca como las lámparas del propio juego, pregunta
`self:room():stops_light_at(x, y)`, si la luz da con roca en un píxel: no siempre donde `solid_at` dice que la sala es
sólida, pues hay roca dibujada donde Samus pasa y la luz atraviesa cristal que ella no puede atravesar.

### Señales y avisos

Lo que pasa en el juego y un look no podría ver se le dice después de la actualización, por la función `on_` de su código
y su nombre, con dónde ocurrió y una tabla de sus datos tal como eran entonces, ya que aquello a lo que le ocurrió puede
haber desaparecido cuando se le dice al look: `on_player_landed(self, x, y, landing)`, donde `landing.speed` es lo rápido que
bajó, y [las demás señales](mod-api/names.md#look-signals), cada una con [sus datos](mod-api/reference.md). De algunas hay más
que decir:

- **Las baldosas de un bloque** (`on_block_broke`) se dicen con el dibujo en que estaban (`breaking.picture`, que dibuja
  `pen:picture_part`) y sus colores, y los tipos del golpe que las rompió (`breaking.kinds`, ninguno donde no las rompió un golpe, como
  bajo sus pies).
- **La muerte de un enemigo** (`on_enemy_died`) se dice con los colores de los dibujos que mostraba, y:
  - `death.enemy`, el enemigo tal como se le dio a tu look mientras vivía, el mismo que dio `self:room():enemies()`, para emparejarlo con
    lo que tu look guardó de él, al que ya no se le puede preguntar nada;
  - `death.frozen`, si estaba congelado;
  - `death.hit`, el golpe que vació su energía, nil donde nada lo golpeó: hacia dónde iba (`way_x`, `way_y`), sus `kinds`, y dónde estaba
    quien lo causó (`by_x`, `by_y`);
  - `death.pictures`, cada dibujo que mostraba, que `pen:picture_seen(picture)` dibuja donde estaba dibujado, tal como lo mostraba el
    juego, con sus colores cambiados y reflejado como estaban, y cuyo `picture:pixels()` da cada píxel dibujado de él, dónde y de qué
    color, en una sola lista.

Un **aviso** (cue) se dice igual, por `on_cue(self, cue, x, y, thing)`: un nombre del juego o de un mod, mostrado donde ocurre, como hace el
código de un jefe con `self:room():shows("example_flame_spat", x, y)`. Donde el juego lo muestra de una cosa, `thing` es esa cosa tal
como era entonces, su cuerpo y sus colores, y si no, nil. El juego muestra:

| Quién lo muestra | Avisos |
| --- | --- |
| Samus | `shinespark_crashed` |
| Crocomire | `crocomire_bridge_crumbling`, `crocomire_bridge_collapsing`, `crocomire_melting`, `crocomire_skeleton_falls_apart` |
| el tanque de Mother Brain y sus esquirlas | `mother_brain_glass_shattered`, `mother_brain_glass_shard_thrown` |
| un Zebetite | `zebetite_chipped`, `zebetite_fell` |
| las rocas de Kraid | `kraid_rock_thrown`, `kraid_rock_flying`, `kraid_rock_shattered` |
| el tubo de cristal de Maridia, en su grieta, al estallar | `glass_tube_shattered` |

Nada del juego sigue a ninguno de los dos.

### Lo que un look pregunta mientras se juega

Lo que un look puede ver por sí mismo se le pregunta a la sala al avanzar; todo ello está [en la referencia](mod-api/reference.md).

Del suelo, en un píxel de `self:room()`:

- `colours_at(x, y)`: los colores de la baldosa dibujada allí, los más usados primero, para partículas del suelo o de la pared; y
  `colour_at(x, y)`, el color de su único píxel allí.
- `tile_picture_at(x, y)`: el dibujo con que se dibuja ahora la baldosa de allí, que dibuja `pen:picture_part`; de una baldosa cuyos
  dibujos cambian, como los de la arena que cae, el que muestra ahora.
- `pull_at(x, y)`: cómo tira hacia abajo el terreno de la sala allí, como lo hace su arena, nil donde nada tira: cuánto tira en cada
  actualización (`speed`), si sostiene lo que está en él (`holds_up`, el fondo de un pozo), y si detiene lo que sube y baja en él, que
  se hunde solo por el tirón (`stops_vertical_speed`).

De lo demás:

- `self:play_sound("samus_map_expand", 2)` hace oír un sonido, uno del juego o uno tuyo de `sounds/`, tantas veces más fuerte de lo que
  es. Un look tiene un solo canal, así que un sonido nuevo corta el anterior. Está aparte de los sonidos del juego: nada del juego lo
  espera.
- `pen:value("names")` da un número que tiene el shader del pincel: el que le dan los `values` del look, o el que da en su lugar una
  opción de tu mod, cuyo propio `look.json` se pone sobre el del look. Así tu código sabe si la opción está encendida.
- `self:room():colour_effect_brightness(name)`: cuán brillante se muestra ahora el efecto de color de la sala de ese nombre (su
  `effect_name`), del color de su paso más oscuro (0) al del más brillante (1), como sube y baja el destello de su relámpago; nil
  donde no corre ninguno de ese nombre.
- `self:room():player():does("boosting")`: lo que hace el jugador, por [estos nombres](mod-api/names.md#what-the-player-is-doing); y
  `self:room():player():charge_shown()`, el dibujo de la carga en su cañón.
- `self:room():enemies()`: sus enemigos, cada uno con los dibujos que muestra (`pictures`) y cuán sólido se ve cada uno (`solidity`), si un disparo
  puede darle ahora donde lo muestra la pantalla (`hittable`) y, si es un jefe que ya se ha alzado para su pelea, qué jefe es
  (`boss`).
- `self:room():items_lying()`: los objetos que hay en ella, cada uno con su cuerpo y los colores del dibujo que muestra ahora; y
  `self:room():shake()`, cuánto tiembla la sala.

### Un estilo del HUD

Un look `"of": "hud"` es un estilo del HUD: el jugador lo elige en HUD, en los ajustes de gráficos, junto a CLÁSICO y FLOTANTE, y se
muestra mientras esté elegido, en cualquier sala en la que se juegue, y sigue de sala en sala como un solo look.

```json
// looks/glass/look.json
{
  "of": "hud",
  "hud": { "name": "hud_style_glass", "inset": 2, "glows": true, "countdown": { "top": 26, "under_map": 64 } },
  "pens": {
    "shade": { "depth": "under_hud", "shader": "looks/glass/shade.gdshader", "covers": "view" },
    "marks": { "depth": "on_hud" },
    "glass": { "depth": "over_hud", "shader": "looks/glass/glass.gdshader", "covers": "view", "reads_hud": true }
  },
  "code": "looks/glass/glass.luau"
}
```

- El juego sigue dibujando el HUD, como lo hace FLOTANTE: la energía, lo que se lleva, el mapa y la cuenta atrás de una huida.
  [`hud`](mod-api/world.md#lookhuddata) dice cómo se llama el estilo (`name`, unas palabras tuyas de `languages/`, o las palabras
  mismas) y cómo se coloca el HUD para él: cuánto más adentro de los bordes de la pantalla, si la energía y lo que se lleva brillan, y
  dónde está la cuenta atrás.
- Sus pinceles dibujan a [las profundidades del HUD](mod-api/names.md#hud-depths): bajo el HUD, también sobre lo que el juego tapa (`over_covers`), sobre él o por delante. Dibujan en los
  píxeles del HUD, con el cero en la esquina de la pantalla estándar; `view` es toda la pantalla. No lanzan partículas.
- Un pincel en `under_hud` puede leer la sala que tiene debajo (`"reads_beneath": true`), como el de una sala
  (`hint_screen_texture`), para desenfocarla o doblarla. Lee la sala tal como se dibuja y nada del HUD, que se dibuja en una imagen
  propia. Todos tus pinceles en `under_hud` se dibujan entonces con la sala, así que el filtro del jugador pasa sobre ellos y la
  pantalla de pausa y los fundidos los cubren. La copia que lee se hace en cada fotograma en que el pincel se muestra: ocúltalo
  (`pen:set_shown(false)`) mientras no tenga nada que dibujar.
- Un pincel con `"reads_hud": true` recibe el HUD como una imagen del tamaño de la pantalla, `uniform sampler2D hud_picture`, con lo que
  dibujaron tus pinceles en `on_hud`. El HUD no se dibuja entonces en ningún otro sitio: tu pincel lo muestra, curvado, coloreado o parte
  a parte.
- `self:hud()` es lo que muestra el HUD ([sus datos](mod-api/reference.md)): los sitios de sus partes, el objeto elegido y lo que se lleva, la cuenta atrás,
  las estaciones de la sala y el trabajo que hace una, si queda poca energía y cuándo fue golpeado el jugador por última vez.
  Mientras se ve la muerte del jugador, `death` dice cuánto lleva y desde hace cuánto se va: el reloj de los looks se detiene durante casi
  toda ella y solo se llama a `draw`, así que dibuja según esas cuentas. `pause` dice cuánto ha llegado o se ha ido una pausa: las
  páginas de la pantalla de pausa siguen siendo del juego, y un look dibuja lo suyo sobre ellas o, mientras el juego se oscurece, sobre la sala. Del calor
  que hace daño al jugador te avisa `on_player_burned`. `raining` dice si llueve ahora en la sala, la dibuje el look que la dibuje. `self:room()` es
  la sala en la que se juega.
- `self:hud().energy` es la energía como la dibuja el HUD, cada cosa por el rectángulo que ocupa: sus tanques (`tanks`), sus dos cifras
  (`figures`), los tanques de reserva junto a ellas (`reserves`) y la marca que dice que la rellenan solos (`auto`, nil mientras no se
  dibuja). Así puedes saber hasta dónde llega. `amount` es cuánta hay y `shown` el valor que se ve: tras un cambio gira hasta la nueva
  cantidad como las ruedas de un contador, y mientras tanto está entre dos valores enteros. Así la dibuja el juego.
- El juego calcula en qué más responde el HUD a lo que pasa y te lo dice, y eso es cosa tuya dibujarlo: el resto de la imagen del HUD está
  en reposo. `self:hud().countdown.bright` es cuántas veces más brillante de lo que es se ve la cuenta atrás, más de 1 un
  momento en cada segundo nuevo, y `self:hud().moved` cuánto se aparta el HUD de su sitio al moverse con el jugador: la energía (`energy`),
  lo del medio (`middle`) y el mapa (`map`), cada uno con `x` e `y` en píxeles enteros. Con REDUCED MOTION nada gira ni se mueve.
- `self:hud().name` es el nombre de la zona, la estación o el jefe al que ha llegado el jugador, nil mientras no toca ninguno o una cuenta
  atrás o una pausa ocupa su sitio: sus líneas (`lines`) como están ahora, con sus letras asentándose, cada una con su sitio, su tipo de letra
  y su color para `pen:words`; sus rayas (`rules`), hasta donde se han extendido; el rectángulo que ocupa todo (`takes`), apartado de la energía y del
  mapa; cuánto lleva mostrándose (`updates`) y cuánto se muestra en total (`lasts`); y `reads`, true cuando ya se lee entero, que es cuando toca un sonido tuyo
  (`self:play_sound`): el juego solo hace sonar un nombre donde lo dibuja él.
- `self:hud().map` es el mapa de la zona en la que se juega, nil en una sala que no está en ninguno: sus celdas (`cells`), cada una con
  su columna y su fila, si se ha explorado o la reveló una estación, si es secreta, el dibujo del que el mapa la saca ahora (que dibuja
  `pen:picture_part`) y las salidas suyas que están tapiadas; cuánto ocupa una celda de una sala (`cell_width`, `cell_height`); y la
  celda en la que empieza la sala (`room_column`, `room_row`) y aquella en la que está el jugador (`player_column`, `player_row`). La
  lista de celdas se hace cada vez que la pides: pídela una vez, cuando empiece lo que muestras.
- `draw_countdown(self, countdown)` dibuja la cuenta atrás de una huida en el lugar del juego, como las funciones de abajo: el HUD la
  muestra solo donde la tuya llama a `self:draw_base()`, y aparece de nuevo cuando se vuelve a mostrar.
- `draw_energy(self, energy)` dibuja los tanques de la energía en el lugar del juego, con un pincel en `on_hud`, en el mismo fotograma en
  que se llama; sus dos cifras y el resto de la parte de la energía siguen siendo del juego. Recibe cuánta hay (`amount`), los tanques
  como los dibujaría el juego (`tanks`, cada uno con su sitio y si está lleno) y con qué se dibujan uno lleno y uno vacío (`full_tank`,
  `empty_tank`: un dibujo, o un cuadrado de un color), las cifras como las dibuja el
  juego (`figures`, lo que muestra cada una, su sitio y su color) y el color de un cero inicial.
- `draw_page(self, page)` dibuja [las páginas de palabras](mod-api/names.md#pages-in-the-huds-style) que el juego muestra en el estilo del
  HUD, la de fin de juego, el aviso en Ceres y el mapa de una partida guardada, en cada fotograma en que se ve una: sus palabras están en `hud_picture`, y `page` dice
  cuál es, dónde están sus líneas, cuánto lleva mostrándose y, cuando se va, desde hace cuánto. El look se hace de nuevo para cada
  página, y allí no se llama a su `step` ni a su `draw`. El mapa de una partida guardada tiene dibujos entre sus palabras, y su primera
  línea es toda la pantalla: una línea posterior queda sobre una anterior. El look se hace de nuevo mientras se carga la partida y otra vez
  cuando aparece la sala, y la página continúa, así que dibuja solo según lo que dice `page`. Si la omites, o ningún pincel lee el HUD, las páginas son las del juego.
- `"curves_banners": true` en `hud` hace que la banda en la que MODERN BANNERS muestra los mensajes se curve como el cristal de un visor,
  y `"darkens_banners": false` deja bajo ella las esquinas de la pantalla como están. Una opción de tu mod puede dar cualquiera de los
  dos: su propio `look.json` se pone sobre el del look.
- Un look que dice que el trabajo de una estación ha acabado nombra los mensajes de la estación en `tells_done`. El juego los omite solo
  donde tu mod responde además que sí a la decisión `hud_tells_work_done`, pues entonces el juego sigue sin esperar al mensaje; así
  TAS SYNC los conserva.
- `self:words("name")` da palabras en el idioma del jugador, `pen:words(text, x, y, "lettering/cut_4.json")` escribe en una de las
  tipografías del juego, y `self:width_of(text, lettering)` las mide. Cualquier look puede usarlas.

La elección del jugador se conserva mientras tu mod está apagado, y entre tanto se muestra FLOTANTE. El mod Visor HUD del proyecto
([`Mods/visor`](../Mods/visor)) es uno entero.

### Un look de un mensaje

Un look `"of": "message"` se muestra con cada mensaje de la banda de MODERN BANNERS, el de un objeto o el aviso de una estación, sea
cual sea el HUD. Se hace cuando se muestra el mensaje y se va con él. Con MODERN BANNERS apagado los mensajes están en la caja del
cartucho, y no se hace.

```json
// looks/runes/look.json
{
  "of": "message",
  "pens": { "letters": { "depth": "on_message", "shader": "looks/runes/ink.gdshader" } },
  "code": "looks/runes/runes.luau"
}
```

- `draw_message_words(self, message)` dibuja las palabras de la banda en el lugar del juego, como las funciones de abajo: todas sus
  letras, las respuestas de una pregunta entre ellas. Lo que se dibuja entre las palabras, la tecla de un botón o el icono de un
  objeto, sigue siendo del juego, y también la raya y el dibujo del objeto. Si la omites, o donde la tuya llama a `self:draw_base()`,
  la banda dibuja sus propias palabras, las de un objeto primero en la escritura de los Chozo, que se descifra en las letras del jugador.
- Sus pinceles dibujan [entre las palabras de la banda](mod-api/names.md#message-depths), en la imagen de la que se dibuja la banda: esta
  pasa cada color de ella a su propia luz, la curva, escribe sus líneas y la rodea de brillo. Dibujan en los píxeles de la pantalla
  estándar, y `view` es la parte de ella en la que pueden dibujarse las palabras de la banda.
- `message`, que también da `self:message()`, es [el mensaje como lo ve un look](mod-api/reference.md#seen_message): si es el de un objeto
  (`message:is_item()`) o un aviso; sus líneas (`message:lines()`), cada una con cuáles de sus palabras es, dónde está, sus letras y las
  teclas de botones que hay entre ellas; cuánto de cada una ha escrito la banda (`message:typed()`); cuánto se retiene
  (`message:holds_for()`) y cuánto lleva mostrándose (`message:shown_for()`), en actualizaciones; y si se está cerrando
  (`message:closing()`). `pen:words(letter.text, letter.x, letter.y, letter.lettering)` escribe una letra donde lo hace la banda, en su
  tipografía.
- Las palabras se dibujan, y antes se llama a `draw`, cuando el mensaje se muestra por primera vez, otra vez cuando cambia la respuesta
  elegida y otra después de un `step` que llama a `self:redraw()`, no en cada fotograma: lo que dibujaron tus pinceles se queda, así que
  pídelo solo donde cambie.
- La banda muestra cada línea solo hasta donde llegan sus propias palabras. Si lo que dibujas de una es más largo, dilo al dibujarla:
  `self:reaches(index, right)`, la línea por su lugar en `message:lines()` y hasta dónde de la pantalla llega la tuya. La banda muestra
  esa línea hasta allí, y es oscura debajo, hasta que las palabras se dibujan otra vez; lo que tarda en escribirse la línea no cambia.
- La tecla de un botón se dibuja debajo de tus pinceles. Para tenerla en otro sitio, quita su rectángulo de la imagen con un pincel cuyo
  shader tenga el `render_mode` `blend_sub`, y dibuja una tuya.
- `step(self)` se llama una vez por cada actualización en que se muestra el mensaje, desde que la banda aparece hasta que se va, aunque el
  juego esté retenido debajo y el reloj de los looks parado (`self:time()`, `self:updates()`): cuenta con `message:shown_for()`. Así hace
  lo mismo por rápida que sea la pantalla.
- No nombra salas, no tiene pasadas ni lanza partículas, y sus pinceles no leen nada de debajo.

### Ocupar el lugar del juego

Una función del código de un look puede ocupar el lugar del dibujo propio del juego, los looks propios del juego incluidos:
los efectos en profundidad del juego son looks propios, escritos en su código por velocidad, y el look de un mod de la misma
función ocupa su lugar como lo hace el de un mod más alto. Si la omites, el juego dibuja como siempre; si la das, se llama la
tuya en su lugar; si la das vacía, no se dibuja nada allí, tampoco el look propio del juego. Dentro de ella,
`self:draw_base()` hace dibujar al siguiente hacia abajo: el look de un mod más bajo de esa función, o el look propio del
juego, y bajo ellos la imagen propia de la cosa. Dentro de una función `draw_`, `self:base_draws()` pregunta, sin dibujar
nada, si `self:draw_base()` haría que un look de debajo dibujara la cosa en el lugar del juego: el look de un mod más bajo de
esa función cuenta como dibujarla, y el look propio del juego solo donde dibujaría esa cosa (el agua del juego dibuja solo el
líquido junto al que está colocada, y con los efectos 3D encendidos). Así un look puede dibujar solo lo que el juego habría
dibujado con su propio look, y dejar lo demás a sus propias imágenes. No hay nada que listar en datos.

Lo que puedes reemplazar, por nombre:

- `draw_liquid(self, liquid)`: el líquido de una sala, que el agua propia del juego (`real_water`) y su lava o ácido
  (`boiling_liquid`) dibujan en su lugar donde una sala los coloca; recibe el líquido tal como lo ve un look, su clase, dónde
  está su superficie y dónde reposa, sin contar su marea (`liquid:level()`), los colores de su dibujo, los más usados
  primero (`liquid:colours()`), y el color en que está dibujado de media (`liquid:average_colour()`). También te dice qué atraviesa
  el líquido, tal como el juego lo calcula para su propio look, así que el tuyo no tiene que vigilar a nadie: pregúntalo al dibujar,
  pues es de la última actualización jugada.
  - `liquid:splashes()`, `liquid:splashes_until()` y `liquid:splashing()`: las últimas dieciséis salpicaduras, cada una en el lugar
    en que la toma `look:liquid_splash` (la primera como `splash0` y `crossing0`), cuándo termina la última (`rings_until`), y con
    qué altura, cuántas gotas y de qué clase salpica este líquido.
  - `liquid:way()` y `liquid:way_until()`: del agua, los últimos treinta y dos puntos del camino del jugador bajo ella, como los toma
    `look:water_body` (`trail0`, `trail_until`).
  - `liquid:drops()`: dónde vuelve a caer en la superficie lo que lanzaron las salpicaduras, en qué actualización y con cuánto peso.
  - `liquid:bodies()`: el jugador y los enemigos cerca de la superficie: dónde está cada uno a lo ancho de la sala, cuánto alcanza a
    cada lado, cuánto de él está bajo la superficie y a qué profundidad está su parte de arriba, y dónde estaba al dibujarse el
    fotograma anterior.
- `load_real_water(self, thing)`: el agua propia del juego, que pone el líquido de una sala (`water_look`) o la sala coloca
  junto a él (`"kind": "real_water"`).
- `load_boiling_liquid(self, thing)`: la lava o el ácido propios del juego, que pone el líquido de una sala (`boiling_look`) o
  la sala coloca junto a él (`"kind": "boiling_liquid"`), con las luces que dan su luz.
- `load_liquid_lamps(self, liquid)`: solo las luces sobre la lava o el ácido propios del juego, hechas el primer fotograma
  en que brillarían, que recibe el líquido del que son las luces tal como lo ve un look; nunca se pide donde el líquido no
  está. Si tu look deja de mostrarse, al cambiar la pantalla, se hacen las del juego, y se sueltan otra vez, llamando de
  nuevo a tu función, cuando el tuyo vuelve a mostrarse. Si lo tomas, la lava o el ácido del juego se siguen dibujando y no encienden luces propias: ilumínalo tú con
  `pen:light`, en cada fotograma en que deba brillar ([La luz de un look](#la-luz-de-un-look)).
- `load_heat_shimmer(self, thing)`: el temblor propio del juego del aire de una sala caliente, que pone su `room_heat` o la
  sala coloca por sí misma (`"kind": "heat_shimmer"`),
  con el vaivén del cartucho de lo que hay detrás de la sala, que se ve en su lugar con los efectos 3D apagados.
- `load_real_fog(self, fog)`: la niebla propia del juego por toda una sala, o la bruma baja sobre sus suelos
  (`"kind": "real_fog"`), con los dibujos de niebla del cartucho, que se ven en su lugar con los efectos 3D apagados: recibe
  la niebla tal como la ve un look, si es una bruma baja (`fog:low()`), cuánto deriva cada segundo, según su archivo de datos
  (`fog:drift_x()`, `fog:drift_y()`), y, para una bruma baja, dónde está el suelo bajo cada baldosa tal como lo calcula el
  juego (`fog:ground_at(column, row)`, su `top` en el primer píxel de la baldosa y cuánto baja (`fall`) por cada píxel de
  ancho, nil donde no hay; `fog:tile_size()`).
- `load_dripping_water(self, drips)`: el agua propia del juego que gotea de un techo (`"kind": "dripping_water"`), con los
  bloques de gotas del cartucho, que se dibujan en su lugar con los efectos 3D apagados: recibe dónde cuelgan sus gotas, tal
  como gotea de ellas el juego (`drips:drips()`, cada una con su `x` y su `y` en los píxeles de la sala).
- `load_falling_spores(self, thing)`: las esporas propias del juego que caen por una sala (`"kind": "falling_spores"`), con
  los dibujos de esporas del cartucho, que se ven en su lugar con los efectos 3D apagados.
- `load_step_bubbles(self, toe)`: cada ráfaga de burbujas que sube donde Samus pisa corriendo bajo el agua, hecha en el
  juego; recibe de dónde sube, la punta de su pie tal como la pone en el suelo el dibujo de su zancada.
- `load_murder_beam(self, shot)`: el vacío que el disparo cargado del Murder Beam abre en el espacio, hecho con cada uno.
- `load_var_beam(self, shot)`: el aspecto en blanco y negro de los disparos del VAR Beam, hecho con cada disparo.
- `load_chainsaw_spin(self, shot)`: el giro del disparo del Chainsaw, hecho con cada disparo.
- `load_shot_in_depth(self, shot)`: un disparo de rayo de Samus dibujado en profundidad, hecho con cada disparo. Si lo
  tomas, se ve el dibujo propio del disparo, como con los efectos 3D apagados; así con cada uno de los que siguen.
- `load_blast_in_depth(self, seen)`: una explosión dibujada en profundidad (el estallido de un disparo, la explosión de un
  misil o de una bomba, la muerte de un enemigo), hecha con cada una; recibe el disparo del que es el estallido, o si no
  dónde está (`seen_position`).
- `load_spit_in_depth(self, seen)`: lo que escupe un enemigo, dibujado en profundidad, hecho con cada cosa; recibe el
  disparo, el enemigo (un rinka) o dónde está (una gota de energía).
- `load_spark_in_depth(self, seen)`: una chispa del Wrecked Ship dibujada en profundidad, hecha con cada una al acercarse a
  la pantalla; recibe el disparo, el enemigo o dónde está.
- `load_bolt_in_depth(self, seen)`: el rayo del ojo de un pirata espacial dibujado en profundidad, hecho con cada uno, que
  recibe el disparo; y el rayo de agarre de Samus dibujado como un relámpago, hecho con cada línea que lanza, que la recibe a ella.
- `load_flare_in_depth(self, samus)`: el destello en el cañón de Samus dibujado en profundidad, hecho con cada carga al
  brillar por primera vez; y el estallido en su cañón del que sale su rayo de agarre, hecho con cada línea que lanza. La
  recibe a ella, cuya carga se muestra (`samus:charge_shown()`, el dibujo de ella, nil mientras no se muestra ninguna) al
  hacerse el destello y no al hacerse el estallido.
- `load_power_bomb_in_depth(self, bomb)`: la explosión de una power bomb dibujada de nuevo, la imagen atraída hacia ella y
  su bola de fuego, hecha con cada bomba al ponerla, que la recibe como un look ve un disparo. Si la tomas, la bomba
  dibuja el óvalo del cartucho.
- `draw_power_bomb_blast(self, bomb)`: el óvalo del cartucho de la explosión de una power bomb, llamada en cada fotograma
  que se muestra mientras la bomba está en la sala, desde la actualización en que se pone: recibe la bomba, dónde está
  (`bomb:position()`), cuánto le queda de mecha y cuánto dura (`bomb:fuse_left()`, `bomb:fuse_updates()`), si su explosión
  está en curso (`bomb:exploding()`), el paso de la explosión que se muestra ahora (`bomb:step()`, desde cero, nil mientras
  no se muestra ninguno) y si esa explosión es la del crystal flash que empezó (`bomb:crystal_flash()`), y para cada paso de
  esa explosión el óvalo que muestra el juego y su color (`bomb:steps()`, `bomb:oval_at(step)`, `bomb:glow_at(step)`) y
  hasta dónde llega su golpe (`bomb:reach_steps()`, `bomb:reach_at(step)`), y hasta dónde llega la explosión hacia abajo
  por lo que llega a lo ancho (`bomb:down_of(across)`). La bomba, su explosión, su sonido y lo que golpea son del juego; el
  óvalo se dibuja solo donde tu función llama a `self:draw_base()`.
- `load_dust_crumble(self, enemy)`: un enemigo que mata una power bomb deshaciéndose en polvo, hecho al morir cada uno, que
  lo recibe. Si lo tomas, su muerte se ve como en el cartucho.
- `load_crumble_dust(self, dust)`: el polvo que cae de cada dibujo del juego que se deshace en polvo, hecho con él, que
  recibe el dibujo del que cae: `dust:piece()`, con dónde está su pie (`x`, `y`), hasta qué distancia a cada lado de ese
  punto cae su polvo (`wide`) y la actualización del reloj de los looks en que se deshace su última fila (`ends`), tal
  como las cuenta `self:updates()`. Si lo tomas, el dibujo se deshace sin el polvo del juego.
- `load_morph_ball_in_depth(self, item)`: la Morph Ball tendida en su sala como un modelo 3D, hecha cuando se sabe por
  primera vez que su objeto es la Morph Ball, que recibe el objeto como un look ve una cosa de la sala. Si la tomas, se
  ven los dibujos propios del objeto.
- `draw_ceres_steam_up(self, vent)`, y `draw_ceres_steam_down`, `draw_ceres_steam_left`, `draw_ceres_steam_right`: un
  respiradero de vapor, por el nombre del archivo de su definición (`objects/ceres_steam_up.json`), que el vapor propio del
  juego dibuja en su lugar. Sus dibujos se vuelven transparentes, y el juego los sigue leyendo. Recibe el respiradero tal como
  lo ve un look: dónde está (`vent:position()`), su definición (`vent:definition()`), si echa su chorro ahora (`vent:jets()`,
  el chorro estallando, alargándose o lleno) y hacia dónde apunta (`vent:way_x()`, `vent:way_y()`, un paso de uno, nil mientras
  no muestra nada).
- `draw_glass_tube(self, tube)`: el tubo de cristal de Maridia, por el nombre del archivo de su definición
  (`objects/glass_tube.json`), cada fotograma mientras está en la sala: recibe el tubo tal como lo ve un look, el dibujo que
  muestra ahora cada uno de sus fragmentos donde se dibuja, y la imagen reflejada al otro lado del tubo de cada fragmento que se
  muestra en los dos sitios (`tube:shards()`, cada uno como un dibujo que el juego mostró, que `pen:picture_seen` dibuja). Los
  dibujos de sus fragmentos y burbujas se vuelven transparentes mientras tu función dibuja en su lugar; el tubo, su estallido y
  sus sonidos son del juego. Al estallar muestra el aviso `glass_tube_shattered`.
- `draw_<nombre>(self, effect)` para un efecto que el juego reproduce desde un archivo de datos, por el nombre de ese archivo,
  como `draw_big_dust_cloud` para `effects/big_dust_cloud.json`: recibe el efecto tal como lo ve un look, el centro de su dibujo,
  ese dibujo como un dibujo que el juego mostró (`effect:picture_seen()`, que `pen:picture_seen` dibuja, nil mientras no muestra
  ninguno), sus colores y el paso de su línea de tiempo que muestra (`effect:step()`, desde cero, en el orden de su archivo).
  Sus dibujos se hacen transparentes mientras tu función dibuja en su lugar.
- `draw_diving_splash(self, effect)` y `draw_lava_spray(self, effect)`: la salpicadura que el juego deja donde los pies del
  jugador cruzan la superficie del agua, y la de la lava o el ácido, recibida como cualquier efecto. Donde se dibujan el agua, la
  lava o el ácido propios del juego, estos lanzan en su lugar una salpicadura propia, una corona, un chorro y gotas, sobre los
  píxeles del juego; con la tuya en su lugar no lanzan ninguna por los pies del jugador, y sí las de los enemigos, las de
  vadear y las de una cabeza que asoma. Si tomas `draw_liquid` y no estas, se ve la salpicadura del cartucho.
- `draw_bubbles(self, effect)`: las burbujas de la respiración de Samus bajo el agua, recibidas como cualquier efecto. Junto al agua
  propia del juego, dibuje quien dibuje el líquido, el juego dibuja en su lugar un soplo de burbujas propias, justo sobre el
  líquido.
- `draw_mother_brain_glass_shard(self, shard)`: un fragmento del cristal de Mother Brain mientras vuela, por el nombre de su
  archivo de datos (`bosses/mother_brain_glass_shard.json`): recibe el disparo tal como lo ve un look, dónde está, el centro de
  su dibujo y el paso de su línea de tiempo que muestra (`shard:step()`). Sus dibujos se hacen transparentes mientras tu
  función dibuja en su lugar.
- `draw_<name>(self, shot)` para un disparo lanzado desde el archivo de datos de un tipo de disparo, por el nombre de ese
  archivo, como `draw_bomb_burst` para el estallido de la bomba de Samus (`samus/shots/bomb_burst.json`): recibe el disparo
  tal como lo ve un look, como el fragmento del cristal, y el dibujo que muestra como un dibujo que mostró el juego
  (`shot:picture_seen()`, que dibuja `pen:picture_seen`, nil mientras no muestra ninguno). Sus dibujos se hacen transparentes
  mientras tu función dibuja en su lugar.
- `draw_eye_door_spit(self, spit)`: lo que escupe el ojo de una puerta con ojo, por el nombre de su archivo de datos
  (`enemies/eye_door_spit.json`), al formarse, al volar y al estallar: recibe el disparo tal como lo ve un look, y cuál de sus
  líneas de tiempo reproduce, por su archivo (`spit:timeline()`): al escupirse (`enemies/eye_door_spit/fired.json`), al estallar
  en la sala (`enemies/eye_door_spit/burst.json`) o al darle un disparo (`enemies/eye_door_spit/shot.json`). Sus dibujos se
  hacen transparentes mientras tu función dibuja en su lugar.
- `draw_pickup(self, drop)`: lo que un enemigo deja para recoger, tirado en la sala, cada uno por este único nombre: recibe
  lo que deja tal como lo ve un look, lo que ocupa de la sala (`drop:body()`, como se te dice al recogerlo o al acabarse su
  tiempo), el dibujo que muestra ahora (`drop:picture()`, por su ruta) y dónde está lo que muestra (`drop:picture_rect()`), ese
  dibujo como se dan los de un enemigo al morir (`drop:picture_seen()`, que dibuja `pen:picture_seen` y cuyo `pixels()` da cada
  píxel dibujado de él, dónde y de qué color; dibuja con este lo que se deja, pues un misil o un supermisil muestra parte del
  dibujo de uno en vuelo, girada para que apunte hacia arriba, y `drop:picture()` lo nombra tal como está en su archivo), si
  ese dibujo es su destello (`drop:flashes()`) y cuánto tiempo le queda (`drop:updates_left()`). Su dibujo se hace
  transparente mientras tu función dibuja en su lugar. Al dejarse se te dice `on_drop_made(self, x, y, made)`, con lo que se
  deja (`made.drop`, lo mismo que recibe `draw_pickup`) y el enemigo del que vino (`made.enemy`, el mismo con que se dijo su
  muerte, tanto si lo dejó al morir como si lo dejaron después sus restos; nil para lo que no dejó ningún enemigo); al irse,
  `on_drop_taken` o, acabado su tiempo, `on_drop_ran_out`.
- `draw_<nombre>(self, remains)` para lo que deja un enemigo donde murió, por el nombre del archivo de datos de la muerte que
  reproduce, como `draw_enemy_death_small` para `effects/enemy_death_small.json`: recibe los restos tal como los ve un look,
  dónde están (`remains:position()`, donde estaba el enemigo al decírsele su muerte), el centro del dibujo que muestran
  (`remains:middle()`) y si el juego muestra la muerte deshaciéndose en polvo en su lugar (`remains:crumbles()`, como muestra
  a un enemigo que mata una power bomb con los efectos 3D encendidos), decidido antes de que tu look los dibuje por primera
  vez. Sus dibujos se hacen transparentes mientras tu función dibuja en su lugar.
- `load_particle_rain(self, rain)`: la lluvia propia del juego, que coloca el Landing Site (`"kind": "particle_rain"`),
  con su lluvia lejana detrás de la sala, sus salpicaduras, el rayo que cae cuando destella el relámpago y el cielo que saca de la
  oscuridad, y los dibujos de lluvia del cartucho, que se ven en su lugar con los efectos 3D apagados: recibe la lluvia tal como la ve un look, si cae ahora (`rain:falls()`), siempre al principio y si no según llueva
  en el tiempo de la partida, como caería la lluvia del juego.

- `load_<nombre>(self, thing)` para algo que una sala coloca y solo se ve, como la lluvia (`load_particle_rain`): el del
  juego no se crea mientras se muestra tu look, y tu look dibuja en su lugar con sus propios pinceles y pasadas. Recibe
  aquello cuyo lugar toma tal como lo ve un look, donde el juego lo da, como da la lluvia, y si no el nombre que el archivo
  de la sala da a la cosa. Se llama una vez, cuando se crearía la cosa: al preparar la sala o, para algo que el juego crea
  mientras se juega, en mitad de la actualización que lo crea, antes del `step` de esa actualización. Si tu
  look deja de mostrarse en la sala, al cambiar la pantalla, se crea el del juego, y se deja de nuevo cuando el tuyo vuelve
  a mostrarse.
- `draw_<nombre>(self, thing)` para algo que el juego necesita, como el líquido de la sala (`draw_liquid`), llamado en cada
  fotograma y dado la cosa tal como la ve un look: la cosa sigue ahí, y su sonido y lo que hace son del juego; lo que se
  dibuja de ella es tuyo, y lo del juego solo donde tu función llama a `self:draw_base()`.

## Cuando algo está mal

Un archivo de un mod se lee cuando el juego lo necesita, y el código se ejecuta cuando se llama, así que un error aparece donde
está. El juego se detiene entonces en una pantalla que dice qué mod, qué archivo, qué línea si la hay y qué pasa, con **TITLE** y
**MODS** debajo. El error completo queda en el registro del juego.

**Mientras haces un mod,** inicia el juego con la carpeta de tu mod: `SuperMetroidRebirth.exe --mod="C:\ruta\a\mi-mod"`. Se juega
con él donde está, solo esa vez, y no se instala nada. En la página de tu mod, **READ AGAIN** toma sus archivos como están ahora,
código incluido, sin reiniciar. (Está en el lugar de **UPDATE**, en un mod sin `source`.)

## Partidas guardadas

Una partida guardada no lleva nada de los mods. Se juega con ellos como los tiene la página MODS del jugador: tu mod activado o no, sus
opciones como están ahí, en la versión instalada. Así, una actualización de tu mod llega a todas las partidas, y una partida puede seguir
sin él: la guardada en una sala tuya no se puede jugar hasta que el mod vuelva a estar activado.

## Mods que se necesitan

En el manifiesto, `"requires": { "base-mod": "[1.0.0, 2.0.0)" }` nombra los mods que el tuyo necesita activados, con las versiones
que sirven, y `"conflicts": ["other-mod"]` los que no pueden estar a su lado. Se le dice al jugador, y tu mod queda fuera hasta
que se arregle.
