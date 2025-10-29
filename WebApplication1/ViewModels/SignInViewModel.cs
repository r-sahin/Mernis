using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class SignInViewModel
    {
        [Display(Name ="TC Kimlik")]
        [Required(ErrorMessage ="TC kimlik alanı boş bırakılamaz")]
        public string TCKimlik { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage ="Şifre alanı boş bırakılamaz")]
        public string Password { get; set; }

        [Display(Name ="Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
