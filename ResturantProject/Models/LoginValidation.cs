
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantProject.Models
{
    public class LoginValidation
    {
        [Key]
        public int LoginId { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "The password must be at least 6 characters long.")]
        [MaxLength(50, ErrorMessage = "The password cannot exceed 50 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$",
    ErrorMessage = "Password must have at least one uppercase, one lowercase, one digit, and one special character.")]

        public string Password { get; set; }
        [NotMapped]
        public string? ReturnUrl { get; set; }


    }
}
