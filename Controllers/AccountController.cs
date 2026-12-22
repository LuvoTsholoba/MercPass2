using MercPass2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


//This Controller will handle the login,Register and the log OUT
namespace MercPass2.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)

        {
            _signInManager = signInManager;
            _userManager = userManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel register)
        {
            if (!ModelState.IsValid)
            {
                var problems = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                ViewBag.Debug = "Form Invalid:" + string.Join("|", problems); 
                return View(register);
            }

            var user = new IdentityUser
            {
                UserName = register.Email,
                Email = register.Email
            };
            var results = await _userManager.CreateAsync(user, register.Password);

            if (results.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Merchandiser");
                await _signInManager.SignInAsync(user, false);
                return RedirectToAction("Login", "Account");
            }

            foreach (var error in results.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(register);

        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginView model)
        {
            if (ModelState.IsValid)
            {
                return View(model);
            }
            var results = await _signInManager.PasswordSignInAsync
                (
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false


                );

            if (results.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null && await _userManager.IsInRoleAsync(user, "Manager"))
                    return RedirectToAction("ManagerDashBoard", "Manager");

                return RedirectToAction("MerchantDashBoard", "Merchandiser");
            }

            ModelState.AddModelError("", "Invalid Login Attempt");
            return View(model);

            



        }
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
    }
}