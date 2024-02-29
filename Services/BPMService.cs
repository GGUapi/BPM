using App_Code.ApiModels.Guid;
using App_Code.ApiModels.Reject;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using OASWeb.ApiModels.Candicate;
using OASWeb.ApiModels.CloseList;
using OASWeb.ApiModels.Data;
using OASWeb.ApiModels.Diagram;
using OASWeb.ApiModels.Draft;
using OASWeb.ApiModels.File;
using OASWeb.ApiModels.Flow;
using OASWeb.ApiModels.FlowStart;
using OASWeb.ApiModels.GetApplicantList;
using OASWeb.ApiModels.GetFormUI;
using OASWeb.ApiModels.NextApprove;
using OASWeb.ApiModels.Org;
using OASWeb.ApiModels.Process;
using OASWeb.ApiModels.StageUI;
using OASWeb.ApiModels.UIBpmProfile;
using OASWeb.ApiModels.Withdraw;
using OASWeb.ViewModels;
using OASWeb.ViewModels.ApproveList;
using OASWeb.ViewModels.Draft;
using OASWeb.ViewModels.Reject;
using RestSharp;
using System.Globalization;
using System.Net;
using System.Xml.Linq;

namespace OASWeb.Services
{
    public class BPMService : IBPMService
    {
        private readonly ILogger<BPMService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BPMService(ILogger<BPMService> logger, IConfiguration configuration, IHttpClientFactory clientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _configuration = configuration;
            _clientFactory = clientFactory;
            _httpContextAccessor = httpContextAccessor;
        }



