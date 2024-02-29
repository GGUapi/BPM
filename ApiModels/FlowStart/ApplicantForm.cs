namespace OASWeb.ApiModels.FlowStart
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class ApproveInfo
    {
    }

    public partial class FormInfo
    {
        public string diagramID { get; set; }
        public string applicantDept { get; set; }
        public string applicantDeptName { get; set; }
        public string applicantID { get; set; }
        public string applicantName { get; set; }
        public string fillerID { get; set; }
        public string fillerName { get; set; }
        public string priority { get; set; }
        public int draftFlag { get; set; }
    }

    public partial class Parameter
    {
        public string Identify { get; set; }
        public string RequisitionID { get; set; }
        public string ProcessID { get; set; }
        public string ApproverID { get; set; }
        public string OriginalApprover { get; set; }
        public string ApplicantID { get; set; }
        public string UserLang { get; set; }
        public string Class { get; set; } = "BPM";
        public string Project { get; set; } = "BPMPro";
        public string ProjectName { get; set; } = "BPM_BPMPro";
        public string ApproverDept { get; set; }
        public string DiagramID { get; set; }
        public int AutoCounter { get; set; }
        public string ChildRequisition { get; set; }
        public int Result { get; set; }
        public int DynaAddType { get; set; }
        public string DynamicApproverID { get; set; }
        public int DraftFlag { get; set; } = 0;
        public string FillerID { get; set; }
        public string OriginalRequisitionID { get; set; }
        public ApproveInfo ApproveInfo { get; set; }
        public string RenderData { get; set; }
        public string UniqueID { get; set; }
        public FormInfo FormInfo { get; set; }
        public string BPMProfileUniqueID { get; set; }
        public string AccountID { get; set; }
        public List<object> RenderDataDiff { get; set; }=new List<object>();
        public bool IsApiCallFunc { get; set; } = true;
    }

    public partial class Project
    {
        public string system { get; set; }
        public string className { get; set; }
        public string projectName { get; set; }
        public string connection { get; set; }
        public bool isDefault { get; set; }
    }

    public partial class Request
    {
        public string system { get; set; } = "One.Bpm";
        public string model { get; set; } = "FlowExec";
        public List<Parameter> parameters { get; set; }
        public object ParentUniqueID { get; set; }
        public bool isReSend { get; set; }
        public string type { get; set; } = "api";
    }

    public class ApplicantForm
    {
        public List<Request> requests { get; set; }
        public List<Project> projects { get; set; } = new List<Project>() {
         new Project(){
          system="Nup",
           className="Nup",
            projectName="Portal",
             connection="Nup",
              isDefault = false
         },
         new Project(){
          system="One.UI",
           className="Nup",
            projectName="Portal",
             connection="Nup",
              isDefault = false
         },
           new Project(){
          system="One.Bpm",
           className="Nup",
            projectName="Portal",
             connection="FM7",
              isDefault = false
         },
             new Project(){
          system="Bpm",
           className="Nup",
            projectName="Portal",
             connection="FM7",
              isDefault = false
         }
        };
        public string loginID { get; set; } = null;
        public string offer { get; set; } = "MTcwMzY2MjY4MQ==";
    }



}
