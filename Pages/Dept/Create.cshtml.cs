using BPMService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SyscomBPM.Models;
using SyscomBPM.ViewModels.Dept;

namespace SyscomBPM.Pages.Dept
{
    public class CreateModel : PageModel
    {
        private readonly OasDB _context;
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<CreateModel> _logger;
        public IList<SelectListItem> BossList { get; set; }
        public IList<SelectListItem> DeptGradeList { get; set; }
        public CreateModel(OasDB context, IBpmService service, UserManager<IdentityUser> userManager, ILogger<CreateModel> logger, IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = service;
            _userManager = userManager;
            _logger = logger;
            _bpmQueryService = bpmQueryService;
        }

        public async Task<IActionResult> OnGet(string selDeptID="")
        {           
            var user = await _context.AspNetUsers.Where(x => x.UserName == User.Identity.Name).FirstOrDefaultAsync();
            if (user != null)
            {
                var memberInfo = _bpmQueryService.GetMemberInfo(User.Identity.Name);
                DeptViewModel = new DeptViewModel();
                DeptViewModel.AutoCounter = 0;
                DeptViewModel.DeptID = "";
                DeptViewModel.DeptName = "";
                DeptViewModel.GradeName= "";
                DeptViewModel.Enabled = 1;
                DeptViewModel.Remark = "";
                DeptViewModel.GradeID = "";                
            }
            DeptGradeList= _bpmService.GetAllDeptGradeList();
            var deptMembers=_bpmService.GetAllDeptMemberInfo(selDeptID);
            if (deptMembers != null && deptMembers.GetAllDeptMemberInfo != null&& deptMembers.GetAllDeptMemberInfo.data.Count>0)
            {
                BossList = deptMembers.GetAllDeptMemberInfo.data.Select(x => new SelectListItem()
                {                    
                    Value = x.userid,
                    Text = x.username + "(" + x.userid + ")"
                }).ToList();
            }
            return Page();
        }

        [BindProperty]
        public SyscomBPM.ViewModels.Dept.DeptViewModel DeptViewModel { get; set; } = default!;

        public async Task<IActionResult> OnPostCreateAsync()
        {                    
            if (!ModelState.IsValid || DeptViewModel == null)
            {
                foreach (var modelStateEntry in ModelState)
                {
                    // Key represents the field name
                    string key = modelStateEntry.Key;

                    // Errors are contained in modelStateEntry.Value.Errors
                    foreach (var error in modelStateEntry.Value.Errors)
                    {
                        // Error message
                        string errorMessage = error.ErrorMessage;

                        // Print or log the error details
                        Console.WriteLine($"Key: {key}, Error: {errorMessage}");
                    }
                }

                return Page();
            }

            try
            {                                            
                var deptCreateRes = _bpmService.InsertDept(User.Identity.Name,"RootCompany", DeptViewModel.DeptID, DeptViewModel.DeptName, DeptViewModel.GradeID ?? "", DeptViewModel.Boss ?? "", DeptViewModel.Remark??"", 1);
                if (deptCreateRes)
                {
                    
                    //List<Toaster> toasterList = new List<Toaster>(); //讓前端葉面顯示右上角 Toastr 資訊
                    //var flowReached = flowStartRes.flowExec.result.flowReached;
                    //var flowReachedResult = flowReached.result;
                    //string successStr = "申請單已送出";
                    //if (!string.IsNullOrEmpty(flowReachedResult))
                    //{

                    //    var flowReachedResult2 = JsonConvert.DeserializeObject<BPMService.ApiModels.Flow.FlowReachedResult>(flowReachedResult);
                    //    if (flowReachedResult2 != null)
                    //    {
                    //        var flowReachedResult3 = flowReachedResult2.FlowServiceFlowReached.result;
                    //        if (flowReachedResult3 != null)
                    //        {
                    //            var eventInfo = flowReachedResult3.EventInfo;
                    //            var nextApprovers = eventInfo.NextApprovers;
                    //            MessageProvider messageProvider = flowReachedResult3.MessageProvider;
                    //            toasterList = messageProvider.Toaster;
                    //            if (nextApprovers.Count == 0)
                    //            {
                    //                successStr = "申請單同意結束";
                    //            }
                    //            string toastContent = "";
                    //            foreach (var t in toasterList)
                    //            {

                    //                toastContent += t.Footer;
                    //            }
                    //            //successStr +="\n"+ toastContent;
                    //            TempData["successContent"] = toastContent;
                    //        }
                    //    }
                    //}
                    //TempData["success"] = successStr;
                    return RedirectToPage("/Dept/Index");
                    //TempData["success"] = "申請單已送出";
                    //return RedirectToPage("/NextApprove/Index");
                }
                else
                {
                    TempData["error"] = "申請單送出失敗";
                    return Page();

                }
               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "" + ex.Message);
                TempData["error"] = "申請單送出失敗";
                return Page();
            }
        }      
    }

}
