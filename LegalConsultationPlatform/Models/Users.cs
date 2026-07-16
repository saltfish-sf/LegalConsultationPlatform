using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LegalConsultationPlatform.Models
{
    public class Users
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string AuthStatus { get; set; }

        public string LawyerLicense { get; set; }

        public DateTime CreateTime { get; set; }
    }
}