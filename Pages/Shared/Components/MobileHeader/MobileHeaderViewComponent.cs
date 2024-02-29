
using Microsoft.AspNetCore.Mvc;
using SyscomBPM.Models;
namespace SyscomBPM.Pages.Shared.Components.MobileHeader
{
    [ViewComponent(Name = "MobileHeader")]
    public class MobileHeaderViewComponent : ViewComponent
    {
        private readonly OasDB _db;
        public MobileHeaderViewComponent(OasDB dB)
        {
            _db = dB;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {


            return View("Index");
        }
    }
}
