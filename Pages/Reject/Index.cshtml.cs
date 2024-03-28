using BPMService.Services;
using BPMService.ViewModels.Reject;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Reject
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        public IList<RejectViewModel> Rejects = new List<RejectViewModel>();
        public IndexModel(OasDB context, IBpmService bPMService)
        {
            _context = context;
            _bpmService = bPMService;
        }
        public void OnGet()
        {
            var userName = User.Identity.Name;
            var dt = _bpmService.GetRejectDataList(userName, "S200", 1, 99999);
            Rejects = dt.Items;
        }
    }
}
