using BPMService.ApiModels.ProcessList;
using BPMService.Services;
using Microsoft.AspNetCore.Mvc;

namespace SyscomBPM.Controllers
{
    /// <summary>
    /// BPM 查詢相關功能 WebApi
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BpmQueryController : ControllerBase
    {

        private readonly IBpmQueryService _bpmQueryService;
        private readonly ILogger<BpmQueryController> _logger;
        public BpmQueryController(ILogger<BpmQueryController> logger, IBpmQueryService bpmQueryService)
        {
            _logger = logger;
            _bpmQueryService = bpmQueryService;
        }

        /// <summary>
        /// 查詢可領用申請單
        /// </summary>
        /// <param name="accountID">登入帳號</param>
        /// <param name="systemType">系統代碼</param>
        /// <param name="page">頁次</param>
        /// <param name="pageSize">每頁顯示幾筆資料</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>

        [HttpGet("GetApplicantDataList")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetApplicantDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            try
            {
                var result = _bpmQueryService.GetApplicantDataList(accountID, systemType, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 查詢待簽核申請單
        /// </summary>
        /// <param name="accountID">登入帳號</param>
        /// <param name="systemType">系統代碼</param>
        /// <param name="startDate">申請日期-起日 yyyy-mm-dd </param>
        /// <param name="endDate">申請日期-訖日 yyyy-mm-dd </param>
        /// <param name="page">頁次</param>
        /// <param name="pageSize">每頁幾筆資料</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetNextApproveDataList")]
        public IActionResult GetNextApproveDataList(string accountID, string systemType, string startDate = "", string endDate = "", int page = 1, int pageSize = 10)
        {
            try
            {
                NextApproveDataReq req = new NextApproveDataReq();
                req.accountID = accountID;
                req.systemType = systemType;
                req.startDate = startDate;
                req.endDate = endDate;
                req.page = page;
                req.pageSize = pageSize;
                var result = _bpmQueryService.GetNextApproveDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 查詢待簽核申請單
        /// </summary>
        /// <param name="req">資料請求物件</param>
        /// <returns></returns>
        /// <remarks>
        ///  req 物件的參數 ex:   <br/>
        /// 
        ///  { <br/>
        ///     "accountID": "使用者帳號", <br/>
        ///     "systemType": "系統代碼",<br/>
        ///     "startDate": "申請日期-起日 yyyy-mm-dd",<br/>
        ///     "endDate": "申請日期-訖日 yyyy-mm-dd",<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("GetNextApproveDataAdvanceList")]
        public IActionResult GetNextApproveDataAdvanceList(NextApproveDataReq req)
        {
            try
            {
                var result = _bpmQueryService.GetNextApproveDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 已駁回申請單
        /// </summary>
        /// <param name="accountID">登入帳號</param>
        /// <param name="systemType">系統別</param>
        /// <param name="startDate">申請日期-起日 yyyy-mm-dd </param>
        /// <param name="endDate">申請日期-訖日 yyyy-mm-dd </param>
        /// <param name="page">頁次</param>
        /// <param name="pageSize">每頁幾筆資料</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetRejectDataList")]
        public IActionResult GetRejectDataList(string accountID, string systemType, string startDate = "", string endDate = "", int page = 1, int pageSize = 10)
        {
            try
            {
                RejectedDataReq req = new RejectedDataReq();
                req.accountID=accountID;
                req.systemType=systemType;
                req.startDate=startDate;
                req.endDate=endDate;
                req.page=page;
                req.pageSize=pageSize;
                var result = _bpmQueryService.GetRejectDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 已駁回申請單
        /// </summary>
        /// <param name="req">資料請求物件</param>
        /// <returns></returns>
        /// <remarks>
        ///  req 物件的參數 ex:   <br/>
        /// 
        ///  { <br/>
        ///     "accountID": "使用者帳號", <br/>
        ///     "systemType": "系統代碼",<br/>
        ///     "startDate": "申請日期-起日 yyyy-mm-dd",<br/>
        ///     "endDate": "申請日期-訖日 yyyy-mm-dd",<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("GetRejectDataAdvanceList")]
        public IActionResult GetRejectDataAdvanceList(RejectedDataReq req)
        {
            try
            {
                var result = _bpmQueryService.GetRejectDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 草稿申請單
        /// </summary>
        /// <param name="accountID">登入帳號</param>
        /// <param name="systemType">系統別</param>
        /// <param name="startDate">儲存日期-起日 yyyy-mm-dd </param>
        /// <param name="endDate">儲存日期-訖日 yyyy-mm-dd </param>
        /// <param name="page">頁次</param>
        /// <param name="pageSize">每頁幾筆資料</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetDraftDataList")]
        public IActionResult GetDraftDataList(string accountID, string systemType, string startDate = "", string endDate = "", int page = 1, int pageSize = 10)
        {
            try
            {
                DraftDataReq req = new DraftDataReq();
                req.startDate = startDate;
                req.endDate = endDate;
                req.page = page;
                req.pageSize = pageSize;
                req.systemType = systemType;
                req.accountID= accountID;                
                var result = _bpmQueryService.GetDraftDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 草稿申請單
        /// </summary>
        /// <param name="req">資料請求物件</param>
        /// <returns></returns>
        /// <remarks>
        ///  req 物件的參數 ex:   <br/>
        /// 
        ///  { <br/>
        ///     "accountID": "使用者帳號", <br/>
        ///     "systemType": "系統代碼",<br/>
        ///     "startDate": "儲存日期-起日 yyyy-mm-dd",<br/>
        ///     "endDate": "儲存日期-訖日 yyyy-mm-dd",<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("GetDraftDataAdvanceList")]
        public IActionResult GetDraftDataAdvanceList(DraftDataReq req)
        {
            try
            {             
                var result = _bpmQueryService.GetDraftDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 已簽核申請單
        /// </summary>
        /// <param name="accountID">登入帳號</param>
        /// <param name="systemType">系統別</param>
        /// <param name="startDate">簽核日期-起日 yyyy-mm-dd </param>
        /// <param name="endDate">簽核日期-訖日 yyyy-mm-dd </param>
        /// <param name="page">頁次</param>
        /// <param name="pageSize">每頁幾筆資料</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetApprovedDataList")]
        public IActionResult GetApprovedDataList(string accountID, string systemType, string startDate = "", string endDate = "", int page = 1, int pageSize = 10)
        {
            try
            {
                ApprovedDataReq req = new ApprovedDataReq();
                req.endDate = endDate;
                req.startDate = startDate;
                req.systemType = systemType;
                req.page = page;
                req.pageSize = pageSize;
                req.accountID = accountID;
                var result = _bpmQueryService.GetApprovedDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 已簽核申請單
        /// </summary>
        /// <param name="req">資料請求物件</param>
        /// <returns></returns>
        /// <remarks>
        ///  req 物件的參數 ex:   <br/>
        /// 
        ///  { <br/>
        ///     "accountID": "使用者帳號", <br/>
        ///     "systemType": "系統代碼",<br/>
        ///     "startDate": "簽核日期-起日 yyyy-mm-dd",<br/>
        ///     "endDate": "簽核日期-訖日 yyyy-mm-dd",<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("GetApprovedDataAdvanceList")]
        public IActionResult GetApprovedDataAdvanceList(ApprovedDataReq req)
        {
            try
            {
                var result = _bpmQueryService.GetApprovedDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 處理中申請單
        /// </summary>
        /// <param name="accountID">登入帳號</param>
        /// <param name="systemType">系統別</param>
        /// <param name="startDate">申請日期-起日 yyyy-mm-dd </param>
        /// <param name="endDate">申請日期-訖日 yyyy-mm-dd </param>
        /// <param name="page">頁次</param>
        /// <param name="pageSize">每頁幾筆</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetProcessDataList")]
        public IActionResult GetProcessDataList(string accountID, string systemType, string startDate = "", string endDate = "", int page = 1, int pageSize = 10)
        {
            try
            {
                ProcessDataReq req = new ProcessDataReq();
                req.accountID=accountID;
                req.systemType=systemType;
                req.startDate=startDate;
                req.endDate=endDate;
                req.page=page;
                req.pageSize=pageSize;
                var result = _bpmQueryService.GetProcessDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 處理中申請單
        /// </summary>
        /// <param name="req">查詢處理中申請單請求物件</param>
        /// <returns></returns>
        /// <remarks>
        ///  req 物件的參數 ex:   <br/>
        /// 
        ///  { <br/>
        ///     "accountID": "使用者帳號", <br/>
        ///     "systemType": "系統代碼",<br/>
        ///     "startDate": "申請日期-起日 yyyy-mm-dd",<br/>
        ///     "endDate": "申請日期-訖日 yyyy-mm-dd",<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("GetProcessDataAdvenceList")]
        public IActionResult GetProcessDataAdvenceList(ProcessDataReq req)
        {
            try
            {
                var result = _bpmQueryService.GetProcessDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 已完結申請單
        /// </summary>
        /// <param name="accountID">登入帳號</param>
        /// <param name="systemType">系統別</param>
        /// <param name="startDate">簽核日期-起日 yyyy-mm-dd </param>
        /// <param name="endDate">簽核日期-訖日 yyyy-mm-dd </param>
        /// <param name="page">頁次</param>
        /// <param name="pageSize">每頁資料筆數</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetClosedDataList")]
        public IActionResult GetClosedDataList(string accountID, string systemType, string startDate = "", string endDate = "", int page = 1, int pageSize = 10)
        {
            try
            {
                ClosedDataReq req = new ClosedDataReq();
                req.accountID=accountID;
                req.systemType=systemType;
                req.startDate=startDate;
                req.endDate=endDate;
                req.page=page;
                req.pageSize=pageSize;
                var result = _bpmQueryService.GetClosedDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 已完結申請單
        /// </summary>
        /// <param name="req">資料請求物建</param>
        /// <returns></returns>
        /// <remarks>
        ///  req 物件的參數 ex:   <br/>
        /// 
        ///  { <br/>
        ///     "accountID": "使用者帳號", <br/>
        ///     "systemType": "系統代碼",<br/>
        ///     "startDate": "簽核日期-起日 yyyy-mm-dd",<br/>
        ///     "endDate": "簽核日期-訖日 yyyy-mm-dd",<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("GetClosedDataAdvanceList")]
        public IActionResult GetClosedDataAdvanceList(ClosedDataReq req)
        {
            try
            {
                var result = _bpmQueryService.GetClosedDataList(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 取得表單設定基本資料
        /// </summary>
        /// <param name="identify">表單識別碼</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetUIBpmProfle")]
        public IActionResult GetUIBpmProfle(string identify)
        {
            try
            {
                var result = _bpmQueryService.GetUIBpmProfle(identify);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 取得申請單流程圖資料
        /// </summary>
        /// <param name="identify">表單識別碼</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetBpmDiagramInfo")]
        public IActionResult GetBpmDiagramInfo(string identify)
        {
            try
            {
                var result = _bpmQueryService.GetBpmDiagramInfo(identify);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 取得表單設定基本資料
        /// </summary>
        /// <param name="uniqueID">表單 GUID， 跟表單識別碼identify 不一樣</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetBpmFormUISchemaData")]
        public IActionResult GetBpmFormUISchemaData(string uniqueID)
        {
            try
            {
                var result = _bpmQueryService.GetBpmFormUISchemaData(uniqueID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 讀取表單 UI 的資料
        /// </summary>
        /// <param name="accountID">登入使用者帳號</param>
        /// <param name="requisitionID">申請單序號</param>        
        /// <param name="identify">表單識別碼</param>        
        /// <returns></returns>
        /// <remarks>
        /// 透過呼叫這個方法可以取得 申請單的UI資料， renderData 與 關卡特別UI控制資訊 SpecificUIControl
        /// <![CDATA[
        /// <code> var uiData = _bpmService.LoadUIData(accountID, requisitionID);
        /// if (uiData != null && uiData.loadUIData != null && uiData.loadUIData.successful)
        ///                 {
        /// var result = uiData.loadUIData.result;
        /// var processFieldControl = result.processFieldControl;
        /// if (processFieldControl != null)
        /// {
        ///     
        ///     SpecificUIControl = JsonConvert.DeserializeObject<Dictionary<string, FieldControl>>(processFieldControl.ToString());
        /// }
        /// string uiRenderData = result.renderData;
        /// formModel = JsonConvert.DeserializeObject<OAS0002ViewModel>(uiRenderData);
        /// if (formModel == null || formModel.data == null)
        ///    {
        /// formModel = new FormModel();
        /// formModel.data = new ViewModels.OAS0002.Data();
        ///  }
        /// }</code>
        /// ]]>
        /// </remarks>        
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("LoadUIData")]
        public IActionResult LoadUIData(string accountID, string requisitionID, string identify)
        {
            try
            {
                var result = _bpmQueryService.LoadUIData(accountID, requisitionID, identify);
                if (result != null && result.loadUIData != null && result.loadUIData.successful)
                {
                    var uiResult = result.loadUIData.result;
                    var processFieldControl = uiResult.processFieldControl;
                    if (processFieldControl != null)
                    {
                        string fc = processFieldControl.ToString().Replace("\r\n", "");
                        //var newfc= JsonConvert.DeserializeObject<object>(fc);
                        uiResult.processFieldControl = fc;
                        result.loadUIData.result = uiResult;
                    }
                    Console.WriteLine("test");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }



        /// <summary>
        /// 取得使用者帳號基本資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <returns></returns>        
        /// <remarks>
        /// 如果需要取得存在BPM 中的使用者帳戶資料，透過此方法取得
        /// <![CDATA[
        /// {
        ///    "accountID": "12345",
        ///    "accountName": "John Doe",
        ///    "job": {
        ///        "grade": "Manager",
        ///        "titleID": "MGR",
        ///        "titleName": "Manager",
        ///        "deptID": "D01",
        ///        "deptName": "Human Resources"
        ///    },
        ///    "subJobs": [
        ///        {
        ///            "grade": "Assistant",
        ///            "titleID": "AST",
        ///            "titleName": "Assistant",
        ///            "deptID": "D02",
        ///            "deptName": "Finance"
        ///        }
        ///    ],
        ///    "companyID": "C01",
        ///    "inCompanyID": "IC01",
        ///    "lang": "en",
        ///    "auth": {
        ///        "sysAdmin": false,
        ///        "organAdmin": true,
        ///        "formManager": false
        ///    },
        ///    "isMobile": "no",
        ///    "WindowsLogin": "john.doe",
        ///    "timezonePST": "PST8PDT",
        ///    "timezoneSVR": "UTC"
        ///}
        /// 
        /// ]]>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetMemberInfo")]
        public IActionResult GetMemberInfo(string accountID)
        {
            try
            {
                var result = _bpmQueryService.GetMemberInfo(accountID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }


        /// <summary>
        /// 取得申請單詳細資料
        /// </summary>
        /// <param name="requisitionID">申請單序號</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetViewRequisitionInfo")]
        public IActionResult GetViewRequisitionInfo(string requisitionID)
        {
            try
            {
                var result = _bpmQueryService.GetViewRequisitionInfo(requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 取得申請單的基本資料
        /// </summary>
        /// <param name="requisitionID">申請單序號</param>        
        /// <param name="identify">表單識別碼</param>        
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        /// 
        /// {
        ///  "getBpmFormMaster": {
        ///    "data": [
        ///      {
        ///        "requisitionID": "ae904e45-4779-4bdf-942a-4af4d3a92ad1",
        ///        "diagramID": "OASP0002",
        ///        "applicantDept": "sa01",
        ///        "applicantDeptName": "系統服務科",
        ///        "applicantID": "H23340",
        ///        "applicantName": "于泳",
        ///        "fillerID": "H23340",
        ///        "fillerName": "于泳",
        ///        "applicantDateTime": "2024-01-21T02:06:18.76",
        ///        "priority": 2,
        ///        "draftFlag": 1,
        ///        "flowActivated": null
        ///      }
        ///    ],
        ///    "successful": true,
        ///    "message": null
        ///  }
        ///}
        /// 
        /// ]]>
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetFormMasterData")]
        public IActionResult GetFormMasterData(string requisitionID, string identify)
        {
            try
            {
                var result = _bpmQueryService.GetFormMasterData(requisitionID, identify);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }



        /// <summary>
        /// 取得申請單導回子系統 URL
        /// </summary>
        /// <param name="requisitionID">申請單序號</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetBpmRedirectUrl")]
        public IActionResult GetBpmRedirectUrl(string requisitionID)
        {
            try
            {
                var result = _bpmQueryService.GetBpmRedirectUrl(requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 取得申請單草稿資料
        /// </summary>
        /// <param name="requisitionID">申請單序號</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>

        [HttpGet("GetDraftInfo")]
        public IActionResult GetDraftInfo(string requisitionID)
        {
            try
            {
                var result = _bpmQueryService.GetDraftInfo(requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }



        /// <summary>
        ///送出簽核時，產生 UI 欄位資料 RendernData 要用到的 bpm 物件內容
        /// </summary>
        /// <param name="accountID">簽核人帳號</param>
        ///<param name="requisitionID">申請單序號</param>
        ///<param name="identify">申請單識別碼</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>

        [HttpGet("GetFlowApproveRenderdataBpmInfo")]
        public IActionResult GetFlowApproveRenderdataBpmInfo(string accountID, string requisitionID, string identify)
        {
            try
            {
                var result = _bpmQueryService.GetFlowApproveRenderdataBpmInfo(accountID, requisitionID, identify);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 取得申請單起單與編輯草稿時的 UIRenderData
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="identify"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetApplicantStartRenderdataBpmInfo")]
        public IActionResult GetApplicantStartRenderdataBpmInfo(string accountID, string requisitionID, string identify)
        {
            try
            {
                var result = _bpmQueryService.GetApplicantStartRenderdataBpmInfo(accountID, requisitionID, identify);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 查詢申請單簽核歷程
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        /// <remarks>
        /// 資料會以陣列的結構回傳，提供給前端做簽核歷程的展現
        /// <![CDATA[
        /// 
        /// [
        ///  {
        ///    "AutoCounter": 153,
        ///    "ApproverDeptName": "系統服務科",
        ///    "ApproverName": "于泳",
        ///    "Date": "2024/02/05",
        ///    "Time": "12:04:23",
        ///    "Comment": "",
        ///    "ResultPrompt": "同意",
        ///    "SignedProcessName": "申請人",
        ///    "OriginerName": "",
        ///    "ProcessID": "AplSlf02",
        ///    "ApproverID": "H23340",
        ///    "ApproverDept": "sa01",
        ///    "ApproveTime": "2024-02-05 12:04:23",
        ///    "Signature_Stamp": "",
        ///    "Stamp": "",
        ///    "processName": "申請人",
        ///    "DiagramID": "OASP0002",
        ///    "Identity": "OAS0002",
        ///    "IdentityName": "廣播設備使用申請單",
        ///    "Icon": "fa-check",
        ///    "IconClass": "bg-success"
        ///  }
        ///]
        /// 
        /// 
        /// ]]>
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetBpmSignedHistory")]
        public IActionResult GetBpmSignedHistory(string requisitionID)
        {
            try
            {
                var result = _bpmQueryService.GetBpmSignedHistory(requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 取得駁回至某個步驟 簽核人的資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="rollbackApprover"></param>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        ///   var rollbackAcct = _bpmService.GetRollbackAccountInfo(User.Identity!.Name, RollbackApproverID, BbViewModel.RequisitionID);
        ///        if (rejectRes.flowExec.result.status == "")
        ///         {
        ///            TempData["success"] = "申請單已駁回至[" + (rollbackAcct != null ? rollbackAcct.approverName : "") + "]";
        ///         }
        ///         else
        ///         {
        ///            TempData["error"] = "申請單駁回至[" + (rollbackAcct != null ? rollbackAcct.approverName : "") + "]失敗";
        ///          
        ///         }
        /// 
        /// 
        /// ]]>
        /// 
        /// </remarks>

        [HttpGet("GetRollbackAccountInfo")]
        public IActionResult GetRollbackAccountInfo(string accountID, string rollbackApprover, string requisitionID)
        {
            try
            {
                var result = _bpmQueryService.GetRollbackAccountInfo(accountID, rollbackApprover, requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 預見所有可能簽核人，在起單時可以查詢到檢視各關卡簽核人的人員資料
        /// 本功能只能在起單 填寫申請單時 使用
        /// </summary>
        /// <param name="accountID">申請人帳號(填單人)</param>
        /// <param name="diagramID">流程識別碼</param>
        /// <returns></returns>        
        /// <remarks>
        /// ex: 流程識別碼 = OASP0002
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetForeseeList")]
        public IActionResult GetForeseeList(string accountID, string diagramID)
        {
            try
            {
                var result = _bpmQueryService.Foresee(accountID, diagramID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 檢視後續簽核人
        /// </summary>
        /// <param name="requisitionID">申請單序號GUID</param>
        /// <param name="accountID">本關卡簽核人帳號</param>
        /// <returns></returns>        
        /// <remarks>
        /// ex: 申請單GUID = cf7384b3-fd8a-474d-8431-50764623e2d2
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("ViewNextSigner")]
        public IActionResult ViewNextSigner(string requisitionID, string accountID)
        {
            try
            {
                var result = _bpmQueryService.ViewNextSigner(requisitionID, accountID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 查詢下一步驟簽核人資料 起單階段 還沒送出申請單
        /// </summary>        
        /// <param name="accountID">填單人帳號</param>
        /// <param name="diagramID">流程識別碼</param>
        /// <returns></returns>        
        /// <remarks>
        /// ex: 流程識別碼 = OASP0002
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("ViewNextSignerBeforeSubmit")]
        public IActionResult ViewNextSignerBeforeSubmit(string accountID, string diagramID)
        {
            try
            {
                var result = _bpmQueryService.ViewNextSignerBeforeSubmit(accountID, diagramID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 檢視下一步驟簽核人
        /// </summary>
        /// <param name="requisitionID">申請單序號GUID</param>
        /// <param name="accountID">本關卡簽核人帳號</param>
        /// <returns></returns>        
        /// <remarks>
        /// ex: 申請單GUID = cf7384b3-fd8a-474d-8431-50764623e2d2
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("ViewSigner")]
        public IActionResult ViewSigner(string requisitionID, string accountID)
        {
            try
            {
                var result = _bpmQueryService.ViewSigner(requisitionID, accountID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 讀取 表單簽核通知 Toaster 資訊
        /// </summary>
        /// <param name="accountID">登入者帳號</param>  
        /// <returns></returns>        
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("ReadToasterBank")]
        public IActionResult ReadToasterBank(string accountID)
        {
            try
            {
                var result = _bpmQueryService.ReadToasterBank(accountID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }



    }
}
