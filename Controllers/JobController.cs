using BPMService.ApiModels.Org;
using BPMService.Services;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using BPMService.NUPModels;

using SyscomBPM.ViewModels;

namespace SyscomBPM.Controllers
{
    /// <summary>
    /// https://www.hangfire.io/overview.html
    /// 排程使用套件，實作方式參考網址
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly ILogger<JobController> _logger;
        private readonly ISyncService _syncService;
        HelloJob jobbbb = new HelloJob();

        public JobController(ISyncService syncService, ILogger<JobController> logger)
        {

            _syncService = syncService;
            _logger = logger;
        }

        [HttpPost]
        [Route("recurring")]
        public IActionResult Recurring()
        {
            //單次立即執行
            BackgroundJob.Enqueue("single", () => Console.WriteLine("單次!"));
            return Ok($"Recurring job started, single");
        }
        [HttpPost]
        [Route("recurring2")]
        public IActionResult Recurring2()
        {
            //單次10秒後執行
            BackgroundJob.Schedule("10second", () => Console.WriteLine("10秒後執行!"), TimeSpan.FromSeconds(10));
            return Ok($"Recurring job started, 10second");
        }
        [HttpPost]
        [Route("syncJobInfo")]
        public IActionResult syncJobInfo()
        {
            //tempDb.JobTitleInfos
            //重複執行，預設為每天00:00啟動
            // RecurringJob.AddOrUpdate("syncJobInfo", () => _syncService.SyncJobTitleData("Administrator"), Cron.MinuteInterval(1));
            //_syncService.SyncJobTitleData("Administrator");
            //return Ok($"Recurring job started, mails will send in every minute");
            OrgSyncInfo res = new OrgSyncInfo();
            res.CreateList = new List<OrgSyncInfoData>();
            res.UpdateList = new List<OrgSyncInfoData>();
            res.ErrorList = new List<OrgSyncInfoData>();
            //同步職稱層級資料
            List<Fse7enOrgJobTitle2Grade> jobList = new List<Fse7enOrgJobTitle2Grade>();
            var hrJobs = _syncService.QueryEmpJobTitleFromHRApi("");



            //var hrRes = QueryEmpFromHRApi("", "");
            if (hrJobs != null && hrJobs.Data.Count > 0)
            {
                //jobList = hrJobs.Select(x => new Fse7enOrgJobTitle2Grade
                //{
                //    AutoCounter = nupDb.Fse7enLangJobTitle2Grades.Max(j => ) + 1,
                //    CompanyId = "RootCompany",
                //    TitleId = x.JobTitleCode,
                //    DisplayName = x.JobTitleName,
                //    JobGrade = 99,
                //    SortOrder = 0,
                //    Version = 1,
                //    WhenChanged = DateTime.Now,
                //    WhoChanged = "Administrator"
                //}).ToList();

                Console.WriteLine("所有職稱 " + jobList);
            }
            foreach (var job in jobList)
            {
                try
                {
                    //NUPTempDb nUPTempDb = new NUPTempDb();
                    if (!_syncService.JobGradeRepeatCheck(job.TitleId))
                    {
                        bool b = _syncService.InsertJobGrade("RootCompany", "Administrator", job.TitleId, job.DisplayName, 99);
                        // bool jobCreated = InsertJobGrade("RootCompany", "", job.TitleId, job.DisplayName, 99);                       
                        //JobTitleInfo jobTitleInfo = new JobTitleInfo();
                        //jobTitleInfo.Code = job.JobTitleCode;
                        //jobTitleInfo.TitleName= job.JobTitleName;
                        //jobTitleInfo.Grade = 99;
                        //nUPTempDb.JobTitleInfos.AddAsync(jobTitleInfo);                        
                        //nUPTempDb.SaveChangesAsync();
                        res.CreateList.Add(new OrgSyncInfoData { Code = job.TitleId, Name = job.DisplayName });
                    }
                    else
                    {
                        string jobTitleId = "";
                        var allJobs = _syncService.GetAllJobGradeInfo();
                        if (allJobs != null && allJobs.Data != null)
                        {
                            allJobs.Data.ForEach(x =>
                            {
                                if (x.JobTitleCode == job.TitleId)
                                {
                                    jobTitleId = x.JobTitleCode;
                                }
                            });
                        }
                        var jobInfo = _syncService.GetJobGradeInfo(jobTitleId);
                        //var oldJob= nUPTempDb.JobTitleInfos.Where(x => x.Code == job.JobTitleCode).FirstOrDefault();
                        //if(oldJob!=null)
                        //{                            
                        //  oldJob.TitleName = job.JobTitleName;
                        // oldJob.Grade = jobInfo.Grade;
                        //nUPTempDb.JobTitleInfos.Update(oldJob);
                        //nUPTempDb.SaveChangesAsync();
                        bool isUpdated = _syncService.UpdateJobGrade("RootCompany", "Adminidtrator", job.TitleId, job.DisplayName, jobInfo != null ? jobInfo.Grade : 99);
                        //_logger.LogDebug("isUpdated {0}", isUpdated);
                        //                            res.UpdateList.Add(new OrgSyncInfoData { Code = job.JobTitleCode, Name = job.JobTitleName });


                        //                      }


                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message, ex);
                    res.ErrorList.Add(new OrgSyncInfoData { Code = job.TitleId, Name = job.DisplayName });

                }
                res.CreateCount = res.CreateList.Count;
                res.UpdateCount = res.UpdateList.Count;
                res.ErrorCount = res.ErrorList.Count;
            }
            //_syncService.SyncJobTitleData("Administrator");
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));

            return Ok(res);

        }
        [HttpPost]
        [Route("syncDeptInfo")]
        public IActionResult syncDeptInfo()
        {
            //重複執行，預設為每天00:00啟動
            _syncService.SyncRootDeptData("Administrator", "20240508");
            //RecurringJob.AddOrUpdate("syncDeptInfo", () => _syncService.SyncRootDeptData("Administrator", "20240508"), Cron.MinuteInterval(2));
            //BackgroundJob.Enqueue("single_syncdeptinfo_1", () => _syncService.SyncRootDeptData("Administrator", "20240508"));
            //BackgroundJob.Schedule("syncdeptinfo10sec", () => _syncService.SyncRootDeptData("Administrator", "20240508"), TimeSpan.FromSeconds(10));
            return Ok($"Recurring job started, mails will send in every minute");
        }
        [HttpPost]
        [Route("syncEmpInfo")]
        public IActionResult syncEmpInfo()
        {

            var res=_syncService.SyncEmpData();
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));

            return Ok(res);
        }

        [HttpPost]
        [Route("syncJobAgentInfo")]
        public IActionResult syncJobAgentInfo()
        {

            // _syncService.SyncEmpData();
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));

            return Ok($"Recurring job started, mails will send in every minute");
        }

        [HttpPost]
        [Route("syncJobTitleInfo")]
        public IActionResult syncJobTitleInfo()
        {
            OrgSyncInfo res = new OrgSyncInfo();
            res.CreateList = new List<OrgSyncInfoData>();
            res.UpdateList = new List<OrgSyncInfoData>();
            res.ErrorList = new List<OrgSyncInfoData>();
            //同步職稱層級資料
            List<JobGradeDatum> jobList = new List<JobGradeDatum>();
            var hrJobs = _syncService.QueryEmpJobTitleFromHRApi("");
            //var hrRes = QueryEmpFromHRApi("", "");
            if (hrJobs != null && hrJobs.Success)
            {
                jobList = hrJobs.Data.Select(x => new JobGradeDatum
                {
                    JobTitleCode = x.JobTitleCode,
                    JobTitleName = x.JobTitleName,
                    JobTitleNameEn = ""
                }).ToList();

                jobList = jobList.DistinctBy(j => new { j.JobTitleCode, j.JobTitleName }).ToList();
                Console.WriteLine("所有職稱 " + jobList);
            }
            Console.WriteLine(jobList);
            foreach (var job in jobList)
            {
                try
                {
                    //NUPTempDb nUPTempDb = new NUPTempDb();
                    if (!_syncService.JobGradeRepeatCheck(job.JobTitleCode))
                    {
                        //bool jobCreated = InsertJobGrade("RootCompany", admin, job.JobTitleCode, job.JobTitleName, 99);                       
                        //JobTitleInfo jobTitleInfo = new JobTitleInfo();
                        //jobTitleInfo.Code = job.JobTitleCode;
                        //jobTitleInfo.TitleName= job.JobTitleName;
                        //jobTitleInfo.Grade = 99;
                        //nUPTempDb.JobTitleInfos.AddAsync(jobTitleInfo);                        
                        //nUPTempDb.SaveChangesAsync();
                        res.CreateList.Add(new OrgSyncInfoData { Code = job.JobTitleCode, Name = job.JobTitleName });
                    }
                    else
                    {
                        string jobTitleId = "";
                        var allJobs = _syncService.GetAllJobGradeInfo();
                        if (allJobs != null && allJobs.Data != null)
                        {
                            allJobs.Data.ForEach(x =>
                            {
                                if (x.JobTitleCode == job.JobTitleCode)
                                {
                                    jobTitleId = x.JobTitleCode;
                                }
                            });
                        }
                        var jobInfo = _syncService.GetJobGradeInfo(jobTitleId);
                        //var oldJob= nUPTempDb.JobTitleInfos.Where(x => x.Code == job.JobTitleCode).FirstOrDefault();
                        //if(oldJob!=null)
                        //{                            
                        //  oldJob.TitleName = job.JobTitleName;
                        // oldJob.Grade = jobInfo.Grade;
                        //nUPTempDb.JobTitleInfos.Update(oldJob);
                        //nUPTempDb.SaveChangesAsync();
                        //bool isUpdated = UpdateJobGrade("RootCompany", admin, job.JobTitleCode, job.JobTitleName, jobInfo != null ? jobInfo.grade : 99);
                        //_logger.LogDebug("isUpdated {0}", isUpdated);
                        //                            res.UpdateList.Add(new OrgSyncInfoData { Code = job.JobTitleCode, Name = job.JobTitleName });


                        //                      }


                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message, ex);
                    res.ErrorList.Add(new OrgSyncInfoData { Code = job.JobTitleCode, Name = job.JobTitleName });

                }
                res.CreateCount = res.CreateList.Count;
                res.UpdateCount = res.UpdateList.Count;
                res.ErrorCount = res.ErrorList.Count;
            }
            //_syncService.SyncJobTitleData("Administrator");
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));

            return Ok(res);
        }
        [HttpPost]
        [Route("getAllJobGradeInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult getAllJobGradeInfo()
        {

            //_syncService.GetAllJobGradeInfo();
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));
            try
            {
                var result = _syncService.GetAllJobGradeInfo();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Save Draft");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
