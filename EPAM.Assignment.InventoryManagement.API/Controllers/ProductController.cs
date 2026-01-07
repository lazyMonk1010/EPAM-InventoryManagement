using EPAM.Assignment.InventoryManagement.Application.Contract;
using EPAM.Assignment.InventoryManagement.Application.DTO;
using Microsoft.AspNetCore.Mvc;

namespace EPAM.Assignment.InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        //public ProductController(IProductService productService)
        //{
        //    _productService = productService;
        //}

        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            _logger.LogInformation("Fetching all products.");
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all products.");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Product/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            _logger.LogInformation("Fetching product with ID {ProductId}.", id);
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    _logger.LogWarning("Product with ID {ProductId} not found.", id);
                    return NotFound();
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching product with ID {ProductId}.", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Product
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] ProductDto productDto)
        {
            _logger.LogInformation("Adding a new product.");
            try
            {
                await _productService.AddProductAsync(productDto);
                return CreatedAtAction(nameof(GetById), new { id = productDto.ProductId }, productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product.");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/Product/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] ProductDto productDto)
        {
            _logger.LogInformation("Updating product with ID {ProductId}.", id);
            if (id != productDto.ProductId)
            {
                _logger.LogWarning("Product ID mismatch for update: {ProductId} vs {BodyProductId}.", id, productDto.ProductId);

                return BadRequest("Product ID mismatch.");
            }
            try
            {
                await _productService.UpdateProductAsync(productDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product with ID {ProductId}.", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/Product/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            _logger.LogInformation("Deleting product with ID {ProductId}.", id);
            try
            {
                await _productService.DeleteProductAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product with ID {ProductId}.", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Product/search?term=abc
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> Search([FromQuery] string term)
        {
            _logger.LogInformation("Searching products with term '{SearchTerm}'.", term);
            try
            {
                var products = await _productService.SearchProductsAsync(term);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with term '{SearchTerm}'.", term);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}