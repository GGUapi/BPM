// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
using System.Collections.Generic;

namespace OASWeb.ApiModels.ApproveList
{
    public class ApproveDataRes
    {
        public GetSignedListFormSearch getSignedListFormSearch { get; set; }
        public partial class CurrentStatus
        {
            public string requisitionID { get; set; }
            public int status { get; set; }
            public object hostRequisition { get; set; }
            public string processID { get; set; }
            public string processName { get; set; }
            public string approverName { get; set; }
            public int closeType { get; set; }
            public object closer { get; set; }
            public string lang { get; set; }
            public object hostProcessID { get; set; }
            public string diagramID { get; set; }
            public object hostDiagramID { get; set; }
            public object hostProcessName { get; set; }
            public object hostLangProcessName { get; set; }
        }

        public partial class Datum
        {
            public List<CurrentStatus> currentStatus { get; set; }
            public int totalCount { get; set; }
            public int fileCounts { get; set; }
            public int priority { get; set; }
            public string requisitionID { get; set; }
            public string serialID { get; set; }
            public string applicantDeptName { get; set; }
            public string applicantName { get; set; }
            public string signedProcessName { get; set; }
            public string arrivalTime { get; set; }
            public string resultPrompt { get; set; }
            public string approveTime { get; set; }
            public string formSubject { get; set; }
            public string formContentLink { get; set; }
         
        }

        public partial class GetSignedListFormSearch
        {
            public List<Datum> data { get; set; }
            public bool successful { get; set; }
            public object message { get; set; }
        }




    }

}