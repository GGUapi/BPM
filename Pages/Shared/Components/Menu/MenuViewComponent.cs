using Microsoft.AspNetCore.Mvc;
using OASWeb.Services;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Shared.Components.Menu
{
    [ViewComponent(Name = "Menu")]
    public class MenuViewComponent : ViewComponent
    {
        private readonly OasDB _db;

        public string DisplayName { get; set; }
        public string DisplayDeptName { get; set; }
        public MenuViewComponent(OasDB dB)
        {
            _db = dB;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userName = User.Identity?.Name;
            try
            {
            }
            catch (Exception e)
            {
            }
            return View("Index", new { DisplayName, DisplayDeptName });
        }
    }
}
