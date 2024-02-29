using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Shared.Components.Operation
{
    [ViewComponent(Name = "Operation")]
    public class OperationViewComponent : ViewComponent
    {
        private readonly OasDB _db;
        public OperationViewComponent(OasDB db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {


            return View("Index");
        }

    }
}
