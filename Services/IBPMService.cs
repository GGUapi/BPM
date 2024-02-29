using App_Code.ApiModels.Guid;
using Microsoft.AspNetCore.Mvc.Rendering;
using OASWeb.ApiModels.Candicate;
using OASWeb.ApiModels.CloseList;
using OASWeb.ApiModels.Data;
using OASWeb.ApiModels.Draft;
using OASWeb.ApiModels.Flow;
using OASWeb.ApiModels.FlowStart;
using OASWeb.ApiModels.GetFormUI;
using OASWeb.ApiModels.Member;
using OASWeb.ApiModels.NextApprove;
using OASWeb.ApiModels.Org;
using OASWeb.ApiModels.Process;
using OASWeb.ApiModels.StageUI;
using OASWeb.ApiModels.UIBpmProfile;
using OASWeb.ApiModels.Withdraw;
using OASWeb.ViewModels;
using OASWeb.ViewModels.ApproveList;
using OASWeb.ViewModels.Draft;
using OASWeb.ViewModels.Reject;

namespace OASWeb.Services
{
    public interface IBPMService
    {
        /// <summary>
        /// 查詢可領用表單
        /// </summary>
        /// <param name="accountID"></param>
        /// <returns></returns>
        IList<FormViewModel> GetApplicantList(string accountID);

        /// <summary>
        ///  查詢待簽核申請單資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        IList<NextApproveViewModel> GetNextApproveList(string accountID, int page = 1, int pageSize = 10);        

        /// <summary>
        /// 取得表單所有 UI 元素
        /// </summary>
        /// <param name="uniqueID">表單唯一識別碼</param>
        /// <returns></returns>
        GetUIDataViewModel GetUIData(string uniqueID);

        /// <summary>
        /// 取得表單設定基本資料
        /// </summary>
        /// <param name="identify">表單識別碼</param>
        /// <returns></returns>
        BpmProfileRes GetUIBpmProfle(string identify);


        /// <summary>
        /// 儲存申請單為草稿
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        SaveDraftRes SaveDraft(string accountID, string requisitionID, string identify, string renderData, string comment);

        /// <summary>
        /// 送出申請單 起單作業
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        FlowStartRes FlowStart(FlowStartReq req);

        /// <summary>
        /// 送出申請單 起單作業
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        ApplicantFormRes ApplicantStart(string accountID, string requisitionID, string identify, string renderData);


        /// <summary>
        /// 取得申請單起單與編輯草稿時的 UIRenderData
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="identify"></param>
        /// <returns></returns>
        object GetApplicantStartRenderdataBpmInfo(string accountID, string requisitionID, string identify);

        /// <summary>
        /// 取得表單的 Guid 資料
        /// </summary>
        /// <param name="identify"></param>
        /// <param name="accountID"></param>
        /// <returns></returns>
        GuidRes GetGuidData(string identify, string accountID);
        
        /// <summary>
        /// 取得申請單設定資料
        /// </summary>
        /// <param name="identify"></param>
        /// <returns></returns>
        BpmInfoRes GetBpmInfo(string identify);

        /// <summary>
        /// 取得申請單流程圖資料
        /// </summary>
        /// <param name="identify"></param>
        /// <returns></returns>
        ApiModels.UIBpmProfile.DiagramDatum GetBpmDiagramInfo(string identify);

        /// <summary>
        /// 取得申請單 導回子系統表單畫面 URL
        /// </summary>
        /// <param name="folderGuid"></param>
        /// <returns></returns>
        string GetBpmRedirectUrl(string folderGuid);
        

        /// <summary>
        /// 取得表單UI欄位Schema 屬性定義
        /// </summary>
        /// <param name="uniqueID"></param>
        /// <returns></returns>
        StageUIRes GetBpmFormUISchemaData(string uniqueID);

        /// <summary>
        /// 檢視申請單下一步驟簽核人資料
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="accountID"></param>
        /// <returns></returns>
        ForeseeData ViewNextSigner(string requisitionID,string accountID);

        ForeseeData ViewNextSignerBeforeSubmit(string applicantID,string diagramID);

        /// <summary>
        /// 檢視申請單後續簽核人資料
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="accountID"></param>
        /// <returns></returns>
        IList<ForeseeData> ViewSigner(string requisitionID, string accountID);

        /// <summary>
        /// 檢視所有可能簽核人資料
        /// </summary>
        /// <param name="accountID">申請人帳號</param>
        /// <param name="diagramID">流程識別碼</param>
        /// <returns></returns>
        IList<ForeseeData> Foresee(string accountID, string diagramID);        

