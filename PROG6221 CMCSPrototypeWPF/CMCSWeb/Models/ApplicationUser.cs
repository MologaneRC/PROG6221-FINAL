using Microsoft.AspNetCore.Identity;

namespace CMCSWeb.Models
{
    // Extends IdentityUser to add custom properties for lecturers
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        
        // Navigation property for claims submitted by this lecturer
        public virtual ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}



