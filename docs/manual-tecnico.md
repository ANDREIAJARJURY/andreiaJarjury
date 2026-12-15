# MANUAL TÉCNICO
## NEXUS — Simulador Táctico

**Versión:** 1.0.0  
**Lenguaje:** C#  
**Interfaz gráfica:** Windows Forms  
**Framework:** .NET Framework 4.7.2  
**Base de datos:** Microsoft SQL Server  
**Repositorio:** https://github.com/ANDREIAJARJURY/andreiaJarjury

---

# 1. Introducción

El presente documento describe la arquitectura, tecnologías, organización del código y funcionamiento interno de NEXUS, un simulador táctico desarrollado en C# mediante Windows Forms.

El sistema implementa programación orientada a objetos (POO), separación de responsabilidades entre interfaz y lógica de negocio, administración de recursos y persistencia de partidas mediante SQL Server.

Este manual está dirigido principalmente a desarrolladores que necesiten instalar, configurar, comprender, mantener o continuar el desarrollo del proyecto.

# 2. Tecnologías utilizadas

| Tecnología | Aplicación dentro del proyecto |
|---|---|
| C# | Lenguaje principal de programación. |
| Windows Forms | Desarrollo de la interfaz gráfica. |
| .NET Framework 4.7.2 | Plataforma de ejecución. |
| SQL Server | Almacenamiento de información. |
| ADO.NET | Comunicación entre C# y SQL Server. |
| GitHub | Control de versiones y distribución. |
| Visual Studio | Entorno de desarrollo. |

# 3. Arquitectura del sistema

NEXUS utiliza una organización por responsabilidades que permite separar la presentación visual, la lógica del simulador y el acceso a los datos.

### 3.1. Capa de presentación

Está representada principalmente por `Form1.cs`.

Sus responsabilidades son:

- Mostrar la interfaz gráfica.
- Recibir las acciones del usuario.
- Presentar las estadísticas del cadete.
- Mostrar el mapa y el inventario.
- Actualizar los elementos visuales.
- Informar los resultados de las operaciones.

### 3.2. Capa de lógica de negocio

Está implementada principalmente en `NexusCore.cs`.

Contiene las clases y métodos que controlan:

- Creación del cadete.
- Exploración de sectores.
- Movimiento por el mapa.
- Combates.
- Administración de energía y estabilidad.
- Inventario.
- Experiencia y niveles.
- Misiones y eventos.

### 3.3. Capa de persistencia

Se encuentra implementada mediante la clase `RepositorioPartidaSql`, también ubicada en `NexusCore.cs`.

Esta clase utiliza ADO.NET para establecer conexiones con SQL Server y ejecutar operaciones sobre la base de datos.

Sus responsabilidades incluyen:

- Guardar partidas.
- Recuperar partidas.
- Actualizar partidas.
- Eliminar partidas.
- Recuperar los datos del cadete.
- Recuperar el estado vital.
- Recuperar los objetos del inventario.

# 4. Organización de archivos

La carpeta principal de la aplicación contiene los siguientes archivos:

| Archivo | Responsabilidad |
|---|---|
| `Program.cs` | Punto de entrada de la aplicación. |
| `Form1.cs` | Interfaz gráfica y eventos de usuario. |
| `Form1.Designer.cs` | Componentes del formulario. |
| `NexusCore.cs` | Clases, lógica del juego y persistencia SQL. |
| `App.config` | Configuración de ejecución de .NET. |
| `Properties/` | Recursos, información y configuración del proyecto. |

Los scripts de base de datos se encuentran en la carpeta `database`.

# 5. Programación orientada a objetos

El proyecto utiliza diferentes conceptos de POO para organizar el comportamiento del simulador.

### 5.1. Herencia

La clase abstracta `Personaje` representa las características generales de un personaje.

A partir de ella se desarrolla la clase `Cadete` y la clase `EnemigoBase`.

Esto permite reutilizar propiedades y comportamientos comunes.

### 5.2. Encapsulamiento

Se utilizan propiedades con restricciones de acceso para proteger determinados valores.

Por ejemplo, la energía y estabilidad del cadete se controlan mediante propiedades que limitan sus valores entre 0 y 100.

### 5.3. Abstracción

La clase `Personaje` define características comunes sin representar directamente un personaje concreto.

### 5.4. Enumeraciones

El proyecto utiliza enumeraciones para organizar los tipos de información.

Entre ellas:

- `TipoItem`
- `RarezaItem`
- `ClaseTactica`
- `TipoAlerta`

Estas enumeraciones permiten trabajar con valores definidos y facilitan la lectura del código.

# 6. Clases principales