        /// <summary>
        /// 讀取表單詳細資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="identify" ></param>
        /// <returns></returns>
        LoadUIRes LoadUIData(string accountID, string requisitionID, string identify);
        NextApproveInfo GetNextApproveInfo(string requisitionID);
        /// <summary>
        /// 取得表單目前進行流程關卡在誰身上的資料  如果沒有資料表示 現在的狀態還在草稿階段
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        ContentProcess GetContentProcess(string requisitionID);

        /// <summary>
        /// 取得使用者帳號基本資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <returns></returns>
        MemberInfo GetMemberInfo(string accountID);

        /// <summary>
        /// 取得申請單基本資料，起單之後才會在這裡查到申請單的狀態
        /// </summary>        
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        SysRequisition GetRequisitionInfo(string requisitionID);


        /// <summary>
        ///  對應 [F7Tep_View_Requisition] 資料
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        ViewSysRequisition GetViewRequisitionInfo(string requisitionID);

        /// <summary>
        /// 取得表單申請人資料
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="identify"></param>
        /// <returns></returns>
        FormMasterData GetFormMasterData(string requisitionID, string identify);

        /// <summary>
        /// 取得表單流程相關資訊
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="applicantDeptID"></param>
        /// <param name="identify"></param>
        /// <returns></returns>
        ApiModels.Diagram.DiagramDatum GetDiagramData(string accountID, string applicantDeptID, string identify);

        /// <summary>
        ///移除草稿
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="uniqueID"></param>
        /// <returns></returns>
        RemoveDraftInfo RemoveDraft(string accountID, int uniqueID);

        /// <summary>
        /// 簡易簽核
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        ApproveSimpleRes FlowApproveSimple(ApproveSimpleReq req);
        /// <summary>
        /// 簡易簽核-同意
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        ApproveSimpleRes FlowApproveAgreeSimple(string approverID, string requisitionID, string comment, string renderData);
        /// <summary>
        /// 簡易簽核-駁回至結束
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        ApproveSimpleRes FlowApproveReject2EndSimple(ApproveSimpleReq req);
        /// <summary>
        /// 查詢已完 結案表單
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        IList<FormViewModel> GetClosedListForm(ClosedFormReq req);
        /// <summary>
        /// 查詢已完 結案表單(包含HR系統的)
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        IList<ClosedFormViewModel> GetClosedFormList(ClosedFormReq req);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountID">簽核人帳號</param>        
        /// <param name="requisitionID">申請單ID</param>
        /// <param name="remark">撤單說明</param>
        /// <returns></returns>
        WithdrawRes Withdraw(string accountID, string requisitionID, string remark);

        /// <summary>
        /// 流程關卡簽核
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        ApiModels.Flow.ApproveRes FlowApprove(ApiModels.Flow.ApproveReq req);


        /// <summary>
        /// 流程關卡-指派代理簽核
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="transferAccountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="comments"></param>
        /// <param name="renderData"></param>
        /// <returns></returns>
        ApiModels.Flow.ApproveRes FlowApproveTransfer(string accountID, string transferAccountID, string requisitionID, string? comments, string renderData);


        /// <summary>
        /// 流程關卡簽核-駁回至指定步驟
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        ApiModels.Flow.ApproveRes FlowReject2Previous(string accountID, string rollbackApprover, string requisitionID, string identify, string comment, string renderData);

        /// <summary>
        /// 流程關卡簽核-駁回結束
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="identify"></param>
        /// <param name="comment"></param>
        /// <param name="renderData"></param>
        /// <returns></returns>
        ApiModels.Flow.ApproveRes FlowReject2End(string accountID, string requisitionID, string identify, string comment, string renderData);

        /// <summary>
        /// 送出簽核時，產生 UI 欄位資料 RendernData 要用到的 bpm 物件內容
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="requisitionID"></param>
        /// <param name="identify"></param>
        /// <returns></returns>
        object GetFlowApproveRenderdataBpmInfo(string accountID, string requisitionID, string identify);
        /// <summary>
        /// 取得表單流程步驟資料
        /// </summary>
        /// <param name="identify"></param>
        /// <returns></returns>
        IList<ProcessData> GetProcessList(string identify);

        /// <summary>
        /// 查詢簽核歷程記錄
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        IList<BpmHistoryData> GetBpmSignedHistory(string requisitionID);

        /// <summary>
        /// 取得組織員工資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="ownerID"></param>
        /// <param name="searchStr"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        OrgInfo GetOrgList(string accountID, string ownerID, string searchStr, int page = 1, int pageSize = 10);

