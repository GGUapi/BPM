using BPMService.ApiModels.Flow;
using BPMService.ApiModels.GetFormUI;
using BPMService.ApiModels.Org;
using BPMService.ApiModels.StageUI;
using BPMService.ApiModels.UIBpmProfile;
using BPMService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SyscomBPM.Models;
using SyscomBPM.ViewModels;
using SyscomBPM.ViewModels.S200F02001;
using System.Security.Cryptography.Xml;
using System.Text.Encodings.Web;

namespace SyscomBPM.Pages.S300.S300F010103
{
    public class ApproveModel : PageModel
    {
        private readonly OasDB _context;
        public List<CheckOptionModel> BroadcastAreas = new List<CheckOptionModel>();
        public List<CheckOptionModel> Languages = new List<CheckOptionModel>();
        private readonly ILogger<ApproveModel> _logger;
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly UserManager<IdentityUser> _userManager;
        public List<Body> UIElements = new List<Body>();
        public IList<BpmHistoryData> BpmSignedHistory = new List<BpmHistoryData>();
        public Dictionary<string, FieldControl> SpecificUIControl = new Dictionary<string, FieldControl>();
        //代理簽核名單
        public IList<SelectListItem> TransferAgentList { get; set; }
        //駁回到指定步驟名單
        public IList<SelectListItem> RollbackAgentList { get; set; }
        //臨時加簽人員名單
        public IList<SelectListItem> CandidateAgentList { get; set; }
        public bool isDraft = false;

        public ApproveModel(OasDB context, IBpmService service, UserManager<IdentityUser> userManager, ILogger<ApproveModel> logger, IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = service;
            _userManager = userManager;
            _logger = logger;
            _bpmQueryService = bpmQueryService;
        }

        [BindProperty]
        public string? DynamicApproverID { get; set; }

        [BindProperty]
        public string? RollbackApproverID { get; set; }

        [BindProperty]
        public string? CandidateApproverID { get; set; }
        [BindProperty]
        public string? Candidate2FrontApproverID { get; set; }



        [BindProperty]
        public SyscomBPM.ViewModels.S300F010103.BbViewModel BbViewModel { get; set; } = default!;
        public SyscomBPM.ViewModels.S300F010103.F010103ViewModel f020001ViewModel { get; set; }

