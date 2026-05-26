# ASP NET DB Integration
First interaction with MS SQL Server.

## Preview
![Apixer Preview](preview.png)

## Setup
1. Clone this repository by running `git clone https://github.com/khianvictorycalderon/asp-net-db-integration.git`
2. Create an `.env` file that contains:
    ```env
    CORS_ALLOWED_ORIGINS=origin-1,origin-2,origin-3
    DB_CONNECTION_STRING=Server=localhost;Database=YourDatabaseName;User Id=sa;Password=YourStrongPassword;TrustServerCertificate=True;
    ```
    *NOTE: Change the credentials depending on your project*
3. Go to your SQL Server and run this query (Create your own database first):
    ```sql
    CREATE TABLE users (
        id INT IDENTITY(1,1) PRIMARY KEY,
        first_name VARCHAR(200) NOT NULL,
        last_name VARCHAR(200) NOT NULL,
        age INT
    );
    ```
4. Run `dotnet clean` to clean unnecessary things.
5. Run `dotnet run` to test API response.

---

## Prerequisites:
- DotNet

---

## Dependencies & Configuration
The following is a list of installed dependencies and configuration settings used in this project.
You don’t need to install anything manually, as all dependencies are already managed through `project-name.csproj`.
This section is provided for reference only, to give you insight into how the project was set up.

## Dependencies:
- `dotnet add package DotNetEnv`
- `dotnet add package Microsoft.EntityFrameworkCore.SqlServer`
- `dotnet add package Microsoft.EntityFrameworkCore.Tools`