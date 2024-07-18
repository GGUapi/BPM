using BPMService.ApiModels.ProcessList;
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
        private readonly IBpmQueryService _bpmQueryService;
        public readonly IConfiguration _configuration;
        public IList<DraftViewModel> Drafts = new List<DraftViewModel>();
        public IndexModel(OasDB context, IBpmService bpmService, IBpmQueryService bpmQueryService, IConfiguration configuration)
        {
            _context = context;
            _bpmService = bpmService;
            _bpmQueryService = bpmQueryService;
            _configuration = configuration;
        }
        public void OnGet()
        {
            var systemType = _configuration["SystemType"] ?? "";
            var userName = User.Identity.Name;
            DraftDataReq draftDataReq = new DraftDataReq();
            draftDataReq.accountID = userName;
            draftDataReq.systemType = systemType;
            draftDataReq.page = 1;
            draftDataReq.pageSize = 99999;
            var dt = _bpmQueryService.GetDraftDataList(draftDataReq);            
            Drafts = dt.Items;
        }
    }
}
