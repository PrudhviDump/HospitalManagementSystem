using HospitalManagementSystem.Models;
using MongoDB.Driver;

namespace HospitalManagementSystem.Helpers
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetSection("MongoDB:ConnectionString").Value;
            var databaseName = configuration.GetSection("MongoDB:DatabaseName").Value;

            if (string.IsNullOrEmpty(connectionString))
                throw new Exception("MongoDB ConnectionString is missing");

            if (string.IsNullOrEmpty(databaseName))
                throw new Exception("MongoDB DatabaseName is missing");

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<User> Users =>
            _database.GetCollection<User>("Users");

    }
}
