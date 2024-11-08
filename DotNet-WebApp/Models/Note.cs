using System;
using System.ComponentModel.DataAnnotations;

namespace DotNet_WebApp.Models{
    public class Note
    {
        public int Id { get; set;}
        [Required]
        public string Text { get; set;}
    }
}

/* run these to install EF Core and SQL Server provider:
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet tool install --global dotnet-ef
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL   # use this one for later RDS


Create the Database Context:
Location: DotNet-WebApp/Data/ApplicationDbContext.cs
Define the context for EF Core.

Configure the Context in Program.cs:
Location: DotNet-WebApp/Program.cs
Update the Program.cs to include the database context.

Add Connection String to appsettings.json:
Location: DotNet-WebApp/appsettings.json
Add the connection string for the database.

Create the Database:
Add Migration and Update Database:
Run the following commands to create a migration and update the database:
dotnet ef migrations add InitialCreate
dotnet ef database update

*/