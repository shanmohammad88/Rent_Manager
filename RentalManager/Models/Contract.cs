namespace RentalManager.Models
{
 public class Contract
 {
 public int Id { get; set; }
 public int TenantId { get; set; }
 public int UnitId { get; set; }
 public System.DateTime StartDate { get; set; }
 public System.DateTime EndDate { get; set; }
 public decimal MonthlyRent { get; set; }
 public int DueDay { get; set; }
 }
}