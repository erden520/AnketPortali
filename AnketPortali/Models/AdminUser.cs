using System.ComponentModel.DataAnnotations;

namespace AnketPortali.Models
{
    public class AdminUser
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string UserName { get; set; } = null!;

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = null!;
    }
}