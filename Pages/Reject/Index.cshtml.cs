using BPMService.ApiModels.ProcessList;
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
        private readonly IBpmQueryService _bpmQueryService;
        public IList<RejectViewModel> Rejects = new List<RejectViewModel>();
        public readonly IConfiguration _configuration;
        public IndexModel(OasDB context, IBpmService bPMService, IBpmQueryService bpmQueryService, IConfiguration configuration)
        {
            _context = context;
            _bpmService = bPMService;
            _bpmQueryService = bpmQueryService;
            _configuration = configuration;
        }
        public void OnGet()
        {
            var systemType = _configuration["SystemType"] ?? "";
            var userName = User.Identity.Name;
            RejectedDataReq req = new RejectedDataReq();
            req.accountID = userName;
            req.systemType = systemType;
            req.page = 1;
            req.pageSize = 99999;
            var dt = _bpmQueryService.GetRejectDataList(req);
            Rejects = dt.Items;
        }
    }
}
