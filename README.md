\# Setup



\## Prereqs

\- .NET 8 SDK (or your project’s version)

\- SQL Server LocalDB (bundled with Visual Studio) or SQL Server/Express

\- (Optional) SSMS





\## 1) Open solution in Visual Studio



\## 2) Create DB schema:

Open the Package Manager Console and run these 2 lines



dotnet tool install --global dotnet-ef

dotnet ef database update