### 6.1. Clase Form1

Es la clase principal de la interfaz gráfica.

Mantiene referencias al motor del simulador y al repositorio SQL.

Entre sus principales responsabilidades están:

- Construir la interfaz.
- Mostrar el registro inicial.
- Procesar los botones.
- Actualizar las estadísticas.
- Administrar los mensajes.
- Ejecutar las operaciones de guardado y carga.

### 6.2. Clase MotorNexus

Es el núcleo de la lógica del simulador.

Administra el estado de la partida y las acciones realizadas por el usuario.

Entre sus métodos principales se encuentran:

| Método | Función |
|---|---|
| `IniciarNuevaPartida()` | Crea un nuevo cadete y configura la sesión. |
| `CargarMapa()` | Establece el mapa del sector. |
| `MoverEnMapa()` | Controla el desplazamiento del personaje. |
| `ExplorarSector()` | Genera eventos de exploración. |
| `EjecutarAccionCombate()` | Procesa las acciones de combate. |
| `Descansar()` | Recupera recursos del cadete. |
| `UsarItem()` | Aplica el efecto de un objeto. |
| `AlternarEscudo()` | Activa o desactiva el escudo. |
| `AlternarSobrecarga()` | Cambia el modo de sobrecarga. |
| `RescatarExplorador()` | Ejecuta la misión de rescate. |
| `InvocarJefeFinal()` | Inicia el combate contra el jefe. |

### 6.3. Clase Cadete

Representa al personaje controlado por el usuario.

Almacena información como:

- Nombre.
- Edad.
- Clase táctica.
- Salud.
- Energía.
- Estabilidad.
- Nivel.
- Experiencia.
- Inventario.
- Ataque y evasión.

### 6.4. Clase Item

Representa los objetos disponibles dentro del simulador.

Cada objeto contiene:

- Nombre.
- Tipo.
- Valor.
- Rareza.
- Descripción.

### 6.5. Clase EnemigoBase

Representa a los enemigos encontrados durante la exploración y los combates.

Contiene información sobre su nombre, salud, ataque y características particulares.

### 6.6. Clase RepositorioPartidaSql

Administra las operaciones de persistencia utilizando SQL Server.

Utiliza `SqlConnection`, `SqlCommand`, `SqlDataReader` y transacciones de ADO.NET.

# 7. Diseño de la base de datos

La base de datos utilizada por el proyecto se denomina:

`SimuladorNexusDB`

Contiene cinco tablas principales.

### 7.1. Tabla CADETES

Almacena la información personal y las características iniciales del cadete.

Campos principales:

- IdCadete.
- Nombre.
- Edad.
- ClaseTactica.
- Evasion.
- AtaqueBase.
- FechaCreacion.

### 7.2. Tabla SECTORES_REALIDAD

Almacena los sectores disponibles.

Campos principales:

- IdSector.
- CodigoSector.
- NombreSector.
- IndiceMapa.

### 7.3. Tabla PARTIDAS

Registra las partidas almacenadas.

Campos principales:

- IdPartida.
- IdCadete.
- IdSector.
- PosX.
- PosY.
- SectoresExplorados.
- EnemigosDerrotados.
- ExploradorRescatado.
- JefeDerrotado.
- FechaGuardado.

### 7.4. Tabla ESTADO_VITAL

Almacena el estado del cadete en una partida.

Campos principales:

- IdEstado.
- IdPartida.
- Salud.
- SaludMax.
- Energia.
- Estabilidad.
- Nivel.
- Experiencia.
- EscudoActivo.
- ModoSobrecarga.

### 7.5. Tabla INVENTARIO_PARTIDA

Almacena los objetos correspondientes a cada partida.

Campos principales:

- IdItemPartida.
- IdPartida.
- NombreItem.
- TipoItem.
- RarezaItem.
- Valor.
- Descripcion.

# 8. Relaciones entre las tablas

La base de datos utiliza claves primarias y foráneas para relacionar los registros.

Las relaciones principales son:

- Un cadete puede estar relacionado con diferentes partidas.
- Un sector puede estar relacionado con diferentes partidas.
- Una partida tiene un registro de estado vital.
- Una partida puede contener varios objetos en su inventario.

Las restricciones de integridad ayudan a evitar registros inválidos y mantener la relación entre los datos.

# 9. Integración entre C# y SQL Server

La comunicación se realiza mediante ADO.NET.

La clase `RepositorioPartidaSql` utiliza la siguiente cadena de conexión predeterminada:

`Server=localhost\SQLEXPRESS;Database=SimuladorNexusDB;Trusted_Connection=True;TrustServerCertificate=True;`

