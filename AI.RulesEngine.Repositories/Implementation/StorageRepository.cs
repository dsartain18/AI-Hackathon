using AI.RulesEngine.Entities.Entities;
using AI.RulesEngine.Repositories.Interfaces;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AI.RulesEngine.Repositories.Implementation
{
    public class StorageRepository : IStorageRepository
    {
        private readonly string _keyVaultUri;
        private readonly string _containerName;

        public StorageRepository(string keyVaultUri, string containerName = "products")
        {
            _keyVaultUri = keyVaultUri ?? throw new ArgumentNullException(nameof(keyVaultUri));
            _containerName = containerName;
        }

        // Helper class for wrapper JSON structure
        private class ProductWrapper
        {
            public List<ProductEntity> Products { get; set; }
        }

        private class ProductRulesWrapper
        {
            public List<ProductRulesEntity> ProductRules { get; set; }
        }

        public List<ProductEntity> GetProducts()
        {
            return GetProductsAsync().GetAwaiter().GetResult();
        }

        public List<ProductRulesEntity> GetProductRules()
        {
            return GetProductRulesAsync().GetAwaiter().GetResult();
        }

        public async Task<List<ProductEntity>> GetProductsAsync()
        {
            try
            {
                // Get storage account connection string from Key Vault
                var credential = new DefaultAzureCredential();
                var secretClient = new SecretClient(new Uri(_keyVaultUri), credential);
                var connectionStringSecret = await secretClient.GetSecretAsync("StorageAccountConnectionString");
                var connectionString = connectionStringSecret.Value.Value;

                // Connect to blob storage
                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient("product.json");

                // Download and deserialize the Products.json file
                if (await blobClient.ExistsAsync())
                {
                    var download = await blobClient.DownloadContentAsync();
                    var jsonContent = download.Value.Content.ToString();
                    
                    // Try to deserialize - handle both array and single object
                    try
                    {
                        // First try as array
                        var products = JsonSerializer.Deserialize<List<ProductEntity>>(jsonContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        return products ?? new List<ProductEntity>();
                    }
                    catch (JsonException jex)
                    {
                        // Try as single object wrapped in object with products property
                        try
                        {
                            var wrapper = JsonSerializer.Deserialize<ProductWrapper>(jsonContent, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });
                            return wrapper?.Products ?? new List<ProductEntity>();
                        }
                        catch
                        {
                            // If both fail, throw with the actual JSON content for debugging
                            throw new InvalidOperationException($"Failed to deserialize JSON. Content: {jsonContent.Substring(0, Math.Min(500, jsonContent.Length))}");
                        }
                    }
                }
                else
                {
                    // File doesn't exist, return empty list
                    return new List<ProductEntity>();
                }
            }
            catch (Exception ex)
            {
                // Log the exception (you may want to use a logger here)
                throw new InvalidOperationException($"Failed to retrieve products from storage: {ex.Message}", ex);
            }
        }

        public async Task<List<ProductRulesEntity>> GetProductRulesAsync()
        {
            try
            {
                // Get storage account connection string from Key Vault
                var credential = new DefaultAzureCredential();
                var secretClient = new SecretClient(new Uri(_keyVaultUri), credential);
                var connectionStringSecret = await secretClient.GetSecretAsync("StorageAccountConnectionString");
                var connectionString = connectionStringSecret.Value.Value;

                // Connect to blob storage
                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient("productrules.json");

                // Download and deserialize the productrules.json file
                if (await blobClient.ExistsAsync())
                {
                    var download = await blobClient.DownloadContentAsync();
                    var jsonContent = download.Value.Content.ToString();
                    
                    // Try to deserialize - handle both array and wrapper object
                    try
                    {
                        // First try as array
                        var productRules = JsonSerializer.Deserialize<List<ProductRulesEntity>>(jsonContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        return productRules ?? new List<ProductRulesEntity>();
                    }
                    catch (JsonException)
                    {
                        // Try as single object wrapped in object with productrules property
                        try
                        {
                            var wrapper = JsonSerializer.Deserialize<ProductRulesWrapper>(jsonContent, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });
                            return wrapper?.ProductRules ?? new List<ProductRulesEntity>();
                        }
                        catch
                        {
                            // If both fail, throw with the actual JSON content for debugging
                            throw new InvalidOperationException($"Failed to deserialize JSON. Content: {jsonContent.Substring(0, Math.Min(500, jsonContent.Length))}");
                        }
                    }
                }
                else
                {
                    // File doesn't exist, return empty list
                    return new List<ProductRulesEntity>();
                }
            }
            catch (Exception ex)
            {
                // Log the exception (you may want to use a logger here)
                throw new InvalidOperationException($"Failed to retrieve product rules from storage: {ex.Message}", ex);
            }
        }
    }
}
