namespace BulkSupplyChain.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public int SupplierId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
