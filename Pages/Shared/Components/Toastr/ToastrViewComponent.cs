using Microsoft.AspNetCore.Mvc;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Shared.Components.Toastr
{
    [ViewComponent(Name = "Toastr")]
    public class ToastrViewComponent : ViewComponent
    {
        private readonly OasDB _db;
        private readonly IConfiguration _configuration;
        public ToastrViewComponent(OasDB dB, IConfiguration configuration)
        {
            _db = dB;
            _configuration = configuration;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
          
            return View("Index");
        }
    }
}
