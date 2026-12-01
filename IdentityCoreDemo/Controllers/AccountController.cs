using IdentityCoreDemo.Models;
using IdentityCoreDemo.Services;
using IdentityCoreDemo.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using System.Text.Encodings.Web;

namespace IdentityCoreDemo.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<Users> _signInManager;
        private readonly ILogger<AccountController> _logger;

        private readonly UserManager<Users> _userManager;
        private readonly IEmailService _emailService;

        public AccountController(SignInManager<Users> _signInManager, UserManager<Users> _userManager, IEmailService _eamilService, ILogger<AccountController> logger)
        {
            this._signInManager = _signInManager;
            this._userManager = _userManager;
            this._emailService = _eamilService;
            this._logger = logger;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel rvm)
        {
            if (ModelState.IsValid)
            {
                Users user = new Users
                {
                    Name = rvm.Name,
                    UserName = rvm.Email,
                    Email = rvm.Email,
                    PhoneNumber = rvm.Phone
                };
                var res=await _userManager.CreateAsync(user, rvm.Password);
                if (res.Succeeded)
                {
                    TempData["Message"] = "User Sucessfully Registerd, Please Login...";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Unable to create user...");
                    foreach(var v in res.Errors)
                    {
                        ModelState.AddModelError("", v.Description);
                    }
                }
            }
            return View(rvm);
        }

        [AllowAnonymous]
        public IActionResult Login(string? ReturnUrl )
        {
            if(ReturnUrl != null)
            {
                TempData["Error"] = "Please Register Or Login First!";
            }

            TempData["ReturnURL"] = ReturnUrl;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var res = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, true);
                if (res.Succeeded) { 

                
                    if(TempData["ReturnURL"] != null)
                    {
                        return Redirect(TempData["ReturnURL"].ToString());
                    }
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid User Id Or Password");
                }
            }
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            if (_signInManager.IsSignedIn(User))
            {
                await _signInManager.SignOutAsync();
                TempData["Message"] = "User Sucessfully Logout...";
            }
            else
            {
                TempData["Error"] = "You Are Not Signed In...";

            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            // Validation errors form ke neeche khud dikhenge (asp-validation-for)
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            _logger.LogInformation("User mila: {Found}", user != null);


            // Sirf tab email bhejo jab user ho aur email confirmed ho  --- && await _userManager.IsEmailConfirmedAsync(user)
            if (user != null)
            {
                var isSent = await SendForgotPasswordEmailAsync(user);
                if (!isSent)
                {
                    ModelState.AddModelError(string.Empty,
                        "Email bhejne mein problem aayi. Kripya baad mein try karein.");
                    return View(model);
                }
            }

            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }


        private async Task<bool> SendForgotPasswordEmailAsync(Users user)
        {
            try
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var resetLink = Url.Action(
                    action: "ResetPassword",
                    controller: "Account",
                    values: new { email = user.Email, token },
                    protocol: Request.Scheme);

                if (string.IsNullOrEmpty(resetLink))
                {
                    _logger.LogError("Reset link generate nahi hua for user {UserId}", user.Id);
                    return false;
                }

                var safeLink = HtmlEncoder.Default.Encode(resetLink);
                var subject = "Reset Your Password";
                var body = BuildResetEmailBody(safeLink);

                return await _emailService.SendMailAsync(user.Email!, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Password reset email fail hui for user {UserId}", user.Id);
                return false;
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation() => View();

        public IActionResult ResetPassword(string Email, string Token)
        {
            if(Email == null || Token == null)
            {
                return BadRequest();
            }
            ResetPasswordViewModel model = new ResetPasswordViewModel { Email = Email, Token = Token, };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var res = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
                    if (res.Succeeded)
                    {
                        TempData["Message"] = "Your Password Has Been Changed Seccessfuly..";
                        return RedirectToAction("Login");
                    }
                    foreach (var x in res.Errors)
                    {
                        ModelState.AddModelError("", x.Description);
                    }
                }
            }
            return View(model);
        }

        private static string BuildResetEmailBody(string safeLink) => $@"
        <div style='font-family:Arial,sans-serif;max-width:480px;margin:auto;
                    padding:24px;border:1px solid #e5e5e5;border-radius:8px;'>
            <h2 style='color:#333;margin-top:0;'>Password Reset Request</h2>
            <p style='color:#555;line-height:1.5;'>
                We received a request to reset the password of your
                <strong>Identity Core Demo</strong> account.
            </p>
            <p style='margin:28px 0;'>
                <a href='{safeLink}'
                   style='background:#0d6efd;color:#ffffff;padding:12px 22px;
                          text-decoration:none;border-radius:6px;display:inline-block;'>
                    Reset Password
                </a>
            </p>
            <p style='color:#888;font-size:13px;'>
                If you did not request this, you can safely ignore this email.
            </p>
            <div style='margin-top:20px;'>
                <strong>Best Regards,</strong><br />
                <i>Identity Core Demo Project</i>
            </div>
        </div>";
    }

}

