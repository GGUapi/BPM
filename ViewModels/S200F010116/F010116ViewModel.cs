using Newtonsoft.Json.Serialization;
using System.Text.Json.Serialization;

namespace SyscomBPM.ViewModels.S200F02001
{

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class DefaultApplicationBpm
    {
    }
    

    public partial class F010116Data
    {
     
        public string remark { get; set; }
        public string? redirectURL { get; set; }
        public DefaultApplication DefaultApplication1 { get; set; } = new DefaultApplication();

    }    

    public partial class FailedVerification
    {
    }

    public partial class PreloadData
    {
    }

    public class F010116ViewModel
    {
        public F010116Data data { get; set; }
        public FailedVerification failedVerification { get; set; } = new FailedVerification();
        public object? bpm { get; set; }= new object();
        public PreloadData preloadData { get; set; } = new PreloadData();

    }


}
