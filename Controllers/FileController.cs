using BPMService.Services;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using NuGet.DependencyResolver;
using RestSharp;
using static System.Net.Mime.MediaTypeNames;
using System.Net.Mail;
using System.Text.Unicode;
using ZstdSharp;

namespace SyscomBPM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IBpmFileService _bpmFileService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<FileController> _logger;
        //private readonly static Dictionary<string, string> _contentTypes = new Dictionary<string, string>
        //{
        //    {".png", "image/png"},
        //    {".jpg", "image/jpeg"},
        //    {".jpeg", "image/jpeg"},
        //    {".gif", "image/gif"},
        //    {".pdf", "application/pdf"},
        //    { ".doc","application/msword"},
        //    { ".docx","application/vnd.openxmlformats-officedocument.wordprocessingml.document"},
        //    { ".ppt","application/vnd.ms-powerpoint"},
        //    { ".pptx","application/vnd.openxmlformats-officedocument.presentationml.presentation"},
        //    { ".rar","application/vnd.rar"},
        //    { ".rtf","application/rtf"},
        //    { ".txt","text/plain"},
        //    { ".vsd","application/vnd.visio"},
        //    { ".xls","application/vnd.ms-excel"},
        //    { ".xlsx","application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"}
        //};

        [Obsolete]
        public FileController(IBpmFileService bpmFileService, ILogger<FileController> logger, IConfiguration configuration)
        {
            _bpmFileService = bpmFileService;
            _logger = logger;
            _configuration = configuration;
        }

        [HttpPost("Upload")]
        public async Task<IActionResult> Upload(List<IFormFile> files)
        {
            try
            {
                var resContnet = await _bpmFileService.UploadFile(files);
                var size = files.Sum(f => f.Length);
                return Ok(resContnet);
            }
            catch (Exception e)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// 上傳檔案 經過清洗作業
        /// </summary>
        /// <param name="systemType"></param>
        /// <param name="files"></param>
        /// <returns></returns>
        [HttpPost("UploadCdr")]
        public async Task<IActionResult> UploadCdr(string systemType,List<IFormFile> files)
        {
            try
            {
                var resContnet = await _bpmFileService.UploadFileCDR(systemType,files);
                var size = files.Sum(f => f.Length);
                return Ok(resContnet);
            }
            catch (Exception e)
            {
                return NotFound();
            }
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
                var request = new RestRequest("", Method.Get);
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

        /// <summary>
        /// 檔案 CDR 下載
        /// </summary>
        /// <param name="uniqueID">檔案序號</param>
        /// <returns></returns>
        [HttpGet("DownloadCdr/{uniqueID}")]
        public async Task<IActionResult> DownloadCdr(string uniqueID)
        {
            if (string.IsNullOrEmpty(uniqueID))
            {
                return NotFound();
            }
            try
            {
                var bpmUrl = _configuration["DownloadFileCDRLocation"] ?? "";
                var client = new RestClient(bpmUrl + "/FileServer/GetFile");
                var request = new RestRequest("", Method.Get);
                request.AddQueryParameter("uniqueID", uniqueID);
                var response = await client.ExecuteAsync(request);
                if (response != null)
                {
                    var contentType = response.ContentType ?? "application/force-download";
 //                   content - disposition: attachment; filename = NUP_0311.zip; filename *= UTF - 8''NUP_0311.zip
 //content - length: 411033318
 //content - type: application / x - zip - compressed
 //date: Mon,13 May 2024 10:07:43 GMT
 //server: Kestrel
 //x - powered - by: ASP.NET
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
