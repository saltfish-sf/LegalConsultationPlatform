using System;
using System.ComponentModel.DataAnnotations;

namespace LegalConsultationPlatform.Models
{
    public class Reviews
    {
        [Key]
        public int ReviewID { get; set; }

        public int ConsultationID { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }

        public DateTime ReviewTime { get; set; }
    }
}