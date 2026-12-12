# Mods

[English](mods.md) · **Español**

Un mod cambia lo que el juego muestra, reproduce o usa: sus imágenes, su música, sus sonidos, sus textos, sus filtros o
los valores de los que está hecho su juego. Los mods se buscan, se instalan, se activan y desactivan, se ordenan, se
actualizan y se desinstalan en la página **MODS** de la pantalla de título. Se guardan en los datos propios del juego,
así que una actualización del juego, y los recursos creados de nuevo a partir de tu ROM, los dejan tal como están.

## La página MODS

En la pantalla de título, elige **MODS**.

- **INSTALLED** lista los mods que has instalado, de arriba abajo del orden, cada uno **ON** u **OFF**. Elige uno para
  ver sus detalles, y:
  - **ENABLED** lo activa o lo desactiva.
  - Cada una de sus opciones, si tiene, con el nombre que le da el mod, activa o desactiva esa parte del mod por sí
    sola. Con el cursor sobre una opción, la página dice lo que hace.
  - **MOVE UP** y **MOVE DOWN** cambian su puesto en el orden. Un mod más arriba en la lista gana a los de debajo.
  - **UPDATE**, para un mod de un repositorio, instala la versión más reciente de allí hecha para tu juego, si es más
    nueva que la instalada.
  - **UNINSTALL** lo quita.
- **BROWSE** lista los mods que los repositorios ofrecen a tu juego: el repositorio propio del juego, siempre, y los que
  añadas. Elige uno para ver sus detalles, e instálalo con **INSTALL**, actualízalo a una versión más nueva con
  **UPDATE**, o quítalo con **UNINSTALL**.
  - **SEARCH** reduce la lista a los mods cuyo nombre, autor o descripción contiene lo que escribas.
  - **REPOSITORIES** lista los repositorios. **ADD REPOSITORY** pide un repositorio de GitHub, como
    `propietario/repositorio` (también sirve una dirección `https://github.com/...`); elige uno que añadiste para
    quitarlo con **REMOVE**. Los mods que instalaste de él se quedan.
- **IMPORT** abre el selector de archivos de tu sistema. Elige el archivo de un mod (`.zip`), o una hoja de sprites de
  SpriteSomething (`.png`), que el juego convierte en un conjunto de sprites y instala como un mod propio.

Los detalles de un mod dan su versión y su autor, las versiones del juego para las que está hecho, el repositorio del
que viene, si cambia el juego, y lo que hace.

Un mod instalado con el mismo id que uno ya instalado ocupa su lugar, y conserva su puesto en el orden y si está
activado. Si un mod no se puede instalar, la página dice por qué, y lo que estaba instalado queda como estaba. No se
descarga nada a menos que lo pidas: un repositorio se lee cuando abres **BROWSE**.

## Cómo se ponen los mods sobre el juego

Cada archivo que el juego lee se busca en los mods activados, de arriba abajo de la lista, y después en los recursos
propios del juego.

- **Un archivo** (una imagen, un sonido, una pieza de música) se lee del primer mod que lo tiene.
- **Un archivo de datos** (`.json`) se lee valor por valor: cada valor viene del primer mod cuya copia del archivo lo da,
  y un valor que ningún mod da viene del propio juego. Un mod cambia solo los valores que nombra, por profundo que estén
  en el archivo. Un valor que un mod da como `null` es `null`: no se pregunta por él a los mods de debajo ni al juego.

Las opciones activadas de un mod se colocan sobre los archivos propios del mod, una opción más arriba en la lista del mod
sobre las de debajo.

## TAS SYNC

Con **TAS SYNC** activado, el juego se ciñe al original fotograma a fotograma. Un mod que pueda cambiar el juego queda
apartado entonces. Los archivos propios de un mod, y cada una de sus opciones, se juzgan por separado: una parte es solo
de aspecto o de sonido cuando todos sus archivos son de estos tipos, y solo esas partes siguen activas con TAS SYNC:

- imágenes (`.png`);
- sonidos y música (`.ogg`), y tus propias pistas de música (`.pcm`, `.wav`);
- la lista de capas de un sonido (`.layers.json`);
- idiomas (`languages/`);
- filtros (`filters/`);
- los colores de Samus (`samus/colours.json`), que da un conjunto de sprites.

Los detalles de un mod dicen CHANGES PLAY de un mod con alguna parte que lleva cualquier otra cosa.

## Versiones del juego

Un mod dice para qué versiones del juego está hecho como NuGet escribe un rango de versiones:

| Rango | Versiones del juego |
| --- | --- |
| `1.5.0` | la 1.5.0 y todas las posteriores |
| `[1.5.0, 2.0.0)` | desde la 1.5.0, hasta la 2.0.0 sin incluirla |
| `[1.5.0, 2.0.0]` | desde la 1.5.0 hasta la 2.0.0 |
| `(, 2.0.0]` | hasta la 2.0.0 |
| `[1.5.0]` | solo la 1.5.0 |

Un corchete incluye su extremo, y un paréntesis lo deja fuera. Una versión de prueba va antes que su versión final, así
que `1.5.0-test.3` va antes que `1.5.0`: escribe `1.5.0-test` para incluir también las versiones de prueba de la 1.5.0.
**BROWSE** ofrece cada mod en su versión más reciente hecha para tu juego, e **IMPORT** instala solo un mod hecho para
él. Un juego que hayas compilado tú no tiene versión, y acepta cualquier mod.

## Crear un mod

