using System.ComponentModel.DataAnnotations;

namespace SmartResortProject.DTOs ;

    public class RegisterUserDto
    {
        [Required(ErrorMessage = "FullName is required")]
        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;
        
        [RegularExpression(@"^01[0125][0-9]{8}$",
            ErrorMessage = "Invalid Egyptian phone number")]
        public string PhoneNumber { get; set; } = null!;
        public string Password { get; set; } = null!;
    }