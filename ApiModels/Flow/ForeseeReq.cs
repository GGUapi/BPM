using OASWeb.ApiModels.Candicate;
using System.Security.Policy;

namespace OASWeb.ApiModels.Flow
{
    public class ForeseeReq
    {
        /// <summary>
        /// 查詢所有可能簽核人
        /// </summary>
        /// <param name="applicantID">申請人帳號</param>
        /// <param name="applicantDept">申請人部門代碼</param>
        /// <param name="diagamID">流程識別碼</param>
        /// <param name="baseURL">BPM URL</param>
        /// <returns></returns>
        public static string ForeseeBody(string applicantID, string applicantDept, string diagamID, string baseURL)
        {
            return "{\"requests\": [{\"system\": \"One.Bpm\",\"model\": \"GetCrossOriginUrl\",\"parameters\": [{\"Url\": \"" + baseURL + "nImgSys/Flow7ForeseeResultID.aspx\",\"PostData\": \"ApplicantDept=" + applicantDept + "&ApplicantID=" + applicantID + "&_FLOWSE7EN_PROJECT_=BPM_BPMPro&DiagramID=" + diagamID + "\"}],\"ParentUniqueID\": null,\"isReSend\": false,\"type\": \"api\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false},{\"system\": \"Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwNjgzNzg2Nw==\"}";
        }

        /// <summary>
        /// 查詢下一步驟簽核人
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="approverID"></param>
        /// <param name="approverDept"></param>
        /// <param name="processID"></param>
        /// <param name="baseURL"></param>
        /// <returns></returns>
        public static string ForeseeNextBody(string requisitionID,string approverID,string approverDept,string processID, string baseURL)
        {

            return "{\"requests\":[{\"system\":\"One.Bpm\",\"model\":\"GetCrossOriginUrl\",\"parameters\":[{\"Url\":\""+ baseURL + "nImgSys/Flow7ForeseeNext.aspx\",\"PostData\":\"_FLOWSE7EN_PROJECT_=BPM_BPMPro&RequisitionID="+ requisitionID + "&ProcessID="+ processID + "&ApproverDept="+approverDept+"&ApproverID="+ approverID + "\"}],\"ParentUniqueID\":null,\"isReSend\":false,\"type\":\"api\"}],\"projects\":[{\"system\":\"Nup\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.UI\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false},{\"system\":\"Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false}],\"loginID\":null,\"offer\":\"MTcwNjg1NzI0Mg==\"}";

        }

        /// <summary>
        /// 檢視下一步驟簽核人
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="approverID"></param>
        /// <param name="approverDept"></param>
        /// <param name="processID"></param>
        /// <param name="baseURL"></param>
        /// <returns></returns>
        public static string ForeseeNextApproverBody(string requisitionID, string approverID, string approverDept, string processID, string baseURL)
        {

            return "{\"requests\":[{\"system\":\"One.Bpm\",\"model\":\"GetCrossOriginUrl\",\"parameters\":[{\"Url\":\""+ baseURL + "nImgSys/Flow7PeekNextID.aspx\",\"PostData\":\"_FLOWSE7EN_PROJECT_=BPM_BPMPro&RequisitionID="+ requisitionID + "&ProcessID="+ processID + "&ApproverDept="+ approverDept + "&ApproverID="+ approverID + "\"}],\"ParentUniqueID\":null,\"isReSend\":false,\"type\":\"api\"}],\"projects\":[{\"system\":\"Nup\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.UI\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false},{\"system\":\"Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false}],\"loginID\":null,\"offer\":\"MTcwNjg1OTMyNQ==\"}";

        }

        /// <summary>
        /// 起單 送出申請單之前，檢視下一步驟簽核人
        /// </summary>
        /// <param name="applicantID"></param>
        /// <param name="applicantDept"></param>
        /// <param name="diagramID"></param>
        /// <param name="baseURL"></param>
        /// <returns></returns>
        public static string ForeseeNextApproveBeforeSubmitFormBody(string applicantID,string applicantDept,string diagramID, string baseURL)
        {
            return "{\"requests\":[{\"system\":\"One.Bpm\",\"model\":\"GetCrossOriginUrl\",\"parameters\":[{\"Url\":\""+ baseURL + "nImgSys/Flow7PeekStartID.aspx\",\"PostData\":\"ApplicantDept="+ applicantDept + "&ApplicantID="+ applicantID + "&_FLOWSE7EN_PROJECT_=BPM_BPMPro&DiagramID="+diagramID+"\"}],\"ParentUniqueID\":null,\"isReSend\":false,\"type\":\"api\"}],\"projects\":[{\"system\":\"Nup\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.UI\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"Nup\",\"isDefault\":false},{\"system\":\"One.Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false},{\"system\":\"Bpm\",\"className\":\"NUP\",\"projectName\":\"Portal\",\"connection\":\"FM7\",\"isDefault\":false}],\"loginID\":null,\"offer\":\"MTcwNjg2MDc1NQ==\"}";
        }

        public static string ForeseeMemberBody(string accountID, string deptID)
        {

            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetLang_MemberInfo\",\"predicate\": null,\"parameters\": [{\"Lang\": \"zh-tw\",\"ApplicantID\": \"" + accountID + "\"}],\"renders\": [{\"name\": \"ChildModel\",\"parameters\": {\"models\": [{\"system\": \"One.Bpm\",\"model\": \"GetLang_DeptInfo\",\"parameters\": {\"ApplicantDept\": \"" + deptID + "\",\"Lang\": \"zh-tw\"},\"propertyName\": \"dept\",\"dynmDataParams\": {}}]}}],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTY5ODczMzQxOA==\"}";

        }
    }
}
