namespace OASWeb.ApiModels.Withdraw
{
    public class WithdrawReq
    {
        public static string reqBody(string accountID,string approverDept,string requisitionID,string identify,string filler,string remark) {
            return "{\"requests\": [    {\"system\": \"One.Bpm\",\"model\": \"Withdraw\",\"parameters\": [    {\"AccountID\": \""+accountID+"\",\"ApproverDept\": \""+approverDept+"\",\"RequisitionID\": \""+requisitionID+"\",\"Identify\": \""+identify+"\",\"Class\": \"BPM\",\"Project\": \"BPMPro\",\"ProjectName\": \"BPM_BPMPro\",\"FillerID\": \""+filler+"\",\"Remark\":\""+remark+"\",\"ResultPrompt\": \"\u8868\u55AE\u64A4\u56DE\"    }],\"ParentUniqueID\": null,\"isReSend\": false,\"type\": \"api\"    }],\"projects\": [    {\"system\": \"Nup\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false    },    {\"system\": \"One.UI\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"Nup\",\"isDefault\": false    },    {\"system\": \"One.Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false    },    {\"system\": \"Bpm\",\"className\": \"NUP\",\"projectName\": \"Portal\",\"connection\": \"FM7\",\"isDefault\": false    }],\"loginID\": null,\"offer\": \"MTY5MjA2NTE2Mg==\"}";
        }
    }
}
