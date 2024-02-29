namespace OASWeb.ApiModels.UIBpmProfile
{ 
   public class BpmProfileRes
    {
        public string UniqueID { get; set; }
        public string DisplayName { get; set; }
        public string SqlUniqueID { get; set; }
        public string Identify { get; set; }
        public string UiUniqueID { get; set; }
        public string SubjectField { get; set; }
        public string SourceFieldsMap { get; set; }
        public string SourceFieldMappingSetting { get; set; }
        public string TargetFieldMappingSetting { get; set; }
        public bool Enabled { get; set; }
        public int CompanyID { get; set; }
        public string CreateTime { get; set; }
        public string Creator { get; set; }
        public string LastModifyTime { get; set; }
        public string LastEditor { get; set; }
        public int SortOrder { get; set; }
        public string DataMapperSchemaInput { get; set; }
    }
}
