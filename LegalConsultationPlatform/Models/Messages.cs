using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalConsultationPlatform.Models
{
    public class Messages
    {
        [Key]
        public int MessageID { get; set; }

        public int ConsultationID { get; set; }

        public int SenderID { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime SendTime { get; set; }

        [ForeignKey("ConsultationID")]
        public virtual Consultations Consultation { get; set; }

        [ForeignKey("SenderID")]
        public virtual Users Sender { get; set; }
    }
}