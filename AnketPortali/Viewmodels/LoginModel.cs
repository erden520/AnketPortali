using System.ComponentModel.DataAnnotations;

namespace AnketPortali.ViewModels
{
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Gereklidir!")]
        public string UserName { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Gereklidir!")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}