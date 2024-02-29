namespace OASWeb.ApiModels.Draft
{

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class Bpm
    {
        public int refill { get; set; }
        public string identify { get; set; }
        public string diagramID { get; set; }
        public string processID { get; set; }
        public string processName { get; set; }
        public string displayName { get; set; }
        public string diagramName { get; set; }
        public string pmisTmpID { get; set; }
        public string filler { get; set; }
        public string serialID { get; set; }
        public string applicantDateTime { get; set; }
        public string priority { get; set; }
        public string @class { get; set; }
        public string project { get; set; }
        public string requisitionID { get; set; }
        public string originalRequisitionID { get; set; }
        public string oldFormRequisitionID { get; set; }
        public string applicantDept { get; set; }
        public int fillerType { get; set; }
        public string applicantDeptName { get; set; }
        public string applicantID { get; set; }
        public string applicantName { get; set; }
        public string fillerID { get; set; }
        public string fillerName { get; set; }
        public int draftFlag { get; set; }
        public string projectCode { get; set; }
        public string isMode { get; set; }
        public string baseUrl { get; set; }
        public string companyID { get; set; }
        public string loginAccountID { get; set; }
        public string loginMemberName { get; set; }
        public string loginDeptName { get; set; }
        public string loginDept { get; set; }
        public string loginTitleGrade { get; set; }
        public string loginTitleID { get; set; }
        public string loginTitleName { get; set; }
        public string loginCompanyID { get; set; }
    }

    public partial class DraftInputData
    {
        public string languageType { get; set; }
        public string broadcastArea { get; set; }
        public string broadcastStartDate { get; set; }
        public string broadcastEndDate { get; set; }
        public string broadcastFrequency { get; set; }
        public string playTime { get; set; }
        public string broadcastContent { get; set; }
        public string remark { get; set; }
        public DefaultApplication1 DefaultApplication1 { get; set; }
        public string accountID { get; set; }
        public string identify { get; set; }
        public string fillerType { get; set; }
        public string userLang { get; set; }
        public string accountDept { get; set; }
        public string ApplicantID { get; set; }
        public string ApplicantDept { get; set; }
        public string ApplicantDeptName { get; set; }
        public string ApplicantName { get; set; }
    }

    public partial class DefaultApplication1
    {
        public DraftInputData data { get; set; }
        public FailedVerification failedVerification { get; set; }
        public Bpm bpm { get; set; }
    }

    public partial class FailedVerification
    {
        public DefaultApplication1 DefaultApplication1 { get; set; }
    }

    public partial class PreloadData
    {
    }

    public class DraftRenderData
    {
        public DraftInputData data { get; set; }
        public FailedVerification failedVerification { get; set; }
        public Bpm bpm { get; set; }
        public PreloadData preloadData { get; set; }
    }


}
