using System.Collections.Generic;
using Dapper;
using Microsoft.Data.SqlClient;
using RentalManager.Data;
using RentalManager.Models;

namespace RentalManager.Services
{
    public class UnitService
    {
        private readonly string _connectionString;

        public UnitService()
        {
            _connectionString = RentalManager.Data.DbHelper.GetConnectionString();
        }

        private SqlConnection GetConn() => new SqlConnection(_connectionString);

        public IEnumerable<dynamic> GetAll()
        {
            using var cn = GetConn();
            cn.Open();
            return cn.Query("SELECT Id, BuildingId, UnitNumber, FloorNumber, Status FROM Units ORDER BY Id DESC;");
        }

        public void Add(int buildingId, string unitNumber, int? floorNumber, string status = "Vacant")
        {
            using var cn = GetConn();
            cn.Open();
            cn.Execute(
                "INSERT INTO Units (BuildingId, UnitNumber, FloorNumber, Status) VALUES (@b,@u,@f,@s);",
                new { b = buildingId, u = unitNumber, f = floorNumber, s = status });
        }

        // overload used by UI which passes Unit model
        public void Add(Unit unit)
        {
            Add(unit.BuildingId, unit.UnitNumber, unit.FloorNumber, unit.Status);
        }

        public void Delete(int id)
        {
            using var cn = GetConn();
            cn.Open();
            cn.Execute("DELETE FROM Units WHERE Id=@i;", new { i = id });
        }

        public void UpdateStatus(int id, string status)
        {
            using var cn = GetConn();
            cn.Open();
            cn.Execute("UPDATE Units SET Status = @s WHERE Id = @id;", new { s = status, id });
        }

        public IEnumerable<dynamic> GetVacantUnits()
        {
            using var cn = GetConn();
            cn.Open();
            return cn.Query("SELECT Id, UnitNumber, BuildingId FROM Units WHERE Status = 'Vacant' ORDER BY Id DESC;");
        }
    }
}
