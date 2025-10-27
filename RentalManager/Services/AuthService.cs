using System;
using Microsoft.Data.SqlClient;
using Dapper;
using BCrypt.Net;

namespace RentalManager.Services
{
    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService(string connectionString)
        {
            _connectionString = connectionString;
            EnsureDefaultAdmin();
        }

        private SqlConnection GetConn() => new SqlConnection(_connectionString);


        // Automatically create a default admin on first run
        private void EnsureDefaultAdmin()
        {
            using var conn = GetConn();
            conn.Open();
            var existing = conn.QuerySingleOrDefault<string>(
                "SELECT Username FROM Users WHERE Username = 'admin';");

            if (existing == null)
            {
                string hash = BCrypt.Net.BCrypt.HashPassword("admin123");
                conn.Execute(
                    "INSERT INTO Users (Username, PasswordHash, Role) VALUES (@u, @p, @r)",
                    new { u = "admin", p = hash, r = "Admin" });
                Console.WriteLine(" Default Admin created: admin / admin123");
            }
        }

        public bool ValidateLogin(string username, string password, string role)
        {
            using var conn = GetConn();
            conn.Open();
            var user = conn.QuerySingleOrDefault<dynamic>(
                "SELECT * FROM Users WHERE Username = @Username AND Role = @Role",
                new { Username = username, Role = role });

            if (user == null) return false;

            return BCrypt.Net.BCrypt.Verify(password, (string)user.PasswordHash);
        }
    }
}
