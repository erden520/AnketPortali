using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models
{
    public class ChangePasswordViewModel
    {
        [Required]
        [Display(Name = "Mevcut Şifre")]
        public string CurrentPassword { get; set; }

        [Required]
        [MinLength(4, ErrorMessage = "Şifre en az 4 karakter olmalı.")]
        [Display(Name = "Yeni Şifre")]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword", ErrorMessage = "Yeni şifreler uyuşmuyor.")]
        [Display(Name = "Yeni Şifre (Tekrar)")]
        public string ConfirmPassword { get; set; }
    }
}