using BPMService.ApiModels.Org;
using BPMService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SyscomBPM.Models;

namespace SyscomBPM.Pages.Dept
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<IndexModel> _logger;
        public List<CompDatum> RootCompany { get; set; }
        public List<DeptInfoDatum> DeptInfoDataList { get; set; }
        public IndexModel(OasDB context, IBpmService bPMService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _bpmService = bPMService;
            _userManager = userManager;
        }

        public void OnGet()
        {
            //CompanyRes
            var compRes=_bpmService.GetCompanyInfo(User!.Identity!.Name!);
            if (compRes != null)
            {
                RootCompany = compRes.GetRootCompany.data;
            }
            var allDeptRes = _bpmService.GetAllDeptInfo(User!.Identity!.Name!,RootCompany[0].deptid);
            if(allDeptRes != null)
            {
                if (allDeptRes.Count > 0)
                {
                    DeptInfoDataList= allDeptRes[0].children;
                }                
            }
        }

        public async Task<IActionResult> OnPostConsolidateDeptAsync()
        {

            return Page();
        }
    }
}
