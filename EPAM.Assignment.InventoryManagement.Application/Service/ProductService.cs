using EPAM.Assignment.InventoryManagement.Application.Contract;
using EPAM.Assignment.InventoryManagement.Application.DTO;
using EPAM.Assignment.InventoryManagement.Domain.Entity;
using EPAM.Assignment.InventoryManagement.Domain.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// This class implements business logic for products and uses the repository interface to interact with data storage.

namespace EPAM.Assignment.InventoryManagement.Application.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllProductsAsync();
            return products.Select(MapToDto);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int productId)
        {
            var product = await _productRepository.GetProductByIdAsync(productId);
            return product == null ? null : MapToDto(product);
        }

        public async Task AddProductAsync(ProductDto productDto)
        {
            var product = MapToEntity(productDto);
            await _productRepository.AddProductAsync(product);
        }

        public async Task UpdateProductAsync(ProductDto productDto)
        {
            var product = MapToEntity(productDto);
            await _productRepository.UpdateProductAsync(product);
        }

        public async Task DeleteProductAsync(int productId)
        {
            await _productRepository.DeleteProductAsync(productId);
        }

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            var products = await _productRepository.SearchProductsAsync(searchTerm);
            return products.Select(MapToDto);
        }

        // Helper method to map Product entity to ProductDto
        private ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Category = product.Category,
                Price = product.Price,
                Quantity = product.Quantity,
                IsActive = product.IsActive,
                CreatedDate = product.CreatedDate
            };
        }

        // Helper method to map ProductDto to Product entity
        private Product MapToEntity(ProductDto dto)
        {
            return new Product
            {
                ProductId = dto.ProductId,
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                Quantity = dto.Quantity,
                IsActive = dto.IsActive,
                CreatedDate = dto.CreatedDate
            };
        }
    }
}