// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using HospitalManagementSystem.Areas.Identity.Data; // for ApplicationUser
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Identity;                // for SignInManager<ApplicationUser>
using Microsoft.AspNetCore.Mvc;                     // for IActionResult, RedirectToPage, LocalRedirect
using Microsoft.AspNetCore.Mvc.RazorPages;          // for PageModel
using Microsoft.Extensions.Logging;                 // for ILogger
using System.Threading.Tasks;

namespace HospitalManagementSystem.Areas.Identity.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, ILogger<LogoutModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        // Handles POST logout
        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return LocalRedirect(returnUrl); // redirect to returnUrl
            }

            return RedirectToPage("/Index"); // fallback to main home page
        }
    }
}