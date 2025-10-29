using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class EgitimKullanici
    {
        [Key]
        public string EğitimKullanıcıId { get; set; }
        public int EğitimId { get; set; }
        public int KullanıcıId { get; set; }
        public TimeSpan ToplamSüre { get; set; }
        public bool TamamlandıMı { get; set; }

        public Egitim Egitim { get; set; }
        public AppUser User { get; set; }
    }
}
