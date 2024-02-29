using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OASWeb.ApiModels.Draft;
using OASWeb.Services;
using OASWeb.ViewModels;
using Org.BouncyCastle.Utilities;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Process
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;

        public IList<ProcessDataViewModel> ProcessList = new List<ProcessDataViewModel>();
        public IndexModel(OasDB context, IBPMService bpmService)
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
