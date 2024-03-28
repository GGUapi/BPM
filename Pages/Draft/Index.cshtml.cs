using BPMService.Services;
using BPMService.ViewModels.Draft;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Draft
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        public IList<DraftViewModel> Drafts = new List<DraftViewModel>();
        public IndexModel(OasDB context, IBpmService bpmService)
        {
            _context = context;
            _bpmService = bpmService;
        }
        public void OnGet()
        {
            var userName = User.Identity.Name;
            var dt = _bpmService.GetDraftDataList(userName, "S200", 1, 9999);
            Drafts = dt.Items;
        }
    }
}
