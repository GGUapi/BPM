using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OASWeb.ApiModels.File;
using System.Collections.Generic;
using OASWeb.Services;
using Microsoft.Extensions.Hosting;
namespace SyscomBPM.Pages.Form
{
    public class FileModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IBPMService _bpmService;
        public readonly AlbumModel model;
        public FileModel(IHttpClientFactory clientFactory, IBPMService bPMService)
        {
            _clientFactory = clientFactory;
            _bpmService = bPMService;
        }
        public string ResponseMessage;
        [BindProperty]
        public IList<IFormFile> UploadedFiles { get; set; }

        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            List<string> fileLinks = new List<string>();
            foreach (var formFile in UploadedFiles)
            {
                if (formFile.Length > 0)
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", formFile.FileName);

                    // Ensure the directory exists
                    var directory = Path.GetDirectoryName(filePath);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    // Save the uploaded file to the server
                    await using (var stream = System.IO.File.Create(filePath))
                    {
                        await formFile.CopyToAsync(stream);
                    }
                    var httpClient = _clientFactory.CreateClient();
                    using (var content = new MultipartFormDataContent())
                    {
                        using (var fileStream = formFile.OpenReadStream())
                        {
                            var fileContent = new StreamContent(fileStream);
                            fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                            {
                                Name = "files",
                                FileName = formFile.FileName
                            };
                            content.Add(fileContent);
                            string protocol = Request.Scheme;
                            var host = HttpContext.Request.Host;
                            string port = host.Port.HasValue ? ":" + host.Port.Value.ToString() : "";
                            string targetUrl = protocol + "://" + host + "/api/file/Upload";
                            var response = await httpClient.PostAsync(targetUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                ResponseMessage = await response.Content.ReadAsStringAsync();
                                IList<FileRes> flist = JsonConvert.DeserializeObject<IList<FileRes>>(ResponseMessage);
                                if (flist != null && flist.Count > 0)
                                {
                                    foreach (var f in flist)
                                    {
                                        fileLinks.Add("/api/File/Download/" + f.uniqueID);
                                    }
                                }
                                TempData["ResponseMessage"] = ResponseMessage;

                            }
                            else
                            {
                                ResponseMessage = "Failed to upload the file.";
                                TempData["ResponseMessage"] = ResponseMessage;
                            }
                        }
                    }
                }
            }
            TempData["DownloadLink"] = fileLinks;
            return RedirectToPage("./File"); // Redirect to a success page or handle accordingly
                                             // Handle the case where no file was uploaded
                                             // return Page();
        }
        [HttpGet("File/DownloadFile")]
        public JsonResult DownloadFile(string uniqueID)
        {

            return new JsonResult("uniqueID");
        }
    }
    public class AlbumModel
    {
        public string Title { get; set; }

        public DateTime Date { get; set; }

        public List<IFormFile> Photos { get; set; }
    }
}
