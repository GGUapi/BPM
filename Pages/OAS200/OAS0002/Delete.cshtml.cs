using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SyscomBPM.Models;
using SyscomBPM.ViewModels.OAS0002;

namespace SyscomBPM.Pages.OAS200.OAS0002
{
    public class DeleteModel : PageModel
    {
        private readonly OasDB _context;

        public DeleteModel(OasDB context)
        {
            _context = context;
        }

        [BindProperty]
        public BbViewModel BbViewModel { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (id == null || BbViewModel == null)
            {
                return NotFound();
            }

            //var bbviewmodel = await BbViewModel.FirstOrDefaultAsync(m => m.RequisitionID == id);

            //if (bbviewmodel == null)
            //{
            //    return NotFound();
            //}
            //else 
            //{
            //    BbViewModel = bbviewmodel;
            //}
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            if (id == null || BbViewModel == null)
            {
                return NotFound();
            }
            //var bbviewmodel = await _context.BbViewModel.FindAsync(id);

            //if (bbviewmodel != null)
            //{
            //    BbViewModel = bbviewmodel;
            //    _context.BbViewModel.Remove(BbViewModel);
            //    await _context.SaveChangesAsync();
            //}

            return RedirectToPage("./Index");
        }
    }
}
