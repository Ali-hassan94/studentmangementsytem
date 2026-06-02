using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectSMS.Models;

namespace ProjectSMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public ViewResult Register()
        {
            return View();
        }
        public ViewResult Login() 
        { 
            return View(); 
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new IdentityUser { UserName = model.Email, Email = model.Email };
            var result = _userManager.CreateAsync(user, model.Password).Result;

            if (result.Succeeded)
            {
                _signInManager.SignInAsync(user, false).Wait();
                return RedirectToAction("Index", "Dashboard");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) 
                return View(model);

            if (_signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false).Result.Succeeded)
                return RedirectToAction("Index", "Dashboard");

            ModelState.AddModelError("", "you invalid login atempt try again please....");
            return View(model);
        }

        public IActionResult Logout()
        {
            _signInManager.SignOutAsync().Wait();
            return RedirectToAction("Login");
        }
    }
}
