# Supermercado

Este proyecto es una aplicación de ejemplo para gestionar las operaciones de un supermercado, incluyendo la gestión de inventario y ventas. Está desarrollado utilizando .NET 9 y Entity Framework Core con MySQL como base de datos.

## Estructura del Proyecto

```bash
├── ventas-service/         # API para gestión de ventas
├── bodega-service/         # API para gestión de bodega
├── bodega-frontend/        # Frontend Blazor para gestión de bodega
├── ventas-frontend/        # Frontend Blazor para sistema de ventas
├── Shared.Data/            # DTOs y modelos compartidos
├── Supermercado.sln       # Solución de Visual Studio
├── mysql-database/         # Scripts de base de datos
```

## Base de Datos

```bash
docker run --name mysql-supermercado -e MYSQL_ROOT_PASSWORD=tupassword -e MYSQL_DATABASE=Supermercado -p 3306:3306 -d mysql:8.0
```

## Ejecución del proyecto

```bash
# 1. Clonar el repositorio
git clone <URL_DEL_REPOSITORIO>
cd supermercado-proy-dis

# 2. Iniciar la base de datos MySQL
docker run --name mysql-supermercado -e MYSQL_ROOT_PASSWORD=tupassword -e MYSQL_DATABASE=Supermercado -p 3307:3306 -d mysql:8.0

# 3. Ejecutar el servicio de bodega (en una terminal)
cd bodega-service
dotnet run --urls="http://localhost:5028"

# 4. Ejecutar el servicio de ventas (en otra terminal)
cd ventas-service
dotnet run --urls="http://localhost:5153"

# 5. Ejecutar el frontend de bodega (en otra terminal)
cd bodega-frontend/bodega-frontend
dotnet run --urls="http://localhost:5100"

# 6. Ejecutar el frontend de ventas (en otra terminal)
cd ventas-frontend/ventas-frontend
dotnet run --urls="http://localhost:5200"
```

## Acceso a las aplicaciones

- **API Bodega**: http://localhost:5028/swagger
- **API Ventas**: http://localhost:5153/swagger  
- **Frontend Bodega**: http://localhost:5100
- **Frontend Ventas**: http://localhost:5200
- **Base de datos MySQL**: localhost:3307 (usuario: root, contraseña: tupassword)

## Funcionalidades Implementadas

### 🏢 **Sistema de Bodega**
- ✅ Visualizar productos por bodega con stock y unidades
- ✅ Agregar/quitar cantidades de productos existentes  
- ✅ Transferir productos entre bodegas
- ✅ Crear productos nuevos con ID automático
- ✅ Carga masiva desde archivo JSON
- ✅ Gestión completa de bodegas (CRUD)
- ✅ Control de precios de productos

### 🛒 **Sistema de Ventas**
- ✅ Registro de ventas desde "Sala de Ventas"
- ✅ Sistema de 10 cajas numeradas (1-10)
- ✅ Registro con fecha, hora, caja y productos
- ✅ Gestión de precios unitarios
- ✅ Historial completo de ventas
- ✅ Detalle de ventas con productos y cantidades
- ✅ Reportes y estadísticas
- ✅ Resumen por cajas y períodos

### 🔧 **Características Técnicas**
- ✅ Base de datos MySQL única compartida
- ✅ Entity Framework Core (Database First)
- ✅ Proyectos ASP.NET Core independientes
- ✅ Frontend Blazor Server moderno
- ✅ DTOs compartidos entre sistemas
- ✅ Interfaces responsive y intuitivas