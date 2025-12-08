using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models
{
    public class ProfileViewModel
    {
        [Required]
        [Display(Name = "Ad Soyad")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; }
    }
}