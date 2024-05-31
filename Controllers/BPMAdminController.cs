using BPMService.ApiModels.Absent;
using BPMService.ApiModels.Org;
using BPMService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;

namespace SyscomBPM.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class BPMAdminController : ControllerBase
    {
        private readonly IBpmService _bpmService;
        private readonly ILogger<BPMAdminController> _logger;
        public BPMAdminController(IBpmService bpmService, ILogger<BPMAdminController> logger)
        {
            _bpmService = bpmService;
            _logger = logger;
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
                // <param name="companyID">公司代碼</param>
                // <param name="deptID">部門代碼</param>
                // <param name="deptName">部門名稱</param>
                // <param name="parentID">上層部門代碼</param>
                // <param name="gradeID">主管帳號</param>
                // <param name="remark">說明</param>
                // <param name="isenabled">是否啟用，預設是 1 啟用</param>
                var result = _bpmService.InsertDept(deptReq.accountID, deptReq.companyID, deptReq.deptID, deptReq.deptName, deptReq.parentID ?? "", deptReq.gradeID ?? "", deptReq.remark ?? "", deptReq.isenabled);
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
                // <param name="companyID">公司代碼</param>
                // <param name="oldDeptID">原部門代碼</param>
                // <param name="deptID">部門代碼</param>
                // <param name="deptName">部門名稱</param>
                // <param name="parentID">上層部門代碼</param>
                // <param name="gradeID">主管帳號</param>
                // <param name="remark">說明</param>
                // <param name="isenabled">是否啟用，預設是 1 啟用</param>

                var result = _bpmService.UpdateDept(deptReq.accountID, deptReq.companyID, deptReq.oldDeptID, deptReq.deptID, deptReq.deptName, deptReq.parentID ?? "", deptReq.gradeID ?? "", deptReq.remark ?? "", deptReq.isenabled);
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


        #region 職務代理人相關功能

        /// <summary>
        /// 新增職務代理人設定
        /// </summary>     
        /// <param name="accountID">被代理人帳號</param>
        /// <param name="timeStart">代理開始時間 yyyy/mm/dd HH:MM ex:2024/05/03 20:00 </param>
        /// <param name="timeEnd">代理開始時間  yyyy/mm/dd HH:MM </param>
        /// <returns></returns>
        /// <remarks>回傳 true 表示可以新增職務代理資料，false 表示已經設定，前端顯示文字資訊為 [時間範圍已存在現有代理中]</remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("AbsentTimeCheck")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult AbsentTimeCheck(string accountID, string timeStart, string timeEnd)
        {
            try
            {
                var result = _bpmService.GetAbsentTimeCheck(accountID, timeStart, timeEnd);
                if (result != null && result.getAbsentTimeCheck != null && result.getAbsentTimeCheck.data != null)
                {
                    return Ok(result.getAbsentTimeCheck.data.Count == 0);
                }
                else
                {
                    return Ok(false);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }


        /// <summary>
        /// 新增職務代理人設定
        /// </summary>     
        /// <param name="accountID">被代理人帳號</param>
        /// <param name="deptID">被代理人任職部門</param>
        /// <param name="timeStart">代理開始時間 yyyy/mm/dd HH:MM ex:2024/05/03 20:00 </param>
        /// <param name="timeEnd">代理結束時間  yyyy/mm/dd HH:MM </param>
        /// <param name="agentID">代理人帳號</param>
        /// <param name="subject">知會訊息主旨</param>
        /// <param name="informContent">知會訊息內文</param>
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        /// 
        /// Response Content:
        /// {
        ///  "insertAbsentInfo": {
        ///    "data": [
        ///      {
        ///      "absentID": "450602D6-E782-4A23-8F76-1E6BCF9DE9C3"
        ///      }
        ///     ],
        ///     "successful": true,
        ///     "message": null
        ///   }
        /// }
        /// ]]>
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("InsertAbsentInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult InsertAbsentInfo(string accountID, string deptID, string timeStart, string timeEnd, string agentID, string subject, string informContent)
        {
            try
            {
                var result = _bpmService.InsertAbsentInfo(accountID, deptID, timeStart, timeEnd, agentID, subject, informContent);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 新增職務代理人設定
        /// </summary>     
        /// <param name="req">設定職務代理人資料物件</param>    
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        ///
        /// {
        ///     "accountID": "E35700",
        ///     "timeStart": "2024-05-16 09:00:00",
        ///     "timeEnd": "2024-05-16 20:00:00",
        ///     "accoundDept": [
        ///       {
        ///         "deptName": "資通處",
        ///         "deptID": "d02",
        ///         "agentID": "S30050",
        ///         "agentName": "洪崇誠",
        ///         "subject": "洪崇誠代簽",
        ///         "informContent": "請洪崇誠代簽"
        ///   },
        ///      {
        ///        "deptName": "副總經理",
        ///        "deptID": "g03",
        ///        "agentID": "U120066299",
        ///        "agentName": "胡榮豐",
        ///        "subject": "胡榮豐代簽",
        ///        "informContent": "請胡榮豐代簽"
        ///    }
        ///    ]
        ///    }
        ///    
        /// 
        /// Response Content :
        /// {
        ///  "insertAbsentInfo": {
        ///   "data": [
        ///     {
        ///       "absentID": "7B5AFFD0-BA0F-43B0-A8D9-2F59CE9AA00F"
        ///    }
        ///    ],
        ///    "successful": true,
        ///    "message": null
        ///     }
        ///     }
        /// ]]>
        /// </remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("InsertAbsentInfoList")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult InsertAbsentInfoList(InsertAbsentAgentReq req)
        {
            try
            {                
                if(req == null)
                {
                    return NotFound();
                }

                var result = _bpmService.InsertAbsentInfo(req);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 刪除職務代理人設定
        /// </summary>     
        /// <param name="absentID">職務代理設定序號</param>
        /// <returns></returns>
        /// <remarks>回傳 true 表示刪除成功</remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("DelAbsentInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult DelAbsentInfo(string absentID)
        {
            try
            {
                var result = _bpmService.DelAbsentInfo(absentID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        /// <summary>
        /// 查詢職務代理人設定資料清單
        /// </summary>     
        /// <param name="accountID">被代理人帳號</param>
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        /// {
        ///  "getAbsentList": {
        ///    "data": [
        ///      {
        ///        "accoundDept": [
        ///          {
        ///            "deptName": "系統服務科",
        ///            "deptID": "sa01",
        ///            "agentID": "Q16400",
        ///            "agentName": "曾少萍"
        ///          }
        ///        ],
        ///        "absentID": "942D7535-B36C-4CAC-990C-29B5565D145D",
        ///        "accountID": "Administrator",
        ///        "status": 1,
        ///        "timeStart": "2024-05-07 00:00:00",
        ///        "timeEnd": "2024-05-07 20:00:00",
        ///        "version": 1,
        ///        "whoChanged": "Administrator",
        ///        "whenChanged": "2024-05-07 14:31:51"
        ///      }
        ///    ],
        ///    "successful": true,
        ///    "message": null
        ///  }
        ///}
        /// 
        /// ]]>
        /// 
        /// <remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetAbsentList")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetAbsentList(string accountID)
        {
            try
            {
                var result = _bpmService.GetAbsentList(accountID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// 查詢被代理人任職的部門資料，會有多筆，一個人可能身兼數職
        /// </summary>     
        /// <param name="accountID">被代理人帳號</param>
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        /// [
        ///      {
        ///         "deptName": "資通處",
        ///         "deptID": "d02"
        ///     },
        ///     {
        ///         "deptName": "副總經理",
        ///         "deptID": "g03"
        ///     }
        /// ]
        /// 
        /// ]]>
        /// 
        /// <remarks>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("GetAbsentAndDelegateDept")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetAbsentAndDelegateDept(string accountID)
        {
            try
            {
                var result = _bpmService.GetAbsentAndDelegateDept(accountID);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        #endregion
    }
}
