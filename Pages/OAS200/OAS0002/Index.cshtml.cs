using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OASWeb.Services;
using SyscomBPM.Models;
using SyscomBPM.ViewModels.OAS0002;

namespace SyscomBPM.Pages.OAS200.OAS0002
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        public List<BbViewModel> bbViewModels { get; set; }
        private readonly IBPMService _bpmService;
        private readonly UserManager<IdentityUser> _userManager;
        public IndexModel(OasDB context, IBPMService bpmService, UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
            _context = context;
            _bpmService = bpmService;
        }

        public IList<BbViewModel> BbViewModel { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var user = HttpContext.User;
            if (user != null)
            {
                var currentUser = await _userManager.GetUserAsync(user);
                var applicantList = _bpmService.GetApplicantList(currentUser.UserName);
            }


            BbViewModel bb = new BbViewModel();

        }
    }
}
