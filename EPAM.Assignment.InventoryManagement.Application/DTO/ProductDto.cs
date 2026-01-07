namespace EPAM.Assignment.InventoryManagement.Application.DTO
{
    // DTO for transferring product data between layers - to separate and prevent the buisness entity (Product) from being exposed to the real wordl
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}