        #region 查詢類有分頁相關功能
        public DataTableModel<FormViewModel> GetApplicantDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            List<FormViewModel> list = GetApplicantList(accountID).ToList();
            if (!string.IsNullOrEmpty(systemType))
            {
                list = list.Where(x => x.FolderGuid.Equals(systemType) || x.DisplayName.Equals(systemType)).ToList();
            }
            DataTableModel<FormViewModel> model = new DataTableModel<FormViewModel>(list, list.Count, page, pageSize);
            return model;
        }
        public DataTableModel<NextApproveViewModel> GetNextApproveDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            List<NextApproveViewModel> list = GetNextApproveList(accountID, 1, 99999).ToList();
            if (!string.IsNullOrEmpty(systemType))
            {
                list = list.Where(x => x.SystemType.Equals(systemType)).ToList();
            }
            DataTableModel<NextApproveViewModel> model = new(list, list.Count, page, pageSize);
            return model;
        }
        public DataTableModel<RejectViewModel> GetRejectDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            List<RejectViewModel> list = GetRejectData(accountID).ToList();
            if (!string.IsNullOrEmpty(systemType))
            {
                list = list.Where(x => x.systemType.Equals(systemType)).ToList();
            }
            DataTableModel<RejectViewModel> model = new(list, list.Count, page, pageSize);
            return model;
        }

        public DataTableModel<DraftViewModel> GetDraftDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            List<DraftViewModel> list = GetDraftList(accountID, 1, 99999).ToList();
            if (!string.IsNullOrEmpty(systemType))
            {
                list = list.Where(x => x.systemType.Equals(systemType)).ToList();
            }
            DataTableModel<DraftViewModel> model = new(list, list.Count, page, pageSize);
            return model;
        }
        public DataTableModel<ApproveDataViewModel> GetApprovedDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            List<ApproveDataViewModel> list = GetApprovedDataList(accountID, 1, 99999);
            if (!string.IsNullOrEmpty(systemType))
            {
                list = list.Where(x => x.systemType.Equals(systemType)).ToList();
            }
            DataTableModel<ApproveDataViewModel> model = new(list, list.Count, page, pageSize);
            return model;
        }

        public DataTableModel<ProcessDataViewModel> GetProcessDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            List<ProcessDataViewModel> list = GetProcessDataList(accountID, 1, 9999).ToList();
            if (!string.IsNullOrEmpty(systemType))
            {
                list = list.Where(x => x.systemType.Equals(systemType)).ToList();
            }
            DataTableModel<ProcessDataViewModel> model = new(list, list.Count, page, pageSize);
            return model;
        }
        public DataTableModel<ClosedFormViewModel> GetClosedDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            ClosedFormReq req = new ClosedFormReq();
            req.page = 1;
            req.pageSize = 99999;
            req.accountID = accountID;
            List<ClosedFormViewModel> list = GetClosedFormList(req).ToList();

            if (!string.IsNullOrEmpty(systemType))
            {
                list = list.Where(x => x.systemType.Equals(systemType) || x.systemName.Equals(systemType)).ToList();
            }
            DataTableModel<ClosedFormViewModel> model = new(list, list.Count, page, pageSize);
            return model;
        }



        #endregion

        #region 查詢相關功能
        /// <summary>
        /// 取得下一位簽核人資料，如果沒有下一位表示該申請表還沒進行簽核 可以當成判斷是否還是草稿的狀態
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        public NextApproveInfo GetNextApproveInfo(string requisitionID)
        {
            NextApproveInfo res = null;
            try
            {
                var body = BpmInfoReq.GetNextApproveInfoReq(requisitionID);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = this.Post2Server(body, bpmUrl + "NT_NTFB_NextApproveInfo.aspx");
                if (content != null)
                {
                    res = new NextApproveInfo();
                    res = JsonConvert.DeserializeObject<NextApproveInfo>(content);
                    if (string.IsNullOrEmpty(res.approverID))
                    {
                        res = null;
                    }
                }
                Console.WriteLine(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                _logger.LogError(ex, ex.Message);
                res = null;

            }
            return res;

        }

        public ApiModels.Member.MemberInfo GetMemberInfo(string accountID)
        {
            ApiModels.Member.MemberInfo res = new ApiModels.Member.MemberInfo();
            try
            {
                ApiModels.NextApprove.ApproveReq requestData = new ApiModels.NextApprove.ApproveReq();
                requestData.dataType = 8;
                requestData.accountID = accountID;
                var body = JsonConvert.SerializeObject(requestData);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_BPM_DataService.aspx");
                if (content != null)
                {
                    res = new ApiModels.Member.MemberInfo();
                    res = JsonConvert.DeserializeObject<ApiModels.Member.MemberInfo>(content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                Console.WriteLine(ex.Message);
                res = null;

            }
            return res;
        }

        public SysRequisition GetRequisitionInfo(string requisitionID)
        {
            SysRequisition res = null;
            try
            {
                ApiModels.NextApprove.ApproveReq requestData = new ApiModels.NextApprove.ApproveReq();
                requestData.dataType = 7;
                requestData.requisitionID = requisitionID;
                var body = JsonConvert.SerializeObject(requestData);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_BPM_DataService.aspx");
                if (content != null)
                {
                    res = new SysRequisition();
                    res = JsonConvert.DeserializeObject<SysRequisition>(content);
                    if (res != null)
                    {
                        if (string.IsNullOrEmpty(res.RequisitionID))
                        {
                            res = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                Console.WriteLine(ex.Message);
                res = null;

            }
            return res;
        }

        public ViewSysRequisition GetViewRequisitionInfo(string requisitionID)
        {
            ViewSysRequisition res = null;
            try
            {
                ApiModels.NextApprove.ApproveReq requestData = new ApiModels.NextApprove.ApproveReq();
                requestData.dataType = 10;
                requestData.requisitionID = requisitionID;
                var body = JsonConvert.SerializeObject(requestData);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_BPM_DataService.aspx");
                if (content != null)
                {
                    res = new ViewSysRequisition();
                    res = JsonConvert.DeserializeObject<ViewSysRequisition>(content);
                    if (res != null)
                    {
                        if (string.IsNullOrEmpty(res.RequisitionID))
                        {
                            res = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
                res = null;

            }
            return res;
        }

        public BpmProfileRes GetUIBpmProfle(string identify)
        {
            BpmProfileRes model = new BpmProfileRes();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                UIDataReq uIDataReq = new UIDataReq();
                uIDataReq.projects = new List<ApiModels.GetFormUI.Project> { };
                uIDataReq.requests = new List<ApiModels.GetFormUI.Request> { };

                var body = "{\"identify\":\"" + identify + "\",\"dataType\":9}";
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    model = JsonConvert.DeserializeObject<BpmProfileRes>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return model;
        }

        public GetUIDataViewModel GetUIData(string uniqueID)
        {
            GetUIDataViewModel model = new GetUIDataViewModel();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_ApiService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                UIDataReq uIDataReq = new UIDataReq();
                uIDataReq.projects = new List<ApiModels.GetFormUI.Project> { new ApiModels.GetFormUI.Project {
                     system="Nup",
                 className = "NUP",
                  projectName="Portal",
                  connection= "Nup",
                  isDefault=false,
                }, new ApiModels.GetFormUI.Project {
                     system="One.UI",
                 className = "NUP",
                  projectName="Portal",
                  connection= "Nup",
                  isDefault=false,
                }, new ApiModels.GetFormUI.Project {
                     system="One.Bpm",
                 className = "NUP",
                  projectName="FM7",
                  connection= "Nup",
                  isDefault=false,
                }, new ApiModels.GetFormUI.Project {
                     system="Bpm",
                 className = "NUP",
                  projectName="FM7",
                  connection= "Nup",
                  isDefault=false,
                } };

                uIDataReq.requests = new List<ApiModels.GetFormUI.Request> { new ApiModels.GetFormUI.Request {
                   system="One.UI",
                   model="GetUIData",
                   parameters=new List<ApiModels.GetFormUI.Parameter>{ new ApiModels.GetFormUI.Parameter {
                   uniqueID=uniqueID,
                   type="Processing",
                   compatibilityVersion=1,
                   deployVersion=0,
                   saveVersion ="1.1.3"
                   } },
                 type="api"
                }

                 };

                var body = JsonConvert.SerializeObject(uIDataReq);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    UIDataRes resData = JsonConvert.DeserializeObject<UIDataRes>(content);
                    if (resData != null)
                    {
                        var uiData = resData.getUIData;
                        if (uiData != null)
                        {
                            var _result = uiData.result;
                            var _resultData = _result.data;
                            if (_resultData != null)
                            {
                                model.Result = new GetUIDataViewModel.RResult()
                                {
                                    Data = _resultData.Select(x => new ViewModels.GetUIDataViewModel.Datum()
                                    {
                                        DisplayName = x.displayName,
                                        FormSchemaMap = x.formSchemaMap,
                                        ImgURL = x.imgURL,
                                        RenderData = x.renderData,
                                        RenderSchema = x.renderSchema,
                                        RenderSchemaEvents = x.renderSchemaEvents,
                                        RenderSchemaEventsMap = x.renderSchemaEventsMap,
                                        RenderSchemaMap = x.renderSchemaMap,
                                        Version = x.version
                                    }).ToList()
                                };

                            }
                            model.Successful = uiData.successful;
                            model.Message = uiData.message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return model;
        }


        public ApiModels.UIBpmProfile.DiagramDatum GetBpmDiagramInfo(string identify)
        {
            ApiModels.UIBpmProfile.DiagramDatum model = null;
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");

                var body = BpmInfoReq.BpmDiagramRequestStr(identify);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    var resContent = JsonConvert.DeserializeObject<BpmDiagramInfoRes>(content);
                    if (resContent != null)
                    {
                        var diam = resContent.getBpmDiagramList;
                        if (diam != null)
                        {
                            model = diam.data[0];
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return model;

        }

        public IdentifyDatum GetBpmIdentify(string folderGuid, string accountID)
        {
            IdentifyDatum model = new IdentifyDatum();

            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");

                var body = BpmInfoReq.BpmIdentifyRequestStr(folderGuid, accountID);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    var resContent = JsonConvert.DeserializeObject<BpmIdentifyRes>(content);
                    if (resContent != null)
                    {
                        var diam = resContent.getBpmIdentifyList;
                        if (diam != null)
                        {
                            model = diam.data[0];
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return model;
        }
        public string GetBpmRedirectUrl(string requisitionID)
        {
            string redirectUrl = "";
            try
            {

                var body = "{\"requisitionID\":\"" + requisitionID + "\"}";
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_NTFB_GetRenderData.aspx");
                if (content != null)
                {
                    BpmRenderData renderDataInfo = JsonConvert.DeserializeObject<BpmRenderData>(content);
                    if (renderDataInfo != null)
                    {
                        var formData = renderDataInfo.getFormData;
                        if (formData != null)
                        {
                            var formDataContent = formData.data;
                            if (formDataContent.Count > 0)
                            {
                                var renderData = formDataContent[0].renderData;
                                if (renderData != null)
                                {

                                    var renderDataObj = JsonConvert.DeserializeObject<RenderData>(renderData);
                                    if (renderDataObj != null)
                                    {
                                        redirectUrl = renderDataObj.redirectURL;
                                    }
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return redirectUrl;
        }



        public StageUIRes GetBpmFormUISchemaData(string uniqueID)
        {
            StageUIRes res = new StageUIRes();
            try
            {
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                string body = BpmInfoReq.GetUISchemaUrl(uniqueID, "http://172.16.123.172");
                var content = this.GetFromServerWithParameter(body);
                res = JsonConvert.DeserializeObject<StageUIRes>(content);
                Console.WriteLine(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                _logger.LogError(ex, ex.Message);

            }

            return res;
        }

        public IList<ForeseeData> ViewSigner(string requisitionID, string accountID)
        {
            IList<ForeseeData> list = new List<ForeseeData>();
            try
            {
                var member = GetMemberInfo(accountID);
                if (member != null)
                {
                    string processID = "";
                    var contentProcess = GetContentProcess(requisitionID);
                    if (contentProcess != null && contentProcess.getContentProcess != null && contentProcess.getContentProcess.data.Count > 0)
                    {
                        var cp = contentProcess.getContentProcess.data[0];
                        if (cp != null)
                        {
                            processID = cp.processID;

                        }
                    }
                    var bpmUrl = _configuration["BPMLocation"] ?? "";
                    var bpmProUrl = _configuration["BPMProLocation"] ?? "";
                    var body = ForeseeReq.ForeseeNextApproverBody(requisitionID, accountID, member.job.deptID, processID, bpmProUrl);
                    var content = Post2Server(body, bpmUrl + "NT_ApiService.aspx");
                    if (content != null)
                    {
                        ForeseeRes foreRes = JsonConvert.DeserializeObject<ForeseeRes>(content);
                        if (foreRes != null && foreRes.getCrossOriginUrl != null && foreRes.getCrossOriginUrl.successful)
                        {
                            string xmlData = foreRes!.getCrossOriginUrl!.result;
                            XDocument doc = XDocument.Parse(xmlData);
                            // Find the <BreifList> element within <Setting>
                            //回傳資料只有中文字
                            XElement breifListElement = doc.Element("Setting")?.Element("BreifList");

                            if (breifListElement != null)
                            {
                                Console.WriteLine("Found <BreifList> tag!");
                                Console.WriteLine(breifListElement.Value);
                                if (!string.IsNullOrEmpty(breifListElement.Value))
                                {
                                    var lev1 = breifListElement.Value.Split(",");
                                    foreach (var a in lev1)
                                    {
                                        var lev2 = a.Split("@");
                                        var mem = GetLangMemberInfo(lev2[0].Trim(), lev2[1].Trim());
                                        ForeseeData res = new ForeseeData();
                                        res.AccountID = lev2[0];
                                        res.Name = mem.name;
                                        res.DeptID = lev2[1];
                                        res.DeptName = mem.deptName;
                                        list.Add(res);
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("<BreifList> tag not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

            }

            return list;
        }

        public ForeseeData ViewNextSignerBeforeSubmit(string accountID, string diagramID)
        {
            ForeseeData res = null;
            try
            {
                var member = GetMemberInfo(accountID);
                if (member != null)
                {

                    var bpmUrl = _configuration["BPMLocation"] ?? "";
                    var bpmProUrl = _configuration["BPMProLocation"] ?? "";
                    var body = ForeseeReq.ForeseeNextApproveBeforeSubmitFormBody(accountID, member.job.deptID, diagramID, bpmProUrl);
                    var content = Post2Server(body, bpmUrl + "NT_ApiService.aspx");
                    if (content != null)
                    {
                        ForeseeRes foreRes = JsonConvert.DeserializeObject<ForeseeRes>(content);
                        if (foreRes != null && foreRes.getCrossOriginUrl != null && foreRes.getCrossOriginUrl.successful)
                        {
                            string xmlData = foreRes!.getCrossOriginUrl!.result;
                            XDocument doc = XDocument.Parse(xmlData);
                            // Find the <BreifList> element within <Setting>
                            //回傳資料只有中文字
                            XElement breifListElement = doc.Element("Setting")?.Element("BreifList");

                            if (breifListElement != null)
                            {
                                Console.WriteLine("Found <BreifList> tag!");
                                Console.WriteLine(breifListElement.Value);
                                if (!string.IsNullOrEmpty(breifListElement.Value))
                                {
                                    var lev1 = breifListElement.Value.Split(",");
                                    foreach (var a in lev1)
                                    {
                                        var lev2 = a.Split("@");
                                        var mem = GetLangMemberInfo(lev2[0].Trim(), lev2[1].Trim());
                                        res = new ForeseeData();
                                        res.AccountID = lev2[0];
                                        res.Name = mem.name;
                                        res.DeptID = lev2[1];
                                        res.DeptName = mem.deptName;
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("<BreifList> tag not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

            }

            return res;
        }

        public ForeseeData ViewNextSigner(string requisitionID, string accountID)
        {
            ForeseeData res = null;
            try
            {
                var member = GetMemberInfo(accountID);
                if (member != null)
                {
                    string processID = "";
                    var contentProcess = GetContentProcess(requisitionID);
                    if (contentProcess != null && contentProcess.getContentProcess != null && contentProcess.getContentProcess.data.Count > 0)
                    {
                        var cp = contentProcess.getContentProcess.data[0];
                        if (cp != null)
                        {
                            processID = cp.processID;

                        }
                    }
                    var bpmUrl = _configuration["BPMLocation"] ?? "";
                    var bpmProUrl = _configuration["BPMProLocation"] ?? "";
                    var body = ForeseeReq.ForeseeNextBody(requisitionID, accountID, member.job.deptID, processID, bpmProUrl);
                    var content = Post2Server(body, bpmUrl + "NT_ApiService.aspx");
                    if (content != null)
                    {
                        ForeseeRes foreRes = JsonConvert.DeserializeObject<ForeseeRes>(content);
                        if (foreRes != null && foreRes.getCrossOriginUrl != null && foreRes.getCrossOriginUrl.successful)
                        {
                            string xmlData = foreRes!.getCrossOriginUrl!.result;
                            XDocument doc = XDocument.Parse(xmlData);
                            // Find the <BreifList> element within <Setting>
                            //回傳資料只有中文字
                            XElement breifListElement = doc.Element("Setting")?.Element("BreifList");

                            if (breifListElement != null)
                            {
                                Console.WriteLine("Found <BreifList> tag!");
                                Console.WriteLine(breifListElement.Value);
                                if (!string.IsNullOrEmpty(breifListElement.Value) && !(breifListElement.Value.Contains("No More Next Approver") || breifListElement.Value.Contains(("已無下一步簽核人"))))
                                {
                                    var lev1 = breifListElement.Value.Split(",");
                                    foreach (var a in lev1)
                                    {
                                        var lev2 = a.Split("@");                                        
                                        res = new ForeseeData();
                                        res.AccountID = accountID;
                                        res.Name = lev2[0];
                                        res.DeptID = member.job.deptID;
                                        res.DeptName = lev2[1];
                                    }
                                }                                    
                            }
                            else
                            {
                                Console.WriteLine("<BreifList> tag not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

            }

            return res;
        }

        public IList<ForeseeData> Foresee(string accountID, string diagramID)
        {
            IList<ForeseeData> list = new List<ForeseeData>();
            try
            {
                var member = GetMemberInfo(accountID);
                if (member != null)
                {
                    var bpmUrl = _configuration["BPMLocation"] ?? "";
                    var bpmProUrl = _configuration["BPMProLocation"] ?? "";
                    var body = ForeseeReq.ForeseeBody(accountID, member.job.deptID, diagramID, bpmProUrl);
                    var content = Post2Server(body, bpmUrl + "NT_ApiService.aspx");
                    if (content != null)
                    {
                        ForeseeRes foreRes = JsonConvert.DeserializeObject<ForeseeRes>(content);
                        if (foreRes != null && foreRes.getCrossOriginUrl != null && foreRes.getCrossOriginUrl.successful)
                        {
                            string xmlData = foreRes!.getCrossOriginUrl!.result;
                            //                            string xmlContent = @"<?xml version=""1.0"" encoding=""utf-8""?>
                            //<Setting>
                            //    <BreifList>H23340@sa01, H66261@sa01</BreifList>
                            //    <RequisitionID>dd77fe19-e462-4108-b8aa-25eb718045d6</RequisitionID>
                            //</Setting>";

                            XDocument doc = XDocument.Parse(xmlData);
                            // Find the <BreifList> element within <Setting>
                            XElement breifListElement = doc.Element("Setting")?.Element("BreifList");

                            if (breifListElement != null)
                            {
                                Console.WriteLine("Found <BreifList> tag!");
                                Console.WriteLine(breifListElement.Value);
                                if (!string.IsNullOrEmpty(breifListElement.Value))
                                {
                                    var lev1 = breifListElement.Value.Split(",");
                                    foreach (var a in lev1)
                                    {
                                        var lev2 = a.Split("@");
                                        var mem = GetLangMemberInfo(lev2[0].Trim(), lev2[1].Trim());
                                        ForeseeData d = new ForeseeData();
                                        d.AccountID = lev2[0];
                                        d.Name = mem.name;
                                        d.DeptID = lev2[1];
                                        d.DeptName = mem.deptName;
                                        list.Add(d);
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("<BreifList> tag not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

            }

            return list;
        }


        /// <summary>
        /// 查詢關卡簽核人資料 姓名 與 部門
        /// </summary>
        /// <param name="accountID">簽核人帳號</param>
        /// <param name="deptID">簽核人部門代碼</param>
        /// <returns></returns>
        private ForeseeMemberData GetLangMemberInfo(string accountID, string deptID)
        {
            ForeseeMemberData data = null;
            try
            {
                var body = ForeseeReq.ForeseeMemberBody(accountID, deptID);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_DataService.aspx");
                if (content != null)
                {
                    ForeseeMemberInfo foreRes = JsonConvert.DeserializeObject<ForeseeMemberInfo>(content);
                    if (foreRes != null & foreRes.getLang_MemberInfo != null)
                    {
                        var resData = foreRes.getLang_MemberInfo.data;
                        if (resData != null && resData.Count > 0)
                        {
                            var name = resData[0].column1;
                            var depts = resData[0].dept;
                            if (depts != null && depts.Count > 0)
                            {
                                var deptName = depts[0].column1;
                                data = new ForeseeMemberData();
                                data.name = name;
                                data.deptName = deptName;
                            }

                        }

                    }

                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
            }
            return data;
        }

        public LoadUIRes LoadUIData(string accountID, string requisitionID, string identify)
        {
            LoadUIRes res = null;
            try
            {
                string processID = "";
                ContentProcess processData = this.GetContentProcess(requisitionID);

                if (processData != null)
                {
                    var uiData = processData.getContentProcess;

                    if (uiData != null && uiData.successful && uiData.data.Count > 0)
                    {
                        var uiRes = uiData.data[0];
                        processID = uiRes.processID;
                    }
                    else
                    {
                        var processList = GetProcessList(identify);
                        var p = processList.Count > 0 ? processList[0] : null;
                        processID = p.ProcessID;
                    }
                }
                else
                {
                    var processList = GetProcessList(identify);
                    var p = processList.Count > 0 ? processList[0] : null;
                    processID = p.ProcessID;

                }
                //this.GetBpmDiagramInfo
                var memberInfo = GetMemberInfo(accountID);
                var diagramInfo = GetBpmDiagramInfo(identify);

                var body = BpmInfoReq.LoadUIDataReq(requisitionID, identify, diagramInfo.diagramID, processID, memberInfo.companyID);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<LoadUIRes>(content);
                    Console.WriteLine("res........");

                }
            }
            catch (Exception ex)
            {
                res = null;
                _logger.LogError(ex, ex.Message);
            }
            //  var body = BpmInfoReq.LoadUIDataReq(requisitionID);
            return res;
        }


        public FormMasterData GetFormMasterData(string requisitionID, string identify)
        {
            FormMasterData res = null;
            try
            {
                var body = BpmInfoReq.GetFormMasterReq(requisitionID, identify);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = this.Post2Server(body, bpmUrl + "NT_DataService.aspx");
                if (content != null)
                {
                    res = new FormMasterData();
                    res = JsonConvert.DeserializeObject<FormMasterData>(content);
                    if (res != null && !res.getBpmFormMaster.successful)
                    {
                        res = null;
                    }
                }
                Console.WriteLine(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                _logger.LogError(ex, ex.Message);
                res = null;
            }
            return res;
        }

        public ApiModels.Diagram.DiagramDatum GetDiagramData(string accountID, string applicantDept, string identify)
        {
            ApiModels.Diagram.DiagramDatum data = null;
            try
            {
                var body = BpmInfoReq.GetDiagramIDReq(accountID, applicantDept, identify);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = this.Post2Server(body, bpmUrl + "NT_DataService.aspx");
                if (content != null)
                {
                    DiagramInfo res = JsonConvert.DeserializeObject<DiagramInfo>(content);
                    if (res != null && res.getDiagramID.successful)
                    {
                        var diagramID = res.getDiagramID;
                        var diagramData = diagramID.data;
                        if (diagramData != null && diagramData.Count > 0)
                        {
                            data = diagramData[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                _logger.LogError(ex, ex.Message);
                data = null;
            }
            return data;
        }

        public Child GetRollbackAccountInfo(string accountID, string rollbackApprover, string requisitionID)
        {
            Child selectRollbackAccount = null;
            try
            {
                var rollbackOrgList = GetRolebackOrgList(requisitionID, accountID);
                if (rollbackOrgList != null && rollbackOrgList.Count > 0)
                {
                    //RollbackAgentList = new List<SelectListItem>();
                    var rollbackApproverInfo = string.IsNullOrEmpty(rollbackApprover) ? new List<string>() : rollbackApprover.Split("_").ToList();
                    var toProcessID = rollbackApproverInfo[0];
                    var toApproverID = rollbackApproverInfo[1];
                    foreach (var a in rollbackOrgList)
                    {
                        if (a.child != null && a.child.Count > 0)
                        {
                            var a1 = a.child.Where(x => x.approverID == toApproverID && x.processID == toProcessID).ToList();
                            selectRollbackAccount = (a1 != null && a1.Count > 0) ? a1.Select(x => x).ToList().FirstOrDefault() : null;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
            }
            return selectRollbackAccount;

        }
        public IList<BpmHistoryData> GetBpmSignedHistory(string requisitionID)
        {
            IList<BpmHistoryData> res = new List<BpmHistoryData>();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                var body = "{\"requisitionID\":\"" + requisitionID + "\",\"dataType\":5}";
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    res = JsonConvert.DeserializeObject<List<BpmHistoryData>>(content);
                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="ownerID"></param>
        /// <param name="searchStr"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public OrgInfo GetOrgList(string accountID, string ownerID, string searchStr = "", int page = 1, int pageSize = 10)
        {
            OrgInfo res = null;
            try
            {
                var body = OrgReq.orgReqBody(accountID, ownerID, searchStr, page, pageSize);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = GetFromServer(body, bpmUrl + "NT_ApiService.aspx");

                if (!string.IsNullOrEmpty(content))
                {
                    res = JsonConvert.DeserializeObject<OrgInfo>(content);
                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return res;
        }



        public object GetApplicantStartRenderdataBpmInfo(string accountID, string requisitionID, string identify)
        {
            object o = null;
            try
            {
                var systemInfo = GetBaseInfo();
                var memberInfo = GetMemberInfo(accountID);
                var diagramInfo = GetBpmDiagramInfo(identify);
                var diagramData = GetDiagramData(memberInfo.accountID, memberInfo.job.deptID, identify);
                o = new OASWeb.ApiModels.FlowStart.Bpm()
                {
                    refill = 0,
                    identify = diagramInfo.identify,
                    diagramID = diagramInfo.diagramID,
                    processID = diagramData.name[0].processID,
                    processName = diagramData.name[0].processName,
                    displayName = diagramInfo.diagramName,
                    diagramName = "",
                    pmisTmpID = "",
                    filler = "",
                    serialID = "(送出後取號)",
                    applicantDateTime = "(送出後寫入)",
                    priority = "2",
                    @class = "BPM",
                    project = "BPMPro",
                    requisitionID = requisitionID,
                    originalRequisitionID = "",
                    oldFormRequisitionID = "",
                    applicantDept = memberInfo.job.deptID,
                    fillerType = 1,
                    applicantDeptName = memberInfo.job.deptName,
                    applicantID = memberInfo.accountID,
                    applicantName = memberInfo.accountName,
                    fillerID = memberInfo.accountID,
                    fillerName = memberInfo.accountName,
                    draftFlag = 1,
                    projectCode = "",
                    isMode = "Applicant",
                    baseUrl = systemInfo.Base_IP,// "http://172.16.123.172:82/BPMPro/",
                    companyID = memberInfo.companyID,
                    loginAccountID = memberInfo.accountID,
                    loginMemberName = memberInfo.accountName,
                    loginDeptName = memberInfo.job.deptName,
                    loginDept = memberInfo.job.deptID,
                    loginTitleGrade = memberInfo.job.grade,
                    loginTitleID = memberInfo.job.titleID,
                    loginTitleName = memberInfo.job.titleName,
                    loginCompanyID = memberInfo.companyID
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return o;
        }

        public object GetFlowApproveRenderdataBpmInfo(string accountID, string requisitionID, string identify)
        {
            object o = null;
            try
            {
                var baseUrl = GetBaseInfo();//  _configuration["BPMLocation"] ?? "";
                var memberInfo = GetMemberInfo(accountID);
                var diagramInfo = GetBpmDiagramInfo(identify);
                var contentProcess = GetContentProcess(requisitionID);
                var formMaster = GetFormMasterData(requisitionID, identify);
                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                var processName = "";
                var processID = "";
                if (contentProcess.getContentProcess != null)
                {
                    var currentProcess = contentProcess.getContentProcess.data[0];
                    processName = currentProcess.processName;
                    processID = currentProcess.processID;
                }


                o = new OASWeb.ApiModels.FlowStart.Bpm()
                {
                    identify = diagramInfo.identify,
                    diagramID = diagramInfo.diagramID,
                    processID = processID,
                    parentRequisition = "",
                    processName = processName,
                    displayName = diagramInfo.diagramName,
                    diagramName = "",
                    requisitionID = requisitionID,
                    @class = "BPM",
                    project = "BPMPro",
                    filler = "",
                    serialID = viewSysRequisition.SerialID,
                    applicantDateTime = string.Format("{0:yyyy-MM-dd HH:mm:ss}", formMaster.getBpmFormMaster.data[0].applicantDateTime),
                    priority = "2",
                    originalRequisitionID = "",
                    applicantDept = formMaster.getBpmFormMaster.data[0].applicantDept,// viewSysRequisition memberInfo.job.deptID,
                    applicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName,// memberInfo.job.deptName,
                    applicantID = formMaster.getBpmFormMaster.data[0].applicantID,// memberInfo.accountID,
                    applicantName = formMaster.getBpmFormMaster.data[0].applicantName,// memberInfo.accountName,
                    fillerID = formMaster.getBpmFormMaster.data[0].fillerID,
                    fillerName = formMaster.getBpmFormMaster.data[0].fillerName,
                    projectCode = "",
                    timezoneSVR = 0,
                    timeOffSet = 8,
                    status = 0,
                    isMode = "Approve",
                    baseUrl = baseUrl.Base_IP,//+ ":82/BPMPro/",
                    companyID = memberInfo.companyID,
                    sAutoCounter = 0,
                    draftFlag = 1,
                    approveSample = "0",
                    sampleList = new List<object>(),
                    childRequisitionID = requisitionID,
                    childDiagramID = diagramInfo.diagramID,
                    approverID = memberInfo.accountID,
                    approverDept = memberInfo.job.deptID,
                    approverDeptName = memberInfo.job.deptName,
                    approverName = memberInfo.accountName,
                    arrivalTime = string.Format("{0:yyyy-MM-dd HH:mm:ss}", viewSysRequisition.TimeStart),
                    originalApprover = " ",
                    originalApproverName = "",
                    timeLimit = viewSysRequisition.TimeLimit != null ? string.Format("{0:yyyy-MM-dd HH:mm:ss}", viewSysRequisition.TimeLimit) : "2999-12-31 00:00:00",
                    dynaAddType = 0,
                    dynamicApproverID = "",
                    dynamicApproverPrompt = "",
                    result = 0,
                    resultPrompt = "",
                    showAgent = "",
                    mAppApprove = 2,
                    signatureStamp = "",
                    signatureFilename = "",
                    comment = "",
                    approveTime = "",
                    draftMSG = "",
                    waitingStatus = 0,
                    rejectType = "1",
                    agreeType = "0",
                    signatureComment = null,
                    rejectWarnTxt = "駁回時必填簽核意見",
                    agreeWarnTxt = "同意時必填簽核意見",
                    checkAgree = false,
                    checkReject = false,
                    submitConfirmFlag = "1",
                    isSubmit = true,
                    submitted = false,
                    isVerification = false,
                    itemID = "",
                    loginAccountID = memberInfo.accountID,
                    loginMemberName = memberInfo.accountName,
                    loginDeptName = memberInfo.job.deptName,
                    loginDept = memberInfo.job.deptID,
                    loginTitleGrade = memberInfo.job.grade,
                    loginTitleID = memberInfo.job.titleID,
                    loginTitleName = memberInfo.job.titleName,
                    loginCompanyID = memberInfo.companyID
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

            }
            return o;
        }

        public DraftInfo GetDraftInfo(string requisitionID)
        {
            DraftInfo res = null;
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                var body = "{\"requisitionID\":\"" + requisitionID + "\",\"dataType\":13}";
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    res = JsonConvert.DeserializeObject<DraftInfo>(content);
                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;
        }




        #endregion 查詢相關功能

        #region Albert Prototype 自己使用的方法，Api 不提供使用
        public IList<FormViewModel> GetApplicantList(string accountID)
        {
            IList<FormViewModel> formViewModel = new List<FormViewModel>();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                ApplicantReq requestData = new ApplicantReq();
                ApiModels.GetApplicantList.Request requestContent = new ApiModels.GetApplicantList.Request();
                requestContent.parameters = new List<ApiModels.GetApplicantList.Parameter> { new ApiModels.GetApplicantList.Parameter() {
                 AccountID = accountID
            } };
                requestContent.renders = new List<ApiModels.GetApplicantList.Render> {
                new ApiModels.GetApplicantList.Render() {
              name="ApplicantFormRedirectUrlProcess",parameters=new ApiModels.GetApplicantList.RenderParameter{ linkName="applicantFormLink" }
            },
                new ApiModels.GetApplicantList.Render() {
            name="ChildModel",parameters=new ApiModels.GetApplicantList.RenderParameter{linkName="applicantFormLink", models=new List<Model>{
                new Model(){  parameters=new ModelParameter(),dynmDataParams=new DynmDataParams() }
            } }
            } };


                requestData.requests = new List<ApiModels.GetApplicantList.Request>() { requestContent };
                requestData.projects = new List<ApiModels.GetApplicantList.Project> {
                new ApiModels.GetApplicantList.Project() { system= "Nup",className= "Nup",projectName= "Portal",connection="NUP",isDefault=false },
            new ApiModels.GetApplicantList.Project() { system= "One.UI",className= "Nup",projectName= "Portal",connection="NUP",isDefault=false },
            new ApiModels.GetApplicantList.Project() { system= "One.Bpm",className= "Nup",projectName= "Portal",connection="FM7",isDefault=false }};

                var body = JsonConvert.SerializeObject(requestData);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    ApplicantRes resData = JsonConvert.DeserializeObject<ApplicantRes>(content);
                    if (resData != null)
                    {
                        var applicantLis = resData.getApplicantList;
                        if (applicantLis != null)
                        {
                            List<ApiModels.GetApplicantList.Datum> dataList = applicantLis.data;
                            formViewModel = dataList.Select(x => new FormViewModel
                            {
                                FolderGuid = x.folderGuid,
                                ApplicantFormLink = x.applicantFormLink,
                                DisplayName = x.displayName,
                                FolderName = x.folderName,
                                Identify = x.identify,
                                NewForm = x.NewForm.Select(p => new FormInfoViewModel
                                {
                                    Identify = p.identify
                                }).ToList()
                            }).ToList();
                        }
                    }
                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return formViewModel;
        }

        public IList<NextApproveViewModel> GetNextApproveList(string accountID, int page = 1, int pageSize = 10)
        {
            IList<NextApproveViewModel> list = new List<NextApproveViewModel>();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                ApiModels.NextApprove.ApproveReq requestData = new ApiModels.NextApprove.ApproveReq();
                requestData.dataType = 1;
                requestData.accountID = accountID;
                requestData.page = page;
                requestData.pageSize = pageSize;

                var body = JsonConvert.SerializeObject(requestData);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    List<ApiModels.NextApprove.ApproveRes> resData = JsonConvert.DeserializeObject<List<ApiModels.NextApprove.ApproveRes>>(content);
                    if (resData != null)
                    {
                        list = resData.Select(x => new NextApproveViewModel
                        {
                            ApplicantDateTime = x.ApplicantDateTime,
                            ApproverDept = x.ApproverDept,
                            ApproverDeptName = x.ApproverDeptName,
                            ApplicantID = x.ApplicantID,
                            ApplicantName = x.ApplicantName,
                            ApplicantDept = x.ApplicantDept,
                            ApplicantDeptName = x.ApplicantDeptName,
                            ApproverID = x.ApproverID,
                            ApproverName = x.ApproverName,
                            DiagramID = x.DiagramID,
                            DiagramName = x.DiagramName,
                            HrStatus = x.HrStatus,
                            RedirectURL = x.RedirectURL,
                            RequisitionID = x.RequisitionID,
                            SystemType = x.SystemType,
                            Identify = x.Identify,
                            SerialID = x.SerialID,
                            ProcessName = x.ProcessName
                        }).OrderByDescending(x => x.ApplicantDateTime).ToList();
                    }

                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return list;
        }

        private IList<RejectViewModel> GetRejectData(string accountID)
        {
            IList<RejectViewModel> rejectList = new List<RejectViewModel>();
            try
            {
                var applicantList = this.GetApplicantList(accountID);
                foreach (var applicant in applicantList)
                {
                    var folderGuid = applicant.FolderGuid;
                    var identify = applicant.Identify;
                    var guidRes = this.GetGuidData(identify, accountID);
                    var guidKey = "";
                    if (guidRes != null)
                    {
                        var searchData = guidRes!.insertAdvSearchApplicant;
                        var guidResult = searchData!.result;
                        guidKey = guidResult.guidKey;
                    }

                    var body = BpmInfoReq.GetRejectRequestData(guidKey);
                    var client = new RestClient();
                    var bpmUrl = _configuration["BPMLocation"] ?? "";
                    var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                    {
                        //JsonSerializer = NewtonsoftJsonSerializer.Default,
                        RequestFormat = DataFormat.Json
                    };

                    request.AddHeader("Content-Type", "application/json");
                    request.AddJsonBody(body);
                    //request.AddParameter("application/json", body, ParameterType.RequestBody);
                    RestResponse response = client.Execute(request);
                    Console.WriteLine(response.Content);

                    if (response != null && response.Content != null)
                    {
                        var content = response.Content;
                        RejectDataRes resData = JsonConvert.DeserializeObject<RejectDataRes>(content);
                        if (resData != null)
                        {
                            var searchContent = resData.getAdvSearchContent;
                            if (searchContent == null)
                            {
                                continue;
                            }
                            var searchData = searchContent.data;
                            if (searchData != null && searchData.Count > 0)
                            {
                                foreach (var d in searchData)
                                {
                                    RejectViewModel m = new RejectViewModel();
                                    m.applicantDeptName = d.applicantDeptName;
                                    m.applicantName = d.applicantName;
                                    m.applicantDateTime = d.applicantDateTime;
                                    m.fillerName = d.fillerName;

                                    m.requisitionID = d.requisitionID;

                                    m.serialID = d.serialID.Replace("\n", "");
                                    var bpmDiagram = GetBpmDiagramInfo(identify);
                                    var diagramID = bpmDiagram.diagramID;
                                    m.diagramID = diagramID;
                                    m.diagramName = bpmDiagram.diagramName;
                                    //var bpmIdentify = GetBpmIdentify(folderGuid, accountID);
                                    m.systemType = folderGuid;// bpmIdentify.folderName;
                                    m.redirectURL = GetBpmRedirectUrl(d.requisitionID);
                                    m.identify = identify;
                                    rejectList.Add(m);
                                }
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return rejectList;
        }

        private List<ApproveDataViewModel> GetApprovedDataList(string accountID, int page = 1, int pageSize = 10)
        {

            List<ApproveDataViewModel> resDataList = new List<ApproveDataViewModel>();
            try
            {
                var applicantList = this.GetApplicantList(accountID);
                foreach (var f in applicantList)
                {
                    var identify = f.Identify;
                    var folderName = f.FolderName;
                    var folderGuid = f.FolderGuid;
                    f.NewForm = f.NewForm.Select(p => new FormInfoViewModel
                    {
                        Identify = p.Identify
                    }).ToList();
                    var diagramInfo = GetBpmDiagramInfo(identify);
                    var jsonData = BpmInfoReq.GetSignedListSearch(accountID, identify, page, pageSize);
                    var bpmUrl = _configuration["BPMLocation"] ?? "";
                    jsonData = Post2Server(jsonData, bpmUrl + "NT_DataService.aspx");
                    if (!string.IsNullOrEmpty(jsonData))
                    {

                        var approveData = JsonConvert.DeserializeObject<OASWeb.ApiModels.ApproveList.ApproveDataRes>(jsonData);
                        if (approveData != null)
                        {
                            var signedListFormSearch = approveData.getSignedListFormSearch;
                            if (signedListFormSearch == null)
                            {
                                continue;
                            }
                            var searchDataList = signedListFormSearch.data;
                            if (searchDataList != null && searchDataList.Count > 0)
                            {
                                foreach (var d in searchDataList)
                                {
                                    ApproveDataViewModel m = new ApproveDataViewModel();
                                    m.identify = identify;
                                    m.diagramID = diagramInfo.diagramID;
                                    m.diagramName = diagramInfo.diagramName;
                                    m.applicantDeptName = d.applicantDeptName;
                                    m.formSubject = d.formSubject;
                                    m.signedProcessName = d.signedProcessName;
                                    m.applicantName = d.applicantName;
                                    m.approveTime = d.approveTime;
                                    m.arrivalTime = d.arrivalTime;
                                    m.fileCounts = d.fileCounts;
                                    m.requisitionID = d.requisitionID;
                                    m.resultPrompt = d.resultPrompt;
                                    m.serialID = d.serialID;
                                    m.totalCount = d.totalCount;
                                    var dataStatus = d.currentStatus;
                                    if (dataStatus != null)
                                    {
                                        m.currentStatus = dataStatus.Select(x => new ApproveDataViewModel.CurrentStatus
                                        {
                                            approverName = x.approverName,
                                            closer = x.closer,
                                            closeType = x.closeType,
                                            diagramID = x.diagramID,
                                            hostRequisition = x.hostRequisition,
                                            processID = x.processID,
                                            processName = x.processName,
                                            requisitionID = x.requisitionID,
                                            status = x.status

                                        }).ToList();
                                        //var bpmIdentify = GetBpmIdentify(folderGuid, accountID);
                                        m.systemType = folderGuid;// bpmIdentify.folderGuid;
                                        m.redirectURL = GetBpmRedirectUrl(d.requisitionID);
                                    }
                                    resDataList.Add(m);
                                }
                            }

                        }
                    }
                }
                resDataList = resDataList.OrderByDescending(x => x.approveTime).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return resDataList;
        }

        private IList<DraftViewModel> GetDraftList(string accountID, int page = 1, int pageSize = 10)
        {
            IList<DraftViewModel> draftList = new List<DraftViewModel>();
            DraftRes res = new DraftRes();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                var body = DraftReq.GetDraftListRequest(accountID, page, pageSize);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    res = JsonConvert.DeserializeObject<DraftRes>(content);
                    if (res != null)
                    {
                        var dataList = res.getDraftList.data;
                        if (dataList != null && dataList.Count > 0)
                        {
                            draftList = dataList.Select(x => new DraftViewModel
                            {
                                applicantFormLink = x.applicantFormLink,
                                displayName = x.displayName,
                                formSubject = x.formSubject,
                                formSubject1 = x.formSubject1,
                                identify = x.identify,
                                redirectURL = GetBpmRedirectUrl(x.requisitionID),
                                refill = x.refill,
                                requisitionID = x.requisitionID,
                                refill1 = x.refill1,
                                savedTime = x.savedTime,
                                uniqueID = x.uniqueID,
                                // systemType = GetBpmIdentify(GetGuidData(x.identify, accountID)!.insertAdvSearchApplicant!.result!.guidKey, accountID)!.folderName
                            }).ToList();
                            foreach (var x in draftList)
                            {
                                var applicantList = GetApplicantList(accountID);
                                if (applicantList != null && applicantList.Count > 0)
                                {
                                    if (applicantList.Where(k => k.Identify == x.identify).FirstOrDefault() != null)
                                    {
                                        if (applicantList.Where(k => k.Identify == x.identify).FirstOrDefault() != null)
                                        {
                                            x.systemType = applicantList.Where(k => k.Identify == x.identify).FirstOrDefault()!.FolderGuid;
                                            x.systemName = applicantList.Where(k => k.Identify == x.identify).FirstOrDefault()!.FolderName;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return draftList;
        }

        public IList<FormViewModel> GetClosedListForm(ClosedFormReq req)
        {
            IList<FormViewModel> formViewModel = new List<FormViewModel>();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                ApplicantReq requestData = new ApplicantReq();
                ApiModels.GetApplicantList.Request requestContent = new ApiModels.GetApplicantList.Request();
                requestContent.parameters = new List<ApiModels.GetApplicantList.Parameter> { new ApiModels.GetApplicantList.Parameter() {
                 AccountID = req.accountID
            } };
                requestContent.renders = new List<ApiModels.GetApplicantList.Render> {
                new ApiModels.GetApplicantList.Render() {
              name="ApplicantFormRedirectUrlProcess",parameters=new ApiModels.GetApplicantList.RenderParameter{ linkName="applicantFormLink" }
            },
                new ApiModels.GetApplicantList.Render() {
            name="ChildModel",parameters=new ApiModels.GetApplicantList.RenderParameter{linkName="applicantFormLink", models=new List<Model>{
                new Model(){  parameters=new ModelParameter(),dynmDataParams=new DynmDataParams() }
            } }
            } };


                requestData.requests = new List<ApiModels.GetApplicantList.Request>() { requestContent };
                requestData.projects = new List<ApiModels.GetApplicantList.Project> {
                new ApiModels.GetApplicantList.Project() { system= "Nup",className= "Nup",projectName= "Portal",connection="NUP",isDefault=false },
            new ApiModels.GetApplicantList.Project() { system= "One.UI",className= "Nup",projectName= "Portal",connection="NUP",isDefault=false },
            new ApiModels.GetApplicantList.Project() { system= "One.Bpm",className= "Nup",projectName= "Portal",connection="FM7",isDefault=false }};

                var body = JsonConvert.SerializeObject(requestData);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    ApplicantRes resData = JsonConvert.DeserializeObject<ApplicantRes>(content);
                    if (resData != null)
                    {
                        var applicantLis = resData.getApplicantList;
                        if (applicantLis != null)
                        {
                            List<ApiModels.GetApplicantList.Datum> dataList = applicantLis.data;
                            formViewModel = dataList.Select(x => new FormViewModel
                            {
                                FolderGuid = x.folderGuid,
                                ApplicantFormLink = x.applicantFormLink,
                                DisplayName = x.displayName,
                                FolderName = x.folderName,
                                Identify = x.identify,
                                NewForm = x.NewForm.Select(p => new FormInfoViewModel
                                {
                                    Identify = p.identify
                                }).ToList()
                            }).ToList();
                        }
                    }
                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return formViewModel;
        }

        public IList<ClosedFormViewModel> GetClosedFormList(ClosedFormReq req)
        {
            IList<ClosedFormViewModel> list = new List<ClosedFormViewModel>();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                ApiModels.NextApprove.ApproveReq requestData = new ApiModels.NextApprove.ApproveReq();
                requestData.dataType = 6;
                requestData.accountID = req.accountID;
                requestData.page = req.page == 0 ? 1 : req.page;
                requestData.pageSize = req.pageSize == 0 ? 10 : req.pageSize;

                var body = JsonConvert.SerializeObject(requestData);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    list = JsonConvert.DeserializeObject<List<ClosedFormViewModel>>(content);
                    if (list == null) { list = new List<ClosedFormViewModel>(); }
                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
                list = new List<ClosedFormViewModel>();
            }
            return list;
        }
        /// <summary>
        /// 取得處理中申請單資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private IList<ProcessDataViewModel> GetProcessDataList(string accountID, int page = 1, int pageSize = 10)
        {
            IList<ProcessDataViewModel> list = new List<ProcessDataViewModel>();
            try
            {
                ApiModels.NextApprove.ApproveReq requestData = new ApiModels.NextApprove.ApproveReq();
                requestData.dataType = 2;
                requestData.accountID = accountID;
                var body = JsonConvert.SerializeObject(requestData);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_BPM_DataService.aspx");
                if (content != null)
                {
                    list = JsonConvert.DeserializeObject<IList<ProcessDataViewModel>>(content);
                }
                else
                {
                    list = new List<ProcessDataViewModel>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return list;
        }

        public GuidRes GetGuidData(string identify, string accountID)
        {
            GuidRes res = new GuidRes();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_ApiService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                var guidKeyRequestStr = BpmInfoReq.GetGuidKey(identify);

                var body = guidKeyRequestStr;
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    res = JsonConvert.DeserializeObject<GuidRes>(content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return res;
        }

        public BpmInfoRes GetBpmInfo(string identify)
        {
            BpmInfoRes model = new BpmInfoRes();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");


                var body = BpmInfoReq.InfoRequestStr(identify);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    model = JsonConvert.DeserializeObject<BpmInfoRes>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return model;


        }


        public ContentProcess GetContentProcess(string requisitionID)
        {
            ContentProcess res = null;
            try
            {
                var contentProcessReq = BpmInfoReq.GetContentProcessReq(requisitionID);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(contentProcessReq, bpmUrl + "NT_DataService.aspx");
                string processID = "";
                string processName = "";
                if (content != null)
                {

                    res = JsonConvert.DeserializeObject<ContentProcess>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                res = null;

            }
            return res;
        }


        public IList<ProcessData> GetProcessList(string identify)
        {
            IList<ProcessData> res = new List<ProcessData>();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                var body = "{\"identify\":\"" + identify + "\",\"dataType\":12}";
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    res = JsonConvert.DeserializeObject<List<ProcessData>>(content);
                    Console.WriteLine(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;
        }


        public List<RollbackDatum> GetRolebackOrgList(string requisitionID, string accountID)
        {
            List<RollbackDatum> res = new List<RollbackDatum>(); ;
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                var body = OrgReq.getRollbackOrgBody(requisitionID, accountID);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    var roleback = JsonConvert.DeserializeObject<RollbackOrgInfo>(content);
                    if (roleback != null && roleback.getBpmRollbackList != null)
                    {
                        res = roleback.getBpmRollbackList.data;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;


        }

        public IList<SelectListItem> GetTransferAgentList(string requisitionID, string accountID, string searchStr = "")
        {
            IList<SelectListItem> transferAgentList = new List<SelectListItem>();
            try
            {
                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                var formMaster = GetFormMasterData(requisitionID, viewSysRequisition.Identify);
                var orgList = GetOrgList(accountID, formMaster.getBpmFormMaster.data[0].applicantID, searchStr, 1, 99999);
                if (orgList != null && orgList.NupSP_OrgSelector != null && orgList.NupSP_OrgSelector.result.Count > 0)
                {
                    transferAgentList = orgList.NupSP_OrgSelector.result.Select(x => new SelectListItem()
                    {
                        //Value = x.accountID + "@" + x.deptID,
                        Value = x.accountID + "@" + x.deptID,
                        Text = x.accountName + "(" + x.deptName + ")"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return transferAgentList;
        }

        public IList<SelectListItem> GetCandidateAgentList(string requisitionID, string accountID, string searchStr = "")
        {
            IList<SelectListItem> candidateAgentList = new List<SelectListItem>();
            try
            {
                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                var formMaster = GetFormMasterData(requisitionID, viewSysRequisition.Identify);
                var orgList = GetOrgList(accountID, formMaster.getBpmFormMaster.data[0].applicantID, searchStr, 1, 99999);
                if (orgList != null && orgList.NupSP_OrgSelector != null && orgList.NupSP_OrgSelector.result.Count > 0)
                {
                    candidateAgentList = orgList.NupSP_OrgSelector.result.Select(x => new SelectListItem()
                    {
                        Value = x.accountID,
                        Text = x.accountName + "(" + x.deptName + ")"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return candidateAgentList;
        }

        public IList<SelectListItem> GetRollbackAgentList(string requisitionID, string accountID)
        {
            List<SelectListItem> rollbackAgentList = new List<SelectListItem>();
            try
            {
                var rollbackOrgList = GetRolebackOrgList(requisitionID, accountID);
                if (rollbackOrgList != null && rollbackOrgList.Count > 0 && rollbackOrgList[0].child != null && rollbackOrgList[0].child.Count > 0)
                {
                    rollbackAgentList = new List<SelectListItem>();
                    foreach (var a in rollbackOrgList)
                    {
                        var a1 = a.child.Select(x => new SelectListItem()
                        {
                            Value = a.processID + "_" + x.approverID,
                            Text = a.processName + " " + x.approverName + "(" + x.approverDept + ")"
                        }).ToList();
                        rollbackAgentList.AddRange(a1);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return rollbackAgentList;
        }

        #endregion Albert Prototype 自己使用的方法，Api 不提供使用


        #region 流程處理區塊

        public FlowStartRes FlowStart(FlowStartReq req)
        {
            FlowStartRes res = new FlowStartRes();
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_NTFB_FlowStart.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                var body = JsonConvert.SerializeObject(req);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    res = JsonConvert.DeserializeObject<FlowStartRes>(content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

            }
            return res;
        }
        public SaveDraftRes SaveDraft(string accountID, string requisitionID, string identify, string renderData, string comment)
        {
            SaveDraftRes res = new SaveDraftRes();
            try
            {
                var memberInfo = GetMemberInfo(accountID);
                var diagramInfo = GetBpmDiagramInfo(identify);
                var formMaster = GetFormMasterData(requisitionID, identify);
                var diagramData = GetDiagramData(memberInfo.accountID, memberInfo.job.deptID, identify);
                var formViewModels = GetApplicantList(memberInfo.accountID);
                var form = formViewModels.Where(x => x.Identify == identify).FirstOrDefault();
                var bpmProfileRes = GetUIBpmProfle(identify);
                var uiData = LoadUIData(memberInfo.accountID, requisitionID, identify);

                SaveDraftInfo requestModel = new SaveDraftInfo();
                requestModel.Project = "BPMPro";
                requestModel.ProjectName = "BPM_BPMPro";
                requestModel.ApproverDept = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].applicantDept : memberInfo.job.deptID;
                requestModel.ApplicantID = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].applicantID : memberInfo.accountID;
                requestModel.ApproveInfo = new ApiModels.Draft.ApproveInfo
                {
                    comment = comment ?? ""

                };
                requestModel.AccountID = memberInfo.accountID;
                requestModel.ApproverID = memberInfo.accountID;
                requestModel.AutoCounter = 0;
                requestModel.BPMProfileUniqueID = bpmProfileRes.DisplayName;
                requestModel.ChildRequisition = "";
                requestModel.DiagramID = diagramInfo.diagramID;
                requestModel.RenderData = renderData;
                requestModel.Identify = identify;
                requestModel.IsApiCallFunc = true;
                requestModel.UserLang = "zh-tw";
                requestModel.UniqueID = uiData.loadUIData.result.uniqueID;
                requestModel.Result = 0;
                requestModel.RequisitionID = requisitionID;
                requestModel.RenderDataDiff = new List<object>();
                requestModel.ProcessID = diagramData.name[0].processID;
                requestModel.OriginalRequisitionID = "";
                requestModel.OriginalApprover = "";
                requestModel.FormInfo = new ApiModels.Draft.FormInfo
                {
                    fillerID = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].fillerID : memberInfo.accountID,
                    fillerName = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].fillerName : memberInfo.accountName,
                    applicantDept = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].applicantDept : memberInfo.job.deptID,
                    applicantDeptName = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].applicantDeptName : memberInfo.job.deptName,
                    diagramID = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].diagramID : diagramInfo.diagramID,
                    applicantID = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].applicantID : memberInfo.accountID,
                    applicantName = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].applicantName : memberInfo.accountName,
                    draftFlag = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].draftFlag : 1,
                    priority = formMaster.getBpmFormMaster.data.Count > 0 ? "" + formMaster.getBpmFormMaster.data[0].priority : "2"

                };
                requestModel.FillerID = formMaster.getBpmFormMaster.data.Count > 0 ? formMaster.getBpmFormMaster.data[0].fillerID : memberInfo.accountID;
                requestModel.Class = "BPM";
                requestModel.DynamicApproverID = "";
                requestModel.DynaAddType = 0;
                requestModel.DraftFlag = 1;
                requestModel.DiagramID = diagramInfo.diagramID;
                var body = JsonConvert.SerializeObject(requestModel);
                string reqStr = @"{
    ""requests"": [
      {
        ""system"": ""One.Bpm"",
        ""model"": ""FlowExec"",
        ""parameters"": [ ";
                reqStr += body;

                reqStr += @" ],
        ""ParentUniqueID"": null,
        ""isReSend"": false,
        ""type"": ""api""
      }
    ],
    ""projects"": [
      {
        ""system"": ""Nup"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.UI"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      },
      {
        ""system"": ""Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      }
    ],
    ""loginID"": null,
    ""offer"": ""MTcwMzU4MTkwMw==""
  }";
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(reqStr, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<SaveDraftRes>(content);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return res;
        }

        public RemoveDraftInfo RemoveDraft(string accountID, int uniqueID)
        {
            RemoveDraftInfo res = new RemoveDraftInfo();
            try
            {
                var body = DraftReq.RemoveDraft(accountID, uniqueID);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = this.Post2Server(body, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<RemoveDraftInfo>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                _logger.LogError(ex, ex.Message);
                res = null;
            }
            return res;
        }

        public ApplicantFormRes ApplicantStart(string accountID, string requisitionID, string identify, string renderData)
        {
            ApplicantFormRes res = new ApplicantFormRes();
            try
            {
                var memberInfo = GetMemberInfo(accountID);
                var formViewModels = GetApplicantList(memberInfo.accountID);
                var form = formViewModels.Where(x => x.Identify == identify).FirstOrDefault();
                var bpmProfileRes = GetUIBpmProfle(form.Identify);
                StageUIRes uiSchemaRes = GetBpmFormUISchemaData(bpmProfileRes.UiUniqueID);
                var diagramData = GetDiagramData(memberInfo.accountID, memberInfo.job.deptID, identify);
                var diagramInfo = GetBpmDiagramInfo(form.Identify);
                var uiData = LoadUIData(memberInfo.accountID, requisitionID, identify);
                if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
                {
                    var result = uiData.loadUIData.result;
                    var processFieldControl = result.processFieldControl;

                }
                ApplicantForm startFlowReq = new ApplicantForm();
                startFlowReq.requests = new List<ApiModels.FlowStart.Request>() { new ApiModels.FlowStart.Request() {
                parameters=new List<ApiModels.FlowStart.Parameter>(){
                new ApiModels.FlowStart.Parameter(){
                        Identify=identify,
                        RequisitionID=requisitionID,
                        ProcessID= diagramData.name[0].processID,
                        ApproverID= memberInfo.accountID,
                    OriginalApprover ="",
                        ApplicantID= memberInfo.accountID,
                        ApproverDept=memberInfo.job.deptID,
                        DiagramID=diagramInfo.diagramID,
                        AutoCounter=0,
                        ChildRequisition="",
                        Result=0,
                        DynamicApproverID="",
                        DynaAddType=0,
                    DraftFlag=0,
                        FillerID=memberInfo.accountID,
                        OriginalRequisitionID="",
                        ApproveInfo=new ApiModels.FlowStart.ApproveInfo(),
                        RenderData=renderData,
                        UniqueID = uiData.loadUIData.result.uniqueID,
                        FormInfo=new ApiModels.FlowStart.FormInfo(){
                                fillerID = memberInfo.accountID,
                                fillerName =memberInfo.accountName,
                                applicantDept = memberInfo.job.deptID,
                                applicantDeptName =memberInfo.job.deptName,
                                diagramID = diagramInfo.diagramID,
                                applicantID =memberInfo.accountID,
                                applicantName = memberInfo.accountName,
                                draftFlag = 0,
                                priority = "2",
                        },
                        BPMProfileUniqueID=bpmProfileRes.DisplayName,
                        AccountID =memberInfo.accountID,
                        RenderDataDiff=new List<object>(),

                        }
                }
            } };

                var body = JsonConvert.SerializeObject(startFlowReq);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApplicantFormRes>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                _logger.LogError(ex, ex.Message);
                res = null;

            }
            return res;
        }

        public ApproveSimpleRes FlowApproveSimple(ApproveSimpleReq req)
        {
            ApproveSimpleRes res = null;
            try
            {
                var body = JsonConvert.SerializeObject(req);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_NTFB_FlowApprove.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApproveSimpleRes>(content);
                    Console.WriteLine("" + res);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("" + ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return res;
        }
        /// <summary>
        /// 表單撤回
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>      
        /// <param name="remark"></param>
        /// <returns></returns>
        public WithdrawRes Withdraw(string accountID, string requisitionID, string remark)
        {
            WithdrawRes res = new WithdrawRes();
            try
            {
                var memberInfo = GetMemberInfo(accountID);
                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                //還沒送出申請的單
                var identify = viewSysRequisition.Identify;
                var formMaster = GetFormMasterData(requisitionID, identify);
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_ApiService.aspx", Method.Post)
                {
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                var body = WithdrawReq.reqBody(accountID, memberInfo.job.deptID, requisitionID, identify, formMaster.getBpmFormMaster.data[0].fillerID, remark);
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    res = JsonConvert.DeserializeObject<WithdrawRes>(content);
                    Console.WriteLine(res);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;
        }

        public ApiModels.Flow.ApproveRes FlowApprove(ApiModels.Flow.ApproveReq req)
        {
            ApiModels.Flow.ApproveRes res = new ApiModels.Flow.ApproveRes();
            try
            {
                var body = JsonConvert.SerializeObject(req);
                string reqStr = @"{
    ""requests"": [
      {
        ""system"": ""One.Bpm"",
        ""model"": ""FlowExec"",
        ""parameters"": [ ";
                reqStr += body;

                reqStr += @" ],
        ""ParentUniqueID"": null,
        ""isReSend"": false,
        ""type"": ""api""
      }
    ],
    ""projects"": [
      {
        ""system"": ""Nup"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.UI"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      },
      {
        ""system"": ""Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      }
    ],
    ""loginID"": null,
    ""offer"": ""MTcwMzU4MTkwMw==""
  }";
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(reqStr, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApiModels.Flow.ApproveRes>(content);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;
        }
        public ApiModels.Flow.ApproveRes FlowApproveTransfer(string accountID, string transferAccountID, string requisitionID, string? comments, string renderData)
        {
            ApiModels.Flow.ApproveRes res = new ApiModels.Flow.ApproveRes();
            try
            {
                ApiModels.Flow.ApproveReq requestModel = new ApiModels.Flow.ApproveReq();

                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                var memberInfo = GetMemberInfo(accountID);
                var diagramInfo = GetBpmDiagramInfo(viewSysRequisition.Identify);
                var formMaster = GetFormMasterData(requisitionID, viewSysRequisition.Identify);
                var diagramData = GetDiagramData(memberInfo.accountID, memberInfo.job.deptID, viewSysRequisition.Identify);
                var formViewModels = GetApplicantList(memberInfo.accountID);
                var form = formViewModels.Where(x => x.Identify == viewSysRequisition.Identify).FirstOrDefault();
                var bpmProfileRes = GetUIBpmProfle(viewSysRequisition.Identify);
                SysRequisition requisitionInfo = GetRequisitionInfo(requisitionID);
                NextApproveInfo nextApprover = GetNextApproveInfo(requisitionID);
                var contentProcess = GetContentProcess(requisitionID);
                var uiData = LoadUIData(memberInfo.accountID, requisitionID, viewSysRequisition.Identify);
                NupSPOrgResult orgAgent = null;
                var orgList = GetOrgList(memberInfo.accountID, formMaster.getBpmFormMaster.data[0].applicantID, "", 1, 99999);
                if (orgList != null && orgList.NupSP_OrgSelector != null && orgList.NupSP_OrgSelector.result.Count > 0)
                {
                    orgAgent = orgList!.NupSP_OrgSelector!.result!.Where(x => (x.accountID + "@" + x.deptID) == transferAccountID).FirstOrDefault()!;

                }
                requestModel.Project = "BPMPro";
                requestModel.ProjectName = "BPM_BPMPro";
                requestModel.ApproverDept = memberInfo.job.deptID;
                requestModel.ApplicantID = formMaster.getBpmFormMaster.data[0].applicantID;
                requestModel.ApproveInfo = new ApiModels.Flow.ApproveInfo()
                {
                    comment = comments ?? "",
                    sAutoCounter = 0,
                    draftFlag = 0,
                    approveSample = "0",
                    sampleList = new List<object>(),
                    childRequisitionID = requisitionID,
                    childDiagramID = diagramData.diagramID,
                    approverID = memberInfo.accountID,
                    approverDept = memberInfo.job.deptID,
                    approverDeptName = memberInfo.job.deptName,
                    approverName = memberInfo.accountName,
                    arrivalTime = string.Format("{0:yyyy-MM-dd HH:mm:ss}", viewSysRequisition.TimeStart),
                    originalApprover = nextApprover != null ? nextApprover.originalApprover : "",
                    originalApproverName = "",
                    timeLimit = requisitionInfo.TimeLimit == null ? "2999-12-31 00:00:00" : string.Format("{0:yyyy-MM-dd HH:mm:ss}", requisitionInfo.TimeLimit),
                    dynaAddType = 4,
                    //    "dynamicApproverID": "E83690@sa01",
                    //"dynamicApproverPrompt": "林正旺(系統服務科)",
                    dynamicApproverID = orgAgent!.accountID + "@" + orgAgent.deptID,
                    dynamicApproverPrompt = orgAgent.accountName + "(" + orgAgent.deptName + ")",
                    result = 0,
                    resultPrompt = "代簽核",
                    showAgent = "",
                    mAppApprove = 2,
                    signatureStamp = "",
                    signatureFilename = "",
                    approveTime = "",
                    draftMSG = "",
                    waitingStatus = 0,
                    rejectType = "1",
                    agreeType = "0",
                    signatureComment = null,
                    rejectWarnTxt = "駁回時必填簽核意見",
                    agreeWarnTxt = "同意時必填簽核意見",
                    checkAgree = false,
                    checkReject = false,
                    submitConfirmFlag = "1",
                    isSubmit = true,
                    submitted = true,
                    isVerification = false,
                    itemID = "transfer"
                };
                requestModel.AccountID = accountID;
                requestModel.ApproverID = accountID;
                requestModel.AutoCounter = 0;
                requestModel.BPMProfileUniqueID = bpmProfileRes.DisplayName;
                requestModel.ChildRequisition = requisitionID;
                requestModel.DiagramID = diagramInfo.diagramID;
                requestModel.RenderData = renderData;

                requestModel.Identify = viewSysRequisition.Identify;
                requestModel.IsApiCallFunc = false;
                requestModel.UserLang = "zh-tw";
                requestModel.UniqueID = uiData.loadUIData.result.uniqueID;
                requestModel.Result = 0;
                requestModel.RequisitionID = requisitionID;
                requestModel.RenderDataDiff = new List<object>();
                requestModel.ProcessID = (contentProcess.getContentProcess != null ? contentProcess.getContentProcess.data[0].processID : "");
                requestModel.OriginalRequisitionID = "";
                requestModel.OriginalApprover = nextApprover == null ? "" : nextApprover.originalApprover;
                requestModel.FormInfo = new ApiModels.Flow.ApproveFormInfo
                {
                    fillerID = formMaster.getBpmFormMaster.data[0].fillerID,
                    fillerName = formMaster.getBpmFormMaster.data[0].fillerName,
                    applicantDept = formMaster.getBpmFormMaster.data[0].applicantDept,
                    applicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName,
                    diagramID = formMaster.getBpmFormMaster.data[0].diagramID,
                    applicantID = formMaster.getBpmFormMaster.data[0].applicantID,
                    applicantName = formMaster.getBpmFormMaster.data[0].applicantName,
                    draftFlag = formMaster.getBpmFormMaster.data[0].draftFlag,
                    priority = "" + formMaster.getBpmFormMaster.data[0].priority
                };
                requestModel.FillerID = formMaster.getBpmFormMaster.data[0].fillerID;
                requestModel.Class = "BPM";
                requestModel.DynamicApproverID = orgAgent!.accountID + "@" + orgAgent.deptID; //   "DynamicApproverID": "E83690@sa01",
                requestModel.DynaAddType = 4;
                requestModel.DraftFlag = 0;
                requestModel.DiagramID = diagramInfo.diagramID;



                var body = JsonConvert.SerializeObject(requestModel);
                string reqStr = @"{
    ""requests"": [
      {
        ""system"": ""One.Bpm"",
        ""model"": ""FlowExec"",
        ""parameters"": [ ";
                reqStr += body;

                reqStr += @" ],
        ""ParentUniqueID"": null,
        ""isReSend"": false,
        ""type"": ""api""
      }
    ],
    ""projects"": [
      {
        ""system"": ""Nup"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.UI"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      },
      {
        ""system"": ""Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      }
    ],
    ""loginID"": null,
    ""offer"": ""MTcwMzU4MTkwMw==""
  }";
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(reqStr, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApiModels.Flow.ApproveRes>(content);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;

        }
        public ApiModels.Flow.ApproveRes FlowReject2Previous(string accountID, string rollbackApprover, string requisitionID, string identify, string comment, string renderData)
        {
            ApiModels.Flow.ApproveRes res = new ApiModels.Flow.ApproveRes();
            try
            {
                var memberInfo = GetMemberInfo(accountID);
                var diagramInfo = GetBpmDiagramInfo(identify);
                var formMaster = GetFormMasterData(requisitionID, identify);
                var diagramData = GetDiagramData(memberInfo.accountID, memberInfo.job.deptID, identify);
                var formViewModels = GetApplicantList(memberInfo.accountID);
                var form = formViewModels.Where(x => x.Identify == identify).FirstOrDefault();
                var bpmProfileRes = GetUIBpmProfle(identify);
                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                var rollbackOrgList = GetRolebackOrgList(requisitionID, memberInfo.accountID);
                Child selectRollbackAccount = GetRollbackAccountInfo(memberInfo.accountID, rollbackApprover, requisitionID);

                var contentProcess = GetContentProcess(requisitionID);
                ApiModels.Process.ProcessDatum processData = new ApiModels.Process.ProcessDatum();
                if (contentProcess.getContentProcess != null)
                {
                    processData = contentProcess.getContentProcess.data[0];
                }
                var uiData = LoadUIData(memberInfo.accountID, requisitionID, identify);

                NextApproveInfo nextApprover = GetNextApproveInfo(requisitionID);
                ApiModels.Flow.ApproveReq requestModel = new ApiModels.Flow.ApproveReq();
                requestModel.Identify = identify;
                requestModel.RequisitionID = requisitionID;
                requestModel.AccountID = memberInfo.accountID;
                requestModel.ProcessID = processData.processID;
                requestModel.ApproverID = memberInfo.accountID;
                requestModel.OriginalApprover = " ";

                requestModel.ApplicantID = formMaster.getBpmFormMaster.data[0].applicantID;
                requestModel.UserLang = "zh-tw";
                requestModel.Class = "BPM";
                requestModel.ApproverDept = memberInfo.job.deptID;
                requestModel.DiagramID = diagramInfo.diagramID;
                requestModel.AutoCounter = 0;
                requestModel.ChildRequisition = requisitionID;
                requestModel.BPMProfileUniqueID = bpmProfileRes.DisplayName;
                requestModel.Result = 0;
                requestModel.DynaAddType = 7;
                requestModel.DynamicApproverID = selectRollbackAccount != null ? (selectRollbackAccount.processID + "_NTFM7Rollback_" + selectRollbackAccount.approverDept + "_NTFM7Rollback_" + selectRollbackAccount.approverID) : "";// "AplSlf02_NTFM7Rollback_sa01_NTFM7Rollback_H23340";
                requestModel.DraftFlag = 0;
                requestModel.FillerID = formMaster.getBpmFormMaster.data[0].fillerID;
                requestModel.OriginalRequisitionID = "";
                requestModel.Project = "BPMPro";
                requestModel.ProjectName = "BPM_BPMPro";
                requestModel.ApproveInfo = new ApiModels.Flow.ApproveInfo()
                {
                    comment = comment ?? "",
                    sAutoCounter = 0,
                    draftFlag = 0,
                    approveSample = "0",
                    sampleList = new List<object>(),
                    childRequisitionID = requisitionID,
                    childDiagramID = diagramData.diagramID,
                    approverID = memberInfo.accountID,
                    approverDept = memberInfo.job.deptID,
                    approverDeptName = memberInfo.job.deptName,
                    approverName = memberInfo.accountName,
                    arrivalTime = formatStringDateTime(nextApprover.timeStart),
                    originalApprover = nextApprover.originalApprover,
                    originalApproverName = "",
                    timeLimit = viewSysRequisition.TimeLimit != null ? string.Format("{0:yyyy-MM-dd HH:mm:ss}", viewSysRequisition.TimeLimit) : "2999-12-31 00:00:00",
                    dynaAddType = 7,
                    dynamicApproverID = selectRollbackAccount != null ? (selectRollbackAccount.processID + "_NTFM7Rollback_" + selectRollbackAccount.approverDept + "_NTFM7Rollback_" + selectRollbackAccount.approverID) : "",
                    dynamicApproverPrompt = selectRollbackAccount != null ? "undefined(" + selectRollbackAccount.approverName + ")" : "",
                    result = 0,
                    resultPrompt = "駁回至指定步驟",
                    showAgent = "",
                    mAppApprove = 2,
                    signatureStamp = "",
                    signatureFilename = "",
                    approveTime = "",
                    draftMSG = "",
                    waitingStatus = 0,
                    rejectType = "1",
                    agreeType = "0",
                    signatureComment = null,
                    rejectWarnTxt = "駁回時必填簽核意見",
                    agreeWarnTxt = "同意時必填簽核意見",
                    checkAgree = false,
                    checkReject = false,
                    submitConfirmFlag = "1",
                    isSubmit = true,
                    submitted = true,
                    isVerification = false,
                    itemID = "CustReject"
                };

                requestModel.RenderData = renderData;
                requestModel.IsApiCallFunc = true;
                requestModel.UniqueID = uiData.loadUIData.result.uniqueID;
                requestModel.RenderDataDiff = new List<object>();
                requestModel.FormInfo = new ApiModels.Flow.ApproveFormInfo
                {
                    fillerID = formMaster.getBpmFormMaster.data[0].fillerID,
                    fillerName = formMaster.getBpmFormMaster.data[0].fillerName,
                    applicantDept = formMaster.getBpmFormMaster.data[0].applicantDept,
                    applicantDeptName = formMaster.getBpmFormMaster.data[0].applicantDeptName,
                    diagramID = formMaster.getBpmFormMaster.data[0].diagramID,
                    applicantID = formMaster.getBpmFormMaster.data[0].applicantID,
                    applicantName = formMaster.getBpmFormMaster.data[0].applicantName,
                    draftFlag = formMaster.getBpmFormMaster.data[0].draftFlag,
                    priority = "" + formMaster.getBpmFormMaster.data[0].priority
                };
                var body = JsonConvert.SerializeObject(requestModel);
                string reqStr = @"{
    ""requests"": [
      {
        ""system"": ""One.Bpm"",
        ""model"": ""FlowExec"",
        ""parameters"": [ ";
                reqStr += body;

                reqStr += @" ],
        ""ParentUniqueID"": null,
        ""isReSend"": false,
        ""type"": ""api""
      }
    ],
    ""projects"": [
      {
        ""system"": ""Nup"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.UI"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      },
      {
        ""system"": ""Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      }
    ],
    ""loginID"": null,
    ""offer"": ""MTcwMzU4MTkwMw==""
  }";
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(reqStr, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApiModels.Flow.ApproveRes>(content);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;
        }

        public ApiModels.Flow.ApproveRes FlowReject2End(string accountID, string requisitionID, string identify, string comment, string renderData)
        {
            ApiModels.Flow.ApproveRes res = new ApiModels.Flow.ApproveRes();
            try
            {
                var memberInfo = GetMemberInfo(accountID);
                var diagramInfo = GetBpmDiagramInfo(identify);
                var formMaster = GetFormMasterData(requisitionID, identify);
                var formViewModels = GetApplicantList(memberInfo.accountID);
                var form = formViewModels.Where(x => x.Identify == identify).FirstOrDefault();
                var bpmProfileRes = GetUIBpmProfle(identify);
                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                var contentProcess = GetContentProcess(requisitionID);
                ApiModels.Process.ProcessDatum processData = new ApiModels.Process.ProcessDatum();
                if (contentProcess.getContentProcess != null)
                {
                    processData = contentProcess.getContentProcess.data[0];
                }
                var uiData = LoadUIData(memberInfo.accountID, requisitionID, identify);

                NextApproveInfo nextApprover = GetNextApproveInfo(requisitionID);

                ApiModels.Flow.ApproveReq requestModel = new ApiModels.Flow.ApproveReq();

                requestModel.Project = "BPMPro";
                requestModel.ProjectName = "BPM_BPMPro";
                requestModel.ApproverDept = nextApprover.approverDept;
                requestModel.ApplicantID = formMaster.getBpmFormMaster.data[0].applicantID;
                requestModel.ApproveInfo = new ApiModels.Flow.ApproveInfo
                {
                    comment = comment ?? "",
                    sAutoCounter = 0,
                    draftFlag = 0,
                    approveSample = "0",
                    sampleList = null,
                    childRequisitionID = viewSysRequisition.ChildRequisitionID,
                    childDiagramID = viewSysRequisition.ChildDiagramID,
                    approverID = nextApprover.approverID,
                    approverDept = nextApprover.approverDept,
                    approverDeptName = nextApprover.approveDeptName,
                    approverName = nextApprover.approverName,
                    arrivalTime = string.Format("{0:yyyy-MM-dd HH:mm:ss}", nextApprover.timeStart),
                    originalApprover = nextApprover.originalApprover,
                    originalApproverName = "",
                    timeLimit = viewSysRequisition.TimeLimit != null ? string.Format("{0:yyyy-MM-dd HH:mm:ss}", viewSysRequisition.TimeLimit) : "2999-12-31 00:00:00",
                    dynaAddType = 9,
                    dynamicApproverID = "",
                    dynamicApproverPrompt = "",
                    result = 0,
                    resultPrompt = "駁回結束",
                    showAgent = "",
                    mAppApprove = 2,
                    signatureStamp = "",
                    signatureFilename = "",
                    approveTime = "",
                    draftMSG = "",
                    waitingStatus = 0,
                    rejectType = "1",
                    agreeType = "0",
                    signatureComment = null,
                    rejectWarnTxt = "駁回時必填簽核意見",
                    agreeWarnTxt = "同意時必填簽核意見",
                    checkAgree = false,
                    checkReject = false,
                    submitConfirmFlag = "1",
                    isSubmit = true,
                    submitted = true,
                    isVerification = false,
                    itemID = "FAbort"
                };
                requestModel.AccountID = accountID;
                requestModel.ApproverID = accountID;
                requestModel.AutoCounter = 0;
                requestModel.BPMProfileUniqueID = bpmProfileRes.DisplayName;
                requestModel.ChildRequisition = requisitionID;
                requestModel.DiagramID = diagramInfo.diagramID;
                requestModel.RenderData = renderData;

                requestModel.Identify = identify;
                requestModel.IsApiCallFunc = true;
                requestModel.UserLang = "zh-tw";
                requestModel.UniqueID = uiData.loadUIData.result.uniqueID;
                requestModel.Result = 0;
                requestModel.RequisitionID = requisitionID;
                requestModel.RenderDataDiff = new List<object>();
                requestModel.ProcessID = nextApprover.processID;
                requestModel.OriginalRequisitionID = "";
                requestModel.OriginalApprover = "";
                requestModel.FormInfo = new ApiModels.Flow.ApproveFormInfo
                {
                    fillerID = formMaster.getBpmFormMaster.data[0].fillerID,
                    fillerName = formMaster.getBpmFormMaster.data[0].fillerName,
                    applicantDept = formMaster.getBpmFormMaster.data[0].applicantDept,
                    applicantDeptName = formMaster.getBpmFormMaster.data[0].applicantName,
                    diagramID = formMaster.getBpmFormMaster.data[0].diagramID,
                    applicantID = formMaster.getBpmFormMaster.data[0].applicantID,
                    applicantName = formMaster.getBpmFormMaster.data[0].applicantName,
                    draftFlag = formMaster.getBpmFormMaster.data[0].draftFlag,
                    priority = "" + formMaster.getBpmFormMaster.data[0].priority
                };
                requestModel.FillerID = formMaster.getBpmFormMaster.data[0].fillerID;
                requestModel.Class = "BPM";
                requestModel.DynamicApproverID = "";
                requestModel.DynaAddType = 9;
                requestModel.DraftFlag = 0;
                requestModel.DiagramID = diagramInfo.diagramID;
                var body = JsonConvert.SerializeObject(requestModel);
                string reqStr = @"{
    ""requests"": [
      {
        ""system"": ""One.Bpm"",
        ""model"": ""FlowExec"",
        ""parameters"": [ ";
                reqStr += body;

                reqStr += @" ],
        ""ParentUniqueID"": null,
        ""isReSend"": false,
        ""type"": ""api""
      }
    ],
    ""projects"": [
      {
        ""system"": ""Nup"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.UI"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""Nup"",
        ""isDefault"": false
      },
      {
        ""system"": ""One.Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      },
      {
        ""system"": ""Bpm"",
        ""className"": ""NUP"",
        ""projectName"": ""Portal"",
        ""connection"": ""FM7"",
        ""isDefault"": false
      }
    ],
    ""loginID"": null,
    ""offer"": ""MTcwMzU4MTkwMw==""
  }";
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(reqStr, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApiModels.Flow.ApproveRes>(content);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;

        }
        public AssignCandidateRes AssignCandidate(string accountID, string candidateApproverID, string requisitionID)
        {
            AssignCandidateRes res = null;
            try
            {
                AssignCanidateParameter requestModel = new AssignCanidateParameter();
                var memberInfo = GetMemberInfo(accountID);
                var viewSysRequisition = GetViewRequisitionInfo(requisitionID);
                var candidateApproverInfo = GetMemberInfo(candidateApproverID ?? "");
                var diagramInfo = GetBpmDiagramInfo(viewSysRequisition.Identify);
                var formMaster = GetFormMasterData(requisitionID, viewSysRequisition.Identify);
                var uiData = LoadUIData(memberInfo.accountID, requisitionID, viewSysRequisition.Identify);
                var maxCounter = GetCandidateListMaxCounter();
                var contentProcess = GetContentProcess(requisitionID);
                OASWeb.ApiModels.Process.ProcessDatum processData = null;
                if (contentProcess.getContentProcess != null)
                {
                    processData = contentProcess.getContentProcess.data[0];

                }
                NextApproveInfo nextApprover = GetNextApproveInfo(requisitionID);
                NupSPOrgResult orgAgent = null;
                var orgList = GetOrgList(memberInfo.accountID, formMaster.getBpmFormMaster.data[0].applicantID, "", 1, 99999);
                if (orgList != null && orgList.NupSP_OrgSelector != null && orgList.NupSP_OrgSelector.result.Count > 0)
                {
                    orgAgent = orgList!.NupSP_OrgSelector!.result!.Where(x => (x.accountID + "@" + x.deptID) == candidateApproverID + "@" + candidateApproverInfo.job.deptID).FirstOrDefault()!;
                }

                requestModel.types = "N";
                requestModel.Identify = diagramInfo.identify;
                requestModel.RequisitionID = requisitionID;
                requestModel.ProcessID = processData != null ? (processData.processID) : nextApprover.processID;// "AplSlf02";
                requestModel.ApproverID = memberInfo.accountID;
                requestModel.ApproverDept = memberInfo.job.deptID;// "sa01";
                requestModel.DynaAddType = 102;
                requestModel.DynamicApproverID = memberInfo.accountID + "_NTFM7Candidate_" + memberInfo.job.deptID + "_NTFM7Candidate_" + candidateApproverInfo.accountID + "_NTFM7Candidate_" + candidateApproverInfo.job.deptID;
                // "H23340_NTFM7Candidate_sa01_NTFM7Candidate_A35670_NTFM7Candidate_d0101";
                requestModel.Result = 0;
                requestModel.Comment = "執行向後加簽";
                requestModel.ResultPrompt = "[臨時加簽]-" + memberInfo.accountName + "(" + memberInfo.job.deptName + ") 向後加簽 " + candidateApproverInfo.accountName + " (" + candidateApproverInfo.job.deptName + ")";
                // "[臨時加簽]-于泳(系統服務科) 向後加簽 林冠汝 (安全行政科)";
                requestModel.cAutoCounter = maxCounter;
                requestModel.cSortOrder = 0;
                requestModel.cApproverID = candidateApproverInfo.accountID;// "A35670";
                requestModel.cApproverDept = candidateApproverInfo.job.deptID;// "d0101";
                requestModel.cProcessEntryCount = 1;
                requestModel.ProjectName = "BPM_BPMPro";
                requestModel.Class = "BPM";
                requestModel.Project = "BPMPro";



                var body = JsonConvert.SerializeObject(requestModel);
                string reqStr = @"
                        {
                      ""requests"": [
                        {
                          ""system"": ""One.Bpm"",
                          ""model"": ""ApproveCandidateList"",
                           ""parameters"": [ ";
                reqStr += body;

                reqStr += @" ],
                          ""ParentUniqueID"": null,
                          ""isReSend"": false,
                          ""type"": ""api""
                        }
                      ],
                      ""projects"": [
                        {
                          ""system"": ""Nup"",
                          ""className"": ""NUP"",
                          ""projectName"": ""Portal"",
                          ""connection"": ""Nup"",
                          ""isDefault"": false
                        },
                        {
                          ""system"": ""One.UI"",
                          ""className"": ""NUP"",
                          ""projectName"": ""Portal"",
                          ""connection"": ""Nup"",
                          ""isDefault"": false
                        },
                        {
                          ""system"": ""One.Bpm"",
                          ""className"": ""NUP"",
                          ""projectName"": ""Portal"",
                          ""connection"": ""FM7"",
                          ""isDefault"": false
                        },
                        {
                          ""system"": ""Bpm"",
                          ""className"": ""NUP"",
                          ""projectName"": ""Portal"",
                          ""connection"": ""FM7"",
                          ""isDefault"": false
                        }
                      ],
                      ""loginID"":null,
                      ""offer"": ""MTcwNTIyNDMyNQ==""
                    }";


                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(reqStr, bpmUrl + "NT_ApiService.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<AssignCandidateRes>(content);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;
        }

        public ApproveSimpleRes FlowApproveAgreeSimple(string approverID, string requisitionID, string comment, string renderData)
        {
            ApproveSimpleRes res = null;
            try
            {
                ApproveSimpleReq req = new ApproveSimpleReq();
                var memberInfo = GetMemberInfo(approverID);
                if (memberInfo != null)
                {
                    req.approverDept = memberInfo.job.deptID;
                    req.approverID = memberInfo.accountID;
                }
                var contentProcess = GetContentProcess(requisitionID);
                if (contentProcess.getContentProcess != null)
                {
                    var currentProcess = contentProcess.getContentProcess.data[0];
                    req.processID = currentProcess.processID;
                }
                req.renderData = renderData;
                req.requisitionID = requisitionID;
                req.comment = comment ?? "";
                req.userLang = "zh-tw";
                req.result = "1";
                req.dynaAddType = "0";
                req.dynamicApproverID = "agree";
                req.resultPrompt = "同意";
                var body = JsonConvert.SerializeObject(req);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_NTFB_FlowApprove.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApproveSimpleRes>(content);
                    Console.WriteLine("" + res);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("" + ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return res;
        }

        public ApproveSimpleRes FlowApproveReject2EndSimple(ApproveSimpleReq req)
        {
            ApproveSimpleRes res = null;
            try
            {
                req.userLang = "zh-tw";
                req.result = "0";
                req.dynaAddType = "9";
                req.dynamicApproverID = "";
                req.resultPrompt = "駁回結束";
                var body = JsonConvert.SerializeObject(req);
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var content = Post2Server(body, bpmUrl + "NT_NTFB_FlowApprove.aspx");
                if (content != null)
                {
                    res = JsonConvert.DeserializeObject<ApproveSimpleRes>(content);
                    Console.WriteLine("" + res);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("" + ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return res;
        }


        #endregion 流程處理區塊



        /// <summary>
        /// 用Get 方法取得資料
        /// </summary>
        /// <param name="requestBody"></param>
        /// <param name="targetUrl"></param>
        /// <returns></returns>
        private string GetFromServer(string requestBody, string targetUrl)
        {
            try
            {
                var client = new RestClient();
                var request = new RestRequest(targetUrl, Method.Get)
                {
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(requestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    var content = response.Content;
                    return content;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);
            }
            return null;
        }
        private string Post2Server(string postBody, string targetUrl)
        {
            var content = "";
            var client = new RestClient();
            try
            {
                var request = new RestRequest(targetUrl, Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };

                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(postBody);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);

                if (response != null)
                {
                    Console.WriteLine(response.Content);
                    content = response.Content;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return content;

        }
        private string GetFromServerWithParameter(string targetUrl)
        {
            var content = "";
            try
            {
                var client = new RestClient(targetUrl);
                var request = new RestRequest()
                {
                    Method = Method.Get,
                    Timeout = -1
                };

                RestResponse response = client.Execute(request);
                content = response.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return content;
        }




        private string formatStringDateTime(string srcDate)
        {
            string dest = "";
            string format = "yyyy/MM/dd tt hh:mm:ss";
            CultureInfo culture = new CultureInfo("zh-TW"); // Taiwanese culture understands the AM/PM designator in Mandarin
            try
            {
                DateTime parsedDate = DateTime.ParseExact(srcDate, format, culture);
                dest = parsedDate.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (FormatException)
            {
                Console.WriteLine("String was not in a valid DateTime format.");
            }
            return dest;
        }

        /* public List<CandidateData> GetCandidateList(string requisitionID, string processID, string accountID)
         {
             List<CandidateData> res = new List<CandidateData>(); ;
             try
             {
                 var client = new RestClient();
                 var bpmUrl = _configuration["BPMLocation"] ?? "";
                 var request = new RestRequest(bpmUrl + "NT_DataService.aspx", Method.Post)
                 {
                     //JsonSerializer = NewtonsoftJsonSerializer.Default,
                     RequestFormat = DataFormat.Json
                 };
                 request.AddHeader("Content-Type", "application/json");
                 var body = OrgReq.getCandidateBody(requisitionID, processID, accountID);
                 request.AddJsonBody(body);
                 //request.AddParameter("application/json", body, ParameterType.RequestBody);
                 RestResponse response = client.Execute(request);
                 Console.WriteLine(response.Content);

                 if (response != null && response.Content != null)
                 {
                     var content = response.Content;
                     var roleback = JsonConvert.DeserializeObject<CandidateOrgInfo>(content);
                     if (roleback != null && roleback.getCandidateList != null)
                     {
                         res = roleback.getCandidateList.data;
                     }

                 }
             }
             catch (Exception ex)
             {
                 Console.WriteLine(ex.Message);
                 _logger.LogError(ex, ex.Message);

             }
             return res;
         }*/

        /// <summary>
        /// 取得加簽資料表最新的序號
        /// </summary>
        /// <returns></returns>
        private int GetCandidateListMaxCounter()
        {
            int counter = 0;
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                var body = "{\"dataType\":14}";
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    counter = Convert.ToInt32(response.Content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return counter;

        }

        public ApiModels.Sys.SystemInfo GetBaseInfo()
        {
            ApiModels.Sys.SystemInfo res = null;
            try
            {
                var client = new RestClient();
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var request = new RestRequest(bpmUrl + "NT_BPM_DataService.aspx", Method.Post)
                {
                    //JsonSerializer = NewtonsoftJsonSerializer.Default,
                    RequestFormat = DataFormat.Json
                };
                request.AddHeader("Content-Type", "application/json");
                var body = "{\"dataType\":21,\"system\":\"WebBPM\"}";
                request.AddJsonBody(body);
                //request.AddParameter("application/json", body, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                if (response != null && response.Content != null)
                {
                    res = JsonConvert.DeserializeObject<ApiModels.Sys.SystemInfo>(response.Content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                _logger.LogError(ex, ex.Message);

            }
            return res;

        }

        public async Task<IList<FileRes>> UploadFile(List<IFormFile> files)
        {
            IList<FileRes> list = new List<FileRes>();
            var resContent = "";
            try
            {

                foreach (var formFile in files)
                {
                    if (formFile.Length > 0)
                    {
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", formFile.FileName);

                        // Ensure the directory exists
                        var directory = Path.GetDirectoryName(filePath);
                        if (!Directory.Exists(directory))
                        {
                            Directory.CreateDirectory(directory);
                        }

                        // Save the uploaded file to the server
                        await using (var stream = System.IO.File.Create(filePath))
                        {
                            await formFile.CopyToAsync(stream);
                        }
                        var httpClient = _clientFactory.CreateClient();
                        using (var content = new MultipartFormDataContent())
                        {
                            using (var fileStream = formFile.OpenReadStream())
                            {
                                var fileContent = new StreamContent(fileStream);
                                //fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                                //{
                                //    Name = "file",
                                //    FileName = formFile.FileName
                                //};
                                fileContent.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                                {
                                    Name = "\"file\"", // The name of the form field
                                    FileName = "\"" + formFile.FileName + "\"" // The file name to use on the server
                                };
                                content.Add(fileContent);
                                var bpmUrl = _configuration["BPMLocation"] ?? "";
                                var response = await httpClient.PostAsync(bpmUrl + "/NUP_UI_UploadFormAttachment.aspx?newtypeMode=general&newtypeWebAPIKey=&isEncrypt=0", content);
                                if (response.IsSuccessStatusCode)
                                {

                                    resContent = await response.Content.ReadAsStringAsync();
                                    FileUploadRes f = JsonConvert.DeserializeObject<FileUploadRes>(resContent);
                                    if (f != null && f.result != null)
                                    {
                                        list.Add(new FileRes()
                                        {
                                            name = f.result.name,
                                            downloadURL = f.result.downloadURL,
                                            uniqueID = f.result.uniqueID
                                        });
                                    }
                                    _logger.LogInformation("" + resContent);
                                    // ResponseMessage = "File uploaded successfully.";
                                }
                                else
                                {
                                    // ResponseMessage = "Failed to upload the file.";
                                }
                                Console.WriteLine(response.Content);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return list;
        }
        public string GetHostIPAddress()
        {

            string hostIpAddress = null;
            try
            {
                // Get the host entry for the local machine
                IPHostEntry hostEntry = Dns.GetHostEntry(Dns.GetHostName());

                // Retrieve the IP addresses of the local machine
                IPAddress[] ipAddresses = hostEntry.AddressList;

                // Select the IPv4 address if available
                IPAddress currentIpAddress = ipAddresses.FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

                if (currentIpAddress != null)
                {
                    hostIpAddress = currentIpAddress.ToString();
                    // Use the host IP address as needed
                    // ...
                }
                else
                {
                    // IPv4 address not found
                    // Handle the situation accordingly
                    // ...
                }
            }
            catch
            {
            }
            return hostIpAddress;
        }
    }
}
