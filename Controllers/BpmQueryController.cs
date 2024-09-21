using BPMService.ApiModels.AdvSearch;
using BPMService.ApiModels.Data;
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
        /// Response Content:<br/>
        /// {<br/>
        /// "items": [<br/>
        ///   {<br/>
        ///     "requisitionID": "aaf40051-aba6-4380-93a6-b89a054d38b0",<br/>
        ///     "approverID": "E35700",<br/>
        ///     "approverDept": "d02",<br/>
        ///     "applicantDateTime": "2024-05-03 11:51:50",<br/>
        ///     "diagramID": "S200F020001P",<br/>
        ///     "diagramName": "Test\\只走流程申請單",<br/>
        ///     "approverName": "余崇立",<br/>
        ///     "approverDeptName": "資通處",<br/>
        ///     "applicantID": "H23340",<br/>
        ///     "applicantDept": "sa01",<br/>
        ///     "applicantName": "于泳",<br/>
        ///     "applicantDeptName": "系統服務科",<br/>
        ///     "hrStatus": null,<br/>
        ///     "redirectURL": "test",<br/>
        ///     "systemType": "S200",<br/>
        ///     "systemName": null,<br/>
        ///     "totalCount": 0,<br/>
        ///     "identify": "S200F020001",<br/>
        ///     "serialID": "2024-05-001",<br/>
        ///     "statusDesc": null,<br/>
        ///     "processName": "處長"<br/>
        ///    },<br/>
        ///   ],<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 1,<br/>
        ///   "pageSize": 10,<br/>
        ///   "lastPage": 1,<br/>
        ///   "nextPage": 1,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": true<br/>
        ///    }<br/>
        /// <br/>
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
                req.accountID = accountID;
                req.systemType = systemType;
                req.startDate = startDate;
                req.endDate = endDate;
                req.page = page;
                req.pageSize = pageSize;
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
        /// Response Data:<br/>
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "totalCount": 0,<br/>
        ///       "savedTime": "2024-06-03T10:55:55",<br/>
        ///       "uniqueID": 128,<br/>
        ///       "refill": 0,<br/>
        ///       "requisitionID": "4a984874-5dcc-4120-8fdc-37991d604200",<br/>
        ///       "identify": "S200F020001",<br/>
        ///       "displayName": "Test\\只走流程申請單",<br/>
        ///       "formSubject": "",<br/>
        ///       "refill1": 0,<br/>
        ///       "formSubject1": "",<br/>
        ///       "webGenerator": 0,<br/>
        ///       "applicantFormLink": "NUPPro/BPM/Common/Applicant?EinB64=UmVxdWlzaXRpb25JRD00YTk4NDg3NC01ZGNjLTQxMjAtOGZkYy0zNzk5MWQ2MDQyMDAmSWRlbnRpZnk9UzIwMEYwMjAwMDEmRGlzcGxheU5hbWU9VGVzdCU1YyVlNSU4ZiVhYSVlOCViNSViMCVlNiViNSU4MSVlNyVhOCU4YiVlNyU5NCViMyVlOCVhYiU4YiVlNSU5NiVhZQ==",<br/>
        ///       "systemType": "S200",<br/>
        ///       "systemName": "辦公室行政支援系統",<br/>
        ///       "redirectURL": ""<br/>
        ///       "fillerID": "H23340",<br/>
        ///       "fillerName": "于泳",<br/>
        ///       "fillerDeptID": "sa01",<br/>
        ///       "fillerDeptName": "系統服務科"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 1,<br/>
        ///   "pageSize": 10,<br/>
        ///   "lastPage": 1,<br/>
        ///   "nextPage": 1,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": true<br/>
        ///     }<br/>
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
                req.accountID = accountID;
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
        /// Response Data:
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "totalCount": 0,<br/>
        ///       "savedTime": "2024-06-03T10:55:55",<br/>
        ///       "uniqueID": 128,<br/>
        ///       "refill": 0,<br/>
        ///       "requisitionID": "4a984874-5dcc-4120-8fdc-37991d604200",<br/>
        ///       "identify": "S200F020001",<br/>
        ///       "displayName": "Test\\只走流程申請單",<br/>
        ///       "formSubject": "",<br/>
        ///       "refill1": 0,<br/>
        ///       "formSubject1": "",<br/>
        ///       "webGenerator": 0,<br/>
        ///       "applicantFormLink": "NUPPro/BPM/Common/Applicant?EinB64=UmVxdWlzaXRpb25JRD00YTk4NDg3NC01ZGNjLTQxMjAtOGZkYy0zNzk5MWQ2MDQyMDAmSWRlbnRpZnk9UzIwMEYwMjAwMDEmRGlzcGxheU5hbWU9VGVzdCU1YyVlNSU4ZiVhYSVlOCViNSViMCVlNiViNSU4MSVlNyVhOCU4YiVlNyU5NCViMyVlOCVhYiU4YiVlNSU5NiVhZQ==",<br/>
        ///       "systemType": "S200",<br/>
        ///       "systemName": "辦公室行政支援系統",<br/>
        ///       "redirectURL": ""<br/>
        ///       "fillerID": "H23340",<br/>
        ///       "fillerName": "于泳",<br/>
        ///       "fillerDeptID": "sa01",<br/>
        ///       "fillerDeptName": "系統服務科"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 1,<br/>
        ///   "pageSize": 10,<br/>
        ///   "lastPage": 1,<br/>
        ///   "nextPage": 1,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": true<br/>
        ///     }<br/>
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
        /// Response Data:
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "currentStatus": [<br/>
        ///         {<br/>
        ///           "requisitionID": "78827ca4-2c81-4b97-afbc-c6e25b55623e",<br/>
        ///           "status": 0,<br/>
        ///           "hostRequisition": null,<br/>
        ///           "processID": "GoSpcJbt02",<br/>
        ///           "processName": "處長",<br/>
        ///           "approverName": "余崇立",<br/>
        ///           "closeType": 0,<br/>
        ///           "closer": null,<br/>
        ///           "diagramID": "S200F020001P"<br/>
        ///     }<br/>
        ///       ],<br/>
        ///       "diagramID": "S200F020001P",<br/>
        ///       "diagramName": "只走流程申請單",<br/>
        ///       "identify": "S200F020001",<br/>
        ///       "totalCount": 28,<br/>
        ///       "fileCounts": 0,<br/>
        ///       "priority": 0,<br/>
        ///       "requisitionID": "78827ca4-2c81-4b97-afbc-c6e25b55623e",<br/>
        ///       "serialID": "2024-04-003",<br/>
        ///       "applicantDeptName": "系統服務科",<br/>
        ///       "applicantName": "于泳",<br/>
        ///       "signedProcessName": "科長",<br/>
        ///       "arrivalTime": "2024-04-26 16:36:23",<br/>
        ///       "resultPrompt": "同意",<br/>
        ///       "approveTime": "2024-04-26 17:09:47",<br/>
        ///       "formSubject": "",<br/>
        ///       "systemType": "S200",<br/>
        ///       "systemName": null,<br/>
        ///       "redirectURL": ""<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 40,<br/>
        ///   "pageSize": 1,<br/>
        ///   "lastPage": 40,<br/>
        ///   "nextPage": 2,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": false<br/>
        ///     }<br/>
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
        ///     "endDate": "簽核日期-訖日 yyyy-mm-dd",<br/>,
        ///     "applicantStartDate":"申請日期-起日 yyyy-mm-dd",,<br/>
        ///     "applicantEndDate":"申請日期-訖日 yyyy-mm-dd",,<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// Response Data:
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "currentStatus": [<br/>
        ///         {<br/>
        ///           "requisitionID": "78827ca4-2c81-4b97-afbc-c6e25b55623e",<br/>
        ///           "status": 0,<br/>
        ///           "hostRequisition": null,<br/>
        ///           "processID": "GoSpcJbt02",<br/>
        ///           "processName": "處長",<br/>
        ///           "approverName": "余崇立",<br/>
        ///           "closeType": 0,<br/>
        ///           "closer": null,<br/>
        ///           "diagramID": "S200F020001P"<br/>
        ///     }<br/>
        ///       ],<br/>
        ///       "diagramID": "S200F020001P",<br/>
        ///       "diagramName": "只走流程申請單",<br/>
        ///       "identify": "S200F020001",<br/>
        ///       "totalCount": 28,<br/>
        ///       "fileCounts": 0,<br/>
        ///       "priority": 0,<br/>
        ///       "requisitionID": "78827ca4-2c81-4b97-afbc-c6e25b55623e",<br/>
        ///       "serialID": "2024-04-003",<br/>
        ///       "applicantDeptName": "系統服務科",<br/>
        ///       "applicantDateTime":"2024-02-02 10:00:00",<br/>
        ///       "applicantName": "于泳",<br/>
        ///       "signedProcessName": "科長",<br/>
        ///       "arrivalTime": "2024-04-26 16:36:23",<br/>
        ///       "resultPrompt": "同意",<br/>
        ///       "approveTime": "2024-04-26 17:09:47",<br/>
        ///       "formSubject": "",<br/>
        ///       "systemType": "S200",<br/>
        ///       "systemName": null,<br/>
        ///       "redirectURL": ""<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 40,<br/>
        ///   "pageSize": 1,<br/>
        ///   "lastPage": 40,<br/>
        ///   "nextPage": 2,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": false<br/>
        ///     }<br/>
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
        /// Response Data:<br/>
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "currentStatus": [<br/>
        ///         {<br/>
        ///           "requisitionID": "aaf40051-aba6-4380-93a6-b89a054d38b0",<br/>
        ///           "status": 0,<br/>
        ///           "hostRequisition": null,<br/>
        ///           "processID": "GoSpcJbt02",<br/>
        ///           "processName": "處長",<br/>
        ///           "approverName": "余崇立",<br/>
        ///           "closeType": 0,<br/>
        ///           "closer": null,<br/>
        ///           "lang": "zh-tw",<br/>
        ///           "hostProcessID": null,<br/>
        ///           "diagramID": "S200F020001P",<br/>
        ///           "hostDiagramID": null,<br/>
        ///           "hostProcessName": null,<br/>
        ///           "hostLangProcessName": null<br/>
        ///     }<br/>
        ///       ],<br/>
        ///       "totalCount": 19,<br/>
        ///       "serialID": "2024-05-001",<br/>
        ///       "formSubject": "",<br/>
        ///       "diagramID": "S200F020001P",<br/>
        ///       "diagramName": "Test\\只走流程申請單",<br/>
        ///       "applicantDateTime": "2024-05-03 11:51:50",<br/>
        ///       "requisitionID": "aaf40051-aba6-4380-93a6-b89a054d38b0",<br/>
        ///       "processing": "GoSpcJbt02]@[處長]@[余崇立",<br/>
        ///       "identify": "S200F020001",<br/>
        ///       "webGenerator": 0,<br/>
        ///       "timeStart": "2024-05-03T11:51:50.903",<br/>
        ///       "deptName": "系統服務科",<br/>
        ///       "applicantName": "于泳",<br/>
        ///       "applicantID": "H23340",<br/>
        ///       "formContentLink": "NUPPro/BPM/Common/FormContent?EinB64=RGlhZ3JhbUlEPVMyMDBGMDIwMDAxUCZJZGVudGlmeT1TMjAwRjAyMDAwMSZSZXF1aXNpdGlvbklEPWFhZjQwMDUxLWFiYTYtNDM4MC05M2E2LWI4OWEwNTRkMzhiMCZSZXF1aXNpdGlvbklEPWFhZjQwMDUxLWFiYTYtNDM4MC05M2E2LWI4OWEwNTRkMzhiMCZEaWFncmFtTmFtZT1UZXN0JTVjJWU1JThmJWFhJWU4JWI1JWIwJWU2JWI1JTgxJWU3JWE4JThiJWU3JTk0JWIzJWU4JWFiJThiJWU1JTk2JWFl",<br/>
        ///       "photograph": "",<br/>
        ///       "systemType": "S200",<br/>
        ///       "systemName": "辦公室行政支援系統",<br/>
        ///       "redirectURL": "test"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 7,<br/>
        ///   "pageSize": 1,<br/>
        ///   "lastPage": 7,<br/>
        ///   "nextPage": 2,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": false<br/>
        ///     }<br/>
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
                req.accountID = accountID;
                req.systemType = systemType;
                req.startDate = startDate;
                req.endDate = endDate;
                req.page = page;
                req.pageSize = pageSize;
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
        /// Response Data:<br/>
        /// {<br/>
        ///   "items": [<br/>
        ///     {<br/>
        ///       "currentStatus": [<br/>
        ///         {<br/>
        ///           "requisitionID": "aaf40051-aba6-4380-93a6-b89a054d38b0",<br/>
        ///           "status": 0,<br/>
        ///           "hostRequisition": null,<br/>
        ///           "processID": "GoSpcJbt02",<br/>
        ///           "processName": "處長",<br/>
        ///           "approverName": "余崇立",<br/>
        ///           "closeType": 0,<br/>
        ///           "closer": null,<br/>
        ///           "lang": "zh-tw",<br/>
        ///           "hostProcessID": null,<br/>
        ///           "diagramID": "S200F020001P",<br/>
        ///           "hostDiagramID": null,<br/>
        ///           "hostProcessName": null,<br/>
        ///           "hostLangProcessName": null<br/>
        ///     }<br/>
        ///       ],<br/>
        ///       "totalCount": 19,<br/>
        ///       "serialID": "2024-05-001",<br/>
        ///       "formSubject": "",<br/>
        ///       "diagramID": "S200F020001P",<br/>
        ///       "diagramName": "Test\\只走流程申請單",<br/>
        ///       "applicantDateTime": "2024-05-03 11:51:50",<br/>
        ///       "requisitionID": "aaf40051-aba6-4380-93a6-b89a054d38b0",<br/>
        ///       "processing": "GoSpcJbt02]@[處長]@[余崇立",<br/>
        ///       "identify": "S200F020001",<br/>
        ///       "webGenerator": 0,<br/>
        ///       "timeStart": "2024-05-03T11:51:50.903",<br/>
        ///       "deptName": "系統服務科",<br/>
        ///       "applicantName": "于泳",<br/>
        ///       "applicantID": "H23340",<br/>
        ///       "formContentLink": "NUPPro/BPM/Common/FormContent?EinB64=RGlhZ3JhbUlEPVMyMDBGMDIwMDAxUCZJZGVudGlmeT1TMjAwRjAyMDAwMSZSZXF1aXNpdGlvbklEPWFhZjQwMDUxLWFiYTYtNDM4MC05M2E2LWI4OWEwNTRkMzhiMCZSZXF1aXNpdGlvbklEPWFhZjQwMDUxLWFiYTYtNDM4MC05M2E2LWI4OWEwNTRkMzhiMCZEaWFncmFtTmFtZT1UZXN0JTVjJWU1JThmJWFhJWU4JWI1JWIwJWU2JWI1JTgxJWU3JWE4JThiJWU3JTk0JWIzJWU4JWFiJThiJWU1JTk2JWFl",<br/>
        ///       "photograph": "",<br/>
        ///       "systemType": "S200",<br/>
        ///       "systemName": "辦公室行政支援系統",<br/>
        ///       "redirectURL": "test"<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 7,<br/>
        ///   "pageSize": 1,<br/>
        ///   "lastPage": 7,<br/>
        ///   "nextPage": 2,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": false<br/>
        ///     }<br/>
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
        /// Response Data:<br/>
        /// {<br/>
        /// "items": [<br/>
        ///   "diagramID": "S200F010116P",<br/>
        ///   "diagramName": "OCC\\廣播設備使用申請單",<br/>
        ///   "identify": "S200F010116",<br/>
        ///   "totalCount": 11,<br/>
        ///   "fileCounts": 0,<br/>
        ///   "priority": 2,<br/>
        ///   "requisitionID": "18e257b3-ac3d-4323-a616-a21e90aaf6e0",<br/>
        ///   "serialID": "2024-02-009",<br/>
        ///   "deptID": "sa01",<br/>
        ///   "deptName": "系統服務科",<br/>
        ///   "applicantName": "于泳",<br/>
        ///   "applicantID": "H23340",<br/>
        ///   "applicantDateTime": "2024-02-15 10:53:28",<br/>
        ///   "closeType": 0,<br/>
        ///   "closerName": null,<br/>
        ///   "closeTime": null,<br/>
        ///   "formSubject": "",<br/>
        ///   "timeLastAction": "2024-03-04 16:08:10",<br/>
        ///   "status": "1",<br/>
        ///   "statusCaption": "同意結束",<br/>
        ///   "formContentLink": "NUPPro/BPM/Common/FormContent?EinB64=RGlhZ3JhbUlEPVMyMDBGMDEwMTE2UCZJZGVudGlmeT1TMjAwRjAxMDExNiZSZXF1aXNpdGlvbklEPTE4ZTI1N2IzLWFjM2QtNDMyMy1hNjE2LWEyMWU5MGFhZjZlMCZSZXF1aXNpdGlvbklEPTE4ZTI1N2IzLWFjM2QtNDMyMy1hNjE2LWEyMWU5MGFhZjZlMCZEaWFncmFtTmFtZT1PQ0MlNWMlZTUlYmIlYTMlZTYlOTIlYWQlZTglYTglYWQlZTUlODIlOTklZTQlYmQlYmYlZTclOTQlYTglZTclOTQlYjMlZTglYWIlOGIlZTUlOTYlYWU=",<br/>
        ///   "systemType": "S200",<br/>
        ///   "systemName": "辦公室行政支援系統",<br/>
        ///   "redirectURL": null[<br/>
        ///   ]
        ///   ,<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 37,<br/>
        ///   "pageSize": 1,<br/>
        ///   "lastPage": 37,<br/>
        ///   "nextPage": 2,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": false<br/>
        ///     }<br/>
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
                req.accountID = accountID;
                req.systemType = systemType;
                req.startDate = startDate;
                req.endDate = endDate;
                req.page = page;
                req.pageSize = pageSize;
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
        ///     "applicantStartDate": "申請日期-起日 yyyy-mm-dd",<br/>
        ///     "applicantEndDate": "申請日期-訖日 yyyy-mm-dd",<br/>
        ///     "formIdentifyList": [<br/>
        ///                         "HR0001","HR0003","OAS0001"<br/>
        ///      ],<br/>
        ///     "page": 1,<br/>
        ///     "pageSize": 10<br/>
        /// }<br/>
        /// 
        /// Response Data:<br/>
        /// {<br/>
        /// "items": <br/>
        ///   "diagramID": "S200F010116P",<br/>
        ///   "diagramName": "OCC\\廣播設備使用申請單",<br/>
        ///   "identify": "S200F010116",<br/>
        ///   "totalCount": 11,<br/>
        ///   "fileCounts": 0,<br/>
        ///   "priority": 2,<br/>
        ///   "requisitionID": "18e257b3-ac3d-4323-a616-a21e90aaf6e0",<br/>
        ///   "serialID": "2024-02-009",<br/>
        ///   "deptID": "sa01",<br/>
        ///   "deptName": "系統服務科",<br/>
        ///   "applicantName": "于泳",<br/>
        ///   "applicantID": "H23340",<br/>
        ///   "applicantDateTime": "2024-02-15 10:53:28",<br/>
        ///   "closeType": 0,<br/>
        ///   "closerName": null,<br/>
        ///   "closeTime": null,<br/>
        ///   "formSubject": "",<br/>
        ///   "timeLastAction": "2024-03-04 16:08:10",<br/>
        ///   "status": "1",<br/>
        ///   "statusCaption": "同意結束",<br/>
        ///   "formContentLink": "NUPPro/BPM/Common/FormContent?EinB64=RGlhZ3JhbUlEPVMyMDBGMDEwMTE2UCZJZGVudGlmeT1TMjAwRjAxMDExNiZSZXF1aXNpdGlvbklEPTE4ZTI1N2IzLWFjM2QtNDMyMy1hNjE2LWEyMWU5MGFhZjZlMCZSZXF1aXNpdGlvbklEPTE4ZTI1N2IzLWFjM2QtNDMyMy1hNjE2LWEyMWU5MGFhZjZlMCZEaWFncmFtTmFtZT1PQ0MlNWMlZTUlYmIlYTMlZTYlOTIlYWQlZTglYTglYWQlZTUlODIlOTklZTQlYmQlYmYlZTclOTQlYTglZTclOTQlYjMlZTglYWIlOGIlZTUlOTYlYWU=",<br/>
        ///   "systemType": "S200",<br/>
        ///   "systemName": "辦公室行政支援系統",<br/>
        ///   "redirectURL": null[<br/>
        ///   ]
        ///   ,<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 37,<br/>
        ///   "pageSize": 1,<br/>
        ///   "lastPage": 37,<br/>
        ///   "nextPage": 2,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": false<br/>
        ///     }<br/>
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
        /// {<br/>
        ///    "accountID": "12345",<br/>
        ///    "accountName": "John Doe",<br/>
        ///    "job": {<br/>
        ///        "grade": "Manager",<br/>
        ///        "titleID": "MGR",<br/>
        ///        "titleName": "Manager",<br/>
        ///        "deptID": "D01",<br/>
        ///        "deptName": "Human Resources"<br/>
        ///    },<br/>
        ///    "subJobs": [<br/>
        ///        {<br/>
        ///            "grade": "Assistant",<br/>
        ///            "titleID": "AST",<br/>
        ///            "titleName": "Assistant",<br/>
        ///            "deptID": "D02",<br/>
        ///            "deptName": "Finance"<br/>
        ///        }<br/>
        ///    ],<br/>
        ///    "companyID": "C01",<br/>
        ///    "inCompanyID": "IC01",<br/>
        ///    "lang": "en",<br/>
        ///    "auth": {<br/>
        ///        "sysAdmin": false,<br/>
        ///        "organAdmin": true,<br/>
        ///        "formManager": false<br/>
        ///    },<br/>
        ///    "isMobile": "no",<br/>
        ///    "WindowsLogin": "john.doe",<br/>
        ///    "timezonePST": "PST8PDT",<br/>
        ///    "timezoneSVR": "UTC"<br/>
        ///} <br/>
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
        /// 檢視下一步驟簽核人(回傳結果只會告訴你下一關是誰)
        /// </summary>
        /// <param name="requisitionID">申請單序號GUID</param>
        /// <param name="accountID">本關卡簽核人帳號</param>
        /// <returns></returns>        
        /// <remarks>
        /// ex: 申請單GUID = cf7384b3-fd8a-474d-8431-50764623e2d2
        /// 
        /// response content:<br/>
        /// {<br/>
        /// "name": "黃慧如",<br/>
        /// "accountID": "H66261",<br/>
        /// "deptName": "系統服務科",<br/>
        /// "deptID": "sa01"<br/>
        /// }<br/>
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
        /// 檢視後續簽核人
        /// </summary>
        /// <param name="requisitionID">申請單序號GUID</param>
        /// <param name="accountID">本關卡簽核人帳號</param>
        /// <returns></returns>        
        /// <remarks>
        /// ex: 申請單GUID = cf7384b3-fd8a-474d-8431-50764623e2d2
        /// <br/>
        /// [<br/>
        ///   {<br/>
        ///     "name": "黃慧如",<br/>
        ///     "accountID": "",<br/>
        ///     "deptName": "系統服務科",<br/>
        ///     "deptID": ""<br/>
        ///     },<br/>
        ///   {<br/>
        ///     "name": " 余崇立",<br/>
        ///     "accountID": "",<br/>
        ///     "deptName": "資通處",<br/>
        ///     "deptID": ""<br/>
        ///     }<br/>
        /// ]<br/>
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


        /// <summary>
        /// 讀取待簽核人資料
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
        [HttpGet("GetNextApproveInfo")]
        public IActionResult GetNextApproveInfo(string requisitionID)
        {
            try
            {
                var result = _bpmQueryService.GetNextApproveInfo(requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 進階搜尋各項狀態申請單
        /// </summary>
        /// <param name="req">查詢參數物件</param>
        /// <returns></returns>
        /// <remarks>
        /// 查詢參數物件的欄位資訊<br/>
        /// accountID 登入使用者的帳號 必填<br/>       
        /// searchStatus 狀態，資料用逗號分隔 必填   <br/>
        /// 0 進行中<br/>
        /// 1 同意結束<br/>
        /// 2 駁回結束<br/>
        /// 3 逾期結束<br/>
        /// 4 表單撤回<br/>
        /// 32 異常表單<br/>
        /// serialID 申請單編號 選填，預設填空值，空值叫做 ""，不是 null <br/>
        /// applicantDept 申請人部門代碼 選填，預設填空值，空值叫做 ""，不是 null <br/>
        /// applicantID 申請人帳號 選填，預設填空值，空值叫做 ""，不是 null <br/>
        /// applicantDateTimeStart 申請單起日 yyyy-MM-dd 選填，預設填空值，空值叫做 ""，不是 null  <br/>
        /// applicantDateTimeEnd 申請單訖日 yyyy-MM-dd 選填，預設填空值，空值叫做 ""，不是 null <br/>
        /// sortField 排序欄位，ApplicantDept(申請單位代碼) ApplicantID(申請人帳號) FillerID(填單人帳號) ApplicantDateTime(申請單申請時間) ApplicantDeptName(申請單位名稱) ApplicantName(申請人姓名) FillerName(填單人姓名)<br/>
        /// sortDepends ASC 升幂，DESC 降冪<br/>
        /// formSubject 申請單主旨，可填入部分文字，模糊搜尋 選填，預設填空值，空值叫做 ""，不是 null <br/>
        /// pageSize 每頁幾筆資料
        /// page   頁次
        /// formIdentifyList 要篩選的表單識別碼
        /// Request :
        ///<![CDATA[ { 
        /// "accountID": "",<br/>
        /// "systemType": "S200",<br/>
        /// "searchStatus": "",<br/>
        /// "serialID": "",<br/>
        /// "applicantDept": "",<br/>
        /// "applicantID": "",<br/>
        /// "applicantDateTimeStart": "",<br/>
        /// "applicantDateTimeEnd": "",<br/>
        /// "sortField": "",<br/>
        /// "sortDepends": "",<br/>
        /// "formSubject": "",<br/>
        /// "pageSize": 0, <br/>
        /// "page": 0, <br/>
        /// "formIdentifyList": ["HR0001","S2000001"] <br/>
        /// } <br/>
        /// ]]><br/>
        /// Response Content:<br/>
        ///       {<br/>
        ///      "items": [<br/>
        ///              {<br/>
        ///                 "rowNumber": 1,<br/>
        ///                 "requisitionID": "36f01276-f9d2-4a46-9111-5a4061cc3439",<br/>
        ///                 "applicantDateTime": "2024-03-11 16:22:19",<br/>
        ///                 "applicantDeptID": "sa01",<br/>
        ///                 "applicantDeptName": "系統服務科",<br/>
        ///                 "applicantName": "于泳",<br/>
        ///                 "applicantID": "H23340",<br/>
        ///                 "fillerID": "H23340",<br/>
        ///                 "fillerName": "于泳",<br/>
        ///                 "serialID": "2024-03-025",<br/>
        ///                 "systemType": "S200",<br/>
        ///                 "systemName": "辦公室行政支援系統",<br/>
        ///                 "redirectURL": "",<br/>
        ///                 "identify": "S200F020001",<br/>
        ///                 "bpmSignedHistory": [<br/>
        ///                                     {<br/>
        ///                                     "autoCounter": 90,<br/>
        ///                                     "approverDeptName": "系統服務科",<br/>
        ///                                     "approverName": "于泳",<br/>
        ///                                     "date": "2024/03/11",<br/>
        ///                                     "time": "16:22:21",<br/>
        ///                                     "comment": "",<br/>
        ///                                     "resultPrompt": "依自我簽核設定,自動同意",<br/>
        ///                                     "signedProcessName": "申請人",<br/>
        ///                                     "originerName": null,<br/>
        ///                                     "processID": "AplSlf01",<br/>
        ///                                     "approverID": "H23340",<br/>
        ///                                     "approverDept": "sa01",<br/>
        ///                                     "approveTime": "2024-03-11 16:22:21",<br/>
        ///                                     "signature_Stamp": "",<br/>
        ///                                     "stamp": "",<br/>
        ///                                     "processName": "申請人",<br/>
        ///                                     "diagramID": null,<br/>
        ///                                     "identity": null,<br/>
        ///                                     "identityName": null,<br/>
        ///                                     "icon": "fa-caret-down",<br/>
        ///                                     "iconClass": "bg-secondary"<br/>
        ///                               },<br/>
        ///                               {<br/>
        ///                                     "autoCounter": 101,<br/>
        ///                                     "approverDeptName": "系統服務科",<br/>
        ///                                     "approverName": "黃慧如",<br/>
        ///                                     "date": "2024/03/11",<br/>
        ///                                     "time": "17:48:23",<br/>
        ///                                     "comment": "執行向後加簽",<br/>
        ///                                     "resultPrompt": "[臨時加簽]-黃慧如(系統服務科) 向後加簽 孫芳瑜(財務處)",<br/>
        ///                                     "signedProcessName": "申請人",<br/>
        ///                                     "originerName": null,<br/>
        ///                                     "processID": "GoSpcJbt01",<br/>
        ///                                     "approverID": "H66261",<br/>
        ///                                     "approverDept": "sa01",<br/>
        ///                                     "approveTime": "2024-03-11 17:48:23",<br/>
        ///                                     "signature_Stamp": "",<br/>
        ///                                     "stamp": "",<br/>
        ///                                     "processName": "科長",<br/>
        ///                                     "diagramID": null,<br/>
        ///                                     "identity": null,<br/>
        ///                                     "identityName": null,<br/>
        ///                                     "icon": "fa-caret-down",<br/>
        ///                                     "iconClass": "bg-secondary"<br/>
        ///                               },<br/>
        ///                               {<br/>
        ///                                     "autoCounter": 102,<br/>
        ///                                     "approverDeptName": "系統服務科",<br/>
        ///                                     "approverName": "黃慧如",<br/>
        ///                                     "date": "2024/03/11",
        ///                                     "time": "17:48:57",<br/>
        ///                                     "comment": "",<br/>
        ///                                     "resultPrompt": "同意",<br/>
        ///                                     "signedProcessName": "科長",<br/>
        ///                                     "originerName": "",<br/>
        ///                                     "processID": "GoSpcJbt01",<br/>
        ///                                     "approverID": "H66261",<br/>
        ///                                     "approverDept": "sa01",<br/>
        ///                                     "approveTime": "2024-03-11 17:48:57",<br/>
        ///                                     "signature_Stamp": "",<br/>
        ///                                     "stamp": "",<br/>
        ///                                     "processName": "科長",<br/>
        ///                                     "diagramID": null,<br/>
        ///                                     "identity": null,<br/>
        ///                                     "identityName": null,<br/>
        ///                                     "icon": "fa-check",<br/>
        ///                                     "iconClass": "bg-success"<br/>
        ///                               }<br/>
        ///                              ]<br/>
        ///     }   <br/> 
        ///   ]<br/>
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 1,<br/>
        ///   "pageSize": 10,<br/>
        ///   "lastPage": 1,<br/>
        ///   "nextPage": 1,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": true<br/>
        ///     }<br/>
        /// <br/>
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("AdvSearchApplicant")]
        public IActionResult AdvSearchApplicant(AdvSearchApplicantReq req)
        {
            try
            {
                var result = _bpmQueryService.AdvSearchApplicant(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 進階搜尋簽核歷程各項狀態申請單
        /// </summary>
        /// <param name="req">查詢參數物件</param>
        /// <returns></returns>
        /// <remarks>
        /// searchStatus 狀態，資料用逗號分隔 必填   <br/>
        /// 0 進行中<br/>
        /// 1 同意結束<br/>
        /// 2 駁回結束<br/>
        /// 3 逾期結束<br/>
        /// 4 表單撤回<br/>
        /// 32 異常表單<br/>
        /// Request :
        ///       <br/>
        ///       {<br/>
        ///         "accountID": "登入帳號 必填",<br/>
        ///         "systemType": "系統代碼 ",<br/>
        ///         "searchStatus": "狀態 0,1,2,3,4,32 必填至少一個",<br/>
        ///         "serialID": "表單編號", 選填，預設填空值，空值叫做 ""，不是 null  <br/>
        ///         "approveDept": "簽核單位代碼", 選填，預設填空值，空值叫做 ""，不是 null <br/>
        ///         "approveID": "簽核人帳號(指定要看誰簽核的，這裡要帶入)", 選填，預設填空值，空值叫做 ""，不是 null <br/>
        ///         "approveDateTimeStart": "簽核開始日期", 選填，預設填空值，空值叫做 ""，不是 null <br/>
        ///         "approveDateTimeEnd": "簽核結束日期", 選填，預設填空值，空值叫做 ""，不是 null <br/>
        ///         "sortField": "排序欄位預設 ApproverDept 必填",<br/>
        ///         "sortDepends": "升降幂 ASC 必填",<br/>
        ///         "formSubject": "主旨", 選填，預設填空值，空值叫做 ""，不是 null <br/>
        ///         "pageSize":每頁幾筆資料 10 必填,<br/>
        ///         "page":頁次 1 必填,<br/>
        ///         "formIdentifyList": []<br/>
        ///           }<br/>
        /// <br/>
        /// <br/>
        /// 
        /// Response Content:<br/>
        /// {<br/>
        ///     "items": [<br/>
        ///       {<br/>
        ///         "rowNumber": 1,<br/>
        ///         "autoCounter": 2,<br/>
        ///         "requisitionID": "c9a350f2-b42e-4d4d-92ea-f5a5cd34a07e",<br/>
        ///         "arrivalTime": "2024-02-06 17:34:34",<br/>
        ///         "approveTime": "2024-02-07 09:34:06",<br/>
        ///         "approverDeptName": "系統服務科",<br/>
        ///         "approverName": "黃慧如",<br/>
        ///         "resultPrompt": "同意",<br/>
        ///         "serialID": "2024-02-001",<br/>
        ///         "applicantDateTime":"2024-02-07 09:34:06",<br/>
        ///         "applicantDeptName": "系統服務科",<br/>
        ///         "applicantDept": null,<br/>
        ///         "applicantName": "于泳",<br/>
        ///         "applicantID": "H23340",<br/>
        ///         "fillerID": "H23340",<br/>
        ///         "fillerName": "于泳",<br/>
        ///         "systemType": "S200",<br/>
        ///         "systemName": "辦公室行政支援系統",<br/>
        ///         "redirectURL": "%2FS200%2FS200F010116%2FEdit%3Fid%3Dc9a350f2-b42e-4d4d-92ea-f5a5cd34a07e%26identify%3DS200F010116",<br/>
        ///         "identify": "S200F010116",<br/>
        ///     }],  
        ///   "currentPage": 1,<br/>
        ///   "totalPages": 1,<br/>
        ///   "pageSize": 10,<br/>
        ///   "lastPage": 1,<br/>
        ///   "nextPage": 1,<br/>
        ///   "previousPage": 1,<br/>
        ///   "isFirstPage": true,<br/>
        ///   "isLastPage": true<br/>
        ///     }<br/>
        /// <br/>
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>

        [HttpPost("AdvSearchApprove")]
        public IActionResult AdvSearchApprove(AdvSearchApproveReq req)
        {
            try
            {
                var result = _bpmQueryService.AdvSearchApprove(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 查詢部門底下的員工資料
        /// </summary>
        /// <param name="deptID">部門代碼</param>
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        /// {<br/>
        ///  "getAllDeptMemberInfo": {<br/>
        ///    "data": [<br/>
        ///      {<br/>
        ///        "partnerflag": 0 欄位忽略，用不到,<br/>
        ///        "secureid": null 帳號=userid，但這欄位用不到，忽略,<br/>
        ///        "userid": "Administrator 帳號",<br/>
        ///        "username": "Administrator 姓名",<br/>
        ///        "isenabled": 1 是否啟用 1:啟用 0:未啟用,<br/>
        ///        "approveright": 0 是否有簽核權 1:有 0:沒有,<br/>
        ///        "sortorder": 0 資料排序順序編號<br/>
        ///      }  <br/>
        ///    ],<br/>
        ///    "successful": true,<br/>
        ///    "message": null<br/>
        ///  }<br/>
        ///}<br/>
        /// 
        /// ]]>
        /// 
        /// </remarks>

        [HttpGet("GetAllDeptMemberInfo")]
        public IActionResult GetAllDeptMemberInfo(string deptID)
        {
            try
            {
                var result = _bpmQueryService.GetAllDeptMemberInfo(deptID);
                return Ok(result);
            }
            catch (Exception ex)
            {                
                BPMService.ApiModels.Org.DeptMemberInfo deptMember=new BPMService.ApiModels.Org.DeptMemberInfo();
                deptMember.successful = false;
                deptMember.message = ex.Message;
                deptMember.data = new List<BPMService.ApiModels.Org.DeptMemberInfoDatum>();                
                _logger.LogError(ex, "Error retrieving applicant data list");
                return Ok(deptMember);
            }
        }

    }


}
