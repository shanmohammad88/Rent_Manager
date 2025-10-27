namespace RentalManager.Models
{
    public class Unit
    {
        public int Id { get; set; }
        public int BuildingId { get; set; }
        public string UnitNumber { get; set; }
        public int FloorNumber { get; set; }
        public string Status { get; set; }
    }
}
