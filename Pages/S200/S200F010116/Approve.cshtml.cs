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
using SyscomBPM.ViewModels.OAS0002;
using System.Text.Encodings.Web;

namespace SyscomBPM.Pages.S200.S200F010116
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
        public BbViewModel BbViewModel { get; set; } = default!;
        public OAS0002ViewModel a200F010116ViewModel { get; set; }

        public async Task<IActionResult> OnGetAsync(string id, string identify)
        {
            try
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
                            a200F010116ViewModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
                            if (a200F010116ViewModel == null || a200F010116ViewModel.data == null)
                            {
                                a200F010116ViewModel = new OAS0002ViewModel();
                                a200F010116ViewModel.data = new OAS0002Data();
                            }
                            Console.WriteLine(uiRenderData);
                        }

                        BbViewModel = new BbViewModel();
                        BbViewModel.SerialID = requisitionInfo.SerialID;
                        BbViewModel.RequisitionID = id;
                        BbViewModel.Identify = identify;
                        BbViewModel.Applicant = formMaster.getBpmFormMaster.data[0].applicantID;
                        BbViewModel.ApplicantDept = formMaster.getBpmFormMaster.data[0].applicantDept;
                        BbViewModel.ApplicantName = formMaster.getBpmFormMaster.data[0].applicantName;
                        BbViewModel.ApplicantDate = string.Format("{0:yyyy-MM-dd HH:mm:ss}", formMaster.getBpmFormMaster.data[0].applicantDateTime);
                        BbViewModel.ApplicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName;
                        BbViewModel.BroadCastContent = a200F010116ViewModel.data.broadcastContent;
                        BbViewModel.BroadCastFrequency = Convert.ToInt32(a200F010116ViewModel.data.broadcastFrequency);
                        BbViewModel.BroadCastStartDate = a200F010116ViewModel.data.broadcastStartDate;
                        BbViewModel.BroadCastEndDate = a200F010116ViewModel.data.broadcastEndDate;
                        BbViewModel.PlayTime = a200F010116ViewModel.data.playTime;
                        BbViewModel.Manager1 = a200F010116ViewModel.data.manager1;
                        BbViewModel.Manager2 = a200F010116ViewModel.data.manager2;

                        BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
                        {
                            Id = "" + x.Id,
                            Name = x.Desc,
                            IsSelected = a200F010116ViewModel.data != null && !string.IsNullOrEmpty(a200F010116ViewModel.data.broadcastArea) ? a200F010116ViewModel.data.broadcastArea.Contains("" + x.Id) : false
                        }).ToListAsync();

                        BbViewModel.BroadCastAreas = BroadcastAreas;
                        Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
                        {
                            Id = "" + x.Id,
                            Name = x.Desc,
                            IsSelected = a200F010116ViewModel.data != null && !string.IsNullOrEmpty(a200F010116ViewModel.data.broadcastArea) ? a200F010116ViewModel.data.languageType.Contains("" + x.Id) : false
                        }).ToListAsync();
                        BbViewModel.Languages = Languages;
                        //處理額外欄位是否要隱藏的設定
                        var formViewModels = _bpmQueryService.GetApplicantList(User.Identity!.Name);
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
                    renderdata = JsonConvert.SerializeObject(a200F010116ViewModel);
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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;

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
                renderdata = JsonConvert.SerializeObject(a200F010116ViewModel.data);
            }
            catch
            {
                //renderdata = "{\"data\":{}}";
                renderdata = "{}";
            }

            var res = _bpmService.FlowApproveAgreeSimple(User.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Comments, renderdata);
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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;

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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;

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
                    renderdata = JsonConvert.SerializeObject(a200F010116ViewModel);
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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;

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
                        renderData = JsonConvert.SerializeObject(a200F010116ViewModel);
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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;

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
                        renderData = JsonConvert.SerializeObject(a200F010116ViewModel);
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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;

            if (!ModelState.IsValid || BbViewModel == null||string.IsNullOrEmpty(CandidateApproverID))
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
        private void ProcessUpdateRenderData()
        {
            //讀取UI資料
            var user = _context.AspNetUsers.Where(x => x.UserName == User.Identity!.Name).FirstOrDefault();
            var viewSysRequisition = _bpmQueryService.GetViewRequisitionInfo(BbViewModel.RequisitionID);
            //還沒送出申請的單
            string identify = viewSysRequisition.Identify;
            var formMaster = _bpmQueryService.GetFormMasterData(BbViewModel.RequisitionID, identify);
            var uiData = _bpmQueryService.LoadUIData(User.Identity!.Name, BbViewModel.RequisitionID, identify);
            if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
            {
                var result = uiData.loadUIData.result;
                string uiRenderData = result.renderData;
                //把 uiRenderData 她轉成物件
                a200F010116ViewModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
                Console.WriteLine(uiRenderData);
            }
            if (a200F010116ViewModel.data == null)
            {
                a200F010116ViewModel.data = new OAS0002Data()
                {
                    broadcastArea = string.Join(",", BbViewModel.BroadCastAreas.Where(x => x.IsSelected).Select(x => x.Id)),
                    broadcastContent = BbViewModel.BroadCastContent,
                    broadcastEndDate = BbViewModel.BroadCastEndDate,
                    broadcastFrequency = "" + BbViewModel.BroadCastFrequency,
                    broadcastStartDate = BbViewModel.BroadCastStartDate,
                    languageType = "zh-tw",
                    manager1 = BbViewModel.Manager1,
                    manager2 = BbViewModel.Manager2,
                    playTime = BbViewModel.PlayTime,
                    remark = BbViewModel.Remark,
                    DefaultApplication1 = new DefaultApplication
                    {
                        data = new DefaultApplicationData
                        {
                            accountID = formMaster.getBpmFormMaster.data[0].applicantID,
                            accountDept = formMaster.getBpmFormMaster.data[0].applicantDept,
                            ApplicantDept = formMaster.getBpmFormMaster.data[0].applicantDept,
                            ApplicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName,
                            identify = identify,
                            userLang = "zh-tw",
                        },
                        failedVerification = new FailedVerification(),
                        bpm = new DefaultApplicationBpm()

                    }
                };
            }
            var oldRenderData = a200F010116ViewModel.data;
            a200F010116ViewModel.bpm = _bpmQueryService.GetFlowApproveRenderdataBpmInfo(User.Identity!.Name, BbViewModel.RequisitionID, identify);
            var broadCastAreas = BbViewModel.BroadCastAreas.Where(x => x.IsSelected).Select(x => x.Id);
            oldRenderData.broadcastArea = string.Join(",", broadCastAreas);
            oldRenderData.broadcastContent = BbViewModel.BroadCastContent;
            oldRenderData.broadcastEndDate = BbViewModel.BroadCastEndDate;
            oldRenderData.broadcastFrequency = "" + BbViewModel.BroadCastFrequency;
            oldRenderData.broadcastStartDate = BbViewModel.BroadCastStartDate;
            var languages = BbViewModel.Languages.Where(x => x.IsSelected).Select(x => x.Id);
            oldRenderData.languageType = string.Join(",", languages);
            oldRenderData.manager1 = BbViewModel.Manager1;
            oldRenderData.manager2 = BbViewModel.Manager2;
            oldRenderData.playTime = BbViewModel.PlayTime;
            oldRenderData.remark = BbViewModel.Remark ?? "";
            a200F010116ViewModel.data = oldRenderData;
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
