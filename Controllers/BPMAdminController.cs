using BPMService.ApiModels.Org;
using BPMService.Services;
using Microsoft.AspNetCore.Mvc;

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
    }
}
