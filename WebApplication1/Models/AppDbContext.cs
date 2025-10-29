using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    public class AppDbContext:IdentityDbContext<AppUser,AppRole,string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Egitim> Egitims { get; set; }
        public DbSet<EgitimAltBaslik> EgitimAltBasliklar { get; set; }
        public DbSet<KullaniciAltBaslik> KullaniciAltBasliklar { get; set; }
        public DbSet<EgitimKullanici> EgitimKullanicilar { get; set; }
    }
}