        /// <summary>
        /// 取得草稿資料
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        DraftInfo GetDraftInfo(string requisitionID);

        /// <summary>
        /// 取得駁回到指定步驟人員名單
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="accountID"></param>
        /// <returns></returns>
        List<RollbackDatum> GetRolebackOrgList(string requisitionID, string accountID);

        /// <summary>
        /// 取得臨時加簽人員名單
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="processID"></param>
        /// <param name="accountID"></param>
        /// <returns></returns>
        //List<CandidateData> GetCandidateList(string requisitionID, string processID, string accountID);

        /// <summary>
        ///  臨時加簽-向後加簽
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="candidateApproverID"></param>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        AssignCandidateRes AssignCandidate(string accountID, string candidateApproverID, string requisitionID);

        /// <summary>
        /// 取得加簽資料表最新的序號
        /// </summary>
        /// <returns></returns>
      //  int GetCandidateListMaxCounter();

        /// <summary>
        /// 取得BPM 系統資訊
        /// </summary>
        /// <returns></returns>
        ApiModels.Sys.SystemInfo GetBaseInfo();

        /// <summary>
        /// 取得駁回至某個步驟 簽核人的資料
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="rollbackApprover"></param>
        /// <param name="requisitionID"></param>
        /// <returns></returns>
        Child GetRollbackAccountInfo(string accountID, string rollbackApprover, string requisitionID);
        /// <summary>
        /// 取得代理簽核人員名單
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="accountID"></param>
        /// <param name="searchStr"></param>
        /// <returns></returns>
        IList<SelectListItem> GetTransferAgentList(string requisitionID, string accountID, string searchStr = "");
        /// <summary>
        /// 取得加簽人員名單
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="accountID"></param>
        /// <param name="searchStr"></param>
        /// <returns></returns>
        IList<SelectListItem> GetCandidateAgentList(string requisitionID, string accountID, string searchStr = "");

        /// <summary>
        /// 取得駁回到可簽核人員名單
        /// </summary>
        /// <param name="requisitionID"></param>
        /// <param name="accountID"></param>
        /// <returns></returns>
        IList<SelectListItem> GetRollbackAgentList(string requisitionID, string accountID);

        /// <summary>
        /// 查詢BPM表單識別資料
        /// </summary>
        /// <param name="folderGuid"></param>
        /// <param name="accountID"></param>
        /// <returns></returns>
        IdentifyDatum GetBpmIdentify(string folderGuid, string accountID);

        #region 查詢類有分頁相關功能
        /// <summary>
        /// 查詢可領用申請單
        /// </summary>
        /// <param name="accountID">使用者帳號</param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        DataTableModel<FormViewModel> GetApplicantDataList(string accountID, string systemType, int page = 1, int pageSize = 10);
        /// <summary>
        /// 查詢待簽核申請單
        /// </summary>
        /// <param name="accountID">使用者帳號</param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        DataTableModel<NextApproveViewModel> GetNextApproveDataList(string accountID, string systemType, int page = 1, int pageSize = 10);
        /// <summary>
        /// 查詢草稿申請單
        /// </summary>
        /// <param name="accountID">使用者帳號</param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        DataTableModel<DraftViewModel> GetDraftDataList(string accountID, string systemType, int page = 1, int pageSize = 10);
        /// <summary>
        /// 查詢已簽核申請單
        /// </summary>
        /// <param name="accountID">使用者帳號</param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        DataTableModel<ApproveDataViewModel> GetApprovedDataList(string accountID, string systemType, int page = 1, int pageSize = 10);

        /// <summary>
        /// 查詢處理中申請單
        /// </summary>
        /// <param name="accountID">使用者帳號</param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        DataTableModel<ProcessDataViewModel> GetProcessDataList(string accountID, string systemType, int page = 1, int pageSize = 10);
        /// <summary>
        /// 查詢已完結申請單
        /// </summary>
        /// <param name="accountID">使用者帳號</param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        DataTableModel<ClosedFormViewModel> GetClosedDataList(string accountID, string systemType, int page = 1, int pageSize = 10);

        /// <summary>
        /// 查詢已駁回申請單
        /// </summary>
        /// <param name="accountID"></param>
        /// <param name="systemType"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        DataTableModel<RejectViewModel> GetRejectDataList(string accountID, string systemType, int page = 1, int pageSize = 10);
        #endregion

        Task<IList<ApiModels.File.FileRes>> UploadFile(List<IFormFile> files);
        /// <summary>
        /// 取得本機伺服器IP
        /// </summary>
        /// <returns></returns>
        string GetHostIPAddress();
    }
}
