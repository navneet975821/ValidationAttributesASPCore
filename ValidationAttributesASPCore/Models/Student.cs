using System.ComponentModel.DataAnnotations;

namespace ValidationAttributesASPCore.Models
{
    public class Student
    {
        [Display(Name = "Student Name")]
        [Required(ErrorMessage = "Name IS Must So you fill it.")]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Name must be 5 to 15 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email Is Must")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Age Is Must")]
        [Range(18, 32, ErrorMessage = "Age Must be within 18 to 32")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "Password Is Must")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$",
        ErrorMessage = "Password must contain Uppercase, Lowercase, Number & 8+ Characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password Is Must")]
        [Compare("Password", ErrorMessage = "Both Password must be Identical")]
        [Display(Name = "Enter Confirm Password")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Contact Number Is Must")]
        [RegularExpression(@"^(\+91[\- ]?)?0?[6-9]\d{9}$", ErrorMessage = "Invalid Contact Number")]
        public string IndianNumber { get; set; }

        [Required(ErrorMessage = "Website URL Is Must")]
        [Url(ErrorMessage = "Invalid URL")]
        public string WebsitesURL { get; set; }
    }
}
