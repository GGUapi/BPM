using BPMService.ApiModels.ProcessList;
using BPMService.Services;
using BPMService.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Process
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;

        public IList<ProcessDataViewModel> ProcessList = new List<ProcessDataViewModel>();
        public IndexModel(OasDB context, IBpmService bpmService, IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = bpmService;
            _bpmQueryService = bpmQueryService;
        }

        public void OnGet()
        {
            var userName = User.Identity.Name;
            ProcessDataReq req = new ProcessDataReq();
            req.accountID = userName;
            req.systemType = "S200";
            req.page = 1;
            req.pageSize = 99999;
            var pt = _bpmQueryService.GetProcessDataList(req);
            ProcessList = pt.Items;
        }
    }
}
