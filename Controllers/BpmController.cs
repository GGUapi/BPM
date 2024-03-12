using App_Code.ApiModels.Guid;
using BPMService.ApiModels.Org;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OASWeb.ApiModels.FlowStart;
using OASWeb.ApiModels.UIBpmProfile;
using OASWeb.Services;
using OASWeb.ViewModels;
using OASWeb.ViewModels.ApproveList;
using OASWeb.ViewModels.Draft;
using OASWeb.ViewModels.Reject;
//using Swashbuckle.AspNetCore.Annotations;

namespace SyscomBPM.Controllers
{
    /// <summary>
    /// BPM 流程 WebApi
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BpmController : ControllerBase
    {

        private readonly IBPMService _bpmService;
        private readonly ILogger<BpmController> _logger;
        public BpmController(IBPMService bpmService, ILogger<BpmController> logger)
        {
            _bpmService = bpmService;
            _logger = logger;
        }


        /// <summary>
        /// 儲存草稿
        /// </summary>
        /// <param name="accountID">帳號</param>
        /// <param name="requisitionID">申請單序號 GUID</param>
        /// <param name="identify">表單識別碼</param>
        /// <param name="renderData">表單UI內容</param>
        /// <param name="comment">簽核意見</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("SaveDraft")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult SaveDraft(string accountID, string requisitionID, string identify, string renderData, string comment = "")
        {
            try
            {
                var result = _bpmService.SaveDraft(accountID, requisitionID, identify, renderData, comment);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Save Draft");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 刪除草稿
        /// </summary>
        /// <param name="accountID">填單人帳號</param>
        /// <param name="uniqueID">申請單序號 GUID</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("RemoveDraft")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult RemoveDraft(string accountID, int uniqueID)
        {
            try
            {
                var result = _bpmService.RemoveDraft(accountID, uniqueID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Remove Draft");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 送出申請單-起單
        /// </summary>
        /// <param name="accountID">申請人帳號</param>
        /// <param name="requisitionID">申請單序號 GUID</param>
        /// <param name="identify">申請單識別碼</param>
        /// <param name="renderData">表單內容</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("ApplicantStart")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ApplicantStart(string accountID, string requisitionID, string identify, string renderData)
        {
            try
            {
                var result = _bpmService.ApplicantStart(accountID, requisitionID, identify, renderData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Applicant Start");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 撤銷申請單
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("Withdraw")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Withdraw(string accountID, string requisitionID, string remark)
        {
            try
            {
                var result = _bpmService.Withdraw(accountID, requisitionID, remark);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Withdraw");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 申請單-指派代理人簽核
        /// </summary>
        /// <param name="accountID">簽核人帳號</param>
        /// <param name="transferAccountID">指派代理人帳號</param>
        /// <param name="requisitionID">申請單序號</param>        
        /// <param name="comment">簽核意見</param>
        /// <param name="renderData">表單資料</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("FlowApproveTransfer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FlowApproveTransfer(string accountID, string transferAccountID, string requisitionID, string? comment, string renderData)
        {
            try
            {
                var result = _bpmService.FlowApproveTransfer(accountID, transferAccountID, requisitionID, comment, renderData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Flow Approve Transfer");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 申請單-駁回至指定步驟
        /// </summary>
        /// <param name="accountID">簽核人帳號</param>
        /// <param name="rollbackApprover">退回指定使用者帳號</param>
        /// <param name="requisitionID">申請單序號</param>
        /// <param name="identify">表單識別碼</param>
        /// <param name="comment">駁回意見(必填)</param>
        /// <param name="renderData">表單資料</param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("FlowReject2Previous")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FlowReject2Previous(string accountID, string rollbackApprover, string requisitionID, string identify, string comment, string renderData)
        {
            try
            {
                var result = _bpmService.FlowReject2Previous(accountID, rollbackApprover, requisitionID, identify, comment, renderData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error FlowReject to Previous");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 申請單-駁回結束
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="identify"></param>
        /// <param name="comment">駁回意見(必填)</param>
        /// <param name="renderData"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("FlowReject2End")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FlowReject2End(string accountID, string requisitionID, string identify, string comment, string renderData)
        {
            try
            {
                var result = _bpmService.FlowReject2End(accountID, requisitionID, identify, comment, renderData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error FlowReject to End");
                return StatusCode(500, "Internal server error");
            }
        }


        /// <summary>
        /// 申請單 向前 臨時加簽，需要其他人會簽時使用本 API,將申請單轉送給 指派的簽核人會簽
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="candidateApproverID"></param>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("AssignCandidate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult AssignCandidate2Front(string accountID, string candidateApproverID, string requisitionID)
        {
            try
            {
                var result = _bpmService.AssignCandidate2Front(accountID, candidateApproverID, requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Assign Candidate");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 申請單 臨時加簽，需要其他人會簽時使用本 API,將申請單轉送給 指派的簽核人會簽
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="candidateApproverID"></param>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("AssignCandidate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult AssignCandidate(string accountID, string candidateApproverID, string requisitionID)
        {
            try
            {
                var result = _bpmService.AssignCandidate(accountID, candidateApproverID, requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Assign Candidate");
                return StatusCode(500, "Internal server error");
            }
        }


        /// <summary>
        /// 申請單簽核-同意
        /// </summary>
        /// <param name="approverID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="comment"></param>
        /// <param name="renderData"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("FlowApproveAgreeSimple")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FlowApproveAgreeSimple(string approverID, string requisitionID, string comment, string renderData)
        {
            try
            {
                var result = _bpmService.FlowApproveAgreeSimple(approverID, requisitionID, comment, renderData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error FlowApprove Agree");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 申請單簽核-同意
        /// </summary>
        /// <param name="approverID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="comment"></param>
        /// <param name="renderData"></param>
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("FlowApproveAgree")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FlowApproveAgree(string approverID, string requisitionID, string comment, string renderData)
        {
            try
            {
                var result = _bpmService.FlowApproveAgree(approverID, requisitionID, comment, renderData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error FlowApprove Agree");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 新增部門資料
        /// </summary>
        ///<param name="deptReq">部門資料</param>
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <returns>
        /// 
        /// </returns>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("InsertDept")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult InsertDept(DeptInsertReq deptReq)
        {
            try
            {
                // <param name="accountID">登入使用者帳號</param>
                // <param name="deptID">部門代碼</param>
                // <param name="deptName">部門名稱</param>
                // <param name="parentDeptID">上層部門</param>
                // <param name="supervisorID">部門主管</param>
                // <param name="remark">說明</param>
                // <param name="isenabled">是否啟用 預設 1 啟用 0: 未啟用</param>
                var result = _bpmService.InsertDept(deptReq.accountID, deptReq.deptID, deptReq.deptName, deptReq.parentDeptID ?? "", deptReq.supervisorID ?? "", deptReq.remark ?? "", deptReq.isenabled);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }
        /// <summary>
        /// 修改部門資料
        /// </summary>
        ///<param name="deptReq">部門資料</param>      
        /// <remarks>
        /// 
        /// 
        /// 
        /// </remarks>
        /// <returns>
        /// 
        /// </returns>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("UpdateDept")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateDept(DeptUpdateReq deptReq)
        {
            try
            {
                // <param name="accountID">登入使用者帳號</param>        
                // <param name="deptID">部門代碼</param>
                // <param name="deptName">部門名稱</param>
                // <param name="parentDeptID">上層部門代碼</param>
                // <param name="supervisorID">主管帳號</param>
                // <param name="remark">說明</param>
                // <param name="isenabled">是否啟用，預設是 1 啟用</param>

                var result = _bpmService.InsertDept(deptReq.accountID, deptReq.deptID, deptReq.deptName, deptReq.parentDeptID ?? "", deptReq.supervisorID ?? "", deptReq.remark ?? "", deptReq.isenabled);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }

        /// <summary>
        /// 刪除部門資料
        /// </summary>     
        /// <param name="deptID">部門代碼</param>
        /// <returns></returns>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("DeleteDept")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult DeleteDept(string deptID)
        {
            try
            {
                var result = _bpmService.DeleteDept(deptID);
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
