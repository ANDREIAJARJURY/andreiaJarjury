# QA & ACCEPTANCE REPORT
## NEXUS — Simulador Táctico

**Versión evaluada:** 1.0.0  
**Tipo de aplicación:** Windows Forms  
**Lenguaje:** C#  
**Base de datos:** Microsoft SQL Server  
**Proyecto:** Programación II

---

# 1. Objetivo de las pruebas

El objetivo de este informe es verificar el funcionamiento de NEXUS, comprobar que sus principales funcionalidades respondan correctamente y evaluar la integración entre la aplicación desarrollada en C# y la base de datos SQL Server.

Las pruebas buscan identificar errores, comprobar los resultados de las operaciones y respaldar el funcionamiento del sistema mediante evidencias reales.

# 2. Alcance de las pruebas

Se consideran las siguientes funcionalidades:

- Inicio de la aplicación.
- Registro y creación de cadetes.
- Exploración de sectores.
- Movimiento por el mapa.
- Sistema de combate.
- Administración del inventario.
- Guardado de partidas.
- Carga de partidas.
- Actualización de partidas.
- Eliminación de partidas.

# 3. Casos de prueba

Los siguientes casos establecen qué se debe comprobar durante la validación.

| ID | Funcionalidad | Resultado esperado |
|---|---|---|
| QA-01 | Inicio del sistema | La ventana principal se muestra correctamente. |
| QA-02 | Registro de cadete | Se crea el personaje con los datos ingresados. |
| QA-03 | Exploración | El sistema procesa la exploración del sector. |
| QA-04 | Movimiento | El personaje se desplaza por el mapa. |
| QA-05 | Combate | Se ejecutan las acciones de ataque y evasión. |
| QA-06 | Inventario | Se muestran y utilizan los objetos disponibles. |
| QA-07 | Guardar partida | Los datos se almacenan en SQL Server. |
| QA-08 | Cargar partida | Se recupera el progreso almacenado. |
| QA-09 | Actualizar partida | Se modifican los datos de la última partida. |
| QA-10 | Eliminar partida | Se elimina la última partida almacenada. |

# 4. Registro de resultados

Los resultados deben completarse después de ejecutar cada prueba en la aplicación.

| ID | Resultado obtenido | Estado |
|---|---|---|
| QA-01 | Pendiente de validación documentada. | Pendiente |
| QA-02 | Pendiente de validación documentada. | Pendiente |
| QA-03 | Pendiente de validación documentada. | Pendiente |
| QA-04 | Pendiente de validación documentada. | Pendiente |
| QA-05 | Pendiente de validación documentada. | Pendiente |
| QA-06 | Pendiente de validación documentada. | Pendiente |
| QA-07 | Existe evidencia visual de guardado exitoso. | Evidencia recibida |
| QA-08 | Existe evidencia visual de carga exitosa. | Evidencia recibida |
| QA-09 | Pendiente de validación documentada. | Pendiente |
| QA-10 | Pendiente de validación documentada. | Pendiente |

# 5. Evidencias del funcionamiento

Se recopilaron capturas de pantalla correspondientes a las principales interfaces de NEXUS.

| N.º | Evidencia | Descripción |
|---|---|---|
| 01 | Pantalla principal | Presentación de la interfaz del simulador. |
| 02 | Registro de cadetes | Configuración inicial del personaje. |
| 03 | Exploración | Visualización del mapa y sectores. |
| 04 | Combate | Interfaz de enfrentamiento. |
| 05 | Inventario | Visualización de objetos disponibles. |
| 06 | Guardar partida | Confirmación de almacenamiento. |
| 07 | Cargar partida | Confirmación de recuperación de información. |

Las capturas originales deberán incorporarse a la carpeta `docs/evidencias/`.

# 6. Integración con SQL Server

La persistencia de datos es una parte importante del sistema.

La aplicación utiliza la base de datos `SimuladorNexusDB`, que contiene las siguientes tablas:

- CADETES.
- SECTORES_REALIDAD.
- PARTIDAS.
- ESTADO_VITAL.
- INVENTARIO_PARTIDA.

La clase `RepositorioPartidaSql` administra las operaciones de persistencia mediante ADO.NET.

Las operaciones principales son guardar, cargar, actualizar y eliminar partidas.

Las evidencias visuales de guardado y carga permiten respaldar que estas operaciones fueron ejecutadas satisfactoriamente en las sesiones mostradas.

# 7. Errores y observaciones

Durante la revisión del proyecto se identificaron aspectos que deben considerarse:

1. La conexión depende de que SQL Server esté instalado y configurado correctamente.
2. La instancia de base de datos debe coincidir con la cadena de conexión.
3. Los scripts de creación de tablas deben ejecutarse con precaución porque eliminan tablas existentes antes de recrearlas.
4. La recuperación de partidas corresponde a la última partida almacenada.
5. Los cambios realizados durante un combate activo no pueden guardarse mediante las operaciones normales de persistencia.

Los errores corregidos durante el desarrollo deberán documentarse aquí con su descripción, solución y evidencia correspondiente.

# 8. Limitaciones pendientes

Se identifican las siguientes oportunidades de mejora:

- Incorporar pruebas automatizadas.
- Mejorar el registro de errores.
- Ampliar las validaciones de entrada.
- Implementar pruebas de rendimiento.
- Mejorar la configuración de conexiones para diferentes entornos.
- Realizar pruebas adicionales en equipos distintos.

Estos puntos se consideran oportunidades de mejora y no necesariamente errores que impidan utilizar la versión actual.

# 9. Criterios de aceptación

Para considerar aceptada una funcionalidad, deberá cumplir las siguientes condiciones:

- Ejecutarse sin errores inesperados.
- Procesar correctamente los datos ingresados.
- Mostrar resultados coherentes.
- Mantener la integridad de la información.
- Presentar evidencia verificable de su funcionamiento.

La aceptación global del producto deberá realizarse después de completar las pruebas pendientes.

# 10. Conclusión

NEXUS cuenta con una aplicación gráfica desarrollada en C#, funcionalidades de exploración, combate e inventario, y un sistema de persistencia mediante SQL Server.

Las evidencias recopiladas permiten documentar las principales interfaces y muestran operaciones satisfactorias de guardado y carga de partidas.

La validación completa requiere ejecutar y registrar los casos de prueba pendientes, con el objetivo de garantizar que el producto cumpla los requisitos establecidos para su entrega.

---

**NEXUS — Simulador Táctico**  
**Versión 1.0.0**  
**Proyecto de Programación II**

**Documento:** QA & Acceptance Report
