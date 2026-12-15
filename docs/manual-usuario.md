# MANUAL DE USUARIO
## NEXUS — Simulador Táctico
**Versión:** 1.0.0  
**Tipo de aplicación:** Windows Forms  
**Tecnología:** C# – .NET Framework 4.7.2  
**Base de datos:** Microsoft SQL Server  
**Repositorio:** https://github.com/ANDREIAJARJURY/andreiaJarjury

---

# 1. Introducción

NEXUS es una aplicación de simulación táctica desarrollada en C# con Windows Forms. Su propósito es ofrecer una experiencia interactiva en la que el usuario controla un cadete, explora diferentes sectores, obtiene recursos, enfrenta enemigos y administra su inventario.

El sistema incorpora una base de datos SQL Server que permite guardar, cargar, actualizar y eliminar partidas, conservando información importante del progreso del jugador.

Este manual explica cómo instalar, iniciar y utilizar las principales funcionalidades de NEXUS, de manera que cualquier usuario pueda manejar el programa sin necesitar ayuda de sus desarrolladores.

# 2. Requisitos del sistema

Para utilizar NEXUS se necesitan los siguientes componentes:

- Sistema operativo Windows.
- .NET Framework 4.7.2.
- Microsoft SQL Server o SQL Server Express.
- Base de datos `SimuladorNexusDB`.
- Aplicación NEXUS descargada desde GitHub.

# 3. Instalación del programa

1. Ingresar al repositorio oficial de NEXUS:
   https://github.com/ANDREIAJARJURY/andreiaJarjury
2. Dirigirse a la sección **Releases**.
3. Seleccionar la versión `v1.0.0`.
4. Descargar el archivo de distribución disponible.
5. Descomprimir el archivo en una carpeta del equipo.
6. Ejecutar el archivo `.exe` de NEXUS.

**Importante:** Para utilizar las funciones de guardado y carga, SQL Server debe estar instalado, iniciado y configurado correctamente.

# 4. Inicialización y registro del cadete

Al iniciar el programa aparece una ventana denominada **INICIALIZACIÓN NEURONAL NEXUS**.

En esta pantalla el usuario debe configurar los datos iniciales de su personaje.

### Datos solicitados

- **Alias del cadete:** nombre que identificará al jugador.
- **Edad:** valor permitido entre 15 y 99 años.
- **Especialización:** permite seleccionar una de las tres clases disponibles.
- **Sector de inmersión:** determina el sector inicial.
- **Energía inicial:** valor entre 30 y 100.
- **Estabilidad:** valor entre 30 y 100.

### Clases disponibles

| Especialización | Característica |
|---|---|
| Vanguardia | Mayor resistencia y salud. |
| Tecnomante | Mayor capacidad de ataque. |
| Espectro | Mayor capacidad de evasión. |

### Sectores disponibles

1. IRIS-07 // Valle de Cristal.
2. IRIS-12 // Sector Abisal.
3. IRIS-21 // Zona de Interferencia.

Una vez completados los datos, presionar **AUTORIZAR ENLACE NEURONAL** para iniciar la sesión.

# 5. Pantalla principal

Después de autorizar el enlace neuronal, aparece la interfaz principal de NEXUS.

La pantalla está organizada en diferentes secciones que permiten controlar el estado del cadete y acceder a las funciones del simulador.

### 5.1. Panel de estado

En la parte superior se muestran los datos principales:

- Nombre y especialización del cadete.
- Nivel y experiencia.
- Sector actual.
- Ataque y evasión.
- Enemigos derrotados.
- Salud.
- Energía.
- Estabilidad.

Las barras permiten observar el estado del personaje durante la partida.

### 5.2. Botones generales

En la parte superior se encuentran las siguientes opciones:

- **GUARDAR:** registra la partida actual en SQL Server.
- **CARGAR:** recupera la última partida guardada.
- **AUDIO:** activa o desactiva los efectos de sonido.
- **NUEVA SESIÓN:** permite iniciar una nueva configuración de cadete.
- **ACTUALIZAR:** modifica la última partida guardada con el estado actual.
- **ELIMINAR:** elimina la última partida almacenada, previa confirmación.

