// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System.ComponentModel.DataAnnotations;
using BPMService.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SyscomBPM.Models;
using BPMService.NUPModels;

namespace SyscomBPM.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly OasDB _context;
        private readonly NupDb _nupContext;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly IBpmService _bpmService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserStore<IdentityUser> _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly ILogger<RegisterModel> _reglogger;
        public LoginModel(SignInManager<IdentityUser> signInManager, ILogger<LoginModel> logger, IBpmService bpmService, OasDB context, NupDb nupContext)
        {
            _signInManager = signInManager;
            _logger = logger;
            _bpmService = bpmService;
            _context = context;
            _nupContext = nupContext;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string ErrorMessage { get; set; }
        public IList<SelectListItem> OrgAgentList { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            //[Required]
            //[EmailAddress]
            //public string Email { get; set; }

            //[Required(ErrorMessage = "必填欄位")]
            //[Phone]
            //[DataType(DataType.PhoneNumber)]
            //[Display(Name = "PhoneNumber")]
            //public string PhoneNumber { get; set; }

            //[Required(ErrorMessage = "必填欄位")]
            //[StringLength(10, ErrorMessage = "{0} 必須介於 {2} 到 {1} 之間", MinimumLength = 6)]
            [Display(Name = "員工編號")]
            public string EmpId { get; set; }
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            //[Required]
            //[DataType(DataType.Password)]
            //public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");
            //var orgList = _context.AspNetUsers.ToList();
            //var orgList=_nupContext.Fse7enOrgMemberInfos.ToList();
            var orgList = _nupContext.F7organViewCurrMembers.ToList();
            if (orgList != null && orgList.Count > 0)
            {
                //var memberStruct = _nupContext.Fse7enOrgMemberStructs;

                OrgAgentList = orgList.Select(x => new SelectListItem()
                {
                    //Value = x.accountID + "@" + x.deptID,
                    Value = x.AccountId,
                    Text = x.MemberName + "@" + x.DeptName + "(" + x.AccountId + "@" + x.DeptId + ")"
                }).ToList();
            }
            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            var orgList = _nupContext.F7organViewCurrMembers.ToList();
            if (orgList != null && orgList.Count > 0)
            {
                //var memberStruct = _nupContext.Fse7enOrgMemberStructs;

                OrgAgentList = orgList.Select(x => new SelectListItem()
                {
                    //Value = x.accountID + "@" + x.deptID,
                    Value = x.AccountId,
                    Text = x.MemberName + "@" + x.DeptName + "(" + x.AccountId + "@" + x.DeptId + ")"
                }).ToList();
            }
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true                
                var cuser = _context.AspNetUsers.Where(x => x.UserName == Input.EmpId).FirstOrDefault();
                if (cuser == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();

                }
                else
                {
                    var result = await _signInManager.PasswordSignInAsync(Input.EmpId, Input.EmpId, Input.RememberMe, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User logged in.");
                        return LocalRedirect(returnUrl);
                    }
                    if (result.RequiresTwoFactor)
                    {
                        return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, Input.RememberMe });
                    }
                    if (result.IsLockedOut)
                    {
                        _logger.LogWarning("User account locked out.");
                        return RedirectToPage("./Lockout");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return Page();
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
