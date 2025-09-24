using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace EmployeeManagement.Model.Entity
{
    //prevent exception of unmapped elements
    [BsonIgnoreExtraElements]
    public class Employee
    {
        [BsonId]
        [BsonElement("_id"), BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name"), BsonRepresentation(BsonType.String)]
        public string Name { get; set; }

        [BsonElement("gender"), BsonRepresentation(BsonType.String)]
        public string Gender { get; set; }

        [BsonElement("phone"), BsonRepresentation(BsonType.String)]
        public string Phone { get; set; }

        [BsonElement("email"), BsonRepresentation(BsonType.String)]

        public string Email { get; set; }

        [BsonElement("password"), BsonRepresentation(BsonType.String)]
        public string Password { get; set; }

        [BsonElement("joinDate"), BsonRepresentation(BsonType.DateTime)]
        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;

        [BsonElement("role"), BsonRepresentation(BsonType.String)]
        public string? Role { get; set; }

        [BsonElement("salary"), BsonRepresentation(BsonType.Decimal128)]
        public decimal? Salary { get; set; }

    }

    public class RefreshToken
    {
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
    }


}
