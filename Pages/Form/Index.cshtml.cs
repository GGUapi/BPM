using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OASWeb.Services;
using OASWeb.ViewModels;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Form
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;
        private readonly UserManager<IdentityUser> _userManager;
        public IndexModel(OasDB context, IBPMService bPMService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _bpmService = bPMService;
            _userManager = userManager;
        }

        public IList<FormViewModel> FormViewModels { get; set; } = default!;

        public async Task OnGetAsync()
        {

            var at = _bpmService.GetApplicantDataList(User.Identity!.Name, "S200", 1, 9999);
            var currentPage = at.CurrentPage;
            var pageSize = at.PageSize;
            var isLastPage = at.IsLastPage;
            var totalPage = at.TotalPages;
            var isFirstPage = at.IsFirstPage;
            FormViewModels = at.Items;


        }
    }
}
