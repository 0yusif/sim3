using System.ComponentModel.DataAnnotations;

namespace sim2n.ViewModels.Account
{
    public class LoginVM
    {
        [Required, MaxLength(100)]
        public string EmailOrUsername { get; set; }
        [Required, MinLength(8), DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsPersistent { get; set; }
    }
}
