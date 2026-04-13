namespace BulkSupplyChain.Models
{
    public class Shipment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
    }
}
