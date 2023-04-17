using System.IO;
using System.Reflection;
using Wkhtmltopdf.NetCore;
using Wkhtmltopdf.NetCore.Options;

namespace HtmlToPDFCore
{
    public class HtmlToPDF
    {
        public PageMargins Margins { get; set; }
        public bool DisableSmartShrinking { get; set; }
        public byte[] ReturnPDF(string html)
        {
            var CurrntPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            // var ss= System.IO.Path.GetDirectoryName(exe);
            var dir = CurrntPath + "/Rotativa";
            WkhtmltopdfConfiguration.RotativaPath = dir;
            var pdf = new GeneratePdf(null);
            var convertOptions = new ConvertOptionsExtended();
            if (Margins != null)
            {
                convertOptions.PageMargins = new Margins(Margins.top, Margins.right, Margins.bottom, Margins.left);
            }
            convertOptions.DisableSmartShrinking = DisableSmartShrinking;
            pdf.SetConvertOptions(convertOptions);
            var buffer = pdf.GetPDF(html);
            return buffer;
        }
    }
}
