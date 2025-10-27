using System.Collections.Generic;
using Dapper;
using Microsoft.Data.SqlClient;
using RentalManager.Data;

namespace RentalManager.Services
{
    public class BuildingService
    {
        private readonly string _connectionString;

        public BuildingService()
        {
            _connectionString = global::RentalManager.Data.DbHelper.GetConnectionString();
        }

        private SqlConnection GetConn() => new SqlConnection(_connectionString);

        public IEnumerable<dynamic> GetAll()
        {
            using var cn = GetConn();
            cn.Open();
            return cn.Query("SELECT Id, Name, Address FROM Buildings ORDER BY Id DESC;");
        }

        public void Add(string name, string address)
        {
            using var cn = GetConn();
            cn.Open();
            cn.Execute("INSERT INTO Buildings (Name, Address) VALUES (@n,@a);",
                new { n = name, a = address });
        }

        public void Delete(int id)
        {
            using var cn = GetConn();
            cn.Open();
            cn.Execute("DELETE FROM Buildings WHERE Id=@i;", new { i = id });
        }
    }
}
