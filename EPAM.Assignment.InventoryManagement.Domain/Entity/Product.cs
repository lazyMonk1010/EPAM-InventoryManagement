namespace EPAM.Assignment.InventoryManagement.Domain.Entity
{
    public class Product
    {
        public int ProductId { get; set; } // Unique identifier for each product
        public string? Name { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}