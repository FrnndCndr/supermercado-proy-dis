# Supermercado

Este proyecto es una aplicación de ejemplo para gestionar las operaciones de un supermercado, incluyendo la gestión de inventario y ventas. Está desarrollado utilizando .NET 9 y Entity Framework Core con MySQL como base de datos.

## Estructura del Proyecto

```bash
├── ventas-service/
├── bodega-service/     
├── Shared.Data/        
├── Supermercado.sln   
├── mysql-database/
```

## Base de Datos

```bash
docker run --name mysql-supermercado -e MYSQL_ROOT_PASSWORD=tupassword -e MYSQL_DATABASE=Supermercado -p 3306:3306 -d mysql:8.0
```

## Ejecución del proyecto

```bash
git clone <URL_DEL_REPOSITORIO>
cd Supermercado

cd bodega-service
dotnet run --urls="http://localhost:5001"
cd ..

cd ventas-service
dotnet run --urls="http://localhost:5002"
cd ..   
```