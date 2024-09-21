// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using MimeKit.Cryptography;
using SyscomBPM.Models;
using BPMService.NUPModels;

namespace SyscomBPM.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserStore<IdentityUser> _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly OasDB _db;
        private readonly NupDb _nupContext;
        public RegisterModel(
            UserManager<IdentityUser> userManager,
            IUserStore<IdentityUser> userStore,
            SignInManager<IdentityUser> signInManager,
            ILogger<RegisterModel> logger,
            OasDB db,NupDb nupContext )
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _db = db;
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
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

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
            //[Display(Name = "Email")]
            //public string Email { get; set; }

            //[Required(ErrorMessage = "必填欄位")]
            //[StringLength(40, ErrorMessage = "{0} 必須介於 {2} 到 {1} 之間", MinimumLength = 2)]
            //[Display(Name = "姓名")]
            //public string DisplayName { get; set; }

            //[Required(ErrorMessage = "必填欄位")]
            //[Phone]
            //[DataType(DataType.PhoneNumber)]
            //[Display(Name = "PhoneNumber")]
            //public string PhoneNumber { get; set; }

            //[Required(ErrorMessage = "必填欄位")]
            //[StringLength(16, ErrorMessage = "{0} 必須介於 {2} 到 {1} 之間", MinimumLength = 4)]
            [Display(Name = "員工編號")]
            public string EmpId { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            //[Required]
            //[StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            //[DataType(DataType.Password)]
            //[Display(Name = "Password")]
            //public string Password { get; set; }


            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            //[DataType(DataType.Password)]
            //[Display(Name = "Confirm password")]
            //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            //public string ConfirmPassword { get; set; }
        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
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
                var user = CreateUser();
                await _userStore.SetUserNameAsync(user, Input.EmpId, CancellationToken.None);
                //await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                // await _userPhoneNumberStore.SetPhoneNumberAsync(user, Input.PhoneNumber, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, Input.EmpId);

                //await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                //await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                //var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");
                    //前台角色名稱
                    var roleName = "Employee"; //Member
                                               //                    MANAGER
                                               //SuperAdmin
                                               //Admin
                                               //Employee
                                               //Approver
                                               //Editor
                                               //判斷角色是否存在
                    await _userManager.AddToRoleAsync(user, roleName);
                    //var isAdmin = user != null&& await _userManager.IsInRoleAsync(user,roleName);

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var aspUser = await _db.AspNetUsers.FindAsync(userId);
                    if (aspUser != null)
                    {
                        var orgMember = _nupContext.F7organViewCurrMembers.Where(x => x.AccountId == Input.EmpId).First();
                        aspUser.DisplayName = orgMember.MemberName;
                        aspUser.State = 1;
                        //var role = _db.AspNetRoles.Where(x => x.NormalizedName == roleName).FirstOrDefault();
                        //if (role != null)
                        //{
                        //    aspUser.Roles = new List<AspNetRole> { role };
                        //}                        
                        _db.Update(aspUser);
                        await _db.SaveChangesAsync();
                    }

                    //var userId = await _userManager.GetUserIdAsync(user);
                    //var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId, code, returnUrl },
                        protocol: Request.Scheme);

                    //await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    //    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        var orgMember = _nupContext.F7organViewCurrMembers.Where(x => x.AccountId == Input.EmpId).First();                        
                        return RedirectToPage("RegisterConfirmation", new { email = orgMember.MemberName, returnUrl });
                        //return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private IdentityUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<IdentityUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(IdentityUser)}'. " +
                    $"Ensure that '{nameof(IdentityUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<IdentityUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<IdentityUser>)_userStore;
        }
    }
}
