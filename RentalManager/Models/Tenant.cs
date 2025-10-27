namespace RentalManager.Models
{
 public class Tenant
 {
 public int Id { get; set; }
 public string Name { get; set; }
 public string Mobile { get; set; }
 public string IDProof { get; set; }
 public int? UnitId { get; set; }
 }
}