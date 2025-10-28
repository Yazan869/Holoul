// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;
using Holoul.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;  // Import logging

namespace Holoul.Areas.Identity.Pages.Account
{
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<HoloulUser> _userManager;
        private readonly ILogger<ResetPasswordModel> _logger;  // Inject logger

        public ResetPasswordModel(UserManager<HoloulUser> userManager, ILogger<ResetPasswordModel> logger)
        {
            _userManager = userManager;
            _logger = logger;  // Assign logger
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "يجب أن تتكون {0} من {2} على الأقل و {1} على الأكثر من الأحرف.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "تأكيد كلمة المرور")]
            [Compare("Password", ErrorMessage = "كلمة المرور وكلمة مرور التأكيد غير متطابقتين.")]
            public string ConfirmPassword { get; set; }

            [Required]
            public string Code { get; set; }
        }

        public IActionResult OnGet(string code = null)
        {
            if (code == null)
            {
                return BadRequest("يجب توفير رمز لإعادة تعيين كلمة المرور.");
            }
            else
            {
                try
                {
                    Input = new InputModel
                    {
                        Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
                    };
                    return Page();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Invalid reset password code: {Code}", code);
                    return BadRequest("رمز إعادة تعيين كلمة المرور غير صالح."); // Or redirect to an error page
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            try
            {
                var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
                if (result.Succeeded)
                {
                    return RedirectToPage("./ResetPasswordConfirmation");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to reset password for user '{Email}'.", Input.Email);
                ModelState.AddModelError(string.Empty, "حدث خطأ أثناء إعادة تعيين كلمة المرور. الرجاء المحاولة مرة أخرى لاحقًا.");
                return Page();
            }
        }
    }
}