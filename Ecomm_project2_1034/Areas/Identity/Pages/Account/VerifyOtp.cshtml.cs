using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Areas.Identity.Pages.Account
{
    public class VerifyOtpModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public VerifyOtpModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Required]
            public string Otp { get; set; }
        }

        public void OnGet(string email, string returnUrl = null)
        {
            Input = new InputModel();
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string email, string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                var otp = TempData["Otp"]?.ToString();
                if (otp == Input.Otp)
                {
                    var user = await _userManager.FindByEmailAsync(email);
                    if (user != null)
                    {
                      await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid OTP.");
            }

            return Page();
        }
    }
}
