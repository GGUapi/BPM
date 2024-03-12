using Microsoft.AspNetCore.Mvc.RazorPages;
using OASWeb.Services;
using OASWeb.ViewModels;
using OASWeb.ViewModels.ApproveList;
using OASWeb.ViewModels.Draft;
using OASWeb.ViewModels.Reject;
using SyscomBPM.Models;

namespace SyscomBPM.Pages
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;
        private readonly ILogger<IndexModel> _logger;
        public readonly IConfiguration _configuration;
        public IList<RejectViewModel> Rejects = new List<RejectViewModel>();
        public IList<NextApproveViewModel> NextApproves { get; set; } = default!;
        public IList<ApproveDataViewModel> Approveds = new List<ApproveDataViewModel>();
        public IList<DraftViewModel> Drafts = new List<DraftViewModel>();
        public IList<ProcessDataViewModel> ProcessList = new List<ProcessDataViewModel>();
        public IndexModel(OasDB context,IConfiguration configuration, IBPMService bpmService, ILogger<IndexModel> logger)
        {
            _context = context;
            _configuration= configuration;
            _bpmService = bpmService;
            _logger = logger;
        }





        public async Task OnGetAsync()
        {
            var userName = User.Identity.Name;
            var nt = _bpmService.GetNextApproveDataList(userName, "S200", 1, 9999);
            NextApproves = nt.Items;

            var rt = _bpmService.GetRejectDataList(userName, "S200", 1, 9999);
            Rejects = rt.Items;

            var at = _bpmService.GetApprovedDataList(userName, "S200", 1, 9999);
            Approveds = at.Items;

            var dt = _bpmService.GetDraftDataList(userName, "S200", 1, 99999);
            Drafts = dt.Items;
            var pt = _bpmService.GetProcessDataList(userName, "S200", 1, 9999);
            ProcessList = pt.Items;

        }
    }
}