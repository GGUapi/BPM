using BPMService.ApiModels.ProcessList;
using BPMService.Services;
using BPMService.ViewModels;
using BPMService.ViewModels.ApproveList;
using BPMService.ViewModels.Draft;
using BPMService.ViewModels.Reject;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MimeKit.Cryptography;
using SyscomBPM.HrModels;
using SyscomBPM.Models;

namespace SyscomBPM.Pages
{
    public class IndexModel : PageModel
    {
        private readonly OasDB _context;
        //private readonly HrDB _hrDB;
        private readonly IBpmService _bpmService;
        private readonly ISyncService _syncService;
        private readonly IBpmQueryService _bpmQueryService;
        private readonly ILogger<IndexModel> _logger;
        public readonly IConfiguration _configuration;
        public IList<RejectViewModel> Rejects = new List<RejectViewModel>();
        public IList<NextApproveViewModel> NextApproves { get; set; } = default!;
        public IList<ApproveDataViewModel> Approveds = new List<ApproveDataViewModel>();
        public IList<DraftViewModel> Drafts = new List<DraftViewModel>();
        public IList<ProcessDataViewModel> ProcessList = new List<ProcessDataViewModel>();
        public IndexModel(OasDB context,
            //HrDB hrDB,
            IConfiguration configuration, IBpmService bpmService, ISyncService syncService, ILogger<IndexModel> logger, IBpmQueryService bpmQueryService)
        {
            _context = context;
           // _hrDB = hrDB;
            _configuration = configuration;
            _bpmService = bpmService;
            _syncService = syncService;
            _logger = logger;
            _bpmQueryService = bpmQueryService;
        }




        //private void SyncRootDeptData(string rootDeptId)
        //{
        //    if (!_syncService.CheckDeptDataExist(rootDeptId))
        //    {
        //        var insertResult = _syncService.InsertDept(User.Identity.Name, "RootCompany", rootDeptId, "暫存新增部門 " + rootDeptId, "RootCompany", "", "新增資料庫" + rootDeptId, 1);
        //        if (insertResult)
        //        {
        //            //var rootInfo = _bpmService.GetAllDeptInfo(User.Identity.Name, rootDeptId);
        //            SyncDeptData(rootDeptId);
        //        }
        //    }
        //    else
        //    {
        //        SyncDeptData(rootDeptId);
        //    }
        //}
        //private void SyncDeptData(string rootDeptId)
        //{
        //    var depts = _hrDB.Depts.ToList();
        //    var todayDept = _syncService.GetAllDeptInfo(User.Identity.Name, rootDeptId);
        //    if (todayDept != null)
        //    {
        //        foreach (var t in todayDept)
        //        {
        //            var parentid = t.parentid;
        //            var children = t.children;
        //            var deptid = t.deptid;
        //            var deptname = t.deptname;
        //            var gradeid = t.gradeid;
        //            var gradeName = t.gradename;
        //            foreach (var dbDept in depts)
        //            {
        //                var dbDeptCode = dbDept.Code;
        //                var dbDeptName = dbDept.Name;
        //                string dbUpdate = string.Format("{0:yyyy-MM-dd HH:MM:ss}", dbDept.UpdateDate ?? dbDept.CreateDate);
        //                if (!_syncService.CheckDeptDataExist(dbDeptCode))
        //                {
        //                    bool isCreated = _syncService.InsertDept(User.Identity.Name, "RootCompany", dbDeptCode, dbDeptName, rootDeptId, "", "新增" + dbDeptName + " 異動日期:" + dbUpdate, 1);
        //                }
        //                else
        //                {
        //                    bool isUpdated = _syncService.UpdateDept(User.Identity.Name, "RootCompany", dbDeptCode, dbDeptCode, dbDeptName, deptid, "", "修改" + dbDeptName + " 異動日期:" + dbUpdate, 1);
        //                }
        //            }
        //        }
        //    }
        //}
        //private void SyncJobGradeData()
        //{
        //    //同步職稱層級資料
        //    var jobList = _hrDB.JobTitles.ToList();
        //    foreach (var job in jobList)
        //    {
        //        if (!_syncService.JobGradeRepeatCheck(job.Code))
        //        {
        //            bool jobCreated = _syncService.InsertJobGrade("RootCompany", User.Identity.Name, job.Code, job.Name, 99);
        //            _logger.LogDebug("jobCreated {0}", jobCreated);
        //        }
        //        else
        //        {
        //            bool isUpdated = _syncService.UpdateJobGrade("RootCompany", User.Identity.Name, job.Code, job.Name, 99);
        //            _logger.LogDebug("isUpdated {0}", isUpdated);
        //        }
        //    }

