namespace OASWeb.ApiModels.UIBpmProfile
{
    public class BpmInfoReq
    {
        public static string InfoRequestStr(string identify) {
            return "{\"requests\": [ {\"commandType\": \"selectText\",\"system\": \"One.UI\",\"model\": \"getBPMProfile\",\"predicate\": \"Identify\",\"parameters\": [ {\"identify\": \""+ identify + "\" }],\"renders\": [ {\"name\": \"Sort\",\"parameters\": { \"sortOrder\": \"asc\"} }],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\" }],\"projects\": [ {\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false }, {\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false }, {\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false }],\"loginID\": null,\"offer\": \"MTcwMTkyMTU5NA==\"}";
        }
        public static string BpmDiagramRequestStr(string identify) {

            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetBpmDiagramList\",\"predicate\": null,\"parameters\": [{\"identify\": \""+ identify + "\",\"Lang\": \"zh-tw\"}],\"renders\": [],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwMTkyMTY2Nw==\"}";
        }
        public static string BpmIdentifyRequestStr(string folderGuid,string accountID) {
            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetBpmIdentifyList\",\"predicate\": \"search\",\"parameters\": [{\"folderGuid\": \""+ folderGuid + "\",\"searchText\": \"\",\"Lang\": \"zh-tw\",\"AccountID\": \""+ accountID + "\"}],\"renders\": [],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwMTkzMjExOQ==\"}";
        }
        /// <summary>
        /// 查詢表單的 GuidKey
        /// </summary>
        /// <param name="identify"></param>
        /// <returns></returns>
        public static string GetGuidKey(string identify)
        {
            return "{\"requests\": [    { \"system\": \"One.Bpm\", \"model\": \"InsertAdvSearchApplicant\", \"parameters\": [     {  \"identify\": \"" + identify + "\",  \"serialID\": \"\",  \"searchStatus\": \"2\",  \"applicantDept\": \"\",  \"applicantID\": \"\",  \"applicantDateTimeStart\": \"\",  \"applicantDateTimeEnd\": \"\",  \"sortField\": \"ApplicantDept\",  \"sortDepends\": \"ASC\",  \"isAdditionalFilters\": \"1\",  \"additionalFilters\": [      {   \"seqID\": 1,   \"andOr\": \"AND\",   \"fieldName\": \"FormSubject\",   \"operatorSetting\": \"LIKE\",   \"searchValue\": \"\",   \"fieldType\": \"ftWideString\",   \"datePicker\": \"\",   \"timePicker\": \"00:00\"      }  ],  \"accountID\": \"Administrator\",  \"lang\": \"zh-tw\"     } ], \"ParentUniqueID\": null, \"isReSend\": false, \"type\": \"api\"    }],\"projects\": [    { \"system\": \"Nup\", \"className\": \"NUP\", \"projectName\": \"Portal\", \"connection\": \"Nup\", \"isDefault\": false    },    { \"system\": \"One.UI\", \"className\": \"NUP\", \"projectName\": \"Portal\", \"connection\": \"Nup\", \"isDefault\": false    },    { \"system\": \"One.Bpm\", \"className\": \"NUP\", \"projectName\": \"Portal\", \"connection\": \"FM7\", \"isDefault\": false    },    { \"system\": \"Bpm\", \"className\": \"NUP\", \"projectName\": \"Portal\", \"connection\": \"FM7\", \"isDefault\": false }],\"loginID\": null,\"offer\": \"MTcwMTgwNzA3MA==\"\r\n}";
        }


