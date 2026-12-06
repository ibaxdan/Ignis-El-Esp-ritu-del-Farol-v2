# Ignis: El Espíritu del Farol

Proyecto de videojuego desarrollado en Unity.

## 🎮 Enlace a Itch.io (Jugar / Descargar)
Puedes jugar la versión web o descargar el ejecutable directamente desde nuestra página oficial en Itch.io:
👉 **[Jugar Ignis: El Espíritu del Farol en Itch.io](https://badan1-42.itch.io/ignis-el-espiritu-del-farol-v2)**

### Instalación de la versión jugable (Build)
1. Ingresa al enlace de **Itch.io** indicado arriba.
2. Si deseas jugarlo en tu computadora, haz clic en **Download** para descargar el archivo comprimido (`.zip`).
3. Extrae todo el contenido del `.zip` en una carpeta de tu equipo.
4. Ejecuta el archivo `.exe` del juego para iniciar.

---

## 🛠️ Instrucciones de Instalación (Proyecto en Unity)

Si deseas abrir, explorar o modificar el código fuente y las escenas dentro del motor de Unity, sigue estos pasos:

### 1. Requisitos previos
* **Unity Hub** instalado en tu computadora.
* **Editor de Unity** instalado (se recomienda usar exactamente la versión especificada dentro de `ProjectSettings/ProjectVersion.txt` para evitar errores de compatibilidad).
* **Git** instalado (opcional, si vas a clonar el repositorio por consola).

### 2. Descargar el código fuente
Elige una de estas dos opciones:
* **Opción A (Con Git):** Abre una terminal y ejecuta `git clone [https://github.com/ibaxdan/Ignis-El-Esp-ritu-del-Farol-v2.git](https://github.com/ibaxdan/Ignis-El-Esp-ritu-del-Farol-v2.git)`
* **Opción B (Descarga directa):** En esta página de GitHub, haz clic en el botón verde **Code** > **Download ZIP** y descomprime la carpeta en tu equipo.

### 3. Abrir el proyecto en Unity Hub
1. Abre **Unity Hub**.
2. Ve a la pestaña **Projects** y haz clic en el botón **Add** (o *Add project from disk*).
3. Busca y selecciona la carpeta raíz del proyecto descargado (`Ignis-El-Esp-ritu-del-Farol-v2`).
4. Verifica que en la columna *Editor Version* coincida con la versión recomendada del proyecto (si no la tienes instalada, Unity Hub te dará la opción de instalarla).
5. Haz clic sobre el nombre del proyecto en la lista para abrirlo.
   > **Nota importante:** La primera vez que abras el proyecto tardará varios minutos mientras Unity regenera automáticamente las carpetas locales ignoradas (`Library`, `Temp`, `Logs`) y compila los shaders y paquetes.

### 4. Ejecutar el juego en el Editor
1. Una vez cargado el editor, dirígete a la ventana **Project** en la parte inferior.
2. Navega hacia la carpeta `Assets/Scenes`.
3. Haz doble clic sobre la escena principal para cargarla en el visor.
4. Presiona el botón **Play (▶)** en la barra superior central de Unity para probar el juego.

---

## 📁 Estructura del Repositorio
* `Assets/` — Escenas, scripts en C#, audio, sprites, shaders, materiales y recursos del juego.
* `Packages/` — Dependencias y paquetes configurados en el Unity Package Manager.
* `ProjectSettings/` — Configuración global del proyecto, controles (Inputs), gráficos y versión del motor.
* `README.md` — Documentación general, instrucciones de instalación y enlace a Itch.io.
