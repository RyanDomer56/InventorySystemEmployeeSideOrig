using MongoDB.Driver;
using System;
using System.Configuration;

namespace InventorySystem.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["MongoDBConnection"]?.ConnectionString;
            var databaseName = ConfigurationManager.AppSettings["DatabaseName"] ?? "InventorySystemDB";
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException("MongoDB connection string not found in configuration");
            }

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<T> GetCollection<T>(string collectionName)
        {
            return _database.GetCollection<T>(collectionName);
        }

        public string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["MongoDBConnection"]?.ConnectionString;
            }
        }

        public string DatabaseName
        {
            get
            {
                return ConfigurationManager.AppSettings["DatabaseName"] ?? "InventorySystemDB";
            }
        }
    }
}