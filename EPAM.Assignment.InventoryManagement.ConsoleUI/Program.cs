using System.Net.Http;
using System.Net.Http.Json;

namespace EPAM.Assignment.InventoryManagement.ConsoleUI
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            // Use your actual API base URL and port
            string apiBaseUrl = "http://localhost:5068/api/Product";

            while (true)
            {
                Console.WriteLine("\nInventory Management System");
                Console.WriteLine("1. View All Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Search Products");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await ViewAllProducts(apiBaseUrl);
                        break;
                    case "2":
                        await AddProduct(apiBaseUrl);
                        break;
                    case "3":
                        await UpdateProduct(apiBaseUrl);
                        break;
                    case "4":
                        await DeleteProduct(apiBaseUrl);
                        break;
                    case "5":
                        await SearchProducts(apiBaseUrl);
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        // Helper to create HttpClient that ignores SSL errors (for local dev)
        static HttpClient GetHttpClient()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return new HttpClient(handler);
        }

        static async Task ViewAllProducts(string apiBaseUrl)
        {
            using var client = GetHttpClient();
            try
            {
                var products = await client.GetFromJsonAsync<List<ProductDto>>(apiBaseUrl);
                if (products != null && products.Count > 0)
                {
                    foreach (var p in products)
                    {
                        Console.WriteLine($"{p.ProductId}: {p.Name} | {p.Category} | {p.Price} | {p.Quantity} | {p.IsActive} | {p.CreatedDate}");
                    }
                }
                else
                {
                    Console.WriteLine("No products found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching products: " + ex.Message);
            }
        }

        static async Task AddProduct(string apiBaseUrl)
        {
            var product = new ProductDto();
            Console.Write("Name: "); product.Name = Console.ReadLine();
            Console.Write("Category: "); product.Category = Console.ReadLine();
            Console.Write("Price: "); product.Price = decimal.TryParse(Console.ReadLine(), out var price) ? price : 0;
            Console.Write("Quantity: "); product.Quantity = int.TryParse(Console.ReadLine(), out var qty) ? qty : 0;
            product.IsActive = true;
            product.CreatedDate = DateTime.Now;

            using var client = GetHttpClient();
            try
            {
                var response = await client.PostAsJsonAsync(apiBaseUrl, product);
                Console.WriteLine(response.IsSuccessStatusCode ? "Product added." : "Failed to add product.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding product: " + ex.Message);
            }
        }

        static async Task UpdateProduct(string apiBaseUrl)
        {
            Console.Write("Enter Product ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            using var client = GetHttpClient();
            try
            {
                var product = await client.GetFromJsonAsync<ProductDto>($"{apiBaseUrl}/{id}");
                if (product == null)
                {
                    Console.WriteLine("Product not found.");
                    return;
                }

                Console.Write($"Name ({product.Name}): "); var name = Console.ReadLine();
                Console.Write($"Category ({product.Category}): "); var category = Console.ReadLine();
                Console.Write($"Price ({product.Price}): "); var price = Console.ReadLine();
                Console.Write($"Quantity ({product.Quantity}): "); var quantity = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(name)) product.Name = name;
                if (!string.IsNullOrWhiteSpace(category)) product.Category = category;
                if (!string.IsNullOrWhiteSpace(price) && decimal.TryParse(price, out var newPrice)) product.Price = newPrice;
                if (!string.IsNullOrWhiteSpace(quantity) && int.TryParse(quantity, out var newQty)) product.Quantity = newQty;

                var response = await client.PutAsJsonAsync($"{apiBaseUrl}/{id}", product);
                Console.WriteLine(response.IsSuccessStatusCode ? "Product updated." : "Failed to update product.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating product: " + ex.Message);
            }
        }

        static async Task DeleteProduct(string apiBaseUrl)
        {
            Console.Write("Enter Product ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            using var client = GetHttpClient();
            try
            {
                var response = await client.DeleteAsync($"{apiBaseUrl}/{id}");
                Console.WriteLine(response.IsSuccessStatusCode ? "Product deleted." : "Failed to delete product.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting product: " + ex.Message);
            }
        }

        static async Task SearchProducts(string apiBaseUrl)
        {
            Console.Write("Enter search term: ");
            var term = Console.ReadLine();

            using var client = GetHttpClient();
            try
            {
                var products = await client.GetFromJsonAsync<List<ProductDto>>($"{apiBaseUrl}/search?term={term}");
                if (products != null && products.Count > 0)
                {
                    foreach (var p in products)
                    {
                        Console.WriteLine($"{p.ProductId}: {p.Name} | {p.Category} | {p.Price} | {p.Quantity} | {p.IsActive} | {p.CreatedDate}");
                    }
                }
                else
                {
                    Console.WriteLine("No products found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error searching products: " + ex.Message);
            }
        }
    }

    
}