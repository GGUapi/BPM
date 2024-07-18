using Newtonsoft.Json.Serialization;
using System.Text.Json.Serialization;

namespace SyscomBPM.ViewModels.S300F010103
{

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class DefaultApplicationBpm
    {
    }
    public partial class Bpm
    {
        [JsonPropertyName("identify")]
        public string identify { get; set; }

        [JsonPropertyName("diagramID")]
        public string diagramID { get; set; }

        [JsonPropertyName("processID")]
        public string processID { get; set; }

        [JsonPropertyName("processName")]
        public string processName { get; set; }

        [JsonPropertyName("displayName")]
        public string displayName { get; set; }

        [JsonPropertyName("requisitionID")]
        public string requisitionID { get; set; }
        [JsonPropertyName("class")]
        public string @class { get; set; }

        [JsonPropertyName("project")]
        public string project { get; set; }

        [JsonPropertyName("filler")]
        public string filler { get; set; }

        [JsonPropertyName("serialID")]
        public string serialID { get; set; }
        [JsonPropertyName("applicantDateTime")]
        public string applicantDateTime { get; set; }

        [JsonPropertyName("priority")]
        public string priority { get; set; }
        [JsonPropertyName("originalRequisitionID")]
        public string originalRequisitionID { get; set; }
        [JsonPropertyName("applicantDept")]
        public string applicantDept { get; set; }

        [JsonPropertyName("applicantDeptName")]
        public string applicantDeptName { get; set; }

        [JsonPropertyName("applicantID")]
        public string applicantID { get; set; }

        [JsonPropertyName("applicantName")]
        public string applicantName { get; set; }
        [JsonPropertyName("fillerID")]
        public string fillerID { get; set; }

        [JsonPropertyName("fillerName")]
        public string fillerName { get; set; }
        [JsonPropertyName("projectCode")]
        public string projectCode { get; set; }


        [JsonPropertyName("timezoneSVR")]
        public int timezoneSVR { get; set; }

        [JsonPropertyName("timeOffSet")]
        public int timeOffSet { get; set; }
        [JsonPropertyName("status")]
        public int status { get; set; }

        [JsonPropertyName("isMode")]
        public string isMode { get; set; }
        [JsonPropertyName("baseUrl")]
        public string baseUrl { get; set; }

        [JsonPropertyName("companyID")]
        public string companyID { get; set; }

        [JsonPropertyName("sAutoCounter")]
        public int sAutoCounter { get; set; }

        [JsonPropertyName("draftFlag")]
        public int draftFlag { get; set; }
        [JsonPropertyName("approveSample")]
        public string approveSample { get; set; }
        [JsonPropertyName("sampleList")]
        public List<object> sampleList { get; set; }
        public string childRequisitionID { get; set; }
        public string childDiagramID { get; set; }

        public string approverID { get; set; }
        public string approverDept { get; set; }
        public string approverDeptName { get; set; }
        public string approverName { get; set; }
        public string arrivalTime { get; set; }
        public string originalApprover { get; set; }
        public string originalApproverName { get; set; }
        public string timeLimit { get; set; }
        public int dynaAddType { get; set; }
        public string dynamicApproverID { get; set; }
        public string dynamicApproverPrompt { get; set; }
        public int result { get; set; }
        public string resultPrompt { get; set; }
        public string showAgent { get; set; }
        public int mAppApprove { get; set; }
        public string signatureStamp { get; set; }
        public string signatureFilename { get; set; }
        public string comment { get; set; }
        public string approveTime { get; set; }
        public string draftMSG { get; set; }
        public int waitingStatus { get; set; }
        public string rejectType { get; set; }
        public string agreeType { get; set; }
        public string signatureComment { get; set; }
        public string rejectWarnTxt { get; set; }
        public string agreeWarnTxt { get; set; }
        public bool checkAgree { get; set; }
        public bool checkReject { get; set; }
        public string submitConfirmFlag { get; set; }
        public bool isSubmit { get; set; }
        public bool submitted { get; set; }
        public bool isVerification { get; set; }
        public string itemID { get; set; }
        [JsonPropertyName("loginAccountID")]
        public string loginAccountID { get; set; }

        [JsonPropertyName("loginMemberName")]
        public string loginMemberName { get; set; }

        [JsonPropertyName("loginDeptName")]
        public string loginDeptName { get; set; }

        [JsonPropertyName("loginDept")]
        public string loginDept { get; set; }

        [JsonPropertyName("loginTitleGrade")]
        public string loginTitleGrade { get; set; }

        [JsonPropertyName("loginTitleID")]
        public string loginTitleID { get; set; }

        [JsonPropertyName("loginTitleName")]
        public string loginTitleName { get; set; }

        [JsonPropertyName("loginCompanyID")]
        public string loginCompanyID { get; set; }





        //[JsonPropertyName("diagramName")]
        //public string diagramName { get; set; }

        //[JsonPropertyName("parentRequisition")]
        //public string parentRequisition { get; set; }

        //[JsonPropertyName("refill")]
        //public int refill { get; set; }
        
        //[JsonPropertyName("pmisTmpID")]
        //public string pmisTmpID { get; set; }
        
        //[JsonPropertyName("oldFormRequisitionID")]
        //public string oldFormRequisitionID { get; set; }


        //[JsonPropertyName("fillerType")]
        //public int fillerType { get; set; }

        
        
        
        

        
        
        

    }

    public partial class F010103Data
    {
     
        public string remark { get; set; }
        public string? redirectURL { get; set; }
        public DefaultApplication DefaultApplication1 { get; set; }

        public string? DptMan1 { get; set; }//自訂義-會辦處室(會辦特定人)
        public string? DptMan2 { get; set; }//自訂義-會辦處室(會辦特定人)
        public string? DptMan3 { get; set; }//自訂義-會辦處室(會辦特定人)
        public string? DptMan4 { get; set; }//自訂義-會辦處室(會辦特定人)
        public string? DptMan5 { get; set; }//自訂義-會辦處室(會辦特定人)

    }

    public partial class DefaultApplication
    {
        public DefaultApplicationData data { get; set; }
        public FailedVerification failedVerification { get; set; }
        public DefaultApplicationBpm bpm { get; set; }
    }
    public partial class DefaultApplicationData
    {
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

    public partial class FailedVerification
    {
        public DefaultApplicationBpm? DefaultApplication1 { get; set; }
    }

    public partial class PreloadData
    {
    }

    public class F010103ViewModel
    {
        public F010103Data data { get; set; }
        public FailedVerification failedVerification { get; set; }
        public object? bpm { get; set; }
        public PreloadData preloadData { get; set; }

    }


}
