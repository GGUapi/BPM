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
        public readonly IConfiguration _configuration;
        public IndexModel(OasDB context, IBpmService bpmService,IBpmQueryService bpmQueryService, IConfiguration configuration)
        {
            _context = context;
            _bpmService = bpmService;
            _bpmQueryService = bpmQueryService;
            _configuration = configuration;
        }

        public IList<NextApproveViewModel> NextApproves { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var systemType = _configuration["SystemType"] ?? "";
            var userName = User.Identity!.Name!;
            NextApproveDataReq req = new NextApproveDataReq();
            req.accountID = userName;
            req.systemType = systemType;
            req.page = 1;
            req.pageSize = 99999;
            var nt = _bpmQueryService.GetNextApproveDataList(req);
            NextApproves = nt.Items;
        }
    }
}
