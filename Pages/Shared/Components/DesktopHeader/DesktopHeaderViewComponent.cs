using Microsoft.AspNetCore.Mvc;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Shared.Components.DesktopHeader
{
    [ViewComponent(Name = "DesktopHeader")]
    public class DesktopHeaderViewComponent : ViewComponent
    {
        private readonly OasDB _db;
        public DesktopHeaderViewComponent(OasDB dB)
        {
            _db = dB;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {


            return View("Index");
        }
    }
}
