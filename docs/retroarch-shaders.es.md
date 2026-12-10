# Filtros de shaders de RetroArch

[English](retroarch-shaders.md) · **Español**

Rebirth puede dibujar su imagen a través de los presets de shaders de RetroArch: pantallas CRT, scanlines, LCD de
portátiles, suavizado xBR y el resto. El juego no incluye ninguno. Los obtienes de RetroArch y los pones en la carpeta
`filters` del juego.

## 1. Consigue los shaders

Descarga los paquetes de shaders de RetroArch. Son los mismos archivos que descarga el Online Updater de RetroArch:

- **Shaders Slang** (el formato actual de RetroArch; la colección más grande):
  [shaders_slang.zip](https://buildbot.libretro.com/assets/frontend/shaders_slang.zip)
- **Shaders GLSL** (el formato antiguo):
  [shaders_glsl.zip](https://buildbot.libretro.com/assets/frontend/shaders_glsl.zip)

Los mismos shaders están en GitHub, en [libretro/slang-shaders](https://github.com/libretro/slang-shaders) y
[libretro/glsl-shaders](https://github.com/libretro/glsl-shaders). Si tienes RetroArch instalado, su carpeta `shaders`
ya contiene `shaders_slang` y `shaders_glsl`, y puedes copiar esas.

## 2. Ponlos en la carpeta filters

La carpeta `filters` está en la carpeta de archivos propia del juego, junto a `saves` y `options.json`:

| Plataforma | Carpeta |
| --- | --- |
| Windows | `%APPDATA%\Godot\app_userdata\Engine\filters` |
| Linux | `~/.local/share/godot/app_userdata/Engine/filters` |
| Iniciado desde RecompLauncher | `filters` en la carpeta de datos del juego |

Al abrir la página FILTER de las opciones se crea la carpeta si todavía no existe. En Windows, pega la ruta en la
barra de direcciones del Explorador de archivos para ir allí.

Descomprime cada paquete en una carpeta propia dentro de `filters`, conservando todas sus subcarpetas. Los presets
encuentran sus shaders e imágenes por rutas relativas a ellos mismos, así que un preset sacado de su paquete no se
cargará:

```
filters/
  shaders_slang/
    crt/
      crt-royale.slangp
      ...
    handheld/
    include/
    ...
  shaders_glsl/
    crt/
    ...
```

Puedes instalar un paquete o los dos. Con los dos, las carpetas con el mismo nombre (`crt`, por ejemplo) aparecen dos
veces en el menú, primero la de GLSL.

Android todavía no es compatible: allí la carpeta del juego está en el almacenamiento privado de la aplicación, donde
no puedes copiar archivos.

## 3. Elige un preset

Abre **Options → GRAPHICS → FILTER**:

- **FOLDER** recorre todas las carpetas que contienen presets, mostradas por su propio nombre (`CRT`, `HANDHELD`, ...).
- **PRESET** recorre los presets de esa carpeta. `OFF` va antes del primero y desactiva el filtro.
- **STATUS** muestra `ON` cuando la imagen se dibuja a través del preset, `OFF` sin ninguno, y `CAN'T USE` cuando el
  preset no se puede dibujar. El motivo se escribe en el registro del juego (`logs/godot.log`, junto a la carpeta
  `filters` en Windows y Linux).

El filtro cubre toda la imagen, incluidos el HUD y los menús. El juego recuerda la elección como cualquier otra opción.

## Presets probados

Estos se instalaron de los paquetes de arriba y se comprobaron en el juego el 2026-12-07:

| Paquete | Presets |
| --- | --- |
| Slang | `crt/crt-royale`, `crt/crt-guest-advanced`, `crt/zfast-crt`, `edge-smoothing/xbrz/xbrz-freescale`, `ntsc/ntsc-adaptive`, `handheld/lcd-grid-v2` |
| GLSL | `crt/crt-geom`, `crt/crt-easymode`, `xbr/xbr-lv2`, `scanlines/scanline` |

La mayoría de los demás presets también se cargan. Algunos necesitan funciones que el renderizador de Godot no tiene, y
esos muestran `CAN'T USE`. Si un preset se carga pero se ve distinto que en RetroArch, repórtalo en
[GitHub Issues](https://github.com/MrJackSpade/SuperMetroidDecomp/issues) e indica la ruta del preset dentro del
paquete.
