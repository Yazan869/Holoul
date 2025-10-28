// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Holoul.Areas.Identity.Data;
using Microsoft.Extensions.Logging; // Add logging

namespace Holoul.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<HoloulUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<ForgotPasswordModel> _logger; // Inject logger

        public ForgotPasswordModel(UserManager<HoloulUser> userManager, IEmailSender emailSender, ILogger<ForgotPasswordModel> logger)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _logger = logger; // Assign logger
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    _logger.LogInformation("User with email '{Email}' not found or not confirmed.", Input.Email);
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }

                // Generate the reset password token
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                // Create the callback URL
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { area = "Identity", code },
                    protocol: Request.Scheme);

                try
                {
                    // Send the email
                    await _emailSender.SendEmailAsync(
                        Input.Email,
                        "إعادة تعيين كلمة المرور",
                        $"الرجاء إعادة تعيين كلمة المرور الخاصة بك عن طريق <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>النقر هنا</a>.");
                    _logger.LogInformation("Reset password email sent to '{Email}'.", Input.Email);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send reset password email to '{Email}'.", Input.Email);
                    ModelState.AddModelError(string.Empty, "حدث خطأ أثناء إرسال البريد الإلكتروني. الرجاء المحاولة مرة أخرى لاحقًا."); // Display user-friendly error
                    return Page(); // Return to the form so the user can try again
                }

                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            return Page();
        }
    }
}