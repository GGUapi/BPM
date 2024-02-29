using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OASWeb.Services;
using OASWeb.ViewModels.Reject;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Reject
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;
        public IList<RejectViewModel> Rejects = new List<RejectViewModel>();
        public IndexModel(OasDB context, IBPMService bPMService)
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
