using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Radhesh.Phone.API.Models;

namespace Radhesh.Phone.API.Database
{
    public class PhoneDbContext : IdentityDbContext<IdentityUser>
    {
        public PhoneDbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<SmartPhoneSpec> Specs { get; set; }
        public DbSet<Smartphone> Smartphones { get; set; }
    }
}
