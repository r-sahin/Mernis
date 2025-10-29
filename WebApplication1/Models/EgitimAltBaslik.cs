using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class EgitimAltBaslik
    {
        [Key]
        public string AltBaşlıkId { get; set; }
        public int EğitimId { get; set; }
        public string AltBaşlıkAdı { get; set; }
        public TimeSpan AltBaşlıkSüresi { get; set; }
        public string AltBaşlıkDosyaYolu { get; set; }
    }
}
