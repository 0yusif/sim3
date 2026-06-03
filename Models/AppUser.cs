using Microsoft.AspNetCore.Identity;

namespace sim2n.Models
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
