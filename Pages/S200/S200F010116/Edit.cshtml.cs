using BPMService.ApiModels.Flow;
using BPMService.ApiModels.GetFormUI;
using BPMService.ApiModels.StageUI;
using BPMService.ApiModels.UIBpmProfile;
using BPMService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SyscomBPM.Models;
using SyscomBPM.ViewModels;
using SyscomBPM.ViewModels.OAS0002;
using System.Text.Encodings.Web;

namespace SyscomBPM.Pages.S200.S200F010116
{
    public class EditModel : PageModel
    {
        private readonly OasDB _context;
        public List<CheckOptionModel> BroadcastAreas = new List<CheckOptionModel>();
        public List<CheckOptionModel> Languages = new List<CheckOptionModel>();
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly ILogger<EditModel> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        public IList<BpmHistoryData> BpmSignedHistory = new List<BpmHistoryData>();
        public List<Body> UIElements = new List<Body>();
        public Dictionary<string, FieldControl> SpecificUIControl = new Dictionary<string, FieldControl>();
        [BindProperty]
        public string? DynamicApproverID { get; set; }
        public EditModel(OasDB context, IBpmService service, UserManager<IdentityUser> userManager, ILogger<EditModel> logger, IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = service;
            _userManager = userManager;
            _logger = logger;
            _bpmQueryService = bpmQueryService;
        }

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
                        BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(id);
                        //讀取UI資料                        
                        var formMaster = _bpmQueryService.GetFormMasterData(id, identify);
                        var uiData = _bpmQueryService.LoadUIData(memberInfo.accountID, id, identify);
                        if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
                        {
                            var result = uiData.loadUIData.result;
                            string uiRenderData = result.renderData;
                            var processFieldControl = result.processFieldControl;
                            if (processFieldControl != null)
                            {
                                //關卡特別UI控制資訊
                                SpecificUIControl = JsonConvert.DeserializeObject<Dictionary<string, FieldControl>>(processFieldControl.ToString());
                            }
                            //把 uiRenderData 她轉成物件
                            a200F010116ViewModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
                            if (a200F010116ViewModel.data == null)
                            {

                            }
                            Console.WriteLine(uiRenderData);

                        }

                        BbViewModel = new BbViewModel();
                        BbViewModel.RequisitionID = id;
                        BbViewModel.Identify = identify;
                        BbViewModel.Applicant = User.Identity!.Name;
                        BbViewModel.ApplicantDept = formMaster.getBpmFormMaster.data[0].applicantDept;
                        BbViewModel.ApplicantName = formMaster.getBpmFormMaster.data[0].applicantName;
                        BbViewModel.ApplicantDate = string.Format("{0:yyyy-MM-dd HH:mm:ss}", formMaster.getBpmFormMaster.data[0].applicantDateTime);
                        BbViewModel.ApplicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName;
                        BbViewModel.BroadCastContent = a200F010116ViewModel.data.broadcastContent;
                        BbViewModel.BroadCastFrequency = Convert.ToInt32(a200F010116ViewModel.data.broadcastFrequency);
                        BbViewModel.BroadCastStartDate = a200F010116ViewModel.data.broadcastStartDate;
                        BbViewModel.BroadCastEndDate = a200F010116ViewModel.data.broadcastEndDate;
                        BbViewModel.Manager1 = a200F010116ViewModel.data.manager1;
                        BbViewModel.Manager2 = a200F010116ViewModel.data.manager2;
                        BbViewModel.PlayTime = a200F010116ViewModel.data.playTime;
                        BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
                        {
                            Id = "" + x.Id,
                            Name = x.Desc,
                            IsSelected = a200F010116ViewModel.data.broadcastArea.Contains("" + x.Id)
                        }).ToListAsync();

