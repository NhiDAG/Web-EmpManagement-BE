using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Model.Entity;

namespace EmployeeManagement.Model.DTO
{
    public class ChatMessageDTO
    {
        public string SenderId { get; set; }

        public string ReceiverId { get; set; }

        [Required]
        public string Content { get; set; }

        public bool IsRead { get; set; }

        public List<Attachment> Attachments { get; set; } = new();
    }
}
