using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Egitim
    {
        [Key]
        public string EğitimId { get; set; }
        public string EğitimAdı { get; set; }
        public string EğitimAçıklaması { get; set; }
        public int EğitimSüresi { get; set; }
        public string EğitiminAnahtarı { get; set; }

        // İlişkiler
        public ICollection<EgitimKullanici> EğitimKullanıcılar { get; set; }
        public ICollection<EgitimAltBaslik> EgitimAltBasliklari { get; set; }
    }
}
