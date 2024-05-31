using System.Text.Encodings.Web;
using BPMService.ApiModels.Flow;
using BPMService.ApiModels.GetFormUI;
using BPMService.ApiModels.StageUI;
using BPMService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SyscomBPM.Models;
using SyscomBPM.ViewModels;
using SyscomBPM.ViewModels.OAS0002;

namespace SyscomBPM.Pages.S200.S200F010116
{
    public class CreateModel : PageModel
    {
        private readonly OasDB _context;
        public List<CheckOptionModel> BroadcastAreas = new List<CheckOptionModel>();
        public List<CheckOptionModel> Languages = new List<CheckOptionModel>();
        public OAS0002ViewModel a200F010116ViewModel { get; set; }
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<CreateModel> _logger;
        public List<Body> UIElements = new List<Body>();
        public Dictionary<string, FieldControl> SpecificUIControl = new Dictionary<string, FieldControl>();
        public CreateModel(OasDB context, IBpmService service, UserManager<IdentityUser> userManager, ILogger<CreateModel> logger, IBpmQueryService bpmQueryService)
        {
            _context = context;
            _bpmService = service;
            _userManager = userManager;
            _logger = logger;
            _bpmQueryService = bpmQueryService;
        }

        public async Task<IActionResult> OnGet(string identify)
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
            }
            catch (Exception e)
            {
                _logger.LogError(e, "" + e.Message);
            }

            var user = await _context.AspNetUsers.Where(x => x.UserName == User.Identity.Name).FirstOrDefaultAsync();
            if (user != null)
            {
                var memberInfo = _bpmQueryService.GetMemberInfo(User.Identity.Name);
                var bpmProfileRes = _bpmQueryService.GetUIBpmProfle(identify);
                StageUIRes uiSchemaRes = _bpmQueryService.GetBpmFormUISchemaData(bpmProfileRes.UiUniqueID);
                UIElements = uiSchemaRes.body;
                BbViewModel = new BbViewModel();
                BbViewModel.RequisitionID = Guid.NewGuid().ToString();
                BbViewModel.Applicant = memberInfo.accountID;
                BbViewModel.ApplicantDept = memberInfo.job.deptID;
                BbViewModel.ApplicantName = memberInfo.accountName;
                BbViewModel.ApplicantDate = string.Format("{0:yyyy-MM-dd HH:mm:ss}", DateTime.Now);
                BbViewModel.ApplicantDeptName = memberInfo.job.deptName;
                BbViewModel.BroadCastContent = "測試廣播";
                BbViewModel.BroadCastFrequency = 15;
                BbViewModel.BroadCastStartDate = string.Format("{0:yyyy-MM-dd}", DateTime.Now);
                BbViewModel.BroadCastEndDate = string.Format("{0:yyyy-MM-dd}", DateTime.Now.AddDays(3));
                BbViewModel.PlayTime = "5分鐘";
                BbViewModel.BroadCastAreas = BroadcastAreas;
                BbViewModel.Languages = Languages;
                BbViewModel.Identify = identify;
                //處理額外欄位是否要隱藏的設定                                
            }
            return Page();
        }

        [BindProperty]
        public BbViewModel BbViewModel { get; set; } = default!;

        public async Task<IActionResult> OnPostCreateAsync()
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
            //BbViewModel.BroadCastAreas.Where(x => x.IsSelected).Select(x => x.Id);
            //BbViewModel.BroadCastAreas = BroadcastAreas;
            //BbViewModel.Languages = Languages;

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
              
                try
                {
                    string scheme = HttpContext.Request.Scheme; // http or https
                    string host = HttpContext.Request.Host.Value; // Host including port if any
                    string path = HttpContext.Request.Path.Value; // Path of the request
                    string queryString = HttpContext.Request.QueryString.Value; // Query string
                    path = path.Replace("Create", "Approve");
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
                Console.WriteLine(flowStartRes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "" + ex.Message);
                TempData["error"] = "申請單送出失敗";
                return Page();
            }
        }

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
                try
                {
                    string scheme = HttpContext.Request.Scheme; // http or https
                    string host = HttpContext.Request.Host.Value; // Host including port if any
                    string path = HttpContext.Request.Path.Value; // Path of the request
                    string queryString = HttpContext.Request.QueryString.Value; // Query string
                    path = path.Replace("Create", "Edit");
                    BbViewModel.RedirectURL = UrlEncoder.Default.Encode(path + "?id=" + BbViewModel.RequisitionID + "&identify=" + BbViewModel.Identify);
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
                catch { }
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
                    return RedirectToPage("/Draft/Index");
                }
                else
                {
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

                TempData["error"] = "申請單草稿儲存失敗";
                return Page();
            }
        }
        private void ProcessUpdateRenderData()
        {
            try
            {
                //讀取UI資料
                var user = _context.AspNetUsers.Where(x => x.UserName == User.Identity!.Name).FirstOrDefault();
                var memberInfo = _bpmQueryService.GetMemberInfo(User.Identity!.Name);
                var diagramInfo = _bpmQueryService.GetBpmDiagramInfo(BbViewModel.Identify);
                var bpmProfileRes = _bpmQueryService.GetUIBpmProfle(BbViewModel.Identify);
                //新增申請單時，初始資料這個 uiData 會拿不到資料是正常的
                var uiData = _bpmQueryService.LoadUIData(memberInfo.accountID, BbViewModel.RequisitionID, BbViewModel.Identify);
                if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
                {
                    var result = uiData.loadUIData.result;
                    string uiRenderData = result.renderData;
                    //把 uiRenderData 她轉成物件
                    if (uiRenderData != null)
                    {
                        a200F010116ViewModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
                    }
                    Console.WriteLine(uiRenderData);
                }
                if (a200F010116ViewModel == null)
                {
                    a200F010116ViewModel = new OAS0002ViewModel();
                }
                var oldRenderData = a200F010116ViewModel.data == null ? new OAS0002Data() : a200F010116ViewModel.data;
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
                oldRenderData.redirectURL = BbViewModel.RedirectURL;
                //組成送給BPM的 renderData 資料中一定要有這一塊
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
                a200F010116ViewModel.data = oldRenderData;
                //組成送給BPM的資料中一定要有這一塊
                a200F010116ViewModel.bpm = _bpmQueryService.GetApplicantStartRenderdataBpmInfo(memberInfo.accountID, BbViewModel.RequisitionID, BbViewModel.Identify);

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                _logger.LogError(e, "" + e.Message);
            }
        }


        //public JsonResult OnGetForeseeSigners([FromForm] string identify)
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
                var list = _bpmQueryService.ViewNextSignerBeforeSubmit(User.Identity.Name, diaInfo.diagramID);
                return new JsonResult(list);
            }
            catch (Exception e)
            {
                return new JsonResult("");
            }

        }
    }

}
