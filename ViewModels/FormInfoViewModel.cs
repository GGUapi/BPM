using System.ComponentModel;

namespace OASWeb.ViewModels
{
    public class FormInfoViewModel
    {
        [DisplayName("起單表單識別碼")]
        public string? Identify { get; set; }
    }
}
