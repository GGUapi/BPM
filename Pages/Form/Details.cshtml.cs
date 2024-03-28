using BPMService.Services;
using BPMService.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Form
{
    public class DetailsModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        public GetUIDataViewModel UIData;
        public DetailsModel(OasDB context, IBpmService bpmService)
        {
            _context = context;
            _bpmService = bpmService;
        }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            //var bpmProfileRes=_bpmService.GetUIBpmProfle(id);
            //if (bpmProfileRes != null) {
            //  UIData = _bpmService.GetUIData( bpmProfileRes.UiUniqueID);
            //}
            //if (UIData == null)
            //{
            //    return NotFound();
            //}            
            return Page();
        }
    }
}
