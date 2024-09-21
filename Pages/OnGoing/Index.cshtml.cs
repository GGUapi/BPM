using BPMService.ApiModels.AdvSearch;
using BPMService.ApiModels.Data;
using BPMService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Controllers;

namespace SyscomBPM.Pages.OnGoing
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;

        [BindProperty]
        public AdvSearchApplicantReq searchReq { get; set; }

        public DataTableModel<AdvSearchContentDatum> list { get; set; }
        public IndexModel(ILogger<IndexModel> logger, IBpmService bpmService, IBpmQueryService bpmQueryService
            )
        {
            _logger = logger;
            _bpmService = bpmService;
            _bpmQueryService = bpmQueryService;            
        }
        public async Task<IActionResult> OnGetAsync()
        {

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            searchReq.searchStatus = "0";
            list = _bpmQueryService.AdvSearchApplicant(searchReq);
            return Page();
        }

        public class OngingViewModel
        {
            public AdvSearchApplicantReq searchReq { get; set; }

        }
    }
}
