using Microsoft.AspNetCore.Mvc;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Shared.Components.BreadCrumb
{
    [ViewComponent(Name = "BreadCrumb")]
    public class BreadCrumbViewComponent : ViewComponent
    {
        private readonly OasDB _db;
        public BreadCrumbViewComponent(OasDB dB)
        {
            _db = dB;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {


            return View("Index");
        }
    }
}
