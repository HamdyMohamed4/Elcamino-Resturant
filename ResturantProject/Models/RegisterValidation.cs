using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace ResturantProject.Models
{
    
    public class RegisterValidation
    {
        [Key]
        public int RegisterId { get; set; }


        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string UserName { get; set; } 

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

        
        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Invalid phone number format.")]
        public string? Phone { get; set; }
    

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$",
            ErrorMessage = "Password must contain at least one uppercase, one lowercase, one number, and one special character.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare("Password", ErrorMessage = "Please enter a matching password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }


        public string? Country {  get; set; }
        
        
        public string? Gender { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? ProfilePicture { get; set; }
       

        public string? Message { get; set; }
        
        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public bool IsEmailValid()
        {
            var emailPattern = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";
            return Regex.IsMatch(Email, emailPattern);
        }






    }
}

