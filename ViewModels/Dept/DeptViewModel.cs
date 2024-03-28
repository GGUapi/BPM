using System.ComponentModel;

namespace SyscomBPM.ViewModels.Dept
{
    public class DeptViewModel
    {
        /// <summary>
        /// 部門序號
        /// </summary>
        [DisplayName("部門序號")]
        public int AutoCounter { get; set; }


        [DisplayName("上層部門")]
        public string parentID { get; set; }
        /// <summary>
        /// 人事系統代碼
        /// </summary>
        [DisplayName("人事系統代碼")]
        public string DeptID { get; set; }


        /// <summary>
        /// 部門名稱
        /// </summary>
        [DisplayName("部門名稱")]
        public string DeptName { get; set; }


        /// <summary>
        /// 部門層級
        /// </summary>
        [DisplayName("部門層級")]
        //[FSe7en_Org_DeptGradeInfo] 對應資料表
        public string? GradeID { get; set; }

        /// <summary>
        /// 部門層級名稱
        /// </summary>
        [DisplayName("部門層級名稱")]
        public string? GradeName { get; set; }
        /// <summary>
        /// 部門主管
        /// </summary>
        [DisplayName("部門主管")]
        public string? Boss { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        [DisplayName("備註")]
        public string? Remark { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        [DisplayName("啟用")]
        public int Enabled { get; set; }
    }
}
