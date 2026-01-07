using System.Collections.Generic;
using System.Threading.Tasks;
using EPAM.Assignment.InventoryManagement.Domain.Entity;

/* This interface is defined in the Domain layer to specify the contract for product-related operations.
 By keeping it here, we ensure that our business logic is independent of any specific data storage or technology.
 The Infrastructure layer will implement this interface, allowing us to swap out implementations easily
 and keep our core logic clean and testable.  */

namespace EPAM.Assignment.InventoryManagement.Domain.Interface
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(int productId);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int productId);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
    }
}