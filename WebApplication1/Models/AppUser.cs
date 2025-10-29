using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models
{
    public class AppUser:IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Birthdate { get; set; }
        public string TcKimlik { get; set; }

        public ICollection<EgitimKullanici> EgitimKullanicilar { get; set; }
        public ICollection<KullaniciAltBaslik> KullaniciAltBasliklar { get; set; }
    }
}
