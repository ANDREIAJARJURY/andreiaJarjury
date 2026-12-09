```markdown
# ENGINEERING REVIEW — NEXUS (`SimuladorNexusWinForms`)

## Misión 01 — Technical Assessment

### 1. Lógica de programación (variables, condicionales o ciclos)
- **Ubicación:** `NexusCore.cs` — `Cadete.SubirNivelSiCorresponde()` y propiedades `Energia` / `Estabilidad`.
- **Código:**
  ```csharp
  public bool SubirNivelSiCorresponde()
  {
      bool subio = false;
      while (Experiencia >= 100)
      {
          Experiencia -= 100;
          Nivel++;
          SaludMax += 20;
          Salud = SaludMax;
          AtaqueBase += 7;
          subio = true;
      }
      return subio;
  }

```

* **Qué hace y por qué importa:** evalúa en un bucle si la experiencia alcanza para subir de nivel, ajusta los contadores y mejora las estadísticas del cadete. Evita que el progreso se quede estancado cuando se ganan grandes cantidades de XP de una sola vez.

### 2. Arreglos o colecciones

* **Ubicación:** `NexusCore.cs` — `MotorNexus._mapasBase` (`char[][,]`) y `Cadete.Inventario` (`List<Item>`).
* **Código:**
```csharp
private readonly char[][,] _mapasBase = new char[3][,];
public List<Item> Inventario { get; } = new List<Item>();

```


* **Qué hace y por qué importa:** almacena las matrices de cada sector (`IRIS-07`, `IRIS-12` e `IRIS-21`) y la lista dinámica de objetos recolectados o equipados durante la partida. Permite recorrer celdas, recoger suministros y consumir ítems sin tamaño fijo.

### 3. Programación orientada a objetos

* **Ubicación:** `NexusCore.cs` — clase abstracta `Personaje` y clases derivadas `Cadete` y `EnemigoBase`.
* **Código:**
```csharp
public abstract class Personaje
{
    public string Nombre { get; protected set; }
    public int Salud { get; set; }
    public int SaludMax { get; protected set; }
    public int AtaqueBase { get; set; }
    public string ArteAscii { get; protected set; } = "";
}

```


* **Qué hace y por qué importa:** centraliza propiedades comunes como `Nombre`, `Salud`, `SaludMax` y `AtaqueBase`, diferenciando luego el comportamiento y estadísticas de `Cadete` (según `ClaseTactica`) y `EnemigoBase` (incluyendo jefes con `EsJefe`).

### 4. Formularios y eventos en Windows Forms

* **Ubicación:** `Form1.cs` — `Form1()`, `Form1_KeyDown` y `ActualizarInterfaz()`.
* **Código:**
```csharp
_motor.OnLog += AgregarLog;
_motor.OnEstadoActualizado += ActualizarInterfaz;
KeyDown += Form1_KeyDown;

```


* **Qué hace y por qué importa:** conecta los eventos del motor del juego (`OnLog` y `OnEstadoActualizado`) y las teclas de movimiento (`W/A/S/D` o flechas) con la interfaz gráfica. Mantiene sincronizados el HUD, el mapa, el inventario y la bitácora sin mezclar toda la lógica en los controles.

### 5. Integración de C# con SQL Server

* **Estado actual:** **Mejora pendiente** en los archivos revisados (`Form1.cs`, `NexusCore.cs`, `Program.cs` y `SimuladorNexusWinFormsjarjury.csproj` no incluyen todavía conexión `SqlConnection` / `SqlCommand` ni capa de acceso a datos).
* **Por qué importa y qué falta:** hoy el estado vive en memoria durante la ejecución y se pierde al cerrar o iniciar una nueva sesión. Falta incorporar la cadena de conexión, consultas parametrizadas con manejo de errores y los métodos de guardado/carga en SQL Server.

---

## Misión 02 — Database Assessment

En el código actual de `SimuladorNexusWinForms` aún no existe una base de datos SQL Server conectada ni tablas creadas en el proyecto.

| Tabla | Create | Read | Update | Delete |
| --- | --- | --- | --- | --- |
| Jugadores / Cadetes | Pendiente | Pendiente | Pendiente | N/A |
| Partidas | Pendiente | Pendiente | Pendiente | Pendiente |
| Estado / Estadísticas | Pendiente | Pendiente | Pendiente | N/A |
| Inventario de partida | Pendiente | Pendiente | Pendiente | Pendiente |

* **Verificación de guardar y continuar partida:** **Pendiente de implementar**. Actualmente `IniciarNuevaPartida(...)` reinicia al cadete, su inventario y el mapa desde cero, y no existe persistencia en disco o SQL Server para reanudar una partida tras cerrar el programa.
* **Principales mejoras pendientes de base de datos:**
1. Diseñar y ejecutar los scripts de creación de base de datos y tablas relacionales con `PK` y `FK` para cadetes, partidas, estado vital e inventario.
2. Crear una clase dedicada de acceso a datos con consultas parametrizadas (`@parametro`), transacciones y captura de errores (`SqlException`).
3. Conectar el guardado y la carga/eliminación de partidas desde los controles de `Form1` hacia `MotorNexus`.



---

## Misión 03 — Infrastructure Request (Proxmox)

1. **Componentes a instalar:** aplicación de escritorio Windows Forms (`SimuladorNexusWinForms`) o servicio/backend si se centraliza acceso a datos, junto con la base de datos de NEXUS y sus scripts de inicialización.
2. **Sistema operativo y software:** Windows Server o estación Windows compatible con `.NET Framework 4.7.2` para ejecutar el binario WinForms, y Microsoft SQL Server (Express o Developer/Standard según entorno de pruebas) con SSMS para administración.
3. **Recursos estimados (vCPU, RAM y almacenamiento):**
* **vCPU:** 2 vCPU.
* **RAM:** 4 GB (recomendado 6–8 GB si corre SQL Server junto con herramientas de prueba en la misma VM).
* **Almacenamiento:** 30–40 GB en disco SSD/NVMe para el sistema operativo, motor SQL Server, base de datos y respaldos.


4. **Motor de base de datos y versión:** Microsoft SQL Server (versión actual compatible con el entorno del laboratorio/bootcamp, por ejemplo SQL Server 2019 o 2022).
5. **Forma de conexión:** conexión desde la aplicación C# mediante `SqlConnection` (red local/VPN o instancia configurada en el servidor, autenticada de forma segura y sin credenciales hardcodeadas en el código).
6. **Justificación de recursos:** la aplicación es un simulador táctico 2D ligero en Windows Forms con mapas en grilla y eventos por turnos/acciones, por lo que no exige GPU de alto cómputo; el consumo principal proviene del sistema operativo, el motor SQL Server en memoria y las pruebas de lectura/escritura de partidas.

```[cite: 14, 16, 17, 18]

Recuerda que este borrador corresponde a los archivos `Form1.cs`, `NexusCore.cs`, `Program.cs` y `SimuladorNexusWinFormsjarjury.csproj`; si en tu repositorio de GitHub tienes otro código distinto (por ejemplo, una versión de consola en `Program.cs`), ajusta los nombres y fragmentos para que reflejen exactamente lo que está subido ahí[cite: 14, 16, 17, 18, 58].

```
