using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalConsultationPlatform.Models
{
    public class Payments
    {
        [Key]
        public int PaymentID { get; set; }

        public int ConsultationID { get; set; }

        public decimal Amount { get; set; }

        [StringLength(20)]
        public string PaymentStatus { get; set; }

        public DateTime? PaymentTime { get; set; }
    }
}