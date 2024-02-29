using Azure;
using Elfie.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI;
using OASWeb.Services;
using RestSharp;
using System.IO;
using System.Net.Mail;
using System.Text;

namespace SyscomBPM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IBPMService _bpmService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<FileController> _logger;
        private readonly static Dictionary<string, string> _contentTypes = new Dictionary<string, string>
        {
            {".png", "image/png"},
            {".jpg", "image/jpeg"},
            {".jpeg", "image/jpeg"},
            {".gif", "image/gif"},
            {".pdf", "application/pdf"},
            { ".doc","application/msword"},
            { ".docx","application/vnd.openxmlformats-officedocument.wordprocessingml.document"},
            { ".ppt","application/vnd.ms-powerpoint"},
            { ".pptx","application/vnd.openxmlformats-officedocument.presentationml.presentation"},
            { ".rar","application/vnd.rar"},
            { ".rtf","application/rtf"},
            { ".txt","text/plain"},
            { ".vsd","application/vnd.visio"},
            { ".xls","application/vnd.ms-excel"},
            { ".xlsx","application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"}
        };

        private readonly string _folder;

        public FileController(Microsoft.AspNetCore.Hosting.IHostingEnvironment env, IBPMService bpmService, ILogger<FileController> logger, IConfiguration configuration)
        {
            // 把上傳目錄設為：wwwroot\UploadFolder
            _folder = $@"{env.WebRootPath}\uploads";
            _bpmService = bpmService;
            _logger = logger;
            _configuration = configuration;
        }

        [HttpPost("Upload")]
        public async Task<IActionResult> Upload(List<IFormFile> files)
        {
            var resContnet = await _bpmService.UploadFile(files);
            var size = files.Sum(f => f.Length);
            return Ok(resContnet);
        }
        [HttpGet("Download/{uniqueID}")]
        public async Task<IActionResult> Download(string uniqueID)
        {
            if (string.IsNullOrEmpty(uniqueID))
            {
                return NotFound();
            }
            try
            {
                var bpmUrl = _configuration["BPMLocation"] ?? "";
                var client = new RestClient(bpmUrl + "NUP_UI_DownloadFormAttachment.aspx");
                //client.AddDefaultParameter("uniqueID", uniqueID);
                var request = new RestRequest("", Method.Get);
                //client.Timeout = -1;
                //var request = new RestRequest(Method.Get.ToString());
                request.AddQueryParameter("uniqueID", uniqueID);
                var response = await client.ExecuteAsync(request);
                if (response != null)
                {
                    var contentType = response.ContentType ?? "application/force-download";
                    var rawBytes = response.RawBytes ?? new byte[0];
                    var fileNameValue = "file_" + contentType.Split("/")[1];
                    if (response.ContentHeaders != null)
                    {
                        var fileName = response.ContentHeaders.Where(x => x.Name == "Content-Disposition").FirstOrDefault();
                        fileNameValue = fileName.Value.ToString().Split(";")[1].Split("=")[1].Replace("\"", "");
                    }
                    return File(rawBytes, contentType, fileNameValue);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return NotFound();
        }

    }
}
