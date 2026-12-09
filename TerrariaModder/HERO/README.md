# HERO para TerrariaModder

Esta carpeta contiene el **primer adaptador de compatibilidad** de HERO para TerrariaModder 0.4.4.

## Estado real

- Proyecto C# tipo plugin, destino .NET Framework 4.8.
- Manifiesto para TerrariaModder.
- Panel arrastrable usando la biblioteca UI oficial.
- Atajo F8 para abrir/cerrar.
- Configuración propia de HERO.
- Comando de diagnóstico `hero.status`.
- No contiene ni incorpora `Exploit/`.

**Esto todavía no es el port completo del panel HERO de tModLoader.** El panel original depende de APIs internas de Terraria/tModLoader y de renderizado XNA; sus pestañas, comandos y funciones deben migrarse y probarse módulo por módulo. Esta primera entrega solo verifica la integración del plugin y su UI básica. No se debe anunciar como build final ni como port completo hasta compilarla y probarla en el juego.

## Estructura de carpetas esperada

Clona ambos repositorios dentro de la misma carpeta padre:

```
tmod/
├── g4/
│   └── TerrariaModder/HERO/
└── terraria-modder/
    ├── src/Core/
    └── Terraria/
        └── Terraria.exe
```

La referencia al Core en `HERO.csproj` espera esa estructura. Ejecuta primero `setup.bat` en el repositorio terraria-modder para enlazar la instalación local de Terraria y preparar el Core.

## Compilar

Desde PowerShell, dentro de `g4/TerrariaModder/HERO`:

```powershell
dotnet restore .\HERO.csproj
dotnet build .\HERO.csproj -c Release
```

El ensamblado esperado es `build\HERO\HERO.dll` dentro del repositorio g4.

Requisitos: Windows 10/11, .NET SDK 6 o posterior, .NET Framework 4.8 Developer Pack y Terraria de PC instalado. El proyecto Core de TerrariaModder referencia Terraria.exe y los ensamblados XNA de la instalación enlazada por `setup.bat`.

## Instalar manualmente

1. Instala TerrariaModder 0.4.4 y verifica que el juego inicia con `TerrariaInjector.exe`.
2. Crea `TerrariaModder\mods\hero\` junto a `Terraria.exe`.
3. Copia `HERO.dll` y `manifest.json` a esa carpeta.
4. Inicia el juego con `TerrariaInjector.exe`.
5. Pulsa F6 y confirma que aparece HERO en la lista de mods.
6. Entra a un mundo y pulsa F8.

No reemplaces archivos del Core. Para volver a vanilla, inicia `Terraria.exe`.

## Siguiente fase

Migrar las pestañas y funciones originales conservando su comportamiento donde la API de TerrariaModder lo permita; adaptar especialmente WorldEdit, perfiles, registros, consola y sincronización multijugador. Cada función debe validarse en single-player y multijugador antes de marcarse como terminada.
