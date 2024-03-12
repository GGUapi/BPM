using BPMService.ApiModels.Org;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using OASWeb.ApiModels.FlowStart;
using OASWeb.ApiModels.UIBpmProfile;
using OASWeb.Services;
using System;

namespace SyscomBPM.Controllers
{
    /// <summary>
    /// BPM 查詢相關功能 WebApi
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BpmQueryController : ControllerBase
    {

        private readonly IBPMService _bpmService;
        private readonly ILogger<BpmQueryController> _logger;
        public BpmQueryController(IBPMService bpmService, ILogger<BpmQueryController> logger)
        {
            _bpmService = bpmService;
            _logger = logger;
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
                var result = _bpmService.GetApplicantDataList(accountID, systemType, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetNextApproveDataList")]
        public IActionResult GetNextApproveDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            try
            {
                var result = _bpmService.GetNextApproveDataList(accountID, systemType, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetRejectDataList")]
        public IActionResult GetRejectDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            try
            {
                var result = _bpmService.GetRejectDataList(accountID, systemType, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetDraftDataList")]
        public IActionResult GetDraftDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            try
            {
                var result = _bpmService.GetDraftDataList(accountID, systemType, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetApprovedDataList")]
        public IActionResult GetApprovedDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            try
            {
                var result = _bpmService.GetApprovedDataList(accountID, systemType, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetProcessDataList")]
        public IActionResult GetProcessDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            try
            {
                var result = _bpmService.GetProcessDataList(accountID, systemType, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetClosedDataList")]
        public IActionResult GetClosedDataList(string accountID, string systemType, int page = 1, int pageSize = 10)
        {
            try
            {
                var result = _bpmService.GetClosedDataList(accountID, systemType, page, pageSize);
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
                var result = _bpmService.GetUIBpmProfle(identify);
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
                var result = _bpmService.GetBpmDiagramInfo(identify);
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
                var result = _bpmService.GetBpmFormUISchemaData(uniqueID);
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
                var result = _bpmService.LoadUIData(accountID, requisitionID, identify);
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
                var result = _bpmService.GetMemberInfo(accountID);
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
                var result = _bpmService.GetViewRequisitionInfo(requisitionID);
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
                var result = _bpmService.GetFormMasterData(requisitionID, identify);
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
                var result = _bpmService.GetBpmRedirectUrl(requisitionID);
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
                var result = _bpmService.GetDraftInfo(requisitionID);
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
                var result = _bpmService.GetFlowApproveRenderdataBpmInfo(accountID, requisitionID, identify);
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
                var result = _bpmService.GetApplicantStartRenderdataBpmInfo(accountID, requisitionID, identify);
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
                var result = _bpmService.GetBpmSignedHistory(requisitionID);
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
                var result = _bpmService.GetRollbackAccountInfo(accountID, rollbackApprover, requisitionID);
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
                var result = _bpmService.Foresee(accountID, diagramID);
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
                var result = _bpmService.ViewNextSigner(requisitionID, accountID);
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
                var result = _bpmService.ViewNextSignerBeforeSubmit(accountID, diagramID);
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
                var result = _bpmService.ViewSigner(requisitionID, accountID);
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
                var result = _bpmService.ReadToasterBank(accountID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 檢查部門資料是否存在，如果要做新增或刪除部門資料都要先呼叫這個API
        /// 檢查存在狀態
        /// </summary>
        /// <param name="deptID"></param>        
        /// <returns></returns>        
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("CheckDeptDataExist")]
        public IActionResult CheckDeptDataExist(string deptID)
        {
            try
            {
                var result = _bpmService.CheckDeptDataExist(deptID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }
     
        /// <summary>
        /// 檢查部門是否有勾稽其他部門或帳號，刪除前要呼叫這個方法檢查
        /// </summary>
        /// <param name="deptID">部門代碼</param>
        /// <returns>回傳 true 為有勾稽其他資料，不能做刪除的動作</returns>  
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("DeptUseCheck")]
        public IActionResult DeptUseCheck(string deptID)
        {
            try
            {
                var result = _bpmService.DeptUseCheck(deptID);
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
