using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalConsultationPlatform.Models
{
    public class Consultations
    {
        [Key]
        public int ConsultationID { get; set; }

        public int UserID { get; set; }

        public int? LawyerID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProblemType { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime? EndTime { get; set; }

        [ForeignKey("UserID")]
        public virtual Users User { get; set; }

        [ForeignKey("LawyerID")]
        public virtual Users Lawyer { get; set; }

        public virtual ICollection<Messages> Messages { get; set; }
    }
}