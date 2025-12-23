using System.ComponentModel.DataAnnotations;

namespace AnketPortali.ViewModels
{
    public class UserUpdateModel
    {
        public string? UserName { get; set; }

        [Display(Name = "Ad Soyad")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }

        [Display(Name = "Mevcut Şifre")]
        public string? CurrentPassword { get; set; }

        [Display(Name = "Yeni Şifre")]
        public string? NewPassword { get; set; }

        [Display(Name = "Yeni Şifre (Tekrar)")]
        [Compare("NewPassword", ErrorMessage = "Şifreler uyuşmuyor.")]
        public string? ConfirmPassword { get; set; }
    }
}