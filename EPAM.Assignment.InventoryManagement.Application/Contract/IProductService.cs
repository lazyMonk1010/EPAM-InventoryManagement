using EPAM.Assignment.InventoryManagement.Application.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

// This interface defines the business operations for products.
// It uses ProductDto to keep the business logic separate from the data access and entity layers.

namespace EPAM.Assignment.InventoryManagement.Application.Contract
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int productId);
        Task AddProductAsync(ProductDto productDto);
        Task UpdateProductAsync(ProductDto productDto);
        Task DeleteProductAsync(int productId);
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
    }
}