using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    public class User
    {
        [Key]   // 🔥 EF bununla primary key oluşturur
        public int Id { get; set; }

        [Required]
        [Display(Name = "İsim")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Soyisim")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "E-posta")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; }

        // Opsiyonel – kullanıcı rolü
        [Display(Name = "Rol")]
        public string Role { get; set; } = "User";
    }
}