        public async Task<IActionResult> OnGetAsync(string id, string identify)
        {
            try
            {
                var user = await _context.AspNetUsers.Where(x => x.UserName == User.Identity.Name).FirstOrDefaultAsync();
                if (user != null)
                {
                    //檢查這個 requisitionID 的簽核人資料                    
                    if (!string.IsNullOrEmpty(id))
                    {
                        var memberInfo = _bpmQueryService.GetMemberInfo(User.Identity.Name);
                        SysRequisition requisitionInfo = _bpmQueryService.GetRequisitionInfo(id);

                        //讀取UI資料
                        var diagramInfo = _bpmQueryService.GetBpmDiagramInfo(identify);
                        var formMaster = _bpmQueryService.GetFormMasterData(id, identify);
                        BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(id);
                        var uiData = _bpmQueryService.LoadUIData(memberInfo.accountID, id, identify);
                        if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
                        {
                            var result = uiData.loadUIData.result;
                            var processFieldControl = result.processFieldControl;
                            if (processFieldControl != null)
                            {
                                //關卡特別UI控制資訊
                                SpecificUIControl = JsonConvert.DeserializeObject<Dictionary<string, FieldControl>>(processFieldControl.ToString());
                            }
                            string uiRenderData = result.renderData;
                            //把 uiRenderData 她轉成物件
                            f020001ViewModel = JsonConvert.DeserializeObject<SyscomBPM.ViewModels.S300F010103.F010103ViewModel>(uiRenderData);
                            if (f020001ViewModel == null || f020001ViewModel.data == null)
                            {
                                f020001ViewModel = new SyscomBPM.ViewModels.S300F010103.F010103ViewModel();
                                f020001ViewModel.data = new SyscomBPM.ViewModels.S300F010103.F010103Data();
                            }
                            Console.WriteLine(uiRenderData);
                        }

                        BbViewModel = new SyscomBPM.ViewModels.S300F010103.BbViewModel();
                        BbViewModel.SerialID = requisitionInfo.SerialID;
                        BbViewModel.RequisitionID = id;
                        BbViewModel.Identify = identify;
                        BbViewModel.Applicant = formMaster.getBpmFormMaster.data[0].applicantID;
                        BbViewModel.ApplicantDept = formMaster.getBpmFormMaster.data[0].applicantDept;
                        BbViewModel.ApplicantName = formMaster.getBpmFormMaster.data[0].applicantName;
                        BbViewModel.ApplicantDate = string.Format("{0:yyyy-MM-dd HH:mm:ss}", formMaster.getBpmFormMaster.data[0].applicantDateTime);
                        BbViewModel.ApplicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName;
                        BbViewModel.DptMan1 = f020001ViewModel.data.DptMan1;
                        BbViewModel.DptMan2 = f020001ViewModel.data.DptMan2;
                        BbViewModel.DptMan3 = f020001ViewModel.data.DptMan3;
                        BbViewModel.DptMan4 = f020001ViewModel.data.DptMan4;
                        BbViewModel.DptMan5 = f020001ViewModel.data.DptMan5;

                        //處理額外欄位是否要隱藏的設定
                        //var formViewModels = _bpmQueryService.GetApplicantList(User.Identity!.Name);
                        var bpmProfileRes = _bpmQueryService.GetUIBpmProfle(identify);
                        StageUIRes uiSchemaRes = _bpmQueryService.GetBpmFormUISchemaData(bpmProfileRes.UiUniqueID);
                        UIElements = uiSchemaRes.body;
                        Console.WriteLine("tester.....");

                        TransferAgentList = _bpmQueryService.GetTransferAgentList(id, memberInfo.accountID, "");
                        CandidateAgentList = _bpmQueryService.GetCandidateAgentList(id, memberInfo.accountID, "");
                        RollbackAgentList = _bpmQueryService.GetRollbackAgentList(id, memberInfo.accountID);

                    }
                }
                // 用 requisition ID 去要表單資料
                // _bpmService.LoadUIData(id);
            }
            catch (Exception e)
            {
                Console.WriteLine("" + e.Message);
                _logger.LogError(e, "" + e.Message);
            }
            return Page();
        }

        private bool BbViewModelExists(string id)
        {
            return true;// (_context.BbViewModel?.Any(e => e.RequisitionID == id)).GetValueOrDefault();
        }

        /// <summary>
        /// 代理簽核
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostTransferAsync()
        {


            if (!ModelState.IsValid || BbViewModel == null || string.IsNullOrEmpty(DynamicApproverID))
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

            if (!string.IsNullOrEmpty(BbViewModel.RequisitionID))
            {
                TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
                CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
                RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);

                try
                {
                    string scheme = HttpContext.Request.Scheme; // http or https
                    string host = HttpContext.Request.Host.Value; // Host including port if any
                    string path = HttpContext.Request.Path.Value; // Path of the request
                    string queryString = HttpContext.Request.QueryString.Value; // Query string
                                                                                // path = path.Replace("Approve", "Details");
                    BbViewModel.RedirectURL = UrlEncoder.Default.Encode(path + "?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "" + ex.Message);
                }
                //讀取UI資料             
                ProcessUpdateRenderData();

                var renderdata = "";
                try
                {
                    renderdata = JsonConvert.SerializeObject(f020001ViewModel);
                }
                catch
                {
                    renderdata = "{\"data\":{}}";
                }

                var approveRes = _bpmService.FlowApproveTransfer(User.Identity!.Name, DynamicApproverID, BbViewModel.RequisitionID, BbViewModel.Comments, renderdata);


                NupSPOrgResult orgAgent = null;
                var formMaster = _bpmQueryService.GetFormMasterData(BbViewModel.RequisitionID, BbViewModel.Identify);
                var orgList = _bpmQueryService.GetOrgList(User.Identity!.Name, formMaster.getBpmFormMaster.data[0].applicantID, "", 1, 99999);
                if (orgList != null && orgList.NupSP_OrgSelector != null && orgList.NupSP_OrgSelector.result.Count > 0)
                {
                    orgAgent = orgList!.NupSP_OrgSelector!.result!.Where(x => x.accountID + "@" + x.deptID == DynamicApproverID).FirstOrDefault()!;

                }

                if (approveRes.flowExec != null && approveRes.flowExec.result.status == "")
                {
                    TempData["success"] = "申請單已轉[" + orgAgent!.accountName + "]代簽";
                }
                else
                {
                    TempData["error"] = "申請單轉[" + orgAgent!.accountName + "]代簽失敗";
                    return Page();
                }

                return Redirect("/NextApprove/Index");
            }
            else
            {
                TempData["error"] = "申請單轉代簽失敗";
                Console.WriteLine("RequisitionID:" + BbViewModel.RequisitionID);
            }

            return Page();
        }

