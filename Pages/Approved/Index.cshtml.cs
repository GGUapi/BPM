using BPMService.ApiModels.ProcessList;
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
        private readonly IBpmQueryService _bpmQueryService;
        public IList<ApproveDataViewModel> Approveds = new List<ApproveDataViewModel>();
        public IndexModel(OasDB context, IBpmService bPMService, IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = bPMService;
            _bpmQueryService = bpmQueryService;
        }
        public void OnGet()
        {
            var userName = User.Identity.Name;
            ApprovedDataReq req = new ApprovedDataReq();
            req.accountID = userName;
            req.systemType = "S200";
            req.page = 1;
            req.pageSize = 99999;
            var at = _bpmQueryService.GetApprovedDataList(req);
            Approveds = at.Items;

        }
    }
}
