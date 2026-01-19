using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HospitalManagementSystem.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonRequired]
        public string Name { get; set; }

        [BsonRequired]
        public string Email { get; set; }

        [BsonRequired]
        public string PasswordHash { get; set; }

        [BsonRequired]
        public Role Role { get; set; }

        // Only for doctors
        public string? Specialization { get; set; }
    }
}
