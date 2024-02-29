namespace OASWeb.ApiModels.Guid
{

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class AdditionalFilter
    {
        public int seqID = 1;
        public string andOr = "AND";
        public string fieldName = "FormSubject";
        public string operatorSetting = "LIKE";
        public string searchValue = "";
        public string fieldType = "ftWideString";
        public string datePicker = "";
        public string timePicker = "00:00";
    }

    public class Parameter
    {

        public string identify { get; set; }
        public string serialID { get; set; }
        public string searchStatus = "2";
        public string applicantDept { get; set; }
        public string applicantID { get; set; }
        public string applicantDateTimeStart { get; set; }
        public string applicantDateTimeEnd { get; set; }
        public string sortField = "StartTime";
        public string sortDepends = "ASC";
        public string isAdditionalFilters = "1";
        public List<AdditionalFilter> additionalFilters { get; set; }
        public string accountID { get; set; }
        public string lang = "zh-tw";
    }

    public class Project
    {
        public string system { get; set; }
        public string className { get; set; }
        public string projectName { get; set; }
        public string connection { get; set; }
        public bool isDefault { get; set; }
    }

    public class Request
    {
        public string system = "One.Bpm";
        public string model = "InsertAdvSearchApplicant";
        public List<Parameter> parameters { get; set; }
        public object ParentUniqueID { get; set; }
        public bool isReSend { get; set; }
        public string type = "api";
    }

    public class GuidReq
    {
        public List<Request> requests { get; set; }
        public List<Project> projects { get; set; }
        public object loginID { get; set; }

        public string offer = "MTcwMTc5NTMwNg==";
    }




}
