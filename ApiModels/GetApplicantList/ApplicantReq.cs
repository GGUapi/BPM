using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace OASWeb.ApiModels.GetApplicantList
{

    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    public class ApplicantReq
    {
        [JsonPropertyName("requests")]
        public List<Request> requests;

        [JsonPropertyName("projects")]
        public List<Project> projects;

        [JsonPropertyName("loginID")]
        public object? loginID;

        [JsonPropertyName("offer")]
        public string offer= "MTcwMTQxMjk0NA==";
    }

    public partial class DynmDataParams
    {
        [JsonPropertyName("identify")]
        public string identify= "identify";
    }

    public partial class Model
    {
        [JsonPropertyName("system")]
        public string system= "One.Bpm";

        [JsonPropertyName("model")]
        public string model= "GetWebGeneratorForm";

        [JsonPropertyName("predicate")]
        public string predicate= "Identify";

        [JsonPropertyName("parameters")]
        public ModelParameter parameters;

        [JsonPropertyName("propertyName")]
        public string propertyName= "NewForm";

        [JsonPropertyName("dynmDataParams")]
        public DynmDataParams dynmDataParams;
    }
    public partial class ModelParameter
    {
       
    }
    public partial class Parameter
    {
        [JsonPropertyName("AccountID")]
        public string AccountID;

        [JsonPropertyName("Lang")]
        public string Lang= "zh-tw";      
    }
    /// <summary>
    /// "renders": [
    /// {}
    /// ]              
    /// </summary>
    public partial class RenderParameter
    {    

        [JsonPropertyName("linkName")]
        public string? linkName;

        [JsonPropertyName("models")]
        public List<Model>? models;
    }

    public partial class Project
    {
        [JsonPropertyName("system")]
        public string system;

        [JsonPropertyName("className")]
        public string className;

        [JsonPropertyName("projectName")]
        public string projectName;

        [JsonPropertyName("connection")]
        public string connection;

        [JsonPropertyName("isDefault")]
        public bool? isDefault;
    }

    public partial class Render
    {
        [JsonPropertyName("name")]
        public string name= "ApplicantFormRedirectUrlProcess";

        [JsonPropertyName("parameters")]
        public RenderParameter parameters;
    }

    public partial class Request
    {
        [JsonPropertyName("commandType")]
        public string commandType="selectText";

        [JsonPropertyName("system")]
        public string system= "One.Bpm";

        [JsonPropertyName("model")]
        public string model= "GetApplicantList";

        [JsonPropertyName("predicate")]
        public object predicate;

        [JsonPropertyName("parameters")]
        public List<Parameter> parameters;

        [JsonPropertyName("renders")]
        public List<Render> renders;

        [JsonPropertyName("ParentUniqueID")]
        public object? ParentUniqueID;

        [JsonPropertyName("isReSend")]
        public bool? isReSend= false;

        [JsonPropertyName("isDynamicCommand")]
        public bool? isDynamicCommand= false;

        [JsonPropertyName("dynamicCommandAction")]
        public int? dynamicCommandAction=0;

        [JsonPropertyName("DynamicCommandTarget")]
        public string DynamicCommandTarget="";
    }


    

}
