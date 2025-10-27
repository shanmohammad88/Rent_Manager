using System.Collections.Generic;
using Dapper;
using Microsoft.Data.SqlClient;
using RentalManager.Models;
using RentalManager.Data;

namespace RentalManager.Services
{
    public class ContractService
    {
        private readonly string _connectionString;

        public ContractService()
        {
            _connectionString = DbHelper.GetConnectionString();
        }

        private SqlConnection GetConn() => new SqlConnection(_connectionString);


        public List<Contract> GetActiveContracts()
        {
            using var conn = GetConn();
            conn.Open();
            var list = conn.Query<Contract>(
                "SELECT Id, TenantId, UnitId, StartDate, EndDate, MonthlyRent, DueDay FROM Contracts ORDER BY Id DESC;"
            );
            return list.AsList();
        }

        public void AddContract(Contract contract)
        {
            using var conn = GetConn();
            conn.Open();
            conn.Execute(
                "INSERT INTO Contracts (TenantId, UnitId, StartDate, EndDate, MonthlyRent, DueDay) VALUES (@TenantId, @UnitId, @StartDate, @EndDate, @MonthlyRent, @DueDay);",
                new
                {
                    contract.TenantId,
                    contract.UnitId,
                    StartDate = contract.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = contract.EndDate.ToString("yyyy-MM-dd"),
                    contract.MonthlyRent,
                    contract.DueDay
                }
            );
        }

        public void DeleteContract(int id)
        {
            using var conn = GetConn();
            conn.Open();
            conn.Execute("DELETE FROM Contracts WHERE Id = @Id;", new { Id = id });
        }

        public string GetUnitName(int unitId)
        {
            using var conn = GetConn();
            conn.Open();
            return conn.QuerySingleOrDefault<string>("SELECT UnitNumber FROM Units WHERE Id = @Id;", new { Id = unitId }) ?? string.Empty;
        }
    }
}