        /// <summary>
        /// 取得駁回申請單資料
        /// </summary>
        /// <param name="guidKey"></param>
        /// <returns></returns>
        public static string GetRejectRequestData(string guidKey)
        {
            return "{\"requests\": [  {    \"commandType\": \"selectText\",    \"system\": \"One.Bpm\",    \"model\": \"GetAdvSearchContent\",    \"predicate\": null,    \"parameters\": [      {        \"guidKey\": \"" + guidKey + "\",        \"sortField\": \"\",        \"sortDepends\": \"\",        \"pageFlag\": -1      }    ],    \"renders\": [      {        \"name\": \"FormContentRedirectUrlProcess\",        \"parameters\": {          \"linkName\": \"formContentLink\"        }      }    ],    \"ParentUniqueID\": null,    \"isReSend\": false,    \"isDynamicCommand\": false,    \"dynamicCommandAction\": 0,    \"DynamicCommandTarget\": \"\",    \"type\": \"data\"  }],\"projects\": [  {    \"system\": \"Nup\",    \"className\": \"NUP\",    \"projectName\": \"Portal\",    \"connection\": \"Nup\",    \"isDefault\": false  },  {    \"system\": \"One.UI\",    \"className\": \"NUP\",    \"projectName\": \"Portal\",    \"connection\": \"Nup\",    \"isDefault\": false  },  {    \"system\": \"One.Bpm\",    \"className\": \"NUP\",    \"projectName\": \"Portal\",    \"connection\": \"FM7\",    \"isDefault\": false  }],\"loginID\": null,\"offer\": \"MTcwMTgwNzA3MA==\"\r\n}";
            //return "{\"requests\": [  {\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetAdvSearchContent\",\"predicate\": null,\"parameters\": [  {\"guidKey\": \"" + guidKey + "\",\"sortField\": \"\",\"sortDepends\": \"\",\"pageFlag\": -1  }],\"renders\": [  {\"name\": \"FormContentRedirectUrlProcess\",\"parameters\": {  \"linkName\": \"formContentLink\"}  }],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\",\"type\": \"data\"  }],\"projects\": [  {\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false  },  {\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false  },  {\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false  }],\"loginID\": null,\"offer\": \"MTcwMTgwNzA3MA==\"}";
        }


        /// <summary>
        /// 已簽核表單查詢request
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="identify"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static string GetSignedListSearch(string accountID, string identify,int page=1,int pageSize=10)
        {
            return "{\"requests\":[{\"commandType\":\"selectText\",\"system\":\"One.Bpm\",\"model\":\"GetSignedListFormSearch\",\"predicate\":null,\"parameters\":[{\"identify\":\"" + identify + "\",\"accountID\":\"" + accountID + "\",\"lang\":\"zh-tw\",\"isSearchAll\":0}],\"renders\":[{\"name\":\"Sort\",\"parameters\":{\"approveTime\":\"DESC\"}},{\"name\":\"Search\",\"parameters\":{\"SearchValues\":\"\"}},{\"name\":\"Pagination\",\"parameters\":{\"pageNo\":"+page+",\"recordsTotal\":"+pageSize+"}},{\"name\":\"ChildModel\",\"parameters\":{\"models\":[{\"system\":\"One.Bpm\",\"model\":\"getFormCurrentStatus\",\"parameters\":{\"Lang\":\"zh-tw\"},\"propertyName\":\"currentStatus\",\"dynmDataParams\":{\"RequisitionID\":\"RequisitionID\"}}]}}," +
                "{\"name\":\"FormContentRedirectUrlProcess\",\"parameters\":{\"linkName\":\"formContentLink\"}}],\"ParentUniqueID\":null,\"isReSend\":false,\"isDynamicCommand\":false,\"dynamicCommandAction\":0,\"DynamicCommandTarget\":\"\",\"type\":\"data\"}]," +
                "\"projects\":[{\"system\":\"Nup\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.UI\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false}," +
                "{\"system\":\"One.Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false}],\"loginID\":null,\"offer\":\"MTY4ODAxMDQxMg==\"}";
            //return "{\"requests\":[{\"commandType\":\"selectText\",\"system\":\"One.Bpm\",\"model\":\"GetSignedListFormSearch\",\"predicate\":null,\"parameters\":[{\"identify\":\""+identify+"\",\"accountID\":\"+accountID+\",\"lang\":\"zh-tw\",\"isSearchAll\":0}],\"renders\":[{\"name\":\"Sort\",\"parameters\":{\"approveTime\":\"DESC\"}},{\"name\":\"Search\",\"parameters\":{\"SearchValues\":\"\"}},{\"name\":\"Pagination\",\"parameters\":{\"pageNo\":1,\"recordsTotal\":10}},{\"name\":\"ChildModel\",\"parameters\":{\"models\":[{\"system\":\"One.Bpm\",\"model\":\"getFormCurrentStatus\",\"parameters\":{\"Lang\":\"zh-tw\"},\"propertyName\":\"currentStatus\",\"dynmDataParams\":{\"RequisitionID\":\"RequisitionID\"}}]}},{\"name\":\"FormContentRedirectUrlProcess\",\"parameters\":{\"linkName\":\"formContentLink\"}}],\"ParentUniqueID\":null,\"isReSend\":false,\"isDynamicCommand\":false,\"dynamicCommandAction\":0,\"DynamicCommandTarget\":\"\",\"type\":\"data\"}],\"projects\":[{\"system\":\"Nup\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.UI\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false}],\"loginID\":\"" + loginID + "\",\"offer\":\"MTY4ODAxMDQxMg==\"}";
        }

