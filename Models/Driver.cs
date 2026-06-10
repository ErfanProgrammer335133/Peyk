namespace Peyk.Models
{
    public class Driver
    {
        public int DriverId { get; set; }
        public int UserId { get; set; }
        public required string Plate { get; set; }
        public int Score { get; set; }
        public Location Location { get; set; }
        public bool IsActive { get; set; }
        public Order? Order { get; set; }
    }
}
