# Task Manager API

RESTful API built with **.NET 9**, **Entity Framework Core** and **SQL Server** running in **Docker**.

## 🚀 Features
- CRUD operations for tasks
- .NET 9 Web API
- Entity Framework Core (Code First)
- SQL Server in Docker
- Swagger / OpenAPI
- REST-compliant responses (201 Created, Location header)

## 🛠 Tech Stack
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server 2022
- Docker
- Swagger

## 📦 Database
SQL Server runs in a Docker container:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Password123!" \
-p 1433:1433 --name sqlserver-taskmanager \
-d mcr.microsoft.com/mssql/server:2022-latest
