using BPMService.ApiModels.Absent;
using BPMService.ApiModels.AdvSearch;
using BPMService.ApiModels.Data;
using BPMService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Org.BouncyCastle.Ocsp;
using System.Collections.Generic;
using System.ComponentModel;

namespace SyscomBPM.Pages.Absent
{
    public class IndexModel : PageModel
    {
        private readonly IBpmService _bpmService;

        [BindProperty]
        public IndexViewModel searchReq { get; set; }
        public DataTableModel<AbsentLogDatum> list = new DataTableModel<AbsentLogDatum>(new List<AbsentLogDatum>(), 0, 1, 10);

        public IndexModel(IBpmService bpmService)
        {
            _bpmService = bpmService;


        }
        public async Task<IActionResult> OnGetAsync()
        {
            //var absentHis = _bpmService.GetAbsentHistoryList(searchReq.accountID, searchReq.startDate, searchReq.endDate);
            //if (absentHis != null)
            //{
            //    List<AbsentLogDatum> res = absentHis.data;
            //    list = new(res, res.Count, searchReq.page, searchReq.pageSize);
            //}
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            var absentHis = _bpmService.GetAbsentHistoryList(searchReq.accountID, searchReq.startDate, searchReq.endDate);
            if (absentHis != null)
            {
                List<AbsentLogDatum> res = absentHis.data;
                list = new(res, res.Count, searchReq.page, searchReq.pageSize);
            }

            
            return Page();
        }
        public class IndexViewModel
        {
            [DisplayName("叫安眀腹")]
            public string accountID { get; set; }

            [DisplayName("琩高癬ら yyyy-MM-dd")]
            public string startDate { get; set; }
            [DisplayName("琩高癢ら yyyy-MM-dd")]
            public string endDate { get; set; }
            [DisplayName("–掸计")]
            public int pageSize { get; set; } = 10;
            [DisplayName("Ω")]
            public int page { get; set; } = 1;

        }
    }


}
