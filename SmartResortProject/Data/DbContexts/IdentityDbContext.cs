using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SmartResortProject.Data.DbContexts ;

    public class IdentityDbContext(DbContextOptions<IdentityDbContext> dbContextOptions) :
        IdentityDbContext<ApplicationUser>(dbContextOptions)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