Un mod es una carpeta de archivos que van en las mismas rutas que los recursos del juego. Para cambiar un archivo de
datos, da solo los valores que cambias. Para cambiar la altura de un salto en el agua, por ejemplo, el
`samus/samus.json` de un mod da solo ese valor dentro de sus `mediums`, y todos los demás valores del archivo siguen
siendo los del juego.

### Opciones

Un mod puede tener opciones: partes suyas que el jugador activa y desactiva por separado, en la página del mod. Los
archivos de cada opción van en la carpeta del mod `options/<id>/`, ordenados como los archivos propios del mod, y se
colocan sobre el juego solo mientras el mod y la opción están activados. El mod enumera sus opciones, en el orden en que
las muestra su página, con **options** en su manifiesto (o, en el mod de un repositorio, en su entrada de `mods.json`):

```json
"options": [
  { "id": "heavy", "name": "Heavy", "description": "Samus cae con más fuerza.", "on": false },
  { "id": "floaty", "name": "Floaty", "description": "Samus salta más alto.", "on": true }
]
```

- **id**: letras minúsculas, cifras, `-` y `_`, empezando por una letra o una cifra; da nombre a la carpeta de la opción.
- **name**, **description** (opcional): como las muestra la página del mod.
- **on**: si la opción está activada cuando se instala el mod, hasta que el jugador la cambie.

Cada opción que el mod enumera tiene su carpeta, y `options/` no lleva nada más. Una opción más arriba en la lista se
coloca sobre las de debajo cuando las dos dan un valor. Lo que el jugador eligió se guarda cuando el mod se actualiza,
para las opciones que sigue teniendo.

### Publicarlo en un repositorio

Todo repositorio de GitHub guarda sus mods como el propio del juego, en una carpeta `Mods` en su raíz:

```
Mods/
├── mods.json
└── mi-mod/
    ├── 1.0.0/
    │   └── music/
    │       └── crateria_arrival.pcm
    └── 1.1.0/
        └── music/
            └── crateria_arrival.pcm
```

`Mods/mods.json`, el manifiesto de versiones del repositorio, nombra cada mod por su id, y cada versión suya con las
versiones del juego para las que está hecha. Los archivos de una versión están en `Mods/<id>/<versión>/`.

```json
{
  "mods": {
    "mi-mod": {
      "name": "Mi mod",
      "author": "Yo",
      "description": "La llegada a Crateria, tocada por una orquesta.",
      "versions": {
        "1.0.0": "[1.5.0, 1.6.0)",
        "1.1.0": "1.6.0"
      }
    }
  }
}
```

- **id**: letras minúsculas, cifras, `-` y `_`, empezando por una letra o una cifra.
- **name**, **author**, **description** (opcional): como los muestra la página MODS.
- **versions**: cada versión, escrita como la escribe NuGet, con el rango de versiones del juego para las que está hecha.
- **options** (opcional): las [opciones](#opciones) del mod.

El juego lee el repositorio en su commit más reciente, y comprueba cada archivo que descarga con el hash que GitHub da de
él. La carpeta de una versión no lleva `mod.json` (el juego escribe uno a partir del manifiesto de versiones), ni
submódulos, ni archivos guardados con Git LFS. La carpeta [`Mods`](../Mods) del repositorio propio del juego tiene un
ejemplo.

### Compartirlo como archivo

Para compartir un mod como archivo para **IMPORT**, comprime su carpeta en un zip con un manifiesto, `mod.json`, en la
raíz del zip o en la raíz de su única carpeta:

```
mi-mod.zip
├── mod.json
└── music/
    └── crateria_arrival.pcm
```

```json
{
  "id": "mi-mod",
  "name": "Mi mod",
  "version": "1.0.0",
  "author": "Yo",
  "description": "La llegada a Crateria, tocada por una orquesta.",
  "game_versions": "[1.5.0, 1.6.0)",
  "source": "yo/mis-mods",
  "options": []
}
```

- **version**: escrita como la escribe NuGet.
- **game_versions**: el rango de versiones del juego para las que está hecho.
- **source** (opcional): el repositorio de GitHub cuya carpeta `Mods` lleva el mod, para que **UPDATE** encuentre allí
  versiones más nuevas.
- **options** (opcional): las [opciones](#opciones) del mod.

## Tipos de mods

- [Música personalizada (packs MSU-1)](custom-music.es.md)
- [Filtros de shaders de RetroArch](retroarch-shaders.es.md)
- Conjuntos de sprites de Samus: usa **IMPORT** con una hoja de SpriteSomething, o haz un mod con las imágenes que daría.
- Idiomas: un archivo en `languages/`, con el nombre del idioma, que tenga todos los nombres del archivo en inglés.
- Perfiles de física: el `samus/samus.json` de un mod da los valores del movimiento de Samus que cambia, y activa, en
  sus `rules`, cualquiera de las reglas que el juego tiene y el original no: `landing_holds_still`, `respin`,
  `quick_morph`, `backflip` y el resto de la lista del juego. Un perfil de física cambia el juego, así que TAS SYNC lo
  aparta.
- Armas: el `samus/weapons/<arma>.json` de un mod da los valores de un arma que cambia, entre ellos sus esperas entre
  disparos. Las formas de un arma con cada conjunto de equipo, sus `variants`, tienen nombre, así que un mod cambia una
  por su nombre.
- El repositorio propio del juego ofrece **Super Metroid Redux**, cuyas opciones son su **Physics**, su **Heavy
  Physics** (colocada sobre la física cuando las dos están activadas) y su **Weapon Cooldown**.
