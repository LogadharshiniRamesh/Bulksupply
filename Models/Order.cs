namespace BulkSupplyChain.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MaterialId { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
    
}
}
