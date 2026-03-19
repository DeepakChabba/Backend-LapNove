using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LapNova_backend.Models.AuthenticationModel
{
    [Index(nameof(EmailId),IsUnique = true )]
    public class RegisterAuth
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required (ErrorMessage = "EmailId is required.")]
        [EmailAddress(ErrorMessage ="Invalid Email Id Formate")]
        public string EmailId { get; set; }
        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit mobile number")]
        public string MobileNo { get; set; }
        [Required]
        public string Role { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(25, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "ConfirmPassword is required.")]
        [NotMapped]
        [Compare("Password", ErrorMessage = "compare Password not matched with password")]
        public string ConfirmPassword { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
    }
}
