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
        private readonly ILogger<IndexModel> _logger;
        public IndexModel(OasDB context, IBpmService bpmService)
        {
            _context = context;
            _bpmService = bpmService;
        }

        public IList<NextApproveViewModel> NextApproves { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var nt = _bpmService.GetNextApproveDataList(User.Identity!.Name!, "S200", 1, 9999);
            NextApproves = nt.Items;
        }
    }
}
