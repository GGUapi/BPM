using BPMService.ApiModels.Absent;
using BPMService.ApiModels.AdvSearch;
using BPMService.ApiModels.Data;
using BPMService.ApiModels.Org;
using BPMService.Services;
using BPMService.ViewModels.Absent;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Packaging;
using SyscomBPM.ViewModels.Api;
using System.Collections.Generic;
using System.Text.Json;

namespace SyscomBPM.Controllers
{
    /// <summary>
    /// 提供給外部系統查詢桃機組織層級相關資料
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class B2eSyncController : ControllerBase
    {
        private readonly ILogger<B2eSyncController> _logger;
        private readonly ISyncService _syncService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly IBpmService _bpmService;

        public B2eSyncController(ILogger<B2eSyncController> logger,
            ISyncService syncService, IBpmQueryService bpmQueryService, IBpmService bpmService)
        {
            _logger = logger;
            _syncService = syncService;
            _bpmQueryService = bpmQueryService;
            _bpmService = bpmService;
        }

        /// <summary>
        /// 同步員工基本資料到 Bpm
        /// </summary>
        /// <param name="empDataList">員工基本資料清單</param>
        /// <remarks>員工資料清單，新增或修改都透過該方法進行對 BPM 做同步作業</remarks>
        /// <example>
        /// 
        /// 
        /// 
        /// </example>
        /// <returns></returns>

        /*[HttpPost("SyncEmpData2Bpm")]
        public IActionResult SyncEmpData2Bpm(object empDataList)
        {
            try
            {

                return Ok("");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }
        */
        /// <summary>
        /// 同步部門資料到 Bpm
        /// </summary>
        /// <param name="deptDataList">部門資料物件</param>
        /// <remarks>
        /// <![CDATA[
        /// 資料格式如下定義:<br/>
        /// 
        /// 
        /// 
        /// ]]>
        /// 
        /// </remarks>
        /// <example>
        /// 
        /// 
        /// 
        /// 
        /// </example>
        /// <returns></returns>
        /*[HttpPost("SyncDeptData2Bpm")]
        public IActionResult SyncDeptData2Bpm(object deptDataList)
        {
            try
            {

                return Ok("");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }*/

        /// <summary>
        /// 同步職稱資料到 Bpm
        /// </summary>
        /// <param name="jobTitleDataList">職稱資料物件</param>
        /// <remarks>
        /// <![CDATA[
        /// 資料格式如下定義:<br/>
        /// 
        /// 
        /// 
        /// ]]>
        /// 
        /// </remarks>
        /// <example>
        /// 
        /// 
        /// 
        /// 
        /// </example>
        /// <returns></returns>
        /*[HttpPost("SyncJobTitleData2Bpm")]
        public IActionResult SyncJobTitleData2Bpm(object jobTitleDataList)
        {
            try
            {

                return Ok("");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }*/

        //[HttpGet("QueryEmpData")]
        //public IActionResult QueryEmpData()
        //{
        //    try
        //    {
        //        string responseText = "{\"Data\":[{\"Id\":21285,\"EmpId\":\"A49920\",\"EmpName\":\"林祥生\",\"EmpNameEn\":null,\"DeptId\":131,\"DeptCode\":\"001\",\"DeptName\":\"總經理室\",\"DeptNameEn\":null,\"JobTitleCode\":\"3005\",\"JobTitleName\":\"總經理\",\"JobTitleNameEN\":null,\"Birthday\":\"1960-03-06T00:00:00\",\"AssumeDate\":\"2024-02-16T12:45:16.7833333\",\"LeaveDate\":\"2020-09-22T00:00:00\",\"UpdateDate\":\"2021-06-02T15:30:49.9966667\"}],\"Message\":\"\",\"Success\":true}";
        //        var res = JsonSerializer.Deserialize<object>(responseText);
        //        return Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving applicant data list");
        //        return StatusCode(500, "Internal server error");
        //    }

        //}


        /// <summary>
        /// ICD_BPM_0122 查詢桃機公司職稱資料
        /// </summary>
        /// <param name="jobTitleCode">職稱代碼(非必填)</param>
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        /// 回應資料定義如下:<br/>
        ///  {
        ///    "success"(是否成功): true,
        ///    "message"(回應描述 success, error): "success",
        ///    "data"(資料陣列): [
        ///      {
        ///        "jobTitleCode"(職稱代碼): "e00",
        ///        "jobTitleName"(職稱): "董事長",
        ///        "jobTitleNameEn"(英文職稱): null,
        ///        "grade"(職級): 0
        ///      },
        ///      {
        ///        "jobTitleCode": "e16",
        ///        "jobTitleName": "工會理事長",
        ///        "jobTitleNameEn": null,
        ///        "grade": 0     
        ///      },
        ///     ]
        ///  }
        /// ]]>
        /// </remarks>       
        /// <response code="200">回傳查詢結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("QueryJobTitle")]
        public IActionResult QueryJobTitle(string? jobTitleCode)
        {
            QueryEmpJobTitleDataRes resModel = new QueryEmpJobTitleDataRes();
            try
            {

                var res = _syncService.GetAllJobGradeInfo();
                List<QueryEmpJobTitleDatum> list = new List<QueryEmpJobTitleDatum>();
                if (res != null && !string.IsNullOrEmpty(jobTitleCode))
                {
                    res.Data = res.Data.Where(x => x.JobTitleCode.Contains(jobTitleCode)).ToList();
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// ICD_BPM_0124 請假代理人資料 (查詢未來且還沒執行的代理資料)
        /// </summary>
        /// <param name="beginDate">請假日期(起)，今天以後的 格式 yyyy-MM-dd </param>
        /// <param name="endDate">請假日期(迄)，今天以後的 格式 yyyy-MM-dd </param>
        /// <param name="empId">請假員工編號 (必填)</param>
        /// <returns></returns>
        /// <remarks>
        /// 回傳資料 data:[] 多筆<br/>
        /// {<br/>
        ///   "success": true,<br/>
        ///   "message": "success",<br/>
        ///   "data": [<br/>
        ///     {<br/>
        ///       "empId": "Administrator(請假人帳號)",<br/>
        ///       "empName": "Administrator(請假人姓名)",<br/>
        ///       "beginDate": "2024-09-03T00:00:00 (請假起日)",<br/>
        ///       "endDate": "2024-09-04T00:00:00 (請假訖日)",<br/>
        ///       "agentEmpId": "A87210(代理人帳號)",<br/>
        ///       "agentName": "周于然(代理人姓名)"<br/>
        ///     }<br/>
        ///   ]<br/>
        ///     }<br/>
        /// 
        /// </remarks>
        /// <response code="200">回傳查詢結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("QueryAgentEmpData")]
        public IActionResult QueryAgentEmpData(string? beginDate, string? endDate, string empId)
        {
            //BeginDate 請假日期(起) string? 格式: yyyy / MM / dd
            //EndDate 請假日期(迄) string? 格式: yyyy / MM / dd
            //EmpId 請假員工編號  string? 取得指定員工資料用

            //EmpAbsentDataSyncViewModel
            EmpAbsentDataSyncViewModel resModel = new EmpAbsentDataSyncViewModel();
            try
            {
                var res = _bpmService.GetAbsentList(empId, beginDate, endDate);
                if (res != null && res.getAbsentList != null && res.getAbsentList.data != null)
                {
                    List<EmpDataSyncViewModel> list = new List<EmpDataSyncViewModel>();
                    res.getAbsentList.data.ForEach(x =>
                    {
                        EmpDataSyncViewModel emp = new EmpDataSyncViewModel();
                        var account = _bpmQueryService.GetMemberInfo(x.accountID);
                        string accountName = "";
                        if (account != null)
                        {
                            accountName = account.accountName;
                        }
                        x.accountName = accountName;
                        emp.EmpId = x.accountID;
                        emp.AgentEmpId = x.accoundDept.FirstOrDefault()!.agentID;
                        emp.AgentName = x.accoundDept.FirstOrDefault()!.agentName;
                        emp.BeginDate = x.timeStart;
                        emp.EndDate = x.timeEnd;
                        emp.EmpName = accountName;
                        list.Add(emp);
                    });
                    resModel.Success = true;
                    resModel.Message = "";
                    resModel.Data = list;

                }
                return Ok(resModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }

        /// <summary>
        /// ICD_BPM_0124 請假代理人資料 (查詢過去 個人職務代理設定記錄)
        /// </summary>
        /// <param name="beginDate">請假日期(起) 格式 yyyy-MM-dd </param>
        /// <param name="endDate">請假日期(迄) 格式 yyyy-MM-dd </param>
        /// <param name="empId">請假員工編號 (必填)</param>
        /// <returns></returns>
        /// <remarks>
        /// 回傳資料 data:[] 多筆<br/>
        ///       {<br/>
        ///  "success": true,<br/>
        ///  "message": "",<br/>
        ///  "data": [<br/>
        ///{<br/>
        ///  "empId": "Administrator 請假人帳號(被代理人)",<br/>
        ///  "empName": "Administrator 請假人姓名(被代理人)",<br/>
        ///  "deptName": "系統服務科",請假人部門名稱(被代理人)<br/>
        ///  "beginDate": "2024-09-03 00:00:00 請假開始時間",<br/>
        ///  "endDate": "2024-09-04 00:00:00 請假結束時間",<br/>
        ///  "agentEmpId": "A87210" 代理人帳號,<br/>
        ///  "agentName": "周于然" 代理人姓名,<br/>
        ///  "agentDeptName": "維護處 代理人部門名稱",<br/>
        ///  "whoChanged": "Administrator 設定者帳號",<br/>
        ///  "whenChanged": "2024-09-02 14:29:50 設定時間",<br/>
        ///  "changedName": "Administrator 設定者姓名",<br/>
        ///  "version": 1  組織版本<br/>
        ///},<br/>
        ///{<br/>
        ///  "empId": "Administrator",<br/>
        ///  "empName": "Administrator",<br/>
        ///  "deptName": "系統服務科",<br/>
        ///  "beginDate": "2024-09-06 00:00:00",<br/>
        ///  "endDate": "2024-09-06 08:00:00",<br/>
        ///  "agentEmpId": "A87210",<br/>
        ///  "agentName": "周于然",<br/>
        ///  "agentDeptName": "維護處",<br/>
        ///  "whoChanged": "Administrator",<br/>
        ///  "whenChanged": "2024-09-05 10:39:03",<br/>
        ///  "changedName": "Administrator",<br/>
        ///  "version": 1<br/>
        ///}   <br/>
        ///  ]<br/>
        ///}<br/>
        /// 
        /// </remarks>
        /// <response code="200">回傳查詢結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("QueryAgentEmpDataHistory")]
        public IActionResult QueryAgentEmpDataHistory(string? beginDate, string? endDate, string empId)
        {
            //BeginDate 請假日期(起) string? 格式: yyyy / MM / dd
            //EndDate 請假日期(迄) string? 格式: yyyy / MM / dd
            //EmpId 請假員工編號  string? 取得指定員工資料用

            //EmpAbsentDataSyncViewModel
            EmpAbsentDataViewModel resModel = new EmpAbsentDataViewModel();
            try
            {
                var res = _bpmService.GetAbsentHistoryList(empId, beginDate, endDate);
                if (res != null && res.data != null)
                {
                    List<EmpAbsentViewModel> list = new List<EmpAbsentViewModel>();
                    res.data.ForEach(x =>
                    {
                        EmpAbsentViewModel emp = new EmpAbsentViewModel();
                        var account = _bpmQueryService.GetMemberInfo(x.accountID);
                        emp.EmpId = x.accountID;
                        emp.EmpName = x.memberName;
                        emp.DeptName = x.deptName;
                        emp.AgentEmpId = x.agentID;
                        emp.AgentName = x.agentName;
                        emp.AgentDeptName = x.agentDeptName;
                        emp.BeginDate = x.timeStart;
                        emp.EndDate = x.timeEnd;
                        emp.ChangedName = x.changedName;
                        emp.WhenChanged = x.whenChanged;
                        emp.WhoChanged = x.whoChanged;
                        emp.Version = x.version;
                        list.Add(emp);
                    });
                    resModel.Success = true;
                    resModel.Message = "";
                    resModel.Data = list;

                }
                return Ok(resModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }



        /// <summary>
        /// ICD_BPM_0123 查詢員工基本資料 
        /// 在BPM帳號資料中會有兩個分別為 1,2 順位的代理人(非請假時的職務代理人)
        /// 基本資料的順位代理人待 新人類解釋正確使用方式
        /// 
        /// </summary>
        /// <param name="empID">查詢的員工帳號(必填)</param>
        /// <remarks>
        /// <![CDATA[
        /// {<br/>
        ///   "data": [<br/>
        ///     {<br/>
        ///       "mobile": "" 行動電話,<br/>
        ///       "onlinedate": "2023-05-01T00:00:00" 到職日,<br/>
        ///       "viewcompanyid": "RootCompany" 公司代碼,<br/>
        ///       "description": "" 描述,<br/>
        ///       "email": "33701@test.airport.com" email,<br/>
        ///       "secureid": "33701" 帳號 = userid,<br/>
        ///       "tel": "" 公司電話,<br/>
        ///       "tel2": "" 分機,<br/>
        ///       "userid": "E35700" 帳號(員工編號),<br/>
        ///       "username": "余崇立" 姓名,<br/>
        ///       "expirationDate": "2199-12-12T00:00:00" 帳號到期日,<br/>
        ///       "agent1st": "" 第1順位代理人帳號,<br/>
        ///       "agent2nd": "",第2順位代理人帳號<br/>
        ///       "agent1stDisplay": null 第1順位代理人姓名,<br/>
        ///       "agent2ndDisplay": null 第2順位代理人姓名,<br/>
        ///       "structData":其他資料 [<br/>
        ///         {<br/>
        ///           "autoCounter": 6,<br/>
        ///           "approveright": 1 是否有簽核權 0:無 1:有,<br/>
        ///           "deptid": "d02" 部門代碼,<br/>
        ///           "autocounter1": 6 該筆資料序號,<br/>
        ///           "isenabled": 1 職務啟用 0:未啟用 1:啟用,<br/>
        ///           "ismainjob": 0 是否專職 0:否 1:是,<br/>
        ///           "jobgrade": 2 職級,<br/>
        ///           "titleid": "e04 職稱代碼",<br/>
        ///           "titlekey": "e04@2 職稱代碼@職級",<br/>
        ///           "instructor": "" 單線上級主管帳號<br/>
        ///     },<br/>
        ///         {<br/>
        ///           "autoCounter": 29,<br/>
        ///           "approveright": 1,<br/>
        ///           "deptid": "g03",<br/>
        ///           "autocounter1": 29,<br/>
        ///           "isenabled": 1,<br/>
        ///           "ismainjob": 1,<br/>
        ///           "jobgrade": 1,<br/>
        ///           "titleid": "e03",<br/>
        ///           "titlekey": "e03@1",<br/>
        ///           "instructor": "32002@g02"<br/>
        ///     }<br/>
        ///       ]<br/>
        ///     }<br/>
        ///   ],<br/>
        ///   "successful": true,<br/>
        ///   "message": null<br/>
        ///     } <br/>
        /// 
        /// 
        /// ]]>
        /// 
        /// </remarks>
        /// <returns></returns>
        [HttpGet("QueryEmpData")]
        public IActionResult QueryEmpData(string empID)
        {
            GetMemberData memberData = null;
            try
            {
                memberData = _syncService.GetEmpData(empID);                
            }
            catch (Exception ex)
            {
                memberData = new GetMemberData();
                memberData.successful = false;
                memberData.message = ex.Message;
                memberData.data = new List<MemberDatum>();
            }
            return Ok(memberData);
        }


        /// <summary>
        /// ICD_BPM_0123 修改員工資料
        /// </summary>
        ///<param name="empData">員工資料</param>      
        /// <remarks>
        /// <![CDATA[ 員工資料物件中的欄位說明:<br/>
        /// 公司代碼 companyID 預設 RootCompany<br/>
        /// 員工帳號 accountID<br/>
        /// 員工姓名 username<br/>
        /// 密碼 pass (實務應用 BPM 的帳號密碼都相同)<br/>
        /// 行動電話 mobile<br/>
        /// 公司電話 tel1<br/>
        /// 分機 tel2<br/>
        /// Email email<br/>
        /// 到職日期  onlineDate YYYY-MM-DD<br/>
        /// 備註 description<br/>
        /// 第一順位代理人帳號 agent1st<br/>
        /// 第二順位代理人帳號 agent2nd<br/>
        /// 
        /// 一個員工如果有多個職務，一定只有一個是專職
        /// dataStruct 物件表示職務資料設定 可多筆
        /// 部門代碼 deptID<br/>
        /// 職稱代碼 titleID<br/>
        /// 主管帳號 instructor<br/>
        /// 是否啟用 預設:0 未啟用 1:啟用 isenabled<br/>
        /// 是否專職 預設:0 否 1:是 ismainjob<br/>
        /// 職級  jobgrade<br/>
        /// 職稱代碼  titleid<br/>
        /// 職稱代碼  titlekey  值 組成方式 titleid@jobgrade <br/>
        /// 資料異動人員ID creator<br/>        
        /// ***** 刪除員工帳號，如果不是特別需要，只能使用修改員工資料將 是否啟用 isenabled 的值帶入 0  未啟用，表示軟刪除<br/>
        /// 
        /// request data :<br/>
        /// {<br/>
        ///       "mobile": "0937018681",<br/>
        ///       "onlinedate": "2024-09-10T00:00:00",<br/>
        ///       "viewcompanyid": "RootCompany",<br/>
        ///       "description": "good",<br/>
        ///       "email": "klhsu@me.com",<br/>
        ///       "secureid": "klhsu001",<br/>
        ///       "tel": "",<br/>
        ///       "tel2": "",<br/>
        ///       "userid": "klhsu001",<br/>
        ///       "username": "KL HSU",<br/>
        ///       "expirationDate": "2199-12-12T00:00:00",<br/>
        ///       "agent1st": "",<br/>
        ///       "agent2nd": "",<br/>
        ///       "agent1stDisplay": null,<br/>
        ///       "agent2ndDisplay": null,<br/>
        ///       "structData": [<br/>
        ///         {<br/>
        ///           "autoCounter": 777,<br/>
        ///           "approveright": 1,<br/>
        ///           "deptid": "d02",<br/>
        ///           "autocounter1": 777,<br/>
        ///           "isenabled": 0,<br/>
        ///           "ismainjob": 0,<br/>
        ///           "jobgrade": 2,<br/>
        ///           "titleid": "e04",<br/>
        ///           "titlekey": "e04@2",<br/>
        ///           "instructor": "",<br/>
        ///           "creator":"Administrator"<br/>
        ///     }<br/>
        ///       ]<br/>
        ///     }<br />
        ///  ]]>   
        /// </remarks>
        /// <returns>
        /// 
        /// </returns>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("UpdateEmpData")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateEmpData(EmpUpdDataReq empData)
        {
            try
            {
              
                /// 公司代碼 companyID 預設 RootCompany
                /// 員工帳號 accountID
                /// 員工姓名 name
                /// 密碼 pass
                /// 行動電話 mobile
                /// 公司電話 tel1
                /// 分機 tel2
                /// Email email
                /// 到職日期  onlineDate YYYY-MM-DD
                /// 備註 description
                /// 部門代碼 deptID
                /// 職稱代碼 titleID
                /// 主管帳號 instructor
                /// 資料異動人員ID creator
                /// 是否啟用 預設:0 未啟用 1:啟用 enabled
                /// 第一順位代理人帳號 agent1st
                /// 第二順位代理人帳號 agent2nd
               

                var result = _syncService.ModifyEmp(empData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }

        /// <summary>
        /// ICD_BPM_0123 新增員工資料
        /// </summary>
        ///<param name="empData">員工資料</param>      
        /// <remarks>
        /// 員工資料物件中的欄位說明:<br/>
        /// 公司代碼 companyID 預設 RootCompany<br/>
        /// 員工帳號 accountID<br/>
        /// 員工姓名 name<br/>
        /// 密碼 pass (實務應用 BPM 的帳號密碼都相同)<br/>
        /// 行動電話 mobile<br/>
        /// 公司電話 tel1<br/>
        /// 分機 tel2<br/>
        /// Email email<br/>
        /// 到職日期  onlineDate YYYY-MM-DD<br/>
        /// 帳號到期日 expirationDate  YYYY-MM-DD
        /// 備註 description<br/>        
        /// 第一順位代理人帳號 agent1st<br/>
        /// 第二順位代理人帳號 agent2nd<br/>
        /// 
        /// 一個員工如果有多個職務，一定只有一個是專職
        /// dataStruct 物件表示職務資料設定 可多筆
        /// 部門代碼 deptID<br/>
        /// 職稱代碼 titleID<br/>
        /// 主管帳號 instructor<br/>
        /// 是否啟用 預設:0 未啟用 1:啟用 isenabled<br/>
        /// 是否專職 預設:0 否 1:是 ismainjob<br/>
        /// 職級  jobgrade<br/>
        /// 職稱代碼  titleid<br/>
        /// 職稱代碼  titlekey  值 組成方式 titleid@jobgrade <br/>
        /// 資料異動人員ID creator<br/>        
        /// request ex:
        /// {
        ///   "companyID": "RootCompany",
        ///   "accountID": "klhsu001",
        ///   "name": "KL HSU",
        ///   "pass": "klhsu001",
        ///   "mobile": "0937018681",
        ///   "tel1": "",
        ///   "tel2": "",
        ///   "email": "klhsu@me.com",
        ///   "onlineDate": "2024-09-10",
        ///   "expirationDate": "2199-12-12",
        ///   "description": "good",
        ///   "agent1st": "H23340",
        ///   "agent2nd": "",
        ///   "empStructData": [
        ///          {
        ///           "approveright": 1,
        ///           "deptid": "d02",
        ///           "isenabled": 1,
        ///           "ismainjob": 0,
        ///           "jobgrade": 2,
        ///           "titleid": "e04",
        ///           "titlekey": "e04@2",
        ///           "instructor": "",
        ///           "creator":"Administrator"
        ///     }
        ///   ]
        ///     }
        /// 
        /// </remarks>
        /// <returns>
        /// 
        /// </returns>
        /// <response code="200">回傳儲存結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("CreateEmpData")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateEmpData(EmpDataReq empData)
        {
            try
            {
                /// <summary>
                /// 公司代碼 companyID 預設 RootCompany
                /// 員工帳號 accountID
                /// 員工姓名 name
                /// 密碼 pass
                /// 行動電話 mobile
                /// 公司電話 tel1
                /// 分機 tel2
                /// Email email
                /// 到職日期  onlineDate YYYY-MM-DD
                /// 備註 description
                /// 部門代碼 deptID
                /// 職稱代碼 titleID
                /// 主管帳號 instructor
                /// 資料異動人員ID creator
                /// 是否啟用 預設:0 未啟用 1:啟用 enabled
                /// 第一順位代理人帳號 agent1st
                /// 第二順位代理人帳號 agent2nd
                /// </summary>

                var result = _syncService.CreateEmp(empData);                
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }
        /// <summary>
        /// ICD_BPM_0124 簽核代理人資料，用員工帳號查詢基本資料設定的順位簽核代理人
        /// </summary>
        /// <param name="EmpId">員工編號(必填)</param>
        /// <returns></returns>
        /// <response code="200">回傳查詢結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpGet("QueryApprovalAgentEmpData")]
        public IActionResult QueryApprovalAgentEmpData(string empId)
        {
            EmpAbsentAgentDataViewModel resModel = new EmpAbsentAgentDataViewModel();
            try
            {
                var empData = _syncService.GetEmpData(empId);

                if (empData != null)
                {
                    List<EmpAbsentAgentViewModel> list = new List<EmpAbsentAgentViewModel>();

                    var dlist = empData.data;
                    list = dlist.Select(x => new EmpAbsentAgentViewModel()
                    {
                        EmpId = x.userid,
                        EmpName = x.username,
                        AgentEmpId1 = x.agent1st,
                        AgentEmpId2 = x.agent2nd,
                        AgentName1 = _bpmQueryService.GetMemberInfo(x.agent1st).accountName,
                        AgentName2 = _bpmQueryService.GetMemberInfo(x.agent2nd).accountName
                    }).ToList();
                    resModel.Data = list;
                    resModel.Success = true;
                    resModel.Message = "";
                    return Ok(resModel);
                }
                else
                {
                    resModel.Data = new List<EmpAbsentAgentViewModel>();
                    resModel.Success = true;
                    resModel.Message = "success";
                    return Ok(resModel);
                }
            }
            catch (Exception ex)
            {
                resModel.Data = new List<EmpAbsentAgentViewModel>();
                resModel.Success = false;
                resModel.Message = ex.Message;
                return Ok(resModel);
            }
        }

        /// <summary>
        /// ICD_BPM_0124  新增簽核代理人資料
        /// 請假時使用，新增簽核代理人，設定完成後，可決定是否發動知會通知信件給代理人
        /// </summary>
        /// <param name="req">簽核代理資料物件</param>
        /// <returns></returns>
        /// <remarks>
        /// <![CDATA[
        /// { <br/>
        /// "accountID":"(請假人)被代理人帳號",<br/>
        /// "deptID":"(請假人)被代理人任職部門",<br/>
        /// "timeStart":"代理時間(起) yyyy-MM-dd HH:mm 2024-09-06 00:00",<br/>
        /// "timeEnd":"代理時間(訖) yyyy-MM-dd HH:mm 2024-09-06 18:00",<br/>
        /// "agentID":"代理人帳號",<br/>
        /// "subject":"知會訊息主旨",<br/>
        /// "informContent":"知會訊息內文",<br/>
        /// "needNotify":false 是否需要發出通知<br/>
        /// }<br/>
        /// <br/>
        /// 回傳結果:<br/>
        /// {<br/>
        ///  "data": [<br/>
        ///    {<br/>
        ///      "absentID": "32284FAD-FCB3-440D-BEFF-92BFC69E4968"  職務代理設定 ID , 刪除設定時帶入使用<br/>
        ///    }<br/>
        ///  ],<br/>
        ///  "successful": true,<br/>
        ///  "message": ""<br/>
        ///}<br/>
        /// ]]>
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("AddApprovalAgentEmpData")]
        public IActionResult AddApprovalAgentEmpData(AbsentInfoReq req)
        {
            InsertAbsentRes res = null;
            try
            {
                res = _bpmService.InsertAbsentInfo(req.accountID, req.deptID, req.timeStart, req.timeEnd, req.agentID, req.subject, req.informContent, req.needNotify);
                return Ok(res.insertAbsentInfo);

            }
            catch (Exception ex)
            {
                res = new InsertAbsentRes();
                res.insertAbsentInfo = new InsertAbsentInfo()
                {
                    data = new List<InsertAbsentInfoDatum>(),
                    message = ex.Message,
                    successful = false
                };

                return Ok(res.insertAbsentInfo);
            }
        }

        /// <summary>
        /// ICD_BPM_0124 刪除簽核代理人資料
        /// </summary>
        /// <param name="absentID">簽核代理編號 GUID </param>
        /// <returns>true : 成功 ,false: 失敗</returns>
        /// <remarks>
        /// <![CDATA[
        /// 
        /// 回應結果:<br/>
        /// boolean true or false<br/>
        /// true 刪除成功<br/>
        /// fasle 刪除失敗<br/>
        /// 
        /// ]]>
        /// </remarks>
        /// <response code="200">回傳結果</response>
        /// <response code="500">系統錯誤</response>
        [HttpPost("DeleteApprovalAgentEmpData")]
        public IActionResult DeleteApprovalAgentEmpData(string absentID)
        {
            DelAbsentAgentRes res = new DelAbsentAgentRes();
            res.delAbsentAgent = new DelAbsentAgent();
            try
            {
                var re = _bpmService.DelAbsentInfo(absentID);                
                res.delAbsentAgent.successful = true;
                res.delAbsentAgent.message = "";
                res.delAbsentAgent.data = new List<object> { re };                
            }
            catch (Exception ex)
            {
                res.delAbsentAgent.successful = false;
                res.delAbsentAgent.message = ex.Message;
                res.delAbsentAgent.data = new List<object> { false };                
            }
            return Ok(res.delAbsentAgent);
        }


        /// <summary>
        /// ICD_BPM_0124 代理他人職務列表
        /// </summary>
        /// <param name="accountID">代理人帳號</param>
        /// <remarks>
        /// <![CDATA[
        /// {
        ///  "data": [
        ///    {
        ///      "totalCount": 1 (資料總筆數，這欄位用不到),
        ///      "version": 1 (組織版本),
        ///      "memberName": "于泳" 請假人(被代理人),
        ///      "deptName": "系統服務科" 請假人部門名稱,
        ///      "timeStart": "2024-09-07 00:00:00" 請假開始時間,
        ///      "timeEnd": "2024-09-07 08:00:00" 請假結束時間,
        ///      "changedName": "Administrator" 代理人姓名,
        ///      "whenChanged": "2024-09-06 14:45:18" 設定時間
        ///    }
        ///  ],
        ///  "successful": true,
        ///  "message": null
        ///}
        /// 
        /// 
        /// ]]>
        /// 
        /// </remarks>
        /// <returns></returns>
        [HttpPost("GetAbsentAgentData")]
        public IActionResult GetAbsentAgentData(string accountID)
        {
            try
            {
                var res = _bpmService.GetAbsentAgent(accountID);
                return Ok(res);
            }
            catch (Exception ex)
            {
                GetAbsentAgent res = new GetAbsentAgent();
                res.message = ex.Message;
                res.successful = false;
                res.data = new List<AbsentAgentDatum>();
                return Ok(res);
            }
        }
        private void FlattenDepartments(DeptInfoDatum dept, List<QueryDeptDatum> flatList)
        {


            QueryDeptDatum q = new QueryDeptDatum();
            q.Id = dept.id;
            q.DeptCode = dept.deptid;
            q.DeptName = dept.deptname;
            q.DeptNameEn = dept.deptname;
            q.DeptAbbr = dept.deptValue;
            q.ParentDeptCode = dept.parentid != null ? dept.parentid : "";
            q.ParentDeptName = dept.parentid != null ? _syncService.GetCurrDeptView(dept.parentid).DisplayName ?? "" : "";
            q.ManagerEmpId = dept.boss ?? "";
            q.ManagerEmpName = string.IsNullOrEmpty(dept.boss) ? "" : _bpmQueryService.GetMemberInfo(dept.boss).accountName ?? "";
            q.Enabled = dept.isenabled;
            q.Description = dept.deptValue;

            flatList.Add(q);
            if (dept.children != null)
            {
                foreach (var child in dept.children)
                {
                    FlattenDepartments(child, flatList);
                }
            }
        }


        /// <summary>
        /// ICD_BPM_0121 查詢部門資料
        /// </summary>        
        /// <param name="deptID">取得指定單位資料用 非必填，如果不填則帶入空字串，查詢全公司部門資料</param>
        /// <returns></returns>
        [HttpGet("QueryDept")]
        public IActionResult QueryDept(string? deptID)
        {
            QueryDeptRes resModel = null;
            try
            {
                var res = _syncService.GetAllDeptInfoByCompany("Administrator");
                if (res != null && res.GetAllDeptInfobyCompany != null && res.GetAllDeptInfobyCompany.data != null)
                {
                    List<QueryDeptDatum> list = new List<QueryDeptDatum>();
                    foreach (var x in res.GetAllDeptInfobyCompany.data)
                    {
                        FlattenDepartments(x, list);
                    }
                    if (!string.IsNullOrEmpty(deptID))
                    {
                        list = list.Where(x => x.DeptCode.Contains(deptID)).ToList();
                    }
                    resModel = new QueryDeptRes();
                    resModel.Success = true;
                    resModel.Message = "";
                    resModel.Data = list;
                }
            }
            catch (Exception e)
            {
                resModel = new QueryDeptRes();
                resModel.Success = false;
                resModel.Message = e.Message;
            }
            return Ok(resModel);
        }

        /// <summary>
        /// 查詢員工在途申請單 (使用主要的情境在 離職或留停時，在送簽核給各系統承辦人，讓承辦人查詢 離職\留停員工的在途表單資料
        /// </summary>
        /// <param name="req">查詢參數物件</param>
        /// <returns></returns>
        /// <remarks>
        /// 查詢參數物件的欄位資訊<br/>
        /// accountID 登入使用者的帳號 必填<br/>       
        /// searchStatus 狀態，不用填值   <br/>
        /// serialID 申請單編號 選填，預設填空值，空值叫做 ""，不是 null <br/>
        /// applicantDept 被查詢申請人部門代碼 選填，預設填空值，空值叫做 ""，不是 null <br/>
        /// applicantID 被查詢的申請人帳號 選填，預設填空值，空值叫做 ""，不是 null <br/>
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
        [HttpPost("QueryOngoingForms")]
        public IActionResult QueryOngoingForms(AdvSearchApplicantReq req)
        {
            DataTableModel<AdvSearchContentDatum> res = null;
            try
            {
                req.searchStatus = "0";
                res = _bpmQueryService.AdvSearchApplicant(req);
                
            }
            catch (Exception e)
            {
                
                List<AdvSearchContentDatum> list = new List<AdvSearchContentDatum>();
                res = new(list, list.Count, req.page, req.pageSize);                
            }
            return Ok(res);

        }
        /// <summary>
        /// ICD_BPM_0121 新增部門資料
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
        public IActionResult CreateDept(DeptInsertReq deptReq)
        {
            try
            {
                // <param name="accountID">登入使用者帳號</param>        
                // <param name="companyID">公司代碼</param>
                // <param name="deptID">部門代碼</param>
                // <param name="deptName">部門名稱</param>
                // <param name="parentID">上層部門代碼</param>
                // <param name="gradeID">組織層級代碼</param>
                // <param name="remark">說明</param>
                // <param name="isenabled">是否啟用，預設是 1 啟用</param>
                var result = _bpmService.InsertDept(deptReq.accountID, deptReq.companyID, deptReq.deptID, deptReq.deptName, deptReq.parentID ?? "", deptReq.gradeID ?? "", deptReq.remark ?? "", deptReq.isenabled=1);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving applicant data list");
                return StatusCode(500, "Internal server error");
            }

        }
        /// <summary>
        /// ICD_BPM_0121 修改部門資料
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
                // <param name="accountID">修改人帳號</param>        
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
        /// ICD_BPM_0121 刪除部門資料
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