# 6. Exploración de sectores

La exploración es una de las funciones principales del simulador.

Para comenzar, presionar el botón **EXPLORAR SECTOR**, ubicado en la consola de comandos.

Durante la exploración pueden aparecer diferentes situaciones:

- Sectores sin anomalías.
- Suministros y objetos especiales.
- Enemigos mecánicos.
- Anomalías hostiles.
- Tormentas cuánticas.

Cada exploración consume energía y puede generar recompensas o situaciones de riesgo.

### 6.1. Satélite cartográfico

En el centro de la pantalla se encuentra el mapa del sector.

El personaje puede desplazarse utilizando las siguientes teclas:

| Tecla | Movimiento |
|---|---|
| W o ↑ | Arriba |
| S o ↓ | Abajo |
| A o ← | Izquierda |
| D o → | Derecha |

También se puede seleccionar otro sector mediante la lista desplegable del mapa.

### 6.2. Leyenda del mapa

Los símbolos representan diferentes elementos:

- **▲:** posición del cadete.
- **◆:** suministro disponible.
- **⚠:** anomalía.
- **?:** datos recuperables.
- **▓:** muro u obstáculo.

Al desplazarse por el mapa se pueden recoger suministros, recuperar experiencia o recibir efectos de las anomalías.

# 7. Sistema de combate

Cuando durante la exploración aparece un enemigo, se activa la zona de combate.

En esta sección se muestra el nombre del enemigo y su barra de salud.

El usuario dispone de tres acciones:

### 7.1. Bláster

Permite realizar un ataque básico contra el enemigo.

Consume 5 puntos porcentuales de energía.

### 7.2. Plasma

Realiza un ataque de mayor potencia que el Bláster.

Consume 20 puntos porcentuales de energía.

### 7.3. Maniobra evasiva / Huir

Permite intentar escapar del combate.

Consume 15 puntos porcentuales de energía. La posibilidad de escape exitoso es del 65 %.

Durante el combate el enemigo puede responder a los ataques, por lo que es importante controlar la salud y utilizar correctamente los recursos disponibles.

# 8. Consola de comandos

En el panel izquierdo se encuentran otras acciones que permiten administrar al cadete.

### 8.1. Ciclo de estasis (Descansar)

Permite recuperar recursos del personaje:

- Energía.
- Salud.
- Estabilidad.

La recuperación de energía depende de si el modo de sobrecarga está activado.

### 8.2. Escudo deflector

Permite activar o desactivar el escudo.

Cuando está activado, reduce el daño recibido de los enemigos, aunque consume energía al activarse.

### 8.3. Sobrecarga

Activa o desactiva el modo de sobrecarga, que modifica la recuperación de energía durante el descanso.

### 8.4. Rescate Vanguard-01

Permite completar la misión de rescate del explorador.

Para realizarla se necesita tener más del 40 % de energía.

Al completarla se obtienen:

- 75 puntos de experiencia.
- Rifle Cuántico Vanguard.

### 8.5. Anomalía Omega

Es el desafío final del simulador.

Para desbloquearlo se necesita alcanzar el nivel 2 o explorar cinco sectores.

Al derrotar al jefe se completa el desafío principal de la anomalía central.

# 9. Armería e inventario

En el panel derecho se encuentra la sección **ARMERÍA E INVENTARIO**.

Aquí se muestran los objetos obtenidos durante la exploración y las recompensas de las misiones.

Entre los objetos disponibles se encuentran:

- Célula de Energía.
- Nanobots Médicos.
- Batería de Fusión.
- Suero Neuro-Estable.
- Núcleo de Sobrecarga.
- Inyector de Nanobots.
- Cristal de Datos.
- Rifle Cuántico Vanguard.

### 9.1. Utilización de objetos

Para utilizar un objeto:

1. Buscar el objeto deseado en la lista.
2. Seleccionarlo con el ratón.
3. Presionar **ACTIVAR / EQUIPAR OBJETO**.
4. El sistema aplicará el efecto correspondiente.

Los objetos pueden recuperar energía, salud o estabilidad, o aumentar el ataque del cadete.

Los objetos utilizados se eliminan del inventario.

# 10. Guardar una partida

NEXUS permite almacenar el progreso utilizando SQL Server.

Para guardar una partida:

1. Asegurarse de que no haya un combate activo.
2. Presionar el botón **GUARDAR**.
3. Esperar a que el sistema procese la operación.
4. Comprobar el mensaje de confirmación.

Cuando el proceso se realiza correctamente, aparece el mensaje:

**GUARDADO EXITOSO**

La aplicación también muestra el identificador de la partida registrada en `SimuladorNexusDB`.

# 11. Cargar una partida

Para recuperar el progreso anteriormente almacenado:

1. Iniciar la aplicación.
2. Presionar el botón **CARGAR**.
3. Esperar a que se consulte SQL Server.
4. Comprobar el mensaje de confirmación.

Cuando la operación se completa correctamente, aparece:

**PARTIDA CARGADA**

La aplicación recupera la última partida almacenada, incluyendo los datos del cadete, estadísticas, sector, posición, estado vital e inventario.

# 12. Actualizar una partida

Esta función permite modificar la última partida guardada sin crear un registro nuevo.

Pasos:

1. Recuperar una partida o continuar jugando.
2. Realizar los cambios deseados.
3. Presionar **ACTUALIZAR**.
4. Esperar el mensaje de confirmación.

Si todavía no existe una partida guardada, el sistema solicitará realizar primero la operación de guardado.

# 13. Eliminar una partida

La opción **ELIMINAR** permite borrar la última partida almacenada en SQL Server.

Para realizar esta operación:

1. Presionar **ELIMINAR**.
2. Leer el mensaje de confirmación.
3. Seleccionar **Sí** para confirmar o **No** para cancelar.
4. Esperar el resultado de la operación.

**Advertencia:** Esta acción no se puede deshacer. Se elimina la última partida guardada de la base de datos, pero la sesión que está abierta continúa funcionando en memoria.

# 14. Solución de problemas frecuentes

### El programa no puede guardar una partida

Posibles causas:

- SQL Server no está iniciado.
- La base de datos `SimuladorNexusDB` no existe.
- La instancia de SQL Server está configurada de manera diferente.

**Solución:** verificar que SQL Server esté funcionando y que la base de datos esté creada y correctamente configurada.

### No se puede cargar una partida

Puede ocurrir porque todavía no existe ninguna partida almacenada.

**Solución:** iniciar una sesión y utilizar primero el botón GUARDAR.

### No se puede atacar durante una exploración

Las acciones de combate solamente están disponibles cuando existe un enemigo activo.

**Solución:** explorar un sector y esperar un encuentro con un enemigo.

### El botón de Anomalía Omega aparece bloqueado

El desafío requiere alcanzar el nivel 2 o explorar al menos cinco sectores.

**Solución:** continuar explorando y obtener experiencia hasta cumplir una de las condiciones.

### No se puede mover el personaje

El movimiento se encuentra deshabilitado durante el combate.

**Solución:** finalizar el combate o escapar antes de continuar explorando.

# 15. Consideraciones importantes

- El sistema utiliza SQL Server para la persistencia de partidas.
- La opción CARGAR recupera la última partida registrada.
- La opción ACTUALIZAR modifica la última partida guardada.
- La opción ELIMINAR borra la última partida guardada.
- El guardado y la carga no conservan los cambios realizados en las casillas del mapa ni un combate activo en curso.
- Las funciones de guardado, carga, actualización y eliminación no están disponibles mientras existe un combate activo.

# 16. Conclusión

NEXUS integra diferentes funcionalidades de exploración, combate, administración de recursos y persistencia de información mediante una interfaz gráfica desarrollada en C#.

Este manual proporciona las instrucciones necesarias para utilizar el simulador, comprender sus controles y administrar las partidas almacenadas en SQL Server.

El objetivo es que cualquier usuario pueda interactuar con el sistema de forma sencilla y aprovechar las funcionalidades disponibles sin depender directamente de los desarrolladores.

---

**NEXUS — Simulador Táctico**  
**Versión 1.0.0**  
**Proyecto de Programación II**  
**Repositorio oficial:** https://github.com/ANDREIAJARJURY/andreiaJarjury
