# Mods

[English](mods.md) · **Español**

Un mod cambia lo que el juego muestra, reproduce o usa: sus imágenes, su música, sus sonidos, sus textos, sus filtros o
los valores de los que está hecho su juego. Los mods se instalan, se activan y desactivan, se ordenan y se desinstalan
en la página **MODS** de la pantalla de título. Se guardan en los datos propios del juego, así que una actualización del
juego, y los recursos creados de nuevo a partir de tu ROM, los dejan tal como están.

## Instalar un mod

En la pantalla de título, elige **MODS**.

- **IMPORT** abre el selector de archivos de tu sistema. Elige el archivo de un mod (`.zip`), o una hoja de sprites de
  SpriteSomething (`.png`), que el juego convierte en un conjunto de sprites y instala como un mod propio.
- **FROM GITHUB** pide un repositorio de GitHub, como `propietario/repositorio` (también sirve una dirección
  `https://github.com/...`), e instala el mod que lleva su versión más reciente.

Un mod instalado con el mismo id que uno ya instalado ocupa su lugar, y conserva su puesto en el orden y si está activado.
Si un mod no se puede instalar, la página dice por qué, y lo que estaba instalado queda como estaba.

Elige un mod de la lista para ver sus propias opciones:

- **ENABLED** lo activa o lo desactiva.
- **MOVE UP** y **MOVE DOWN** cambian su puesto en el orden. Un mod más arriba en la lista gana a los de debajo.
- **UPDATE**, para un mod cuyo manifiesto nombra su repositorio, instala la versión más reciente de allí si es más
  nueva que la instalada.
- **UNINSTALL** lo quita.

No se descarga nada a menos que lo pidas.

## Cómo se ponen los mods sobre el juego

Cada archivo que el juego lee se busca en los mods activados, de arriba abajo de la lista, y después en los recursos
propios del juego.

- **Un archivo** (una imagen, un sonido, una pieza de música) se lee del primer mod que lo tiene.
- **Un archivo de datos** (`.json`) se lee valor por valor: cada valor viene del primer mod cuya copia del archivo lo da,
  y un valor que ningún mod da viene del propio juego. Un mod cambia solo los valores que nombra, por profundo que estén
  en el archivo. Un valor que un mod da como `null` es `null`: no se pregunta por él a los mods de debajo ni al juego.

## TAS SYNC

Con **TAS SYNC** activado, el juego se ciñe al original fotograma a fotograma. Un mod que pueda cambiar el juego queda
apartado entonces. Un mod es solo de aspecto o de sonido cuando todos sus archivos son de estos tipos, y solo esos mods
siguen activos con TAS SYNC:

- imágenes (`.png`);
- sonidos y música (`.ogg`), y tus propias pistas de música (`.pcm`, `.wav`);
- la lista de capas de un sonido (`.layers.json`);
- idiomas (`languages/`);
- filtros (`filters/`);
- los colores de Samus (`samus/colours.json`), que da un conjunto de sprites.

La página MODS dice CHANGES PLAY de un mod que lleva cualquier otra cosa.

## Crear un mod

Un mod es un zip. Sus archivos van en las mismas rutas que los recursos del juego, con un manifiesto, `mod.json`, en la
raíz del zip o en la raíz de su única carpeta:

```
mi-mod.zip
├── mod.json
└── music/
    └── crateria_arrival.pcm
```

`mod.json`:

```json
{
  "id": "mi-mod",
  "name": "Mi mod",
  "version": "1.0",
  "author": "Yo",
  "game_versions": "1.4",
  "source": "yo/mi-mod"
}
```

- **id**: letras minúsculas, cifras, `-` y `_`, empezando por una letra o una cifra. Nombra la carpeta del mod; un mod
  instalado con el mismo id sustituye al instalado.
- **name**, **version**, **author**: como los muestra la página MODS. Hacen falta un nombre y una versión.
- **game_versions**: las versiones del juego para las que está hecho el mod, como tú las escribas.
- **source** (opcional): el repositorio de GitHub, `propietario/repositorio`, cuyas versiones llevan el mod, para que
  **UPDATE** encuentre las más nuevas.

Para cambiar un archivo de datos, da solo los valores que cambias. Para cambiar la altura de un salto en el agua, por
ejemplo, el `samus/samus.json` de un mod da solo ese valor dentro de sus `mediums`, y todos los demás valores del archivo
siguen siendo los del juego.

## Publicar un mod en GitHub

Cada versión (release) del repositorio lleva el mod como **exactamente un archivo `.zip`**. GitHub publica una suma
SHA-256 de cada archivo de una versión, y el juego instala el zip solo si el archivo que descarga tiene esa suma.
**UPDATE** instala una versión más nueva cuando la etiqueta de la versión más reciente es distinta de la instalada.

## Tipos de mods

- [Música personalizada (packs MSU-1)](custom-music.es.md)
- [Filtros de shaders de RetroArch](retroarch-shaders.es.md)
- Conjuntos de sprites de Samus: usa **IMPORT** con una hoja de SpriteSomething, o haz un mod con las imágenes que daría.
- Idiomas: un archivo en `languages/`, con el nombre del idioma, que tenga todos los nombres del archivo en inglés.
- Física: valores de `samus/samus.json`.
