namespace SyscomBPM.ViewModels.Api
{
    public class AbsentInfoReq
    {
        /// <summary>
        /// 被代理人帳號
        /// </summary>
        public string accountID { get; set; }
        /// <summary>
        /// 被代理人 任職部門代碼
        /// </summary>
        public string deptID { get; set; }
        /// <summary>
        /// 代理起日時間 yyyy-MM-dd HH:mm
        /// </summary>
        public string timeStart { get; set; }
        /// <summary>
        /// 代理訖日時間 yyyy-MM-dd HH:mm
        /// </summary>
        public string timeEnd { get; set; }
        /// <summary>
        /// 代理人帳號
        /// 格式可以是 帳號 或是 帳號@部門代碼  A12345 or A12345@dep001
        /// </summary>
        public string agentID { get; set; }

        /// <summary>
        /// 知會主旨
        /// </summary>
        public string subject { get; set; }
        /// <summary>
        /// 知會內文
        /// </summary>
        public string informContent { get; set; }

        /// <summary>
        /// 是否需要通知代理人
        /// </summary>
        public bool needNotify { get; set;  }
    }
}
