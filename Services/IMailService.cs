using SyscomBPM.Models;

namespace SyscomBPM.Services
{
    public interface IMailService
    {
        bool SendMail(MailData mailData);
    }
}
