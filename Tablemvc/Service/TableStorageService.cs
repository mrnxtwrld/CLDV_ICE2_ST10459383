using Azure;
using Azure.Data.Tables;
using Tablemvc.Models;

namespace Tablemvc.Service
{
    public class TableStorageService
    {
        private readonly TableClient _tableClient;

        public TableStorageService(IConfiguration config)
        {
            // Read connection string and table name from appsettings.json
            string connectionString = config["TableStorage:ConnectionString"];
            string tableName = config["TableStorage:TableName"];

            // Initialize TableClient with connection string and table name
            _tableClient = new TableClient(connectionString, tableName);

            // Ensure the table exists in Cosmos DB
            _tableClient.CreateIfNotExists();
        }

        // Add or update a product
        public async Task UpsertProductAsync(Product product)
        {
            await _tableClient.UpsertEntityAsync(product, TableUpdateMode.Replace);
        }

        // Get a product by PartitionKey and RowKey
        public async Task<Product?> GetProductAsync(string partitionKey, string rowKey)
        {
            try
            {
                var resp = await _tableClient.GetEntityAsync<Product>(partitionKey, rowKey);
                return resp.Value;
            }
            catch (Azure.RequestFailedException)
            {
                return null;
            }
        }

        // Query all products in a partition
        public async Task<IList<Product>> QueryByPartitionAsync(string partitionKey)
        {
            var list = new List<Product>();
            AsyncPageable<Product> results = _tableClient.QueryAsync<Product>(p => p.PartitionKey == partitionKey);
            await foreach (var p in results)
            {
                list.Add(p);
            }
            return list;
        }

    }
}

