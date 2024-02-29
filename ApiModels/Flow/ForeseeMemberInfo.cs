namespace OASWeb.ApiModels.Flow
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class ForeseeMemberDatum
    {
        public List<ForeseeMemberDept> dept { get; set; }
        public string column1 { get; set; }
    }

    public partial class ForeseeMemberDept
    {
        public string column1 { get; set; }
    }

    public partial class GetLangMemberInfo
    {
        public List<ForeseeMemberDatum> data { get; set; }
        public bool successful { get; set; }
        public object message { get; set; }
    }
    public partial class ForeseeMemberData
    {
        public string name { get; set; }
        public string deptName { get; set; }
    }

    public class ForeseeMemberInfo
    {
        public GetLangMemberInfo getLang_MemberInfo { get; set; }
    }


}