        /// <summary>
        /// 同意簽核
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostAgreeAsync()
        {


            TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);
            BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(BbViewModel.RequisitionID);
            if (!ModelState.IsValid || BbViewModel == null)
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
                string scheme = HttpContext.Request.Scheme; // http or https
                string host = HttpContext.Request.Host.Value; // Host including port if any
                string path = HttpContext.Request.Path.Value; // Path of the request
                string queryString = HttpContext.Request.QueryString.Value; // Query string
                //path = path.Replace("Approve", "Details");
                BbViewModel.RedirectURL = UrlEncoder.Default.Encode(path + "?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "" + ex.Message);
            }

            ProcessUpdateRenderData();
            var renderdata = "";
            try
            {
             //   renderdata = JsonConvert.SerializeObject(f020001ViewModel.data);
               // if (!renderdata.StartsWith("\"data\":")) {
                    renderdata = JsonConvert.SerializeObject(f020001ViewModel);
              //  }
            }
            catch
            {
                //renderdata = "{\"data\":{}}";
                renderdata = "{}";
            }

            var res = _bpmService.FlowApproveAgree(User.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Comments, renderdata);
            //var res = _bpmService.FlowApproveAgreeSimple(User.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Comments, renderdata);
            if (res.flowExec != null && res.flowExec.result.status == "")
            {
                List<Toaster> toasterList = new List<Toaster>(); //讓前端葉面顯示右上角 Toastr 資訊
                var flowReached = res.flowExec.result.flowReached;
                var flowReachedResult = flowReached.result;
                string successStr = "申請單已同意";
                if (!string.IsNullOrEmpty(flowReachedResult))
                {

                    var flowReachedResult2 = JsonConvert.DeserializeObject<BPMService.ApiModels.Flow.FlowReachedResult>(flowReachedResult);
                    if (flowReachedResult2 != null)
                    {
                        var flowReachedResult3 = flowReachedResult2.FlowServiceFlowReached.result;
                        if (flowReachedResult3 != null)
                        {
                            var eventInfo = flowReachedResult3.EventInfo;
                            var nextApprovers = eventInfo.NextApprovers;
                            MessageProvider messageProvider = flowReachedResult3.MessageProvider;
                            toasterList = messageProvider.Toaster;
                            if (nextApprovers.Count == 0)
                            {
                                successStr = "申請單同意結束";
                            }
                            string toastContent = "";
                            foreach (var t in toasterList)
                            {

                                toastContent += t.Footer;
                            }
                            //successStr +="\n"+ toastContent;
                            TempData["successContent"] = toastContent;
                        }
                    }
                }
                TempData["success"] = successStr;
                return RedirectToPage("/NextApprove/Index");
            }
            else
            {
                TempData["error"] = "申請單同意失敗";
                return Page();
            }

        }
        /// <summary>
        /// 撤單
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostWithdrawAsync()
        {

            TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);
            BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(BbViewModel.RequisitionID);
            if (ModelState.IsValid)
            {
                var withdrawRes = _bpmService.Withdraw(User.Identity.Name, BbViewModel.RequisitionID, BbViewModel.WithdrawReason ?? "");
                if (withdrawRes.withdraw.result.withdrawOK)
                {
                    TempData["success"] = "申請單已撤回";
                    return RedirectToPage("/NextApprove/Index");

                }
                else
                {
                    TempData["error"] = "申請單撤回失敗";
                    return Page();
                }
            }
            else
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

        }

        /// <summary>
        /// 駁回結束
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostReject2EndAsync()
        {
            BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);
            BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(BbViewModel.RequisitionID);

            if (!ModelState.IsValid || BbViewModel == null)
            {
                return Page();
            }
            else
            {

                try
                {
                    string scheme = HttpContext.Request.Scheme; // http or https
                    string host = HttpContext.Request.Host.Value; // Host including port if any
                    string path = HttpContext.Request.Path.Value; // Path of the request
                    string queryString = HttpContext.Request.QueryString.Value; // Query string
                    path = path.Replace("Approve", "Details");
                    BbViewModel.RedirectURL = UrlEncoder.Default.Encode(path + "?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "" + ex.Message);
                }

                //讀取UI資料          
                ProcessUpdateRenderData();

                var renderdata = "";
                try
                {
                    renderdata = JsonConvert.SerializeObject(f020001ViewModel.data);
                }
                catch
                {
                    renderdata = "{\"data\":{}}";
                }

                var approveRes = _bpmService.FlowReject2End(User.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Comments, renderdata);
                if (approveRes.flowExec.result.status == "")
                {
                    List<Toaster> toasterList = new List<Toaster>(); //讓前端葉面顯示右上角 Toastr 資訊
                    var flowReached = approveRes.flowExec.result.flowReached;
                    var flowReachedResult = flowReached.result;
                    string successStr = "申請單已駁回";
                    if (!string.IsNullOrEmpty(flowReachedResult))
                    {

                        var flowReachedResult2 = JsonConvert.DeserializeObject<BPMService.ApiModels.Flow.FlowReachedResult>(flowReachedResult);
                        if (flowReachedResult2 != null)
                        {
                            var flowReachedResult3 = flowReachedResult2.FlowServiceFlowReached.result;
                            if (flowReachedResult3 != null)
                            {
                                var eventInfo = flowReachedResult3.EventInfo;
                                var nextApprovers = eventInfo.NextApprovers;
                                MessageProvider messageProvider = flowReachedResult3.MessageProvider;
                                toasterList = messageProvider.Toaster;
                                if (nextApprovers.Count == 0)
                                {
                                    successStr = "申請單駁回結束";
                                }
                                string toastContent = "";
                                foreach (var t in toasterList)
                                {

                                    toastContent += t.Footer;
                                }
                                //successStr +="\n"+ toastContent;
                                TempData["successContent"] = toastContent;
                            }
                        }
                    }
                    TempData["success"] = successStr;
                    //TempData["success"] = "申請單駁回結束";
                    return Redirect("/NextApprove/Index");
                }
                else
                {
                    TempData["error"] = "申請單駁回失敗";
                    return Page();
                }

            }

        }


        /// <summary>
        /// 駁回到前一個步驟
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostReject2PreviousAsync()
        {
            BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();

            TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);
            BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(BbViewModel.RequisitionID);

            if (!ModelState.IsValid || BbViewModel == null)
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
            else
            {
                if (!string.IsNullOrEmpty(BbViewModel.RequisitionID))
                {
                    try
                    {
                        string scheme = HttpContext.Request.Scheme; // http or https
                        string host = HttpContext.Request.Host.Value; // Host including port if any
                        string path = HttpContext.Request.Path.Value; // Path of the request
                        string queryString = HttpContext.Request.QueryString.Value; // Query string
                        //path = path.Replace("Approve", "Details");
                        BbViewModel.RedirectURL = UrlEncoder.Default.Encode(path + "?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);

                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "" + ex.Message);
                    }
                    //讀取UI資料                    
                    ProcessUpdateRenderData();
                    var renderData = "";
                    try
                    {
                        renderData = JsonConvert.SerializeObject(f020001ViewModel);                        
                    }
                    catch
                    {
                        renderData = "{\"data\":{}}";
                    }
                    var rejectRes = _bpmService.FlowReject2Previous(User.Identity!.Name, RollbackApproverID, BbViewModel.RequisitionID, BbViewModel.Comments, renderData);
                    var rollbackAcct = _bpmQueryService.GetRollbackAccountInfo(User.Identity!.Name, RollbackApproverID, BbViewModel.RequisitionID);
                    if (rejectRes.flowExec.result.status == "")
                    {
                        List<Toaster> toasterList = new List<Toaster>(); //讓前端葉面顯示右上角 Toastr 資訊
                        var flowReached = rejectRes.flowExec.result.flowReached;
                        var flowReachedResult = flowReached.result;
                        string successStr = "申請單已駁回";
                        if (!string.IsNullOrEmpty(flowReachedResult))
                        {

                            var flowReachedResult2 = JsonConvert.DeserializeObject<BPMService.ApiModels.Flow.FlowReachedResult>(flowReachedResult);
                            if (flowReachedResult2 != null)
                            {
                                var flowReachedResult3 = flowReachedResult2.FlowServiceFlowReached.result;
                                if (flowReachedResult3 != null)
                                {
                                    var eventInfo = flowReachedResult3.EventInfo;
                                    var nextApprovers = eventInfo.NextApprovers;
                                    MessageProvider messageProvider = flowReachedResult3.MessageProvider;
                                    toasterList = messageProvider.Toaster;
                                    if (nextApprovers.Count == 0)
                                    {
                                        successStr = "申請單已駁回結束";
                                    }
                                    string toastContent = "";
                                    foreach (var t in toasterList)
                                    {

                                        toastContent += t.Footer;
                                    }
                                    //successStr +="\n"+ toastContent;
                                    TempData["successContent"] = toastContent;
                                }
                            }
                        }
                        TempData["success"] = successStr;
                        //TempData["success"] = "申請單已駁回至[" + (rollbackAcct != null ? rollbackAcct.approverName : "") + "]";
                    }
                    else
                    {
                        TempData["error"] = "申請單駁回至[" + (rollbackAcct != null ? rollbackAcct.approverName : "") + "]失敗";
                        return Page();
                    }

                }
                else
                {
                    Console.WriteLine("RequisitionID:" + BbViewModel.RequisitionID);
                    TempData["error"] = "申請單駁回失敗";
                    return Page();
                }



            }
            return Redirect("/NextApprove/Index");
        }

        /// <summary>
        /// 儲存草稿
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostApproveSaveDraftAsync()
        {
            BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();

            TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);
            BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(BbViewModel.RequisitionID);
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(BbViewModel.RequisitionID))
                {
                    try
                    {
                        string scheme = HttpContext.Request.Scheme; // http or https
                        string host = HttpContext.Request.Host.Value; // Host including port if any
                        string path = HttpContext.Request.Path.Value; // Path of the request
                        string queryString = HttpContext.Request.QueryString.Value; // Query string
                        //path = path.Replace("Approve", "Details");
                        BbViewModel.RedirectURL = UrlEncoder.Default.Encode(path + "?id=" + BbViewModel.RequisitionID);

                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "" + ex.Message);
                    }
                    //讀取UI資料                
                    ProcessUpdateRenderData();

                    var renderData = "{\"data\":{}}";
                    try
                    {
                        renderData = JsonConvert.SerializeObject(f020001ViewModel);
                    }
                    catch
                    {
                    }
                    var saveResult = _bpmService.SaveDraft(User.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Identify, renderData, BbViewModel.Comments ?? "");
                    if (saveResult.flowExec != null && saveResult.flowExec.result.status == "")
                    {
                        List<Toaster> toasterList = new List<Toaster>(); //讓前端葉面顯示右上角 Toastr 資訊
                        var flowReached = saveResult.flowExec.result.flowReached;
                        var flowReachedResult = flowReached.result;
                        string successStr = "申請單已儲存";
                        if (!string.IsNullOrEmpty(flowReachedResult))
                        {

                            var flowReachedResult2 = JsonConvert.DeserializeObject<BPMService.ApiModels.Flow.FlowReachedResult>(flowReachedResult);
                            if (flowReachedResult2 != null)
                            {
                                var flowReachedResult3 = flowReachedResult2.FlowServiceFlowReached.result;
                                if (flowReachedResult3 != null)
                                {
                                    var eventInfo = flowReachedResult3.EventInfo;
                                    var nextApprovers = eventInfo.NextApprovers;
                                    MessageProvider messageProvider = flowReachedResult3.MessageProvider;
                                    toasterList = messageProvider.Toaster;
                                    if (nextApprovers.Count == 0)
                                    {
                                        successStr = "申請單同意結束";
                                    }
                                    string toastContent = "";
                                    foreach (var t in toasterList)
                                    {

                                        toastContent += t.Footer;
                                    }
                                    //successStr +="\n"+ toastContent;
                                    TempData["successContent"] = toastContent;
                                }
                            }
                        }
                        TempData["success"] = successStr;
                    }
                    else
                    {
                        TempData["error"] = "申請單儲存失敗";
                        return Page();
                    }
                }
                else
                {
                    Console.WriteLine("RequisitionID:" + BbViewModel.RequisitionID);
                    TempData["error"] = "申請單儲存失敗";
                    return Page();
                }
            }
            else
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
            return Redirect("/NextApprove/Index");
            //return RedirectToPage("/Index");
        }

        /// <summary>
        /// 臨時加簽
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostCandidateAsync()
        {

            BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);
            BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(BbViewModel.RequisitionID);

            if (!ModelState.IsValid || BbViewModel == null || string.IsNullOrEmpty(CandidateApproverID))
            {
                return Page();
            }

            if (!string.IsNullOrEmpty(BbViewModel.RequisitionID))
            {
                //讀取UI資料
                var user = await _context.AspNetUsers.Where(x => x.UserName == User.Identity!.Name).FirstOrDefaultAsync();
                ProcessUpdateRenderData();
                var candidateApproverInfo = _bpmQueryService.GetMemberInfo(CandidateApproverID ?? "");
                var approveRes = _bpmService.AssignCandidate(User.Identity!.Name, CandidateApproverID, BbViewModel.RequisitionID);
                if (approveRes != null && approveRes.approveCandidateList.result.successful)
                {
                    TempData["success"] = "申請單已加簽給[" + candidateApproverInfo.accountName + "]";
                    //加簽後 回到 簽核畫面
                    return Redirect("Approve?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);
                }
                else
                {
                    TempData["error"] = "申請單加簽給[" + candidateApproverInfo.accountName + "]失敗";
                    return Page();
                }
            }
            else
            {
                Console.WriteLine("RequisitionID:" + BbViewModel.RequisitionID);
                var candidateApproverInfo = _bpmQueryService.GetMemberInfo(CandidateApproverID ?? "");
                TempData["error"] = "申請單加簽給[" + candidateApproverInfo.accountName + "]失敗";
            }

            return Page();
        }

        /// <summary>
        /// 臨時向前加簽
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostCandidate2FrontAsync()
        {
            BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
            {
                Id = "" + x.Id,
                Name = x.Desc,
            }).ToListAsync();
            TransferAgentList = _bpmQueryService.GetTransferAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            CandidateAgentList = _bpmQueryService.GetCandidateAgentList(BbViewModel.RequisitionID, User!.Identity!.Name, "");
            RollbackAgentList = _bpmQueryService.GetRollbackAgentList(BbViewModel.RequisitionID, User!.Identity!.Name);
            BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(BbViewModel.RequisitionID);
            if (!ModelState.IsValid || BbViewModel == null || string.IsNullOrEmpty(Candidate2FrontApproverID))
            {
                return Page();
            }

            if (!string.IsNullOrEmpty(BbViewModel.RequisitionID))
            {
                //讀取UI資料
                var user = await _context.AspNetUsers.Where(x => x.UserName == User.Identity!.Name).FirstOrDefaultAsync();
                ProcessUpdateRenderData();
                var candidateApproverInfo = _bpmQueryService.GetMemberInfo(Candidate2FrontApproverID ?? "");
                var approveRes = _bpmService.AssignCandidate2Front(User.Identity!.Name, Candidate2FrontApproverID, BbViewModel.RequisitionID);
                if (approveRes != null && approveRes.approveCandidateList.result.successful)
                {
                    TempData["success"] = "申請單已加簽給[" + candidateApproverInfo.accountName + "]";
                    //加簽後 回到 簽核畫面
                    return Redirect("Approve?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);
                }
                else
                {
                    TempData["error"] = "申請單加簽給[" + candidateApproverInfo.accountName + "]失敗";
                    return Page();
                }
            }
            else
            {
                Console.WriteLine("RequisitionID:" + BbViewModel.RequisitionID);
                var candidateApproverInfo = _bpmQueryService.GetMemberInfo(Candidate2FrontApproverID ?? "");
                TempData["error"] = "申請單加簽給[" + candidateApproverInfo.accountName + "]失敗";
            }

            return Page();
        }
        private void ProcessUpdateRenderData()
        {
            //讀取UI資料
            var user = _context.AspNetUsers.Where(x => x.UserName == User.Identity!.Name).FirstOrDefault();
            var viewSysRequisition = _bpmQueryService.GetViewRequisitionInfo(BbViewModel.RequisitionID);
            var requiData = _bpmQueryService.GetRequisitionInfo(BbViewModel.RequisitionID);
            var nextApprInfo = _bpmQueryService.GetNextApproveInfo(BbViewModel.RequisitionID);
            //還沒送出申請的單
            string identify = viewSysRequisition.Identify;
            var formMaster = _bpmQueryService.GetFormMasterData(BbViewModel.RequisitionID, identify);
            var uiData = _bpmQueryService.LoadUIData(User.Identity!.Name, BbViewModel.RequisitionID, identify);
            if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
            {
                var result = uiData.loadUIData.result;
                string uiRenderData = result.renderData;
                //把 uiRenderData 她轉成物件
                f020001ViewModel = JsonConvert.DeserializeObject<SyscomBPM.ViewModels.S300F010103.F010103ViewModel>(uiRenderData);
                Console.WriteLine(uiRenderData);
            }
            if (f020001ViewModel.data == null)
            {
                f020001ViewModel.data = new SyscomBPM.ViewModels.S300F010103.F010103Data()
                {
                    remark = BbViewModel.Remark,
                    DptMan1 = BbViewModel.DptMan1,
                    DptMan2 = BbViewModel.DptMan2,
                    DptMan3 = BbViewModel.DptMan3,
                    DptMan4 = BbViewModel.DptMan4,
                    DptMan5 = BbViewModel.DptMan5,

                    DefaultApplication1 = new ViewModels.S300F010103.DefaultApplication
                    {
                        data = new ViewModels.S300F010103.DefaultApplicationData
                        {
                            accountID = formMaster.getBpmFormMaster.data[0].applicantID,
                            accountDept = formMaster.getBpmFormMaster.data[0].applicantDept,
                            ApplicantDept = formMaster.getBpmFormMaster.data[0].applicantDept,
                            ApplicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName,
                            identify = identify,
                            userLang = "zh-tw",
                        },
                        failedVerification = new ViewModels.S300F010103.FailedVerification(),
                        bpm = new ViewModels.S300F010103.DefaultApplicationBpm()

                    }
                };
            }
            else {
                if (f020001ViewModel.data.DefaultApplication1 != null)
                {
                    f020001ViewModel.data.DefaultApplication1.failedVerification = f020001ViewModel.data.DefaultApplication1.failedVerification == null ? new ViewModels.S300F010103.FailedVerification() : f020001ViewModel.data.DefaultApplication1.failedVerification;
                    f020001ViewModel.data.DefaultApplication1.bpm = f020001ViewModel.data.DefaultApplication1 == null ? new ViewModels.S300F010103.DefaultApplicationBpm() : f020001ViewModel.data.DefaultApplication1.bpm;
                }
                else { 
                }
                f020001ViewModel.data.DefaultApplication1.failedVerification = f020001ViewModel.data.DefaultApplication1.failedVerification == null ? new ViewModels.S300F010103.FailedVerification() : f020001ViewModel.data.DefaultApplication1.failedVerification;
                f020001ViewModel.data.DefaultApplication1.bpm = f020001ViewModel.data.DefaultApplication1 == null ? new ViewModels.S300F010103.DefaultApplicationBpm() : f020001ViewModel.data.DefaultApplication1.bpm;
            }

            if (f020001ViewModel.failedVerification == null) {
                f020001ViewModel.failedVerification = new ViewModels.S300F010103.FailedVerification();
            }
            var oldRenderData = f020001ViewModel.data;            
            oldRenderData.remark = BbViewModel.Remark ?? "";
            f020001ViewModel.bpm = _bpmQueryService.GetFlowApproveRenderdataBpmInfo(User.Identity!.Name, BbViewModel.RequisitionID, identify);            
            f020001ViewModel.data = oldRenderData;           
        }

        /// <summary>
        /// 後續簽核人
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        public JsonResult OnGetForeseeSigners(string requisitionID)
        {
            IList<ForeseeData> list = new List<ForeseeData>();
            try
            {
                list = _bpmQueryService.ViewSigner(requisitionID, User.Identity!.Name!);
            }
            catch (Exception e)
            {
            }
            return new JsonResult(list);

        }
        /// <summary>
        /// ForeseeNextSigners
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        public JsonResult OnGetForeseeNextSigners(string requisitionID)
        {
            try
            {
                var data = _bpmQueryService.ViewNextSigner(requisitionID, User.Identity!.Name!);
                return new JsonResult(data);
            }
            catch (Exception e)
            {
                return new JsonResult("");
            }

        }
    }
}
