using BPMService.ApiModels.CloseList;
using BPMService.ApiModels.ProcessList;
using BPMService.Services;
using BPMService.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Closed
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        public readonly IConfiguration _configuration;
        public List<ClosedFormViewModel> ClosedList = new List<ClosedFormViewModel>();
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
            ClosedDataReq dataReq = new ClosedDataReq();
            dataReq.systemType = systemType;
            dataReq.page = 1;
            dataReq.pageSize = 99999;
            dataReq.accountID = User.Identity!.Name!;
            var dataModel = _bpmQueryService.GetClosedDataList(dataReq);
            ClosedList = dataModel.Items;
        }
    }
}
