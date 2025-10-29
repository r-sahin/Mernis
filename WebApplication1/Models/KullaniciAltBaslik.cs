using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class KullaniciAltBaslik
    {
        [Key]
        public string KullanıcıAltBaşlıkId { get; set; }
        public int AltBaşlıkId { get; set; }
        public int KullanıcıId { get; set; }
        public TimeSpan GeçirilenSüre { get; set; }
        public bool TamamlandıMı { get; set; }

        public EgitimAltBaslik EgitimAltBaslik { get; set; }
        public AppUser User { get; set; }
    }
}
