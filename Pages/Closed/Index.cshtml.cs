using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OASWeb.ApiModels.CloseList;
using OASWeb.Services;
using OASWeb.ViewModels;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Closed
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;
        public List<ClosedFormViewModel> ClosedList = new List<ClosedFormViewModel>();
        public IndexModel(OasDB context, IBPMService bpmService)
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
