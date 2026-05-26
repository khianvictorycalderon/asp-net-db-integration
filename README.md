# ASP NET DB Integration
First interaction with MS SQL Server.

## Preview
![SQL Server Management Studio Preview](sql_server_studio.png)
![Apixer Preview](apixer.png)

## Setup
1. Clone this repository by running `git clone https://github.com/khianvictorycalderon/asp-net-db-integration.git`
2. Update the `appsettings.Development.json` depending on your local database.
3. Run this if you haven't ran it before:
    ```cmd
    dotnet tool install --global dotnet-ef --version 8.0.0
    ```
4. Run the following CMD comamnds:
    ```
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```
5. Run `dotnet clean` to clean unnecessary things.
6. Run `dotnet run` to test API response.

---

## Prerequisites:
- DotNet
- SQL Server

---

## Dependencies & Configuration
The following is a list of installed dependencies and configuration settings used in this project.
You don’t need to install anything manually, as all dependencies are already managed through `project-name.csproj`.
This section is provided for reference only, to give you insight into how the project was set up.

## Dependencies:
- `dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0`
- `dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0`
- `dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0`