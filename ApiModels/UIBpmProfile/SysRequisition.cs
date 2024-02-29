namespace OASWeb.ApiModels.UIBpmProfile
{
    public class SysRequisition
    {
        public string RequisitionID { get; set; }

        public int? AutoCounter { get; set; }
        public string SerialID { get; set; }
        public string DiagramID { get; set; }
        public string ApplicantID { get; set; }
        public string DeptID { get; set; }
        public int? Status { get; set; }
        public DateTime? TimeStart { get; set; }
        public DateTime? TimeLastAction { get; set; }
        public DateTime? TimeLimit { get; set; }
        public string ParentRequisition { get; set; }
        public string ParentProcessID { get; set; }
        public int ParentProcessCnt { get; set; }
        public string RootRequisition { get; set; }
        public int? HashCode { get; set; }
        public int? FatalCode { get; set; }
        public string Project { get; set; }
        public int? SimFlag { get; set; }
        public int? OrgVersion { get; set; }
        public int? RtzYear
        {
            get; set;
        }
        public int? RtzMonth
        {
            get; set;
        }
        public int? RtzDay { get; set; }
        public string HostRequisition { get; set; }
        public string HostProcessID { get; set; }
        public int? HostProcessCnt { get; set; }
        public int? AnyObjection { get; set; }
        public int? AnyCustomRollback { get; set; }
        public string PrevActionElapsed
        { get; set; }
        public string TransactionID
        { get; set; }
    }
}
