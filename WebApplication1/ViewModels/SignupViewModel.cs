using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class SignupViewModel
    {
        [Required(ErrorMessage ="Ad Alanı boş bırakılamaz")]
        [Display(Name ="Ad")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad Alanı Boş Bırakılamaz")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; }

        [Display(Name ="Doğum Tarihi")]
        [Required(ErrorMessage ="Doğum Tarihi Alanı Boş Bırakılamaz")]
        public DateTime Birthdate { get; set; }

        [Required(ErrorMessage ="Kullanıcı Adı alanı boş bırakılamaz.")]
        [Display(Name ="Kullanıcı Adı")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email alanı boş bırakılamaz.")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage ="Geçersiz Email Formatı girildi.")]
        public string Email { get; set; }

        [MinLength(11,ErrorMessage ="TC kimlik alanı en az 11 haneli olmalıdır")]
        [Display(Name ="TC kimlik")]
        [Required(ErrorMessage ="TC kimlik alanı boş bırakılamaz")]
        public string TCKimlik { get; set; }

        [Display(Name ="Telefon Numarası")]
        [Required (ErrorMessage ="Telefon Numarası Alanı boş bırakılamaz.")]
        public string Phone { get; set; }

        [Display(Name ="Şifre")]
        [Required(ErrorMessage ="Şifre Alanı Boş Bırakılamaz.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare(nameof(Password),ErrorMessage ="Şifreler eşleşmiyor")]
        [Required(ErrorMessage ="Şifre onay alanı boş bırakılamaz")]
        [Display(Name ="Şifre Tekrar")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
