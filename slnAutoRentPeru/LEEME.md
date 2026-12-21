# API REST AutoRent Perú

## Ejecutar (terminal de VS Code, dentro de slnAutoRentPeru)
    dotnet tool install --global dotnet-ef      (solo si no lo tienes)
    cd ApiAutoRentPeru
    dotnet restore
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    (ejecutar BD_AutoRentPeru.sql en SQL Server Management Studio)
    dotnet run

Swagger: http://localhost:5080/swagger
Si usas SQL Express, cambia en appsettings.json: Server=localhost\\SQLEXPRESS

## Funcionamiento
El controlador recibe la petición HTTP, valida los datos y llama al repositorio.
El repositorio usa DataContext (Entity Framework Core) para leer y guardar en SQL Server.
El repositorio se inyecta con AddScoped en Program.cs.
