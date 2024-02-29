namespace OASWeb.ApiModels.Sys
{
    public class SystemInfo
    {

        public SystemInfo()
        {
            //
            // TODO: 在這裡新增建構函式邏輯
            //
        }
        public string UniqueID { get; set; }
        public string System { get; set; }
        public string System_Name { get; set; }
        public string Base_IP { get; set; }
        public string SSO_Url { get; set; }
        public string Logout_Url { get; set; }
        public string Notify_Url { get; set; }
        public string Todo_Url { get; set; }
        public int SortNo { get; set; }
        public bool Enabled { get; set; }
        public string IT_Message { get; set; }
        //public string SystemKey { get; set; }
        public DateTime Permission_Time { get; set; }
        public string SystemType { get; set; }
        public string Login_Url { get; set; }
    }
}

