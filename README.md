# GFM.EF.Template - API REST con Clean Architecture

API REST desarrollada en .NET 9 con Entity Framework Core, siguiendo los principios de Clean Architecture y la filosofía KISS (Keep It Simple and Stupid).

## 📋 Características

- **.NET 9** con C# 
- **Entity Framework Core 9** con SQL Server
- **Clean Architecture** con separación clara de responsabilidades
- **Swagger/OpenAPI** para documentación interactiva
- **Patrón Repository** genérico
- **CRUD completo** para Clientes y Órdenes de Compra

## 🏗️ Estructura del Proyecto

```
GFM.EF.Template/
├── Domain/                 # Capa de Dominio (Entidades y Contratos)
│   ├── Entities/          # Entidades del negocio
│   └── Interfaces/        # Interfaces de repositorios
├── Application/           # Capa de Aplicación (Lógica de negocio)
│   ├── DTOs/             # Data Transfer Objects
│   ├── Interfaces/       # Contratos de servicios
│   └── UseCases/         # Implementación de casos de uso
├── Infrastructure/        # Capa de Infraestructura (Acceso a datos)
│   ├── Data/             # DbContext y configuraciones
│   └── Repositories/     # Implementación de repositorios
└── Controllers/           # Capa de Presentación (API Controllers)
```

## 🚀 Requisitos Previos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/sql-server) (Local o remoto)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) / [VS Code](https://code.visualstudio.com/) / [Rider](https://www.jetbrains.com/rider/)

## ⚙️ Configuración

### 1. Clonar el Repositorio

```bash
git clone [URL_DEL_REPOSITORIO]
cd GFM.EF.Template
```

### 2. Configurar la Cadena de Conexión

Editar el archivo `appsettings.json` con los datos de tu servidor SQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=GFM_Template;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

#### Ejemplos de Cadenas de Conexión:

**SQL Server Local con Autenticación de Windows:**
```json
"DefaultConnection": "Server=localhost;Database=GFM_Template;Trusted_Connection=true;TrustServerCertificate=true"
```

**SQL Server Local con Autenticación SQL:**
```json
"DefaultConnection": "Server=localhost;Database=GFM_Template;User Id=sa;Password=Tu_Password_Seguro;TrustServerCertificate=True"
```

**Azure SQL Database:**
```json
"DefaultConnection": "Server=tcp:servidor.database.windows.net,1433;Database=GFM_Template;User Id=usuario;Password=password;Encrypt=True;"
```

### 3. Instalar Dependencias

```bash
dotnet restore
```

### 4. Crear la Base de Datos

#### Opción A: Usando Entity Framework Migrations (Recomendado)

```bash
# Crear la base de datos y aplicar migraciones
dotnet ef database update --project GFM.EF.Template

# Si necesitas crear una nueva migración
dotnet ef migrations add NombreMigracion --project GFM.EF.Template
```

#### Opción B: Ejecutar Script SQL Manualmente

Si prefieres crear las tablas manualmente, ejecuta este script en tu SQL Server:

```sql
-- Crear base de datos
CREATE DATABASE GFM_Template;
GO

USE GFM_Template;
GO

-- Tabla Clientes
CREATE TABLE [Clientes] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [Telefono] nvarchar(20) NULL,
    [FechaCreacion] datetime2 NOT NULL,
    [Activo] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
);

-- Tabla OrdenesCompra
CREATE TABLE [OrdenesCompra] (
    [Id] int NOT NULL IDENTITY,
    [ClienteId] int NOT NULL,
    [NumeroOrden] nvarchar(50) NOT NULL,
    [FechaOrden] datetime2 NOT NULL,
    [MontoTotal] decimal(18,2) NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    [FechaCreacion] datetime2 NOT NULL,
    CONSTRAINT [PK_OrdenesCompra] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrdenesCompra_Clientes_ClienteId] 
        FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION
);

-- Índices
CREATE UNIQUE INDEX [IX_Clientes_Email] ON [Clientes] ([Email]);
CREATE INDEX [IX_OrdenesCompra_ClienteId] ON [OrdenesCompra] ([ClienteId]);
CREATE UNIQUE INDEX [IX_OrdenesCompra_NumeroOrden] ON [OrdenesCompra] ([NumeroOrden]);
```

