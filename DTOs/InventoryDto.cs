namespace BulkSupplyChain.DTOs
{
    public class InventoryDto
    {
        public int MaterialId { get; set; }
        public int SupplierId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
