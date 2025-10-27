using System.Collections.Generic;
using Dapper;
using Microsoft.Data.SqlClient;
using RentalManager.Data;
using RentalManager.Models;

namespace RentalManager.Services
{
 public class PaymentService
 {
 private readonly string _connectionString;

 public PaymentService()
 {
 _connectionString = DbHelper.GetConnectionString();
 }

 private SqlConnection GetConn() => new SqlConnection(_connectionString);

 public IEnumerable<dynamic> GetPaymentsByTenant(int tenantId)
 {
 using var conn = GetConn();
 conn.Open();
 return conn.Query(@"SELECT p.Id, p.PaymentDate, p.Amount, p.PaymentMode, p.PaymentMonth, c.MonthlyRent, u.UnitNumber AS UnitNumber
 FROM Payments p
 JOIN Contracts c ON p.ContractId = c.Id
 JOIN Units u ON p.UnitId = u.Id
 WHERE p.TenantId = @t
 ORDER BY p.PaymentDate DESC;", new { t = tenantId });
 }

 public void AddPayment(int tenantId, int contractId, int unitId, System.DateTime date, decimal amount, string mode, string paymentMonth)
 {
 using var conn = GetConn();
 conn.Open();
 conn.Execute(@"INSERT INTO Payments (TenantId, ContractId, UnitId, PaymentDate, Amount, PaymentMode, PaymentMonth)
 VALUES (@TenantId, @ContractId, @UnitId, @PaymentDate, @Amount, @PaymentMode, @PaymentMonth);",
 new { TenantId = tenantId, ContractId = contractId, UnitId = unitId, PaymentDate = date.ToString("yyyy-MM-dd"), Amount = amount, PaymentMode = mode, PaymentMonth = paymentMonth });
 }

 public IEnumerable<dynamic> GetPaymentsByMonth(string month)
 {
 using var conn = GetConn();
 conn.Open();
 return conn.Query(@"SELECT p.Id, p.TenantId, p.ContractId, p.UnitId, p.PaymentDate, p.Amount, p.PaymentMode, p.PaymentMonth, t.Name as TenantName, u.UnitNumber AS UnitNumber
 FROM Payments p
 JOIN Tenants t ON p.TenantId = t.Id
 JOIN Units u ON p.UnitId = u.Id
 WHERE p.PaymentMonth = @m
 ORDER BY p.TenantId;", new { m = month });
 }

 public decimal GetReceivedTotalForMonth(string month)
 {
 using var conn = GetConn();
 conn.Open();
 return conn.QuerySingleOrDefault<decimal>("SELECT ISNULL(SUM(Amount),0) FROM Payments WHERE PaymentMonth = @m;", new { m = month });
 }
 }
}