## 🎯 Ejecutar el Proyecto

### Modo Desarrollo

```bash
# Ejecutar con hot reload
dotnet watch run --project GFM.EF.Template

# O ejecutar normal
dotnet run --project GFM.EF.Template
```

La API estará disponible en:
- **HTTPS:** `https://localhost:5001`
- **HTTP:** `http://localhost:5000`
- **Swagger UI:** `https://localhost:5001/` (se abre automáticamente en desarrollo)

### Modo Producción

```bash
# Compilar
dotnet build -c Release

# Publicar
dotnet publish -c Release -o ./publish

# Ejecutar
dotnet ./publish/GFM.EF.Template.dll
```

## 📚 API Endpoints

### Clientes

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/clientes` | Obtener todos los clientes |
| GET | `/api/clientes/{id}` | Obtener cliente por ID |
| POST | `/api/clientes` | Crear nuevo cliente |
| PUT | `/api/clientes/{id}` | Actualizar cliente |
| DELETE | `/api/clientes/{id}` | Eliminar cliente |

#### Ejemplo POST Cliente:
```json
{
  "nombre": "Juan Pérez",
  "email": "juan.perez@email.com",
  "telefono": "555-0123"
}
```

### Órdenes de Compra

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/ordenescompra` | Obtener todas las órdenes |
| GET | `/api/ordenescompra/{id}` | Obtener orden por ID |
| POST | `/api/ordenescompra` | Crear nueva orden |
| PUT | `/api/ordenescompra/{id}` | Actualizar orden |
| DELETE | `/api/ordenescompra/{id}` | Eliminar orden |

#### Ejemplo POST Orden de Compra:
```json
{
  "clienteId": 1,
  "numeroOrden": "ORD-2024-001",
  "fechaOrden": "2024-01-15T10:30:00",
  "montoTotal": 1500.50
}
```

## 🧪 Pruebas con Swagger

1. Ejecutar el proyecto
2. Navegar a `https://localhost:5001/`
3. Explorar los endpoints disponibles
4. Hacer clic en "Try it out" para probar cada endpoint
5. Completar los parámetros requeridos
6. Ejecutar con "Execute"

## 🛠️ Comandos Útiles

### Entity Framework

```bash
# Ver migraciones
dotnet ef migrations list --project GFM.EF.Template

# Agregar migración
dotnet ef migrations add [NombreMigracion] --project GFM.EF.Template

# Actualizar base de datos
dotnet ef database update --project GFM.EF.Template

# Revertir migración
dotnet ef database update [MigracionAnterior] --project GFM.EF.Template

# Eliminar última migración
dotnet ef migrations remove --project GFM.EF.Template

# Generar script SQL
dotnet ef dbcontext script --project GFM.EF.Template
```

### .NET CLI

```bash
# Restaurar paquetes
dotnet restore

# Compilar
dotnet build

# Ejecutar tests
dotnet test

# Limpiar archivos compilados
dotnet clean
```

## 📝 Notas Importantes

1. **Seguridad**: Nunca subas credenciales reales en `appsettings.json` al repositorio
2. **Migraciones**: Siempre revisa las migraciones antes de aplicarlas en producción
3. **Connection String**: Usa variables de entorno o Azure Key Vault en producción
4. **CORS**: Configura CORS según tus necesidades en `Program.cs`

## 🐛 Solución de Problemas

### Error: "Cannot open database"
- Verificar que SQL Server esté ejecutándose
- Confirmar que la cadena de conexión es correcta
- Asegurar que el usuario tiene permisos para crear/acceder la base de datos

### Error: "The Entity Framework tools version is older"
```bash
# Actualizar herramientas de EF
dotnet tool update --global dotnet-ef
```

### Error: "No migrations have been applied"
```bash
# Aplicar migraciones pendientes
dotnet ef database update --project GFM.EF.Template
```

## 👥 Contacto

- **Equipo**: GRUPO FONME
- **Email**: contacto@grupofonme.com

---

Desarrollado con ❤️ siguiendo Clean Architecture y principios KISS