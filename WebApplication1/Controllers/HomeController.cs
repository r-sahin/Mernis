using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IMernisService _mernisService;
        
        public HomeController(ILogger<HomeController> logger, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IEmailService emailService,IMernisService mernisService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _logger = logger;
            _mernisService = mernisService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Pass the errors into TempData for the view to process with SweetAlert
                TempData["ModelStateErrors"] = ModelState.Values
                    .Where(v => v.Errors.Count > 0)
                    .Select(v => v.Errors.First().ErrorMessage)
                    .ToList();
                return View(model);
            }

            var isValidTC = await _mernisService.VerifyIdentityAsync(model.TCKimlik, model.FirstName, model.LastName, model.Birthdate.Year);
            if (!isValidTC)
            {
                ModelState.AddModelError(string.Empty, "Girmiş olduğunuz TC kimlik numarası yanlış. Lütfen TC kimlik numaranızı doğru girin.");
                TempData["ModelStateErrors"] = ModelState.Values
                    .Where(v => v.Errors.Count > 0)
                    .Select(v => v.Errors.First().ErrorMessage)
                    .ToList();
                return View(model);
            }

            var user = new AppUser()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Birthdate = model.Birthdate,
                UserName = model.UserName,
                TcKimlik = model.TCKimlik,
                Email = model.Email,
                PhoneNumber = model.Phone
            };

            var signupUser = await _userManager.CreateAsync(user, model.ConfirmPassword);
            if (!signupUser.Succeeded)
            {
                foreach (var item in signupUser.Errors)
                {
                    ModelState.AddModelError(string.Empty, item.Description);
                }
                TempData["ModelStateErrors"] = ModelState.Values
                    .Where(v => v.Errors.Count > 0)
                    .Select(v => v.Errors.First().ErrorMessage)
                    .ToList();
                return View(model);
            }

            TempData["Success"] = "Üyelik işlemi başarılı bir şekilde gerçekleşti";
            return RedirectToAction(nameof(HomeController.Signup));
        }




    }
}
