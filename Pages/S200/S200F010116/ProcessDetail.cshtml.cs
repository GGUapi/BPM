using BPMService.ApiModels.GetFormUI;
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

namespace SyscomBPM.Pages.S200.S200F010116
{
    public class ProcessDetailModel : PageModel
    {
        private readonly OasDB _context;
        public List<CheckOptionModel> BroadcastAreas = new List<CheckOptionModel>();
        public List<CheckOptionModel> Languages = new List<CheckOptionModel>();
        public IList<BpmHistoryData> BpmSignedHistory = new List<BpmHistoryData>();
        private readonly IBpmService _bpmService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly ILogger<ProcessDetailModel> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        public List<Body> UIElements = new List<Body>();
        public string ReturnURL { get; set; }
        public Dictionary<string, FieldControl> SpecificUIControl = new Dictionary<string, FieldControl>();
        public bool isDraft = false;

        public ProcessDetailModel(OasDB context, IBpmService service, UserManager<IdentityUser> userManager, ILogger<ProcessDetailModel> logger, IBpmQueryService bpmQueryService)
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
        public async Task<IActionResult> OnGetAsync(string id, string returnURL)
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
                        ReturnURL = returnURL;
                        var memberInfo = _bpmQueryService.GetMemberInfo(User.Identity.Name);
                        //還沒送出申請的單
                        var viewSysRequisition = _bpmQueryService.GetViewRequisitionInfo(id);
                        string identify = viewSysRequisition.Identify;
                        //讀取UI資料
                        //var diagramInfo = _bpmService.GetBpmDiagramInfo(identify);
                        var formMaster = _bpmQueryService.GetFormMasterData(id, identify);
                        BpmSignedHistory = _bpmQueryService.GetBpmSignedHistory(id);
                        var uiData = _bpmQueryService.LoadUIData(memberInfo.accountID, id, identify);
                        if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
                        {
                            var result = uiData.loadUIData.result;
                            string uiRenderData = result.renderData;
                            //把 uiRenderData 她轉成物件
                            a200F010116ViewModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
                            Console.WriteLine(uiRenderData);

                        }
                        if (a200F010116ViewModel.data == null)
                            a200F010116ViewModel.data = new OAS0002Data();

                        BbViewModel = new BbViewModel();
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
                        var lastApproverComments = BpmSignedHistory.LastOrDefault();
                        BbViewModel.Comments = lastApproverComments!.Comment ?? "";
                        BbViewModel.Remark = a200F010116ViewModel.data.remark ?? "";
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
                        var formViewModels = _bpmQueryService.GetApplicantList(memberInfo.accountID);
                        var bpmProfileRes = _bpmQueryService.GetUIBpmProfle(identify);
                        StageUIRes uiSchemaRes = _bpmQueryService.GetBpmFormUISchemaData(bpmProfileRes.UiUniqueID);
                        UIElements = uiSchemaRes.body;
                        Console.WriteLine("tester.....");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("" + e.Message);
                _logger.LogError(e, "" + e.Message);
            }

            return Page();
        }

        public IList<SelectListItem> TransferAgentList { get; set; }
        //駁回到指定步驟名單
        public IList<SelectListItem> RollbackAgentList { get; set; }
        //臨時加簽人員名單
        public IList<SelectListItem> CandidateAgentList { get; set; }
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
                    return RedirectToPage("/Process/Index");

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
    }
}
