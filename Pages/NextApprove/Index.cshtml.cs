using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OASWeb.Services;
using OASWeb.ViewModels;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.NextApprove
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBPMService _bpmService;
        private readonly ILogger<IndexModel> _logger;
        public IndexModel(OasDB context, IBPMService bpmService)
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
