using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OASWeb.ApiModels.Draft;
using OASWeb.ApiModels.NextApprove;
using OASWeb.Services;
using OASWeb.ViewModels.ApproveList;
using OASWeb.ViewModels.Reject;
using Org.BouncyCastle.Utilities;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Approved
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;
        public IList<ApproveDataViewModel> Approveds = new List<ApproveDataViewModel>();
        public IndexModel(OasDB context, IBPMService bPMService)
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
