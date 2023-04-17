using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using EmailServiceReference;
using HtmlToOpenXml;
using Lkq.Core.PGWTruckload.Interfaces;
using Microsoft.Extensions.Options;
using System.IO;
using System.Threading.Tasks;

namespace Lkq.Core.PGWTruckload.Services
{
    public class MailService : IMailService
    {

        private readonly MailSettings _mailSettings;
        public MailService(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }

        public async Task SendEmailAsync(StockReport stockReport, string emailid, string custMail = "")
        {
            var ms = CreatePDF(stockReport);
            byte[] fileBytes = null;
            fileBytes = ms.ToArray();

            string textBody = "Stock out report for PGW Autoglass order # <b>" + stockReport?.StockDetail?.PPGOrderNumber + "</b> , Customer PO# <b>" + stockReport?.StockDetail?.CustomerPO + " </b> has been created.<br/> ";
            textBody += StockOutReportTemplate.GetHTMLString(stockReport);
            textBody += "<br />Regards<br />PGW Auto Glass";

            var emailToUser = new SendEmailRequest
            {
                Body = textBody,
                FromAddress = _mailSettings.FromMail,
                FromName = _mailSettings.FromName,
                Subject = _mailSettings.Subject,
            };
            var oS = new FileAttachment[1];
            oS[0] = new FileAttachment();
            oS[0].FileBytes = fileBytes;
            oS[0].FileName = "StockOutReport.doc";
            emailToUser.Attachments = oS;

            emailToUser.IsBodyHtml = true;

            if (custMail == "")
                emailToUser.ToAddresses = new string[] { emailid };
            else
                emailToUser.ToAddresses = new string[] { emailid, custMail };

            SmtpServiceClient emailSer = new SmtpServiceClient();

            await emailSer.SendEmailAsync(emailToUser);
        }

        public string GetStockOutHTMLContent(StockReport stockReport)
        {
            return StockOutReportTemplate.GetHTMLString(stockReport); 
        }
        public MemoryStream CreatePDF(StockReport stockReport)
        {
            string htmlValue = StockOutReportTemplate.GetHTMLString(stockReport);

            using MemoryStream stream = new MemoryStream();
            using WordprocessingDocument package = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document);

            MainDocumentPart mainPart = package.MainDocumentPart;
            if (mainPart == null)
            {
                mainPart = package.AddMainDocumentPart();
                new Document(new Body()).Save(mainPart);
            }
            HtmlConverter converter = new HtmlConverter(mainPart);
            converter.ParseHtml(htmlValue);

            mainPart.Document.Save();

            return stream;
        }
    }
}
