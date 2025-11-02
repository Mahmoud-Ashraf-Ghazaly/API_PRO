using API_PRO.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API_PRO.Context
{
    public class APIContext: IdentityDbContext<ApplicationUser>
    {
        public APIContext(DbContextOptions<APIContext> options) : base(options)
        {

        }


        public DbSet<Tasks> Tasks { get; set; }

    }
}