        /// <summary>
        /// 取得表單 UI 元件的定義
        /// </summary>
        /// <param name="uiUniqueID"></param>
        /// <param name="targetUrl"></param>
        /// <returns></returns>
        public static string GetUISchemaUrl(string uiUniqueID,string targetUrl) {
        //http://172.16.123.172//Object/UI/form/deploy/processing/A93D0214-980E-4C9E-AE5C-4DAB92E66D80/renderSchema.json?h=7333DE18D37BE063D1B611901EC0C34B
            return "" + targetUrl + "//Object/UI/form/deploy/processing/"+ uiUniqueID + "/renderSchema.json?";
        }

        public static string GetDraftList(string accountID,int page=1,int pageSize=10) {

            return "{\"requests\": [    {\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetDraftList\",\"predicate\": \"Primary\",\"parameters\": [    {\"Lang\": \"zh-tw\",\"AccountID\": \""+ accountID + "\"    }],\"renders\": [    {\"name\": \"Sort\",\"parameters\": {}    },    {\"name\": \"Search\",\"parameters\": {    \"SearchValues\": \"\"}    },    {\"name\": \"Pagination\",\"parameters\": {    \"pageNo\": "+ page + ",    \"recordsTotal\": "+pageSize+"}    },    {\"name\": \"ApplicantFormRedirectUrlProcess\",\"parameters\": {    \"linkName\": \"applicantFormLink\"}    }],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"    }],\"projects\": [    {\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false    },    {\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false    },    {\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false    }],\"loginID\": null,\"offer\": \"MTcwMjI1ODQzNQ==\"}";
        }

        public static string GetProcessDataList(string accountID,int page=1,int pageSize=10) {
            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetProcessingList\",\"predicate\": \"All\",\"parameters\": [{\"Lang\": \"zh-tw\",\"AccountID\": \""+ accountID + "\"}],\"renders\": [{\"name\": \"Sort\",\"parameters\": {}},{\"name\": \"Search\",\"parameters\": {\"SearchValues\": \"\"}},{\"name\": \"Pagination\",\"parameters\": {\"pageNo\": "+ page + ",\"recordsTotal\": "+pageSize+"}},{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"getFormCurrentStatus\",\"parameters\": {\"Lang\": \"zh-tw\"},\"propertyName\": \"currentStatus\",\"dynmDataParams\": {\"RequisitionID\": \"RequisitionID\"}}]}},{\"name\": \"FormContentRedirectUrlProcess\",\"parameters\": {\"linkName\": \"formContentLink\"}},{\"name\": \"GetMemberPhotograph\",\"parameters\": {\"photograph\": \"photograph\",\"dynmStr\": \"applicantID\"}}],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwMjI4NjcwNA==\"}";
        }
        public static string LoadUIDataReq(string requisitionID,string identify,string diagramID,string processID,string companyID) {

            return "{\"requests\": [{\"system\": \"One.UI\",\"model\": \"loadUIData\",\"parameters\": [{\"identify\": \""+ identify + "\",\"requisitionID\": \""+ requisitionID + "\",\"diagramID\": \""+ diagramID + "\",\"processID\": \""+ processID + "\",\"companyID\": \""+ companyID + "\"}],\"ParentUniqueID\": null,\"isReSend\": false,\"type\": \"api\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false},{\"system\": \"Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwMzA1ODAyMg==\"\r\n}";
        }
        public static string GetNextApproveInfoReq(string requisitionID)
        {            
            return "{\"requisitionID\": \""+ requisitionID + "\"}";
        }

        public static string GetContentProcessReq(string requisitionID) {

            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetContentProcess\",\"predicate\": null,\"parameters\": [{\"RequisitionID\": \""+ requisitionID + "\",\"timezoneSVR\": 0,\"Lang\": \"zh-tw\"}],\"renders\": [],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwMzA1ODAyMg==\"}";
        }

        public static string GetFormMasterReq(string requisitionID,string identify)
        {
            return "{\"requests\": [  {\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetBpmFormMaster\",\"predicate\": null,\"parameters\": [  {\"RequisitionID\": \""+ requisitionID + "\",\"Identify\": \""+ identify + "\",\"Lang\": \"zh-tw\"  }],\"renders\": [],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"  }],\"projects\": [  {\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false  },  {\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false  },  {\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false  }],\"loginID\": null,\"offer\": \"MTcwMzIyNTUzMg==\"}";

        }
        public static string GetDiagramIDReq(string accountID,string applicantDeptID,string identify) {

            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetDiagramID\",\"predicate\": null,\"parameters\": [{\"Identify\": \""+identify+"\",\"ApplicantID\": \""+ accountID + "\",\"ApplicantDept\": \""+applicantDeptID+"\"}],\"renders\": [{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"GetProcessName\",\"predicate\": \"Start\",\"parameters\": {},\"propertyName\": \"name\",\"dynmDataParams\": {\"DiagramID\": \"DiagramID\"}}]}},{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"GetDiagramPicPath\",\"parameters\": {},\"propertyName\": \"viewDiagram\",\"dynmDataParams\": {\"DiagramID\": \"diagramID\"}}]}},{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"GetBpmIdentifySetting\",\"parameters\": {\"identify\": \""+identify+"\"},\"propertyName\": \"identifySetting\",\"dynmDataParams\": {}}]}},{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"getButtonApplicantView\",\"parameters\": {\"identify\": \""+identify+"\",\"Lang\": \"zh-tw\"},\"propertyName\": \"headerButton\",\"dynmDataParams\": {}}]}},{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"GetHelpContent\",\"parameters\": {\"identify\": \""+identify+"\",\"Lang\": \"zh-tw\"},\"propertyName\": \"helpContent\",\"dynmDataParams\": {}}]}},{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"getApplicantSendFormFuncButton\",\"predicate\": \"Applicant\",\"parameters\": {\"identify\": \""+identify+"\",\"Lang\": \"zh-tw\"},\"propertyName\": \"footerFuncButton\",\"dynmDataParams\": {}}]}}],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwMzA1NDI1Mg==\"}";
        }

        public static string GetBpmSignedHistoryReq(string requisitionID,string identify) {            
            return "{\"requests\":[{\"system\":\"One.Bpm\",\"model\":\"GetBPMSignHistory\",\"parameters\":[{\"RequisitionID\":\"" + requisitionID + "\",\"Identify\":\"" + identify + "\",\"Lang\":\"zh-tw\"}],\"ParentUniqueID\":null,\"isReSend\":false,\"type\":\"api\"}]," +
                    "\"projects\":[{\"system\":\"Nup\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.UI\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false}," +
                    "{\"system\":\"One.Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false},{\"system\":\"Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false}]," +
                    "\"loginID\":null,\"offer\":\"MTY4ODAyMDkwNw==\"}";
        }
    }
}
