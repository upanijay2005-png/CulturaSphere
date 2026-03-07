using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace CulturaSphere.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<UserPreference> Preferences { get; set; }
    }
}