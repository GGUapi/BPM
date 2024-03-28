using BPMService.ApiModels.CloseList;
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
        public List<ClosedFormViewModel> ClosedList = new List<ClosedFormViewModel>();
        public IndexModel(OasDB context, IBpmService bpmService)
        {
            _context = context;
            _bpmService = bpmService;
        }

        public void OnGet()
        {
            ClosedFormReq req = new ClosedFormReq();
            req.accountID = User.Identity!.Name!;
            var dataModel = _bpmService.GetClosedDataList(User.Identity!.Name!, "S200", 1, 99999);
            ClosedList = dataModel.Items;
        }
    }
}
