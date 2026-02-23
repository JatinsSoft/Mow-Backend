using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Mail;

namespace MealsOnWheels.Shared.DTO.MasterData
{
    public class EmailData
    {
        public EmailData() {
        
            Attachments = new List<Attachment>();
        }
        public List<string> ToEmailAddress { get; set; } = null!;
        public string FromEmailAddress { get; set; } = null!;
        public List<string> CCEmailAddress { get; set; } = null!;
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public List<Attachment> Attachments { get; set; }
    }
}