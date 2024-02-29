using OASWeb.ApiModels.StageUI;
using System.ComponentModel;

namespace OASWeb.ApiModels.Member
{
    /// <summary>
    /// MemberInfo 的摘要描述
    /// </summary>
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class Auth
    {
        public bool sysAdmin { get; set; }
        public bool organAdmin { get; set; }
        public bool formManager { get; set; }
    }

    public partial class Job
    {
        [DisplayName("職級")]
        public string grade { get; set; }
        [DisplayName("職稱代碼")]
        public string titleID { get; set; }
        [DisplayName("職務名稱")]
        public string titleName { get; set; }
        [DisplayName("部門代碼")]
        public string deptID { get; set; }
        [DisplayName("部門名稱")]
        public string deptName { get; set; }
    }

    public class MemberInfo
    {
        [DisplayName("帳號")]
        public string accountID { get; set; }
        [DisplayName("姓名")]
        public string accountName { get; set; }
        [DisplayName("工作職掌資訊")]
        public Job job { get; set; }
        public List<SubJob> subJobs { get; set; }
        [DisplayName("公司代碼")]
        public string companyID { get; set; }
        public string inCompanyID { get; set; }
        public string lang { get; set; }
        public Auth auth { get; set; }
        public string isMobile { get; set; }
        public string WindowsLogin { get; set; }
        public string timezonePST { get; set; }
        public string timezoneSVR { get; set; }
    }

    public partial class SubJob
    {
        public string grade { get; set; }
        public string titleID { get; set; }
        public string titleName { get; set; }
        public string deptID { get; set; }
        public string deptName { get; set; }
    }
}
