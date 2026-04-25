using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Models;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        private IActionResult RedirectAuthenticatedUser()
        {
            if (User.IsInRole(Role.SuperAdmin) || User.IsInRole(Role.Admin))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectAuthenticatedUser();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string userName = model.UserName.Trim();
            string email = model.Email.Trim();
            string fullName = model.FullName.Trim();

            var existingByUsername = await _userManager.FindByNameAsync(userName);
            if (existingByUsername is not null)
            {
                ModelState.AddModelError(nameof(model.UserName), "Bu istifadəçi adı artıq mövcuddur.");
                return View(model);
            }

            var existingByEmail = await _userManager.FindByEmailAsync(email);
            if (existingByEmail is not null)
            {
                ModelState.AddModelError(nameof(model.Email), "Bu e-poçt artıq mövcuddur.");
                return View(model);
            }

            AppUser user = new()
            {
                FullName = fullName,
                UserName = userName,
                Email = email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, Role.User);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            try
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                var confirmationLink = Url.Action(
                    nameof(ConfirmEmail),
                    "Account",
                    new { userId = user.Id, token },
                    Request.Scheme);

                if (string.IsNullOrWhiteSpace(confirmationLink))
                {
                    await _userManager.DeleteAsync(user);
                    ModelState.AddModelError(string.Empty, "Təsdiq linki yaradıla bilmədi.");
                    return View(model);
                }

                await _emailService.SendAsync(
                    user.Email!,
                    "Confirm your email",
                    $"""
                    <p>Please confirm your email by clicking the link below:</p>
                    <p><a href="{confirmationLink}">Confirm Email</a></p>
                    """);
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                ModelState.AddModelError(string.Empty, "Təsdiq e-poçtu göndərilə bilmədi. Mail ayarlarını yoxlayın və yenidən cəhd edin.");
                return View(model);
            }

            return RedirectToAction(nameof(RegisterConfirmation));
        }

        [HttpGet]
        public IActionResult RegisterConfirmation()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectAuthenticatedUser();

            return View();
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectAuthenticatedUser();

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            AppUser? user;

            if (model.UserNameOrEmail.Contains('@'))
                user = await _userManager.FindByEmailAsync(model.UserNameOrEmail.Trim());
            else
                user = await _userManager.FindByNameAsync(model.UserNameOrEmail.Trim());

            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "İstifadəçi adı/e-poçt və ya şifrə yanlışdır.");
                return View(model);
            }

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                ModelState.AddModelError(string.Empty, "Zəhmət olmasa əvvəlcə e-poçtunuzu təsdiqləyin.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Hesab müvəqqəti bloklanıb. Zəhmət olmasa bir az sonra yenidən cəhd edin.");
                return View(model);
            }

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "İstifadəçi adı/e-poçt və ya şifrə yanlışdır.");
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            if (await _userManager.IsInRoleAsync(user, Role.SuperAdmin) ||
                await _userManager.IsInRoleAsync(user, Role.Admin))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return BadRequest();

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return NotFound();

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
                return View("ConfirmEmailFailed");

            return View("ConfirmEmailSuccess");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectAuthenticatedUser();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());

            if (user is not null && await _userManager.IsEmailConfirmedAsync(user))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var resetLink = Url.Action(
                    nameof(ResetPassword),
                    "Account",
                    new { userId = user.Id, token },
                    Request.Scheme);

                await _emailService.SendAsync(
                    user.Email!,
                    "Reset password",
                    $"""
                    <p>Reset your password by clicking the link below:</p>
                    <p><a href="{resetLink}">Reset Password</a></p>
                    """);
            }

            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return BadRequest();

            return View(new ResetPasswordVM
            {
                UserId = userId,
                Token = token
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null)
                return RedirectToAction(nameof(ResetPasswordConfirmation));

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }
    }
}
