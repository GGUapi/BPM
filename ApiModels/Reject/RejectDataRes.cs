
using System.Collections.Generic;

namespace App_Code.ApiModels.Reject
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class Datum
    {
        public int rowNumber { get; set; }
        public string requisitionID { get; set; }
        public string applicantDateTime { get; set; }
        public string applicantDeptName { get; set; }
        public string applicantName { get; set; }
        public string fillerName { get; set; }
        public string serialID { get; set; }
        public string formContentLink { get; set; }
    }

    public partial class GetAdvSearchContent
    {
        public List<Datum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }

    public class RejectDataRes
    {
        public GetAdvSearchContent getAdvSearchContent { get; set; }
    }





}