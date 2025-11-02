using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace API_PRO.Models
{
    public class ApplicationUser:IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string fullName { get; set; }

        public List<Tasks> tasks { get; set; }
    }
}
