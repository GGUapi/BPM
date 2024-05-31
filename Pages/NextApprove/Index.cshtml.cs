using BPMService.ApiModels.ProcessList;
using BPMService.Services;
using BPMService.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.NextApprove
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly ILogger<IndexModel> _logger;
        public IndexModel(OasDB context, IBpmService bpmService,IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = bpmService;
            _bpmQueryService = bpmQueryService;
        }

        public IList<NextApproveViewModel> NextApproves { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var userName = User.Identity!.Name!;
            NextApproveDataReq req = new NextApproveDataReq();
            req.accountID = userName;
            req.systemType = "S200";
            req.page = 1;
            req.pageSize = 99999;
            var nt = _bpmQueryService.GetNextApproveDataList(req);
            NextApproves = nt.Items;
        }
    }
}
