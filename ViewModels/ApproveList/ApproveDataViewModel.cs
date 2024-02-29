// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OASWeb.ViewModels.ApproveList
{
    public class ApproveDataViewModel
    {
        public List<CurrentStatus> currentStatus { get; set; }
        public string diagramID { get; set; }
        public string diagramName { get; set; }
        public string identify { get; set; }
        public int totalCount { get; set; }

        /// <summary>
        /// 附件數量
        /// </summary>
        public int fileCounts { get; set; }

        /// <summary>
        /// 優先權
        /// </summary>
        public int priority { get; set; }

        /// <summary>
        /// 申請單唯一編號
        /// </summary>
        public string requisitionID { get; set; }


        public string serialID { get; set; }
        /// <summary>
        /// 申請人部門名稱
        /// </summary>
        public string applicantDeptName { get; set; }

        /// <summary>
        /// 申請人姓名
        /// </summary>
        public string applicantName { get; set; }
        /// <summary>
        /// 目前簽核關卡名稱
        /// </summary>
        public string signedProcessName { get; set; }
        /// <summary>
        /// 申請單送達時間
        /// </summary>
        public string arrivalTime { get; set; }
        /// <summary>
        /// 簽核結果
        /// </summary>
        public string resultPrompt { get; set; }

        /// <summary>
        /// 審核時間
        /// </summary>
        public string approveTime { get; set; }

        /// <summary>
        /// 申請單主旨
        /// </summary>
        public string formSubject { get; set; }

        /// <summary>
        /// 系統代碼
        /// </summary>
        public string systemType { get; set; }
        
        public string systemName { get; set; }

        /// <summary>
        /// 系統申請單導頁 URL
        /// </summary>
        public string redirectURL { get; set; }

        /// <summary>
        /// 簽核關卡資訊
        /// </summary>
        public partial class CurrentStatus
        {
            /// <summary>
            /// 申請單唯一編號 同上層
            /// </summary>
            public string requisitionID { get; set; }
            /// <summary>
            /// 簽核狀態代碼
            /// </summary>
            public int status { get; set; }
            public object hostRequisition { get; set; }

            /// <summary>
            /// 流程關卡代碼
            /// </summary>
            public string processID { get; set; }

            /// <summary>
            /// 流程關卡名稱
            /// </summary>
            public string processName { get; set; }

            /// <summary>
            /// 簽核人姓名
            /// </summary>
            public string approverName { get; set; }

            public int closeType { get; set; }
            public object closer { get; set; }
            //public string lang { get; set; }
            //public object hostProcessID { get; set; }
            /// <summary>
            /// 表單流程識別碼
            /// </summary>
            public string diagramID { get; set; }
            //public object hostDiagramID { get; set; }
            //public object hostProcessName { get; set; }
            //public object hostLangProcessName { get; set; }
        }
    }



}
