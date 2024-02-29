namespace OASWeb.ApiModels.UIBpmProfile
{
    /// <summary>
    /// 對應 [F7Tep_View_Requisition] 資料
    /// </summary>
    public class ViewSysRequisition
    {
        public string RequisitionID { get; set; }
        public string ChildRequisitionID { get; set; }
        public string SerialID { get; set; }
        public string Identify { get; set; }
        public string ChildDiagramID { get; set; }
        public string DiagramID { get; set; }
        public string DiagramName { get; set; }
        public string DeptID { get; set; }
        public string DeptName { get; set; }
        public string ApplicantID { get; set; }
        public string FillerID { get; set; }
        public string FillerName { get; set; }
        public string ApplicantName { get; set; }
        public int Status { get; set; }
        public DateTime? TimeStart { get; set; }
        public DateTime? TimeLastAction { get; set; }
        public DateTime? TimeLimit { get; set; }
        public int CloseType { get; set; }
        public string CloseManager { get; set; }
        public string Closer { get; set; }
        public string CloserName { get; set; }
        public DateTime? CloseTime { get; set; }
        public int SpendMinute { get; set; }
        public string ParentRequisition { get; set; }
        public string RootRequisition { get; set; }
        public int Ver { get; set; }
    }
}
