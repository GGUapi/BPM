using System.ComponentModel;

namespace OASWeb.ViewModels
{
    public class FormViewModel
    {
        public FormViewModel() { }

        [DisplayName("表單資料夾序號")]
        public string FolderGuid { get; set; }

        [DisplayName("表單資料夾名稱")]
        public string FolderName { get; set; }
        [DisplayName("表單名稱")]
        public string DisplayName { get; set; }
        [DisplayName("表單識別碼")]
        public string Identify { get; set; }
        [DisplayName("表單連結")]
        public string ApplicantFormLink { get; set; }
        [DisplayName("起單表單識別碼物件")]
        public List<FormInfoViewModel>? NewForm { get; set; }
    }
}
