using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models
{
    public class AdminUser
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }   // Ad Soyad

        [Required]
        public string Username { get; set; }  // Kullanıcı adı

        [Required]
        public string Password { get; set; }  // Şifre

        public int FailedAttempts { get; set; } = 0;  // Cooldown için

        public DateTime? LockoutEnd { get; set; }     // Cooldown bitiş zamanı
    }
}