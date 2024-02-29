using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OASWeb.Services;
using OASWeb.ViewModels.ApproveList;
using OASWeb.ViewModels.Draft;
using OASWeb.ViewModels.Reject;
using OASWeb.ViewModels;
using OASWeb.ApiModels.NextApprove;
using Org.BouncyCastle.Utilities;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Draft
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;
        public IList<DraftViewModel> Drafts = new List<DraftViewModel>();
        public IndexModel(OasDB context, IBPMService bpmService)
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
