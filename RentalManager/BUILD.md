Steps to run and produce installation-ready EXE

1. Build and run locally (debug):
 - Open project in Visual Studio2022/2023 or VS Code.
 - Ensure NuGet packages are restored (dotnet restore).
 - Build and run the project. The app will create `rental_manager.db` in the application folder and show the Login screen.

2. Default credentials:
 - Username: `admin`
 - Password: `admin123`
 - Role: `Admin`

3. Generate a single-file self-contained EXE (Windows x64):
 - From command line in project folder (where RentalManager.csproj lives):
 `dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeAllContentForSelfExtract=true -o ./publish`
 - The generated EXE will be in `publish` folder. Copy that folder to a Windows machine and run the EXE.

4. Create an installer (optional):
 - Use tools such as Inno Setup, WiX Toolset, or Advanced Installer and package the `publish` output. Include the `rental_manager.db` if you want prepopulated data.

5. Dependencies already referenced:
 - Dapper
 - Microsoft.Data.SqlClient
 - QuestPDF (used for PDF export)
 - BCrypt.Net-Next

6. Notes and testing checklist:
 - Login -> Dashboard -> use navigation buttons to open Buildings, Units, Tenants, Contracts, Payments, Reports.
 - Payments: select tenant to auto-load unit and rent. Record payments and view history.
 - Reports: select month, generate Rent Due List or Paid Summary; Export PDF will create a file in app folder and open it.
 - Database file `rental_manager.db` will be created in application base directory on first run.

7. Troubleshooting:
 - If NuGet packages missing: `dotnet restore` or in Visual Studio use Restore NuGet Packages.
 - If PDF export fails, ensure QuestPDF is installed (it is referenced in the project file). If needed run `dotnet add package QuestPDF`.

If you want, I can create an installer script (Inno Setup) or add an appsettings file next.