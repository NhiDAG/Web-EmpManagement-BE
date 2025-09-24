using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Model.Entity
{
    public class ChatMessage
    {
        [BsonId]
        [BsonElement("_id"), BsonRepresentation(BsonType.ObjectId)]
        public string MessageId { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonElement("senderId"), BsonRepresentation(BsonType.ObjectId)]
        public string SenderId { get; set; }

        [BsonElement("receiverId"), BsonRepresentation(BsonType.ObjectId)]
        public string ReceiverId { get; set; }

        [Required]
        [BsonElement("content"), BsonRepresentation(BsonType.String)]
        public string Content { get; set; }

        [BsonElement("timeStamp"), BsonRepresentation(BsonType.DateTime)]
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

        [BsonElement("isRead"), BsonRepresentation(BsonType.Boolean)]
        public bool IsRead { get; set; }

        [BsonElement("attachments")]
        public List<Attachment> Attachments { get; set; } = new();
    }

    public class Attachment
    {
        [BsonElement("type")]
        public string Type { get; set; }

        [BsonElement("url")]
        public string Url { get; set; }
    }
}
