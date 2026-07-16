using System.ComponentModel.DataAnnotations;

namespace LegalConsultationPlatform.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "请输入用户名")]
        public string Username { get; set; }

        [Required(ErrorMessage = "请输入密码")]
        public string Password { get; set; }

        public string VerificationCode { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "请输入用户名")]
        [StringLength(50)]
        public string Username { get; set; }

        [Required(ErrorMessage = "请输入密码")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "密码至少6位")]
        public string Password { get; set; }

        [Required(ErrorMessage = "请确认密码")]
        [Compare("Password", ErrorMessage = "两次密码不一致")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "请选择角色")]
        public string Role { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string VerificationCode { get; set; }
    }

    public class LawyerRegisterViewModel : RegisterViewModel
    {
        public string LawyerLicense { get; set; }
    }
}