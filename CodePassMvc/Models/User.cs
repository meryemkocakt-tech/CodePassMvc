using System;
using System.ComponentModel.DataAnnotations;

namespace CodePassMvc.Models
{
    public class User
    {
        [Key]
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

        [Required]
        [Display(Name = "Rol")]
        public string Role { get; set; } = "User";

        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [StringLength(11, MinimumLength = 11, ErrorMessage = "National ID must be 11 digits.")]
        public string NationalId { get; set; }  

        [StringLength(20)]
        public string PhoneNumber { get; set; }


    }
}
