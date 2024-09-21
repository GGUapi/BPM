Support for ASP.NET Core Identity was added to your project.

For setup and configuration information, see https://go.microsoft.com/fwlink/?linkid=2116645.


Use migrations to create the database
A database needs to be created for the following:

OasDB
In Visual Studio, use the Package Manager Console to scaffold a new migration and apply it to the database:

PM> Add-Migration [migration name]
PM> Update-Database
Alternatively, you can scaffold a new migration and apply it from a command prompt at your project directory:

> dotnet ef migrations add [migration name]
> dotnet ef database update
Applying existing migrations may resolve this issue
There are migrations that have not been applied to the following database(s):

ApplicationDbContext
20231205122551_InitialCreate
Apply Migrations

In Visual Studio, you can use the Package Manager Console to apply pending migrations to the database:

PM> Update-Database
Alternatively, you can apply pending migrations from a command prompt at your project directory:

> dotnet ef database update



set ASPNETCORE_ENVIRONMENT=Staging
set ASPNETCORE_ENVIRONMENT=Release

-- ORM generate
dotnet ef dbcontext scaffold "Server=localhost;Initial Catalog=NUP;Persist Security Info=False;User ID=sa;Password=123456;Encrypt=False;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --context NupDb -f --output-dir NUPModels
dotnet ef dbcontext scaffold "Server=localhost;Initial Catalog=BPMPro;Persist Security Info=False;User ID=sa;Password=123456;Encrypt=False;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --context BPMProDb -f --output-dir BPMProModels
dotnet ef dbcontext scaffold "Server=localhost;Initial Catalog=NUPTemp;Persist Security Info=False;User ID=sa;Password=123456;Encrypt=False;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --context NUPTempDb -f --output-dir NUPTempModels

bitbucket token
Authorization: Bearer ATCTT3xFfGN0LMNzPoQYRsst7MFDvCvxOGfJaOxwNnJgz9wdYpkHCL3Irztm-ZXVfIL-uOU94JUGtpuquiLxQdmSOVjVKtZwOh1PPBDlFBESFni9Noe029h6m4fLz3fIJFMqUfVTfAMDkzQmJ67vAZxq2pC2eZTiOn8s25R-M5uC25WoQLV9qz0=FB8478BF