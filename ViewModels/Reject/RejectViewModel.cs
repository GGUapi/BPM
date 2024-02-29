using System.ComponentModel.DataAnnotations;

namespace OASWeb.ViewModels.Reject
{
    public class RejectViewModel
    {
        /// <summary>
        /// 流程識別碼
        /// </summary>
        public string diagramID { get; set; }
        /// <summary>
        /// 流程名稱
        /// </summary>
        public string diagramName { get; set; }

        /// <summary>
        ///  資料列號
        /// </summary>
        public int rowNumber { get; set; }
        /// <summary>
        /// 申請單唯一ID
        /// </summary>
        public string requisitionID { get; set; }
        /// <summary>
        /// 申請單送件時間
        /// </summary>
        public string applicantDateTime { get; set; }
        /// <summary>
        /// 申請人部門名稱
        /// </summary>
        public string applicantDeptName { get; set; }
        /// <summary>
        /// 申請人姓名
        /// </summary>
        public string applicantName { get; set; }
        /// <summary>
        /// 填單人
        /// </summary>
        public string fillerName { get; set; }

        public string serialID { get; set; }
        /// <summary>
        /// 系統別
        /// </summary>
        public string systemType { get; set; }
        
        public string systemName { get; set; }
        /// <summary>
        /// 導頁到原表單URL
        /// </summary>
        public string redirectURL { get; set; }

        /// <summary>
        /// 表單識別碼
        /// </summary>
        public string identify { get; set; }
    }
}