                        BbViewModel.BroadCastAreas = BroadcastAreas;
                        Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
                        {
                            Id = "" + x.Id,
                            Name = x.Desc,
                            IsSelected = a200F010116ViewModel.data.languageType.Contains("" + x.Id)
                        }).ToListAsync();
                        BbViewModel.Languages = Languages;
                        //處理額外欄位是否要隱藏的設定
                        var bpmProfileRes = _bpmQueryService.GetUIBpmProfle(identify);
                        StageUIRes uiSchemaRes = _bpmQueryService.GetBpmFormUISchemaData(bpmProfileRes.UiUniqueID);
                        UIElements = uiSchemaRes.body;
                        Console.WriteLine("tester.....");
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "" + e.Message);
            }
            return Page();
        }




        /// <summary>
        /// 送出申請單
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostSubmitAsync()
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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;


            try
            {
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

                //讀取UI資料                        

                ProcessUpdateRenderData();
                try
                {
                    string scheme = HttpContext.Request.Scheme; // http or https
                    string host = HttpContext.Request.Host.Value; // Host including port if any
                    string path = HttpContext.Request.Path.Value; // Path of the request
                    string queryString = HttpContext.Request.QueryString.Value; // Query string
                    path = path.Replace("Edit", "Approve");
                    BbViewModel.RedirectURL = UrlEncoder.Default.Encode(path + "?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "" + ex.Message);
                }
                var renderdata = "";
                try
                {
                    renderdata = JsonConvert.SerializeObject(a200F010116ViewModel);
                }
                catch
                {
                    renderdata = "{\"data\":{}}";
                }
                var flowStartRes = _bpmService.ApplicantStart(User.Identity.Name, BbViewModel.RequisitionID, BbViewModel.Identify, renderdata);
                if (flowStartRes.flowExec != null && flowStartRes.flowExec.result.status == "")
                {
                    List<Toaster> toasterList = new List<Toaster>(); //讓前端葉面顯示右上角 Toastr 資訊
                    var flowReached = flowStartRes.flowExec.result.flowReached;
                    var flowReachedResult = flowReached.result;
                    string successStr = "申請單已送出";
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
                    TempData["error"] = "申請單送出失敗";
                    return Page();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("flowStartRes......error.");
                _logger.LogError(e, "" + e.Message);
                TempData["error"] = "申請單送出失敗";
                return Page();
            }
        }

        /// <summary>
        /// 儲存草稿
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostSaveDraftAsync()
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
            if (BbViewModel.BroadCastAreas == null) BbViewModel.BroadCastAreas = BroadcastAreas;
            if (BbViewModel.Languages == null) BbViewModel.Languages = Languages;

            if (ModelState.IsValid)
            {
                //讀取UI資料
                ProcessUpdateRenderData();
                var renderData = "{\"data\":{}}";
                try
                {
                    renderData = JsonConvert.SerializeObject(a200F010116ViewModel);
                }
                catch { }
                var saveResult = _bpmService.SaveDraft(User!.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Identify, renderData, BbViewModel.Comments ?? "");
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
                    return Redirect("/Draft/Index");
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
                TempData["error"] = "申請單草稿儲存失敗";
                return Page();
            }

            //return RedirectToPage("/Index");
        }

        /// <summary>
        /// 刪除草稿
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> OnPostDeleteDraftAsync()
        {
            var draftInfo = _bpmQueryService.GetDraftInfo(BbViewModel.RequisitionID);
            var user = await _context.AspNetUsers.Where(x => x.UserName == User.Identity!.Name).FirstOrDefaultAsync();
            var memberInfo = _bpmQueryService.GetMemberInfo(User.Identity.Name);
            var removeResult = _bpmService.RemoveDraft(memberInfo.accountID, draftInfo.UniqueID);
            if (removeResult != null && removeResult.removeDraft.result.resultMesg[0].status == 1)
            {
                TempData["success"] = "刪除成功";// resultMsg;
                return Redirect("/Draft/Index");
            }
            else
            {
                TempData["error"] = "刪除失敗";// resultMsg;
                return Page();
            }
        }
        private void ProcessUpdateRenderData()
        {
            //讀取UI資料
            var user = _context.AspNetUsers.Where(x => x.UserName == User.Identity!.Name).FirstOrDefault();
            var uiData = _bpmQueryService.LoadUIData(User.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Identify);
            if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
            {
                var result = uiData.loadUIData.result;
                string uiRenderData = result.renderData;
                //把 uiRenderData 她轉成物件
                a200F010116ViewModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
            }
            var oldRenderData = a200F010116ViewModel.data ?? new OAS0002Data();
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
            //組成送給BPM的 renderData 資料中一定要有這一塊
            if (oldRenderData.DefaultApplication1 == null)
            {
                var memberInfo = _bpmQueryService.GetMemberInfo(User.Identity!.Name);
                oldRenderData.DefaultApplication1 = new DefaultApplication()
                {
                    data = new DefaultApplicationData()
                    {
                        ApplicantID = memberInfo.accountID,
                        ApplicantName = memberInfo.accountName,
                        ApplicantDept = memberInfo.job.deptID,
                        ApplicantDeptName = memberInfo.job.deptName,
                        identify = BbViewModel.Identify,
                        userLang = "zh-tw",
                        accountID = memberInfo.accountID,
                        accountDept = memberInfo.job.deptID,
                        fillerType = "1"
                    }

                };
            }
            a200F010116ViewModel.data = oldRenderData;
            a200F010116ViewModel.bpm = _bpmQueryService.GetApplicantStartRenderdataBpmInfo(User.Identity!.Name, BbViewModel.RequisitionID, BbViewModel.Identify);

        }
        public JsonResult OnGetForeseeSigners(string identify)
        {
            IList<ForeseeData> list = new List<ForeseeData>();
            try
            {
                var diaInfo = _bpmQueryService.GetBpmDiagramInfo(identify);
                list = _bpmQueryService.Foresee(User.Identity.Name, diaInfo.diagramID);

            }
            catch (Exception e)
            {

            }
            return new JsonResult(list);

        }
        public JsonResult OnGetForeseeNextSigners(string identify)
        {
            try
            {
                var diaInfo = _bpmQueryService.GetBpmDiagramInfo(identify);
                var data = _bpmQueryService.ViewNextSignerBeforeSubmit(User.Identity.Name, diaInfo.diagramID);
                return new JsonResult(data);
            }
            catch (Exception e)
            {
                return new JsonResult("");
            }

        }

    }
}
