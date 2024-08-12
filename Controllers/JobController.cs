using BPMService.Services;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

            //重複執行，預設為每天00:00啟動
            RecurringJob.AddOrUpdate("syncJobInfo", () => _syncService.SyncJobTitleData("Administrator"), Cron.MinuteInterval(1));

            return Ok($"Recurring job started, mails will send in every minute");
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

            _syncService.SyncEmpData();
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));

            return Ok($"Recurring job started, mails will send in every minute");
        }

        [HttpPost]
        [Route("syncJobAgentInfo")]
        public IActionResult syncJobAgentInfo()
        {

            _syncService.SyncEmpData();
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));

            return Ok($"Recurring job started, mails will send in every minute");
        }

        [HttpPost]
        [Route("syncJobTitleInfo")]
        public IActionResult syncJobTitleInfo()
        {

            _syncService.SyncJobTitleData("Administrator");
            //重複執行，預設為每天00:00啟動
            //RecurringJob.AddOrUpdate("syncEmpInfo", () => _syncService.SyncEmpData(), Cron.MinuteInterval(10));

            return Ok($"Recurring job started, mails will send in every minute");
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
