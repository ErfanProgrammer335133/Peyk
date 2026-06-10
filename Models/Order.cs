namespace Peyk.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int DriverId { get; set; }
        public int ParcelId { get; set; }
        public required Driver Driver { get; set; }
        public required  Customer Customer { get; set; }
        public required Parcel Parcel { get; set; }
        public required Location Reference { get; set; }
        public required Location Destination { get; set; }
        public long Rent { get; set; }
    }
}
