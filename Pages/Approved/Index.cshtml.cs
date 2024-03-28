using BPMService.Services;
using BPMService.ViewModels.ApproveList;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Approved
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        public IList<ApproveDataViewModel> Approveds = new List<ApproveDataViewModel>();
        public IndexModel(OasDB context, IBpmService bPMService)
        {
            _context = context;
            _bpmService = bPMService;
        }
        public void OnGet()
        {
            var userName = User.Identity.Name;
            var at = _bpmService.GetApprovedDataList(userName, "S200", 1, 9999);
            Approveds = at.Items;

        }
    }
}
