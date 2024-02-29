using Microsoft.AspNetCore.Mvc;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Shared.Components.MobileMenu
{
    [ViewComponent(Name = "MobileMenu")]
    public class MobileMenuViewComponent : ViewComponent
    {
        private readonly OasDB _db;
        public MobileMenuViewComponent(OasDB dB)
        {
            _db = dB;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {


            return View("Index");
        }
    }
}
