using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OASWeb.ApiModels.GetFormUI;
using OASWeb.ApiModels.NextApprove;
using OASWeb.ApiModels.StageUI;
using OASWeb.ApiModels.UIBpmProfile;
using OASWeb.Services;
using SyscomBPM.Models;
using SyscomBPM.ViewModels;
using SyscomBPM.ViewModels.OAS0002;

namespace SyscomBPM.Pages.OAS200.OAS0002
{
    public class DetailsModel : PageModel
    {
        private readonly OasDB _context;
        public List<CheckOptionModel> BroadcastAreas = new List<CheckOptionModel>();
        public List<CheckOptionModel> Languages = new List<CheckOptionModel>();
        public IList<BpmHistoryData> BpmSignedHistory = new List<BpmHistoryData>();
        private readonly IBPMService _bpmService;
        private readonly ILogger<IndexModel> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        public List<Body> UIElements = new List<Body>();
        public Dictionary<string, FieldControl> SpecificUIControl = new Dictionary<string, FieldControl>();
        public bool isDraft = false;
        public string ReturnURL { get; set; }

        public DetailsModel(OasDB context, IBPMService service, UserManager<IdentityUser> userManager, ILogger<IndexModel> logger)
        {
            _context = context;
            _bpmService = service;
            _userManager = userManager;
            _logger = logger;
        }
        [BindProperty]
        public BbViewModel BbViewModel { get; set; } = default!;
        public OAS0002ViewModel oAS0002ViewModel { get; set; }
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
                        var memberInfo = _bpmService.GetMemberInfo(User.Identity.Name);
                        SysRequisition requisitionInfo = _bpmService.GetRequisitionInfo(id);
                        var viewSysRequisition = _bpmService.GetViewRequisitionInfo(id);
                        //還沒送出申請的單
                        string identify = viewSysRequisition.Identify;
                        //讀取UI資料
                        var diagramInfo = _bpmService.GetBpmDiagramInfo(identify);
                        var formMaster = _bpmService.GetFormMasterData(id, identify);
                        BpmSignedHistory = _bpmService.GetBpmSignedHistory(id);
                        var uiData = _bpmService.LoadUIData(memberInfo.accountID, id, identify);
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
                            oAS0002ViewModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
                            Console.WriteLine(uiRenderData);

                        }
                        if (oAS0002ViewModel.data == null)
                            oAS0002ViewModel.data = new OAS0002Data();

                        BbViewModel = new BbViewModel();
                        BbViewModel.RequisitionID = id;
                        BbViewModel.Identify = identify;
                        BbViewModel.Applicant = formMaster.getBpmFormMaster.data[0].applicantID;
                        BbViewModel.ApplicantDept = formMaster.getBpmFormMaster.data[0].applicantDept;
                        BbViewModel.ApplicantName = formMaster.getBpmFormMaster.data[0].applicantName;
                        BbViewModel.ApplicantDate = string.Format("{0:yyyy-MM-dd HH:mm:ss}", formMaster.getBpmFormMaster.data[0].applicantDateTime);
                        BbViewModel.ApplicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName;
                        BbViewModel.BroadCastContent = oAS0002ViewModel.data.broadcastContent;
                        BbViewModel.BroadCastFrequency = Convert.ToInt32(oAS0002ViewModel.data.broadcastFrequency);
                        BbViewModel.BroadCastStartDate = oAS0002ViewModel.data.broadcastStartDate;
                        BbViewModel.BroadCastEndDate = oAS0002ViewModel.data.broadcastEndDate;
                        BbViewModel.PlayTime = oAS0002ViewModel.data.playTime;
                        BbViewModel.Manager1 = oAS0002ViewModel.data.manager1;
                        BbViewModel.Manager2 = oAS0002ViewModel.data.manager2;

                        BroadcastAreas = await _context.BroadCastAreas.Select(x => new CheckOptionModel
                        {
                            Id = "" + x.Id,
                            Name = x.Desc,
                            IsSelected = oAS0002ViewModel.data != null && !string.IsNullOrEmpty(oAS0002ViewModel.data.broadcastArea) ? oAS0002ViewModel.data.broadcastArea.Contains("" + x.Id) : false
                        }).ToListAsync();

                        BbViewModel.BroadCastAreas = BroadcastAreas;
                        Languages = await _context.LanguageTypes.Select(x => new CheckOptionModel
                        {
                            Id = "" + x.Id,
                            Name = x.Desc,
                            IsSelected = oAS0002ViewModel.data != null && !string.IsNullOrEmpty(oAS0002ViewModel.data.broadcastArea) ? oAS0002ViewModel.data.languageType.Contains("" + x.Id) : false
                        }).ToListAsync();
                        BbViewModel.Languages = Languages;
                        //處理額外欄位是否要隱藏的設定
                        var formViewModels = _bpmService.GetApplicantList(memberInfo.accountID);
                        var bpmProfileRes = _bpmService.GetUIBpmProfle(identify);
                        StageUIRes uiSchemaRes = _bpmService.GetBpmFormUISchemaData(bpmProfileRes.UiUniqueID);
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
    }
}
