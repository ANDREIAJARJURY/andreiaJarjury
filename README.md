# NEXUS — Simulador Táctico (`v1.0.0-rc.1`)

Versión candidata a liberación (**Release Candidate 1**) de `SimuladorNexusWinFormsjarjury` (C# Windows Forms, .NET Framework 4.7.2 + SQL Server), preparada para pruebas de control de calidad (QA)[cite: 8, 10].

## Funcionalidades disponibles
- Inicialización de cadete (alias, edad, clase táctica, sector inicial, energía y estabilidad)[cite: 7, 8].
- Exploración y mapa táctico por sectores (`IRIS-07 // Valle de Cristal`, `IRIS-12 // Sector Abisal`, `IRIS-21 // Zona de Interferencia`) con movimiento `W/A/S/D` o flechas[cite: 7, 8].
- Combate por turnos (Bláster, Plasma, maniobra evasiva), escudo deflector, sobrecarga, descanso, rescate de `Vanguard-01`, jefe final y efectos de sonido[cite: 7, 8].
- Inventario con uso/equipamiento de ítems[cite: 7, 8].
- Guardado y carga de partida en SQL Server mediante `RepositorioPartidaSql` (`GUARDAR` y `CARGAR`).

## Instalación, configuración y ejecución
1. **Ejecución directa desde Release:** descarga `SimuladorNexusWinForms-v1.0.0-rc.1.zip` desde la sección Releases, descomprímelo y ejecuta `SimuladorNexusWinFormsjarjury.exe`[cite: 8, 12].
2. **Compilación en Visual Studio:** abre el proyecto en Visual Studio (`.NET Framework v4.7.2`), selecciona la configuración **Release** y compila (`Ctrl + Shift + B`)[cite: 10].
3. **Base de datos SQL Server:** asegúrate de tener activa la base de datos `SimuladorNexusDB` en SQL Server (`JOKERWARS\SQLEXPRESS` por defecto) con autenticación integrada, sin contraseñas en el código.

## Datos de prueba
- **Alias:** `Shadow-07`[cite: 7, 8]
- **Edad:** `22`[cite: 7, 8]
- **Clase:** `Vanguardia`[cite: 7, 8]
- **Sector:** `IRIS-07 // Valle de Cristal`[cite: 7, 8]
- **Energía / Estabilidad iniciales:** `100` / `100`[cite: 7, 8]

## Limitaciones conocidas
- La cadena de conexión por defecto apunta a `JOKERWARS\SQLEXPRESS`; en otros equipos puede requerir ajuste de instancia o tener el servicio SQL Server encendido.
- Al guardar y cargar se restauran cadete, sector, posición, estadísticas, estado vital e inventario, pero no se guarda el estado de las casillas modificadas del mapa ni un combate activo en curso.
