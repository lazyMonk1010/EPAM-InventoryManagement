using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using EPAM.Assignment.InventoryManagement.Domain.Entity;
using EPAM.Assignment.InventoryManagement.Domain.Interface;

namespace EPAM.Assignment.InventoryManagement.Infrastructure.Repository
{
    // This class handles all database operations for products using ADO.NET.
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        // The connection string tells ADO.NET how to connect to your database.
        // You will pass this string when creating an instance of this class.
        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Gets all products from the database.
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();

            // Always use try-catch for database operations to handle errors gracefully.
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = "SELECT ProductId, Name, Category, Price, Quantity, IsActive, CreatedDate FROM Products";
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var product = new Product
                            {
                                ProductId = reader.GetInt32(0),
                                Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                                Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Price = reader.GetDecimal(3),
                                Quantity = reader.GetInt32(4),
                                IsActive = reader.GetBoolean(5),
                                CreatedDate = reader.GetDateTime(6)
                            };
                            products.Add(product);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Here you would log the error using Serilog 
                // For now, just rethrow the exception.
                throw new Exception("An error occurred while retrieving products from the database.", ex);
            }

            return products;
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            Product? product = null;

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = "SELECT ProductId, Name, Category, Price, Quantity, IsActive, CreatedDate FROM Products WHERE ProductId = @ProductId";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                product = new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                                    Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Price = reader.GetDecimal(3),
                                    Quantity = reader.GetInt32(4),
                                    IsActive = reader.GetBoolean(5),
                                    CreatedDate = reader.GetDateTime(6)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Here you would log the error using Serilog (to be set up in the API layer).
                throw new Exception("An error occurred while retrieving the product from the database.", ex);
            }

            return product;
        }


        public async Task AddProductAsync(Product product)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"INSERT INTO Products (Name, Category, Price, Quantity, IsActive, CreatedDate)
                          VALUES (@Name, @Category, @Price, @Quantity, @IsActive, @CreatedDate)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", (object?)product.Name ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Category", (object?)product.Category ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Quantity", product.Quantity);
                        command.Parameters.AddWithValue("@IsActive", product.IsActive);
                        command.Parameters.AddWithValue("@CreatedDate", product.CreatedDate);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while adding the product to the database.", ex);
            }
        }

        public async Task UpdateProductAsync(Product product)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"UPDATE Products
                          SET Name = @Name,
                              Category = @Category,
                              Price = @Price,
                              Quantity = @Quantity,
                              IsActive = @IsActive,
                              CreatedDate = @CreatedDate
                          WHERE ProductId = @ProductId";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", (object?)product.Name ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Category", (object?)product.Category ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Quantity", product.Quantity);
                        command.Parameters.AddWithValue("@IsActive", product.IsActive);
                        command.Parameters.AddWithValue("@CreatedDate", product.CreatedDate);
                        command.Parameters.AddWithValue("@ProductId", product.ProductId);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the product in the database.", ex);
            }
        }

        public async Task DeleteProductAsync(int productId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = "DELETE FROM Products WHERE ProductId = @ProductId";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the product from the database.", ex);
            }
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            var products = new List<Product>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"SELECT ProductId, Name, Category, Price, Quantity, IsActive, CreatedDate
                          FROM Products
                          WHERE (Name LIKE @SearchTerm OR Category LIKE @SearchTerm)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var product = new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                                    Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Price = reader.GetDecimal(3),
                                    Quantity = reader.GetInt32(4),
                                    IsActive = reader.GetBoolean(5),
                                    CreatedDate = reader.GetDateTime(6)
                                };
                                products.Add(product);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while searching for products in the database.", ex);
            }

            return products;
        }
    }
}