Esta configuración utiliza una instancia local de SQL Server Express y autenticación de Windows.

### 9.1. Guardado de partidas

El método `GuardarPartida()` realiza las siguientes operaciones:

1. Comprueba que exista un motor y un cadete.
2. Abre la conexión con SQL Server.
3. Inicia una transacción.
4. Obtiene o registra el sector.
5. Inserta los datos del cadete.
6. Inserta la partida.
7. Inserta el estado vital.
8. Inserta los objetos del inventario.
9. Confirma la transacción.

Si ocurre un error, se ejecuta una reversión mediante `Rollback()`.

### 9.2. Carga de partidas

El método `CargarUltimaPartida()` recupera la última partida registrada.

Para ello consulta:

- La información de la partida.
- Los datos del cadete.
- El estado vital.
- Los objetos del inventario.

Finalmente, restaura la información dentro del motor mediante `RestaurarDesdePersistencia()`.

### 9.3. Actualización

El método `ActualizarUltimaPartida()` modifica la última partida almacenada sin crear una nueva.

### 9.4. Eliminación

El método `EliminarUltimaPartida()` elimina el último registro de partida y sus datos dependientes, de acuerdo con las relaciones y restricciones de la base de datos.

# 10. Instalación y configuración

Para preparar el entorno de desarrollo se recomienda seguir este procedimiento:

1. Instalar Visual Studio.
2. Contar con el componente de desarrollo de escritorio de .NET.
3. Instalar .NET Framework 4.7.2.
4. Instalar SQL Server Express.
5. Descargar o clonar el repositorio.
6. Abrir el archivo del proyecto `.csproj` desde Visual Studio.
7. Verificar la instancia de SQL Server configurada en `NexusCore.cs`.

### Configuración de SQL Server

Ejecutar los scripts disponibles en el repositorio en el siguiente orden:

1. `01_CrearBD_NEXUS.sql`
2. `02_CrearTablas.sql`
3. `03_DatosIniciales.sql`

**ADVERTENCIA:** El segundo script elimina las tablas existentes antes de volver a crearlas. Debe utilizarse únicamente durante la instalación inicial o después de realizar una copia de seguridad de los datos.

### Ejecución

Después de configurar la base de datos:

1. Abrir el proyecto en Visual Studio.
2. Seleccionar la configuración Release.
3. Compilar la solución.
4. Corregir cualquier dependencia o error detectado.
5. Ejecutar la aplicación.

# 11. Manejo de errores

El proyecto incorpora bloques `try-catch` para controlar problemas durante las operaciones con SQL Server.

Se contemplan situaciones como:

- Fallos al abrir conexiones.
- Errores durante el guardado.
- Problemas al recuperar información.
- Ausencia de partidas almacenadas.
- Errores inesperados durante las operaciones.

Los mensajes se muestran mediante ventanas de información y advertencia para orientar al usuario.

# 12. Seguridad y mantenimiento

Para mantener el proyecto correctamente se recomienda:

- No publicar contraseñas ni credenciales privadas.
- Utilizar consultas parametrizadas.
- Mantener copias de seguridad de la base de datos.
- No ejecutar scripts destructivos sobre información importante.
- Revisar los errores registrados durante las operaciones.
- Mantener actualizado el repositorio.
- Probar los cambios antes de publicar nuevas versiones.

La cadena de conexión actual utiliza autenticación integrada de Windows. En instalaciones diferentes se deberá verificar la instancia y los permisos correspondientes.

# 13. Posibles mejoras futuras

Como oportunidades de evolución del sistema se proponen:

- Incorporar autenticación de usuarios.
- Implementar diferentes perfiles de acceso.
- Mejorar el sistema de estadísticas.
- Añadir reportes de partidas.
- Incorporar pruebas automatizadas.
- Separar la persistencia en un proyecto independiente.
- Implementar una configuración externa de la conexión SQL.
- Mejorar la gestión de registros y auditoría.

Estas propuestas representan mejoras futuras y no funcionalidades que se deban considerar ya implementadas.

# 14. Conclusión

NEXUS es un proyecto que integra programación orientada a objetos, desarrollo de interfaces gráficas y administración de datos mediante SQL Server.

Su arquitectura permite separar la lógica del simulador de la presentación visual y las operaciones de persistencia.

Este documento proporciona una referencia técnica para comprender el funcionamiento del sistema, preparar su instalación y facilitar su mantenimiento y evolución.

---

**NEXUS — Simulador Táctico**  
**Versión 1.0.0**  
**Proyecto de Programación II**  
**Repositorio oficial:** https://github.com/ANDREIAJARJURY/andreiaJarjury
