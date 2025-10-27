using System;
using Microsoft.Data.SqlClient;

namespace RentalManager.Data
{
    internal static class DbHelper
    {
        private static readonly string ServerConnectionString =
            "Server=DESKTOP-AVU3U22;User Id=sa;Password=1234;TrustServerCertificate=True;";

        private static readonly string DatabaseName = "RentalDB";

        // 👇 Fixed: both connections now point to DESKTOP-AVU3U22
        private static readonly string ConnectionString =
            $"Server=DESKTOP-AVU3U22;Database={DatabaseName};User Id=sa;Password=1234;TrustServerCertificate=True;";

        public static string GetConnectionString() => ConnectionString;

        public static void InitializeDatabase()
        {
            // 1) Ensure database exists
            using (var masterConn = new SqlConnection(ServerConnectionString))
            {
                masterConn.Open();
                var createDbCmd = $"IF DB_ID('{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}];";
                using var cmd = new SqlCommand(createDbCmd, masterConn);
                cmd.ExecuteNonQuery();
            }

            // 2) Connect to the database and create tables if missing
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            // Buildings Table
            var sqlBuildings = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Buildings')
                CREATE TABLE Buildings (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(200) NOT NULL,
                    Address NVARCHAR(MAX)
                );";
            new SqlCommand(sqlBuildings, conn).ExecuteNonQuery();

            // Units Table
            var sqlUnits = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Units')
                CREATE TABLE Units (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    BuildingId INT NOT NULL,
                    UnitNumber NVARCHAR(100) NOT NULL,
                    FloorNumber INT NULL,
                    Status NVARCHAR(50) NOT NULL DEFAULT 'Vacant',
                    FOREIGN KEY (BuildingId) REFERENCES Buildings(Id) ON DELETE CASCADE
                );";
            new SqlCommand(sqlUnits, conn).ExecuteNonQuery();

            // Tenants Table
            var sqlTenants = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tenants')
                CREATE TABLE Tenants (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(200) NOT NULL,
                    Mobile NVARCHAR(50),
                    IDProof NVARCHAR(200),
                    UnitId INT NULL,
                    FOREIGN KEY(UnitId) REFERENCES Units(Id) ON DELETE SET NULL
                );";
            new SqlCommand(sqlTenants, conn).ExecuteNonQuery();

            // Users Table
            var sqlUsers = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(100) NOT NULL UNIQUE,
                    PasswordHash NVARCHAR(500) NOT NULL,
                    Role NVARCHAR(50) NOT NULL
                );";
            new SqlCommand(sqlUsers, conn).ExecuteNonQuery();

            // Contracts Table
            var sqlContracts = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Contracts')
                CREATE TABLE Contracts (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    TenantId INT NOT NULL,
                    UnitId INT NOT NULL,
                    StartDate DATE NOT NULL,
                    EndDate DATE NOT NULL,
                    MonthlyRent DECIMAL(18,2) NOT NULL,
                    DueDay INT NOT NULL,
                    FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
                    FOREIGN KEY (UnitId) REFERENCES Units(Id) ON DELETE CASCADE
                );";
            new SqlCommand(sqlContracts, conn).ExecuteNonQuery();

            // Payments Table
            // Payments Table
            var sqlPayments = @"
    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Payments')
    CREATE TABLE Payments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TenantId INT NOT NULL,
        ContractId INT NOT NULL,
        UnitId INT NOT NULL,
        PaymentDate DATE NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        PaymentMode NVARCHAR(100),
        PaymentMonth NVARCHAR(20),
        FOREIGN KEY (TenantId) REFERENCES Tenants(Id),
        FOREIGN KEY (ContractId) REFERENCES Contracts(Id),
        FOREIGN KEY (UnitId) REFERENCES Units(Id)
    );";
            new SqlCommand(sqlPayments, conn).ExecuteNonQuery();


            Console.WriteLine("✅ SQL Server DB initialized successfully.");
        }
    }
}
