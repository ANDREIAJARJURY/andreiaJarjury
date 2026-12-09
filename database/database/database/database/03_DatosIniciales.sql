USE SimuladorNexusDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SECTORES_REALIDAD WHERE CodigoSector = N'IRIS-07')
BEGIN
    INSERT INTO dbo.SECTORES_REALIDAD (CodigoSector, NombreSector, IndiceMapa)
    VALUES
        (N'IRIS-07', N'IRIS-07 // Valle de Cristal', 0),
        (N'IRIS-12', N'IRIS-12 // Sector Abisal', 1),
        (N'IRIS-21', N'IRIS-21 // Zona de Interferencia', 2);
END
GO
```[cite: 25]

---

### Cómo subirlos a tu GitHub
1. Entra a tu repositorio en GitHub, ve a **Add file** > **Create new file** y escribe `database/01_CrearBD_NEXUS.sql` como nombre de archivo.
2. Pega el primer bloque SQL y haz clic en **Commit changes**.
3. Repite el mismo proceso con `database/02_CrearTablas.sql` y `database/03_DatosIniciales.sql`.

Si luego quieres agregar también la clase en C# (`GestorGuardado.cs` con `SqlConnection`, parámetros `@` y `SqlTransaction`) para conectar estos scripts con tu `MotorNexus` y `Form1`, avísame y te la armo.
