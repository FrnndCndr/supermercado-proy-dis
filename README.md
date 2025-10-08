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