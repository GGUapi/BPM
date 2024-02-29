using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.NextApprove
{
    public class ApproveRes
    {
        [JsonPropertyName("requisitionID")]
        public string RequisitionID;

        [JsonPropertyName("approverID")]
        public string ApproverID;

        [JsonPropertyName("approverDept")]
        public string ApproverDept;

        [JsonPropertyName("applicantDateTime")]
        public string ApplicantDateTime;

        [JsonPropertyName("diagramID")]
        public string DiagramID;

        [JsonPropertyName("diagramName")]
        public string DiagramName;

        [JsonPropertyName("approverName")]
        public string ApproverName;

        [JsonPropertyName("approverDeptName")]
        public string ApproverDeptName;

        [JsonPropertyName("applicantID")]
        public string ApplicantID;

        [JsonPropertyName("applicantName")]
        public string ApplicantName;

        [JsonPropertyName("applicantDept")]
        public string ApplicantDept;

        [JsonPropertyName("applicantDeptName")]
        public string ApplicantDeptName;

        [JsonPropertyName("hrStatus")]
        public string HrStatus;

        [JsonPropertyName("redirectURL")]
        public string RedirectURL;

        [JsonPropertyName("systemType")]
        public string SystemType;

        [JsonPropertyName("identify")]
        public string Identify;

        [JsonPropertyName("serialID")]
        public string SerialID;

        [JsonPropertyName("processName")]
        public string ProcessName;

    }
}
