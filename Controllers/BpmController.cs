using BPMService.ApiModels.Candicate;
using BPMService.ApiModels.Draft;
using BPMService.ApiModels.Flow;
using BPMService.ApiModels.FlowStart;
using BPMService.ApiModels.Withdraw;
using BPMService.Services;
using Microsoft.AspNetCore.Mvc;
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

        private readonly IBpmService _bpmService;
        private readonly ILogger<BpmController> _logger;
        public BpmController(IBpmService bpmService, ILogger<BpmController> logger)
        {
            _bpmService = bpmService;
            _logger = logger;
        }


        /// <summary>
        /// 儲存草稿
        /// </summary>
        /// <param name="saveDraftReq">草稿內容</param>        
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
        public IActionResult SaveDraft(SaveDraftReq saveDraftReq)
        {
            try
            {
                var result = _bpmService.SaveDraft(saveDraftReq.accountID, saveDraftReq.requisitionID, saveDraftReq.identify, saveDraftReq.renderData, saveDraftReq.comment??"");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Save Draft");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 刪除草稿，在申請單尚未送出簽核時才可以使用的Api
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
        /// <param name="applicantStartReq">申請單資訊</param>        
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
        public IActionResult ApplicantStart(ApplicantStartReq applicantStartReq)
        {
            try
            {
                var result = _bpmService.ApplicantStart(applicantStartReq.accountID, applicantStartReq.requisitionID, applicantStartReq.identify, applicantStartReq.renderData);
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
        /// <param name="withdrawReq">撤單內容</param>

        /// <returns></returns>
        /// <remarks>
        /// 簽核階段，申請人或簽核人可以使用此方法撤銷申請單
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("Withdraw")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Withdraw(WithdrawRq withdrawReq)
        {
            try
            {
                var result = _bpmService.Withdraw(withdrawReq.accountID, withdrawReq.requisitionID, withdrawReq.remark);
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
        /// <param name="candidateReq">指派代理簽核內容</param>        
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
        public IActionResult FlowApproveTransfer(CandidateReq candidateReq)
        {
            try
            {
                var result = _bpmService.FlowApproveTransfer(candidateReq.accountID, candidateReq.transferAccountID, candidateReq.requisitionID, candidateReq.comment, candidateReq.renderData);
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
        /// <param name="flowRejectReq">駁回內容</param>        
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
        public IActionResult FlowReject2Previous(FlowRejectReq flowRejectReq)
        {
            try
            {
                var result = _bpmService.FlowReject2Previous(flowRejectReq.accountID, flowRejectReq.rollbackApprover, flowRejectReq.requisitionID,flowRejectReq.comment, flowRejectReq.renderData);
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
        /// <param name="flowRejectReq">駁回內容</param>        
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
        public IActionResult FlowReject2End(FlowReject2EndReq flowRejectReq)
        {
            try
            {
                var result = _bpmService.FlowReject2End(flowRejectReq.accountID, flowRejectReq.requisitionID, flowRejectReq.comment, flowRejectReq.renderData);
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
        /// 向前加簽的邏輯是，如果你指定加簽給某個部門的人，該部門的人要先簽核後，才會回到原簽核人手上，同意後往下一關走。
        /// 
        /// </summary>
        /// <param name="candidate2FrontReq">加簽內容</param>        
        /// <returns></returns>
        /// <remarks>
        /// 
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("AssignCandidate2Front")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult AssignCandidate2Front(Candidate2FrontReq candidate2FrontReq)
        {
            try
            {
                var result = _bpmService.AssignCandidate2Front(candidate2FrontReq.accountID, candidate2FrontReq.candidateApproverID, candidate2FrontReq.requisitionID);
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
        /// <param name="candidate2BackReq">指派加簽內容</param>        
        /// <returns></returns>
        /// <remarks>
        /// 申請單做此加簽操作時，如果指派給會簽的人後，自己要先做簽核同意，才會在被指定加簽的人畫面上看到這張待簽核表單，該員簽核後，送往該員的主管繼續簽核，完成最後一關時，為同意結束。       
        /// 
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("AssignCandidate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult AssignCandidate(Candidate2BackReq candidate2BackReq)
        {
            try
            {
                var result = _bpmService.AssignCandidate(candidate2BackReq.accountID, candidate2BackReq.candidateApproverID, candidate2BackReq.requisitionID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Assign Candidate");
                return StatusCode(500, "Internal server error");
            }
        }


        /*/// <summary>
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
        //[HttpPost("FlowApproveAgreeSimple")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public IActionResult FlowApproveAgreeSimple(string approverID, string requisitionID, string comment, string renderData)
        //{
        //    try
        //    {
        //        var result = _bpmService.FlowApproveAgreeSimple(approverID, requisitionID, comment, renderData);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error FlowApprove Agree");
        //        return StatusCode(500, "Internal server error");
        //    }
        //}
        */
        /// <summary>
        /// 申請單簽核-同意
        /// </summary>
        /// <param name="flowAgreeReq">簽核同意內容</param>        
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
        public IActionResult FlowApproveAgree(FlowAgreeReq flowAgreeReq)
        {
            try
            {
                var result = _bpmService.FlowApproveAgree(flowAgreeReq.approverID, flowAgreeReq.requisitionID, flowAgreeReq.comment, flowAgreeReq.renderData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error FlowApprove Agree");
                return StatusCode(500, "Internal server error");
            }
        }



    }


}
