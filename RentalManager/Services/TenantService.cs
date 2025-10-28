using System.Collections.Generic;
using Dapper;
using Microsoft.Data.SqlClient;
using RentalManager.Data;
using RentalManager.Models;

namespace RentalManager.Services
{
    public class TenantService
    {
        private readonly string _connectionString;
        private readonly UnitService _unitService;

        public TenantService()
        {
            _connectionString = DbHelper.GetConnectionString();
            _unitService = new UnitService();
        }

        private SqlConnection GetConn() => new SqlConnection(_connectionString);


        public IEnumerable<dynamic> GetAll()
        {
            using var conn = GetConn();
            conn.Open();
            return conn.Query(@"
                SELECT
                    t.Id, 
                    t.Name, 
                    t.Mobile, 
                    t.IDProof, 
                    t.UnitId,
                    u.UnitNumber AS UnitNumber,
                    b.Name AS BuildingName
                FROM Tenants t
                LEFT JOIN Units u ON t.UnitId = u.Id
                LEFT JOIN Buildings b ON u.BuildingId = b.Id
                ORDER BY t.Id DESC;");
        }

        public IEnumerable<LookupItem> SearchTenants(string? term = null, int maxResults = 50)
        {
            using var conn = GetConn();
            conn.Open();

            term = string.IsNullOrWhiteSpace(term) ? null : term.Trim();

            return conn.Query<LookupItem>(@"
                SELECT TOP (@max)
                    Id,
                    Name
                FROM Tenants
                WHERE (@term IS NULL OR Name LIKE @pattern)
                ORDER BY Name ASC;",
                new
                {
                    max = maxResults,
                    term,
                    pattern = term is null ? null : term + "%"
                });
        }

        public void Add(Tenant tenant)
        {
            using var conn = GetConn();
            conn.Open();
            conn.Execute(@"INSERT INTO Tenants (Name, Mobile, IDProof, UnitId) VALUES (@Name, @Mobile, @IDProof, @UnitId);", tenant);

            if (tenant.UnitId.HasValue)
                _unitService.UpdateStatus(tenant.UnitId.Value, "Occupied");
        }

        public void Delete(int tenantId)
        {
            using var conn = GetConn();
            conn.Open();

            var unitId = conn.QuerySingleOrDefault<int?>("SELECT UnitId FROM Tenants WHERE Id = @Id", new { Id = tenantId });

            conn.Execute("DELETE FROM Tenants WHERE Id = @Id", new { Id = tenantId });

            if (unitId.HasValue)
                _unitService.UpdateStatus(unitId.Value, "Vacant");
        }

        public IEnumerable<dynamic> GetVacantUnits()
        {
            using var conn = GetConn();
            conn.Open();
            return conn.Query(@"
                SELECT 
                    Id, 
                    UnitNumber AS UnitNumber, 
                    BuildingId 
                FROM Units 
                WHERE Status = 'Vacant' 
                ORDER BY Id DESC;");
        }
    }
}
