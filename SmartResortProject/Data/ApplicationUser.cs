using Microsoft.AspNetCore.Identity;

namespace SmartResortProject.Data ;

    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
    }