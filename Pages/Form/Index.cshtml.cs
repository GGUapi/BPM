using BPMService.Services;
using BPMService.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Form
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly UserManager<IdentityUser> _userManager;
        public IndexModel(OasDB context, IBpmService bPMService, UserManager<IdentityUser> userManager, IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = bPMService;
            _userManager = userManager;
            _bpmQueryService = bpmQueryService;
        }

        public IList<FormViewModel> FormViewModels { get; set; } = default!;

        public async Task OnGetAsync()
        {

            var at = _bpmQueryService.GetApplicantDataList(User.Identity!.Name, "S200", 1, 9999);
            var currentPage = at.CurrentPage;
            var pageSize = at.PageSize;
            var isLastPage = at.IsLastPage;
            var totalPage = at.TotalPages;
            var isFirstPage = at.IsFirstPage;
            FormViewModels = at.Items;


        }
    }
}
