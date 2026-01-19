# Guía de Migraciones - Entity Framework Core

## Crear Migración Inicial

Ejecutar este comando en PowerShell desde el directorio raíz del proyecto:

```powershell
dotnet ef migrations add InitialCreate
```

Este comando creará:
- Carpeta `Migrations/` con la migración inicial
- Archivo `[timestamp]_InitialCreate.cs` con los cambios de schema

## Aplicar Migraciones a la Base de Datos

```powershell
dotnet ef database update
```

Este comando:
1. Conecta a SQL Server usando la cadena en `appsettings.json`
2. Crea las tablas necesarias
3. Registra la migración en la tabla `__EFMigrationsHistory`

## Verificar Estado de Migraciones

```powershell
dotnet ef migrations list
```

## Crear Nueva Migración (después de cambios en modelos)

1. Modificar los modelos en la carpeta `Models/`
2. Ejecutar:
   ```powershell
   dotnet ef migrations add NombreDeLaMigracion
   ```
3. Aplicar los cambios:
   ```powershell
   dotnet ef database update
   ```

## Revertir Última Migración

```powershell
dotnet ef database update [NombreMigracionAnterior]
```

## Eliminar Última Migración No Aplicada

```powershell
dotnet ef migrations remove
```

## Troubleshooting

### Error: "No se puede conectar a la base de datos"

Verificar:
1. SQL Server está corriendo: `Get-Service MSSQLSERVER`
2. La cadena de conexión es correcta en `appsettings.json`
3. El servidor `DES-APLICABE01` es accesible
4. El usuario `app_githubprueba` tiene permisos

### Error: "La base de datos no existe"

Crear manualmente:
```sql
CREATE DATABASE DB_GitHubTest26;
```

### Error: "El usuario no existe"

Crear el usuario en SQL Server:
```sql
CREATE LOGIN app_githubprueba WITH PASSWORD = 'app_githubprueba';
CREATE USER app_githubprueba FOR LOGIN app_githubprueba;
GRANT ALL PRIVILEGES ON DATABASE DB_GitHubTest26 TO app_githubprueba;
```

## Tabla Creada

La migración inicial creará la siguiente tabla:

```sql
CREATE TABLE [Clientes] (
    [ClienteId] int NOT NULL IDENTITY,
    [Usuario] varchar(255) NOT NULL,
    [ContraseñaHash] varchar(500) NOT NULL,
    [Nombre] varchar(255) NOT NULL,
    [Email] varchar(255) NOT NULL,
    [Estado] varchar(50) NOT NULL DEFAULT 'Activo',
    [FechaCreacion] datetime2 NOT NULL DEFAULT GETUTCDATE(),
    [FechaModificacion] datetime2 NULL,
    [Descripcion] varchar(500) NULL,
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([ClienteId]),
    CONSTRAINT [UC_Clientes_Usuario] UNIQUE ([Usuario]),
    CONSTRAINT [UC_Clientes_Email] UNIQUE ([Email])
);
```

## Scripts SQL Útiles

### Ver estructura de la tabla:
```sql
EXEC sp_help 'Clientes';
```

### Ver índices:
```sql
SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID('Clientes');
```

### Limpiar datos de prueba:
```sql
DELETE FROM Clientes;
DBCC CHECKIDENT ('Clientes', RESEED, 0);
```
