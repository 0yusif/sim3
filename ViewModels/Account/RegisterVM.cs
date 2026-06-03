using System.ComponentModel.DataAnnotations;

namespace sim2n.ViewModels.Account
{
    public class RegisterVM
    {
        [Required, MinLength(3), MaxLength(20)]
        public string FirstName { get; set; }
        [Required, MinLength(3), MaxLength(30)]
        public string LastName { get; set; }
        [Required, MinLength(3), MaxLength(30)]
        public string Username { get; set; }
        [Required, MaxLength(50), DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required, MinLength(8), DataType(DataType.Password)]
        public string Password { get; set; }
        [Required, MinLength(8), DataType(DataType.Password), Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
