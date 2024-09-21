using BPMService.ApiModels.Absent;
using BPMService.ApiModels.Data;
using BPMService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;
using static SyscomBPM.Pages.Absent.IndexModel;

namespace SyscomBPM.Pages.Absent
{
    public class CreateModel : PageModel
    {
        private readonly IBpmService _bpmService;

        [BindProperty]
        public SearchViewModel searchReq { get; set; }
        [BindProperty]
        public CreateViewModel createViewModel { get; set; }

        public DataTableModel<AbsentListDatum> list = new DataTableModel<AbsentListDatum>(new List<AbsentListDatum>(), 0, 1, 10);
        public CreateModel(IBpmService bpmService)
        {
            _bpmService = bpmService;


        }
        public async Task<IActionResult> OnGetAsync()
        {
            var absents = _bpmService.GetAbsentList(searchReq.accountID, searchReq.startDate, searchReq.endDate);
            if (absents != null && absents.getAbsentList != null && absents.getAbsentList.data != null)
            {
                List<AbsentListDatum> res = absents.getAbsentList.data;
                list = new(res, res.Count, searchReq.page, searchReq.pageSize);
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            var absents = _bpmService.GetAbsentList(searchReq.accountID, searchReq.startDate, searchReq.endDate);
            if (absents != null&& absents.getAbsentList!=null && absents.getAbsentList.data!=null)
            {                
                List<AbsentListDatum> res = absents.getAbsentList.data;
                list = new(res, res.Count, searchReq.page, searchReq.pageSize);
            }
            return Page();
        }

        public class SearchViewModel
        {
            [DisplayName("請假人帳號")]
            public string accountID { get; set; }

            [DisplayName("查詢起日 yyyy-MM-dd")]
            public string startDate { get; set; }
            [DisplayName("查詢訖日 yyyy-MM-dd")]
            public string endDate { get; set; }
            [DisplayName("每頁筆數")]
            public int pageSize { get; set; } = 10;
            [DisplayName("頁次")]
            public int page { get; set; } = 1;

        }
        public class CreateViewModel
        {
            [DisplayName("請假人")]
            string accountID { get; set; }
            [DisplayName("請假人任職部門")]
            string deptID { get; set; }

            [DisplayName("請假開始時間 yyyy-MM-dd HH:mm")]
            string timeStart { get; set; }
            [DisplayName("請假結束時間 yyyy-MM-dd HH:mm")]
            string timeEnd { get; set; }
            [DisplayName("代理人")]
            string agentID { get; set; }
            [DisplayName("通知主旨")]
            string subject { get; set; }
            [DisplayName("通知主旨")]
            string informContent { get; set; }
            [DisplayName("是否需要發通知給代理人")]
            bool needNotify { get; set; }

        }
    }
}
