namespace OASWeb.ApiModels.Draft
{
    public class DraftReq
    {
        public static string GetDraftListRequest(string accountID,int page=1,int pageSize=10) {
            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetDraftList\",\"predicate\": \"Primary\",\"parameters\": [{\"Lang\": \"zh-tw\",\"AccountID\": \""+ accountID + "\"}],\"renders\": [{\"name\": \"Sort\",\"parameters\": {}},{\"name\": \"Search\",\"parameters\": {\"SearchValues\": \"\"}},{\"name\": \"Pagination\",\"parameters\": {\"pageNo\": "+page+",\"recordsTotal\": "+pageSize+"}},{\"name\": \"ApplicantFormRedirectUrlProcess\",\"parameters\": {\"linkName\": \"applicantFormLink\"}}],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwMTk5OTEyOQ==\"}";
        }
        public static string RemoveDraft(string accountID,int uniqueID) {

            return "{\"requests\":[{\"system\":\"One.Bpm\",\"model\":\"RemoveDraft\",\"parameters\":[{\"uniqueIDList\":[{\"uniqueID\":" + uniqueID + "}],\"accountID\":\"" + accountID + "\"}],\"ParentUniqueID\":null,\"isReSend\":false,\"type\":\"api\"}],\"projects\":[{\"system\":\"Nup\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.UI\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false},{\"system\":\"Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false}],\"loginID\":null,\"offer\":\"MTcwMzU3MTg1NQ==\"}";
        }
    }
}