        //}
        //private async Task SyncEmpData()
        //{
        //    var empList = await _hrDB.EmpData.Include(x => x.JobTitle).Select(x => new EmpDataReq
        //    {
        //        accountID = x.EmpId,
        //        name = x.EmpName,
        //        deptID = x.Dept.Code,
        //        titleID = x.JobTitle!.Code,
        //        onlineDate = string.Format("{0:yyyy-MM-dd}", x.AssumeDate),
        //        creator = User!.Identity!.Name!,
        //        companyID = "RootCompany",
        //        instructor="",
        //        email = "",
        //        mobile = "",
        //        pass = x.EmpId
        //    }).ToListAsync();

        //    //var empDataList=_hrDB.VwEmpData.ToList();
        //    foreach (var emp in empList)
        //    {
        //        if (!_syncService.EmpExistCheck(emp.accountID))
        //        {
        //            bool success = _syncService.InsertEmp(emp);
        //            _logger.LogDebug("allDeptInfoList {0}", success);
        //        }
        //        else
        //        {
        //            bool success = _syncService.UpdateEmp(emp);
        //            if (success)
        //            {
        //                _syncService.UpdateEmpPass(emp.accountID, emp.accountID);
        //                _logger.LogDebug("update allDeptInfoList {0}", emp.accountID);
        //            }
        //            _logger.LogDebug("update allDeptInfoList {0}", emp.accountID);
        //        }
        //    }
        //}
        public async Task OnGetAsync()
        {
            var systemType =_configuration["SystemType"] ?? "";
            var userName = User.Identity.Name;
            NextApproveDataReq nextReq = new NextApproveDataReq();
            nextReq.accountID = userName;
            nextReq.systemType = systemType;
            nextReq.page = 1;
            nextReq.pageSize = 99999;
            var nt = _bpmQueryService.GetNextApproveDataList(nextReq);
            nt.Items=nt.Items.OrderByDescending(x => x.ApplicantDateTime).ToList();
            NextApproves = nt.Items;

           /* RejectedDataReq rejReq = new RejectedDataReq();
            rejReq.accountID = userName;
            rejReq.systemType = systemType;
            rejReq.page = 1;
            rejReq.pageSize = 99999;
            var rt = _bpmQueryService.GetRejectDataList(rejReq);
            rt.Items = rt.Items.OrderByDescending(x => x.applicantDateTime).ToList();
            Rejects = rt.Items;

            ApprovedDataReq approvedDataReq = new ApprovedDataReq();
            approvedDataReq.accountID = userName;
            approvedDataReq.systemType = systemType;
            approvedDataReq.page = 1;
            approvedDataReq.pageSize = 99999;
            var at = _bpmQueryService.GetApprovedDataList(approvedDataReq);
            at.Items = at.Items.OrderByDescending(x => x.applicantDateTime).ToList();
            Approveds = at.Items;

            DraftDataReq draftDataReq = new DraftDataReq();
            draftDataReq.accountID = userName;
            draftDataReq.systemType = systemType;
            draftDataReq.page = 1;
            draftDataReq.pageSize = 99999;
            var dt = _bpmQueryService.GetDraftDataList(draftDataReq);
            dt.Items = dt.Items.OrderByDescending(x => x.savedTime).ToList();
            Drafts = dt.Items;

            ProcessDataReq processDataReq = new ProcessDataReq();
            processDataReq.accountID = userName;
            processDataReq.systemType = systemType;
            processDataReq.page = 1;
            processDataReq.pageSize = 99999;

            var pt = _bpmQueryService.GetProcessDataList(processDataReq);
            pt.Items = pt.Items.OrderByDescending(x => x.applicantDateTime).ToList();
            ProcessList = pt.Items;*/

           // var depts = _hrDB.Depts.ToList();
           //logger.LogDebug("depts {0}", depts);


            //部門代碼如有異動
            //若是透過同步而來，可忽略待其同步完畢後即可正常使用

            //但如若是手動維護組織的話
            //不可擅自於組織資料表中直接變更 DeptID
            //會造成許多系統層面的問題發生

            //以下分成兩個須調整的方向與您說明
            //1.
            //若原先資訊部代碼從 IT 變更為 MIS
            //需要先建立新的資訊部的部門後
            //再將此部門底下的人搬移至此部門底下
            //方可將原部門停用
            //並於 NUP 資料庫中執行以下命令
            //exec ReInsDeptNestedModelVal
            //藉此讓系統自動處理 FSe7en_Org_DeptNestedModel 資料表

            //2.
            //由於部門代碼的更動
            //會造成原先起單、簽核時所對應的部門不正確
            //需要採用表單的批次功能，如附圖

            //將原先簽核、申請的資料進行變更
            //1.先建立BPM 上組織 部門 YYYMMDD 今天日期的部門
            //string today = "20240318";
            //SyncRootDeptData(today);
            // _syncService.SyncRootDeptData(User!.Identity!.Name!,"20240318");
            //同步職稱層級資料
            //SyncJobGradeData();
            // _syncService.SyncJobGradeData(User!.Identity!.Name!);
            //同步員工資料
            //await  SyncEmpData();
            //_syncService.SyncEmpData();

        }
    }
}