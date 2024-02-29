using Microsoft.Identity.Client;

namespace OASWeb.ApiModels.Org
{
    public class OrgReq
    {
        public static string orgReqBody(string accountID, string ownerID, string searchStr = "", int page = 1, int pageSize = 10)
        {
            return "{\"requests\": [  {    \"system\": \"Nup\",    \"model\": \"NupSP_OrgSelector\",    \"parameters\": [      {        \"model\": \"\",        \"Project\": \"Portal\",        \"OwnerID\": \"" + ownerID + "\",        \"Lang\": \"zh-tw\",        \"AccountID\": \"" + accountID + "\",        \"SearchStr\": \"" + searchStr + "\",        \"PageNo\": " + page + ",        \"PageSize\": " + pageSize + ",        \"Predicate\": \"All\"      }    ],    \"ParentUniqueID\": null,    \"isReSend\": false,    \"renders\": [      {        \"name\": \"Sort\",        \"parameters\": {          \"deptID\": \"asc\",          \"SortOrder\": \"asc\"        }      },      {        \"name\": \"Pagination\",        \"parameters\": {          \"pageNo\": " + page + ",          \"recordsTotal\": " + pageSize + "        }      }    ],    \"predicate\": \"All\"  }],\"projects\": [  {    \"system\": \"Nup\",    \"className\": \"NUP\",    \"projectName\": \"Portal\",    \"connection\": \"Nup\",    \"isDefault\": false  },  {    \"system\": \"One.UI\",    \"className\": \"NUP\",    \"projectName\": \"Portal\",    \"connection\": \"Nup\",    \"isDefault\": false  },  {    \"system\": \"One.Bpm\",    \"className\": \"NUP\",    \"projectName\": \"Portal\",    \"connection\": \"FM7\",    \"isDefault\": false  },  {    \"system\": \"Bpm\",    \"className\": \"NUP\",    \"projectName\": \"Portal\",    \"connection\": \"FM7\",    \"isDefault\": false  }],\"loginID\": null,\"offer\": \"MTcwNDk0MTIyOQ==\"}";
        }
        public static string getCandidateBody(string requisitionID,string processID, string accountID) {

            return "{\"requests\": [{\"commandType\": \"selectText\",\"system\": \"One.Bpm\",\"model\": \"GetCandidateList\",\"predicate\": null,\"parameters\": [{\"RequisitionID\": \""+ requisitionID + "\",\"ProcessID\": \""+processID+"\",\"AccountID\": \""+ accountID + "\",\"Lang\": \"zh-tw\"}],\"renders\": [],\"ParentUniqueID\": null,\"isReSend\": false,\"isDynamicCommand\": false,\"dynamicCommandAction\": 0,\"DynamicCommandTarget\": \"\"}],\"projects\": [{\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false},{\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false}],\"loginID\": null,\"offer\": \"MTcwNTIyMTE3Nw==\"}";
        }

        public static string getRollbackOrgBody(string requisitionID, string accountID) {

            return "{  \"requests\": [{  \"commandType\": \"selectText\",  \"system\": \"One.Bpm\",  \"model\": \"GetBpmRollbackList\",  \"predicate\": null,  \"parameters\": [{  \"ChildRequisitionID\": \"" + requisitionID + "\",  \"Lang\": \"zh-tw\",  \"AccountID\": \"" + accountID + "\"}  ],  \"renders\": [{  \"name\": \"ChildModel\",  \"parameters\": {\"models\": [  {\"system\": \"One.Bpm\",\"model\": \"GetBpmRollbackListDetail\",\"parameters\": {  \"Lang\": \"zh-tw\",  \"AccountID\": \"" + accountID + "\"},\"propertyName\": \"child\",\"dynmDataParams\": {  \"ProcessID\": \"ProcessID\",  \"RequisitionID\": \"RequisitionID\"}  }]  }}  ],  \"ParentUniqueID\": null,  \"isReSend\": false,  \"isDynamicCommand\": false,  \"dynamicCommandAction\": 0,  \"DynamicCommandTarget\": \"\"}  ],  \"projects\": [{  \"system\": \"Nup\",  \"className\": \"NUP\",  \"projectName\": \"Portal\",  \"connection\": \"Nup\",  \"isDefault\": false},{  \"system\": \"One.UI\",  \"className\": \"NUP\",  \"projectName\": \"Portal\",  \"connection\": \"Nup\",  \"isDefault\": false},{  \"system\": \"One.Bpm\",  \"className\": \"NUP\",  \"projectName\": \"Portal\",  \"connection\": \"FM7\",  \"isDefault\": false}  ],  \"loginID\": null,  \"offer\": \"MTcwNTIyMjA3NQ==\"}";
        }
    }
}
