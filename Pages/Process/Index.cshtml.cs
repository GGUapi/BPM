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

        public IList<ProcessDataViewModel> ProcessList = new List<ProcessDataViewModel>();
        public IndexModel(OasDB context, IBpmService bpmService)
        {
            _context = context;
            _bpmService = bpmService;
        }

        public void OnGet()
        {
            var userName = User.Identity.Name;
            var pt = _bpmService.GetProcessDataList(userName, "S200", 1, 9999);
            ProcessList = pt.Items;
        }
    }
}
