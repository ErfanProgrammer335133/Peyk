namespace Peyk.Models
{
    public class Parcel
    {
        public int ParcelId { get; set; }
        public required string Name { get; set; }
        public required string Explanation { get; set; }
        public double Weight { get; set; }
        public Order? Order { get; set; }
    }
}
