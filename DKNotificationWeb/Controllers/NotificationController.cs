using DKNotificationWeb.Classes;
using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using ClosedXML.Excel;

namespace DKNotificationWeb.Controllers
{
    public class NotificationController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> PDF(string code)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(code))
                    return File(GetEmptyExcel(), GetExcelMimeType(), "empty.xlsx");

                string decodedCode = HttpUtility.UrlDecode(code);
                string[] parts = decodedCode.Split('|');
                if (parts.Length != 3)
                    return File(GetEmptyExcel(), GetExcelMimeType(), "invalid_format.xlsx");

                string tokenEnc = parts[0];
                string passEnc = parts[1];
                string pdfIdStr = parts[2];

                var tokenHelper = new TokenGenerateNoti();
                int customerId = tokenHelper.GetCustomerIdIfValid(tokenEnc, passEnc);
                if (customerId == -1)
                    return File(GetEmptyExcel(), GetExcelMimeType(), "unauthorized.xlsx");

                if (!int.TryParse(pdfIdStr, out int pdfId))
                    return File(GetEmptyExcel(), GetExcelMimeType(), "invalid_id.xlsx");

                DataTable dt = SQLCrud.LoadDataIntoGridView(
                    $"SELECT PDFFile FROM PDFSNotification WITH (NOLOCK) WHERE ID = {pdfId} AND CustomerID = {customerId}",
                    customerId
                );

                if (dt == null || dt.Rows.Count == 0 || dt.Rows[0]["PDFFile"] == DBNull.Value)
                    return File(GetEmptyExcel(), GetExcelMimeType(), "not_found.xlsx");

                byte[] fileBytes = dt.Rows[0]["PDFFile"] as byte[];
                if (fileBytes == null || fileBytes.Length == 0)
                    return File(GetEmptyExcel(), GetExcelMimeType(), "empty.xlsx");

                return File(fileBytes, GetExcelMimeType(), $"LogoRapor_{pdfId}.xlsx");
            }
            catch (Exception ex)
            {
                TextLog.TextLogging("HATA: " + ex.Message, -1);
                return File(GetEmptyExcel(), GetExcelMimeType(), "error.xlsx");
            }
        }

        private string GetExcelMimeType()
        {
            return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        }

        private byte[] GetEmptyExcel()
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Boş Rapor");
                ws.Cell(1, 1).Value = "Veri bulunamadı.";
                using (var ms = new MemoryStream())
                {
                    wb.SaveAs(ms);
                    return ms.ToArray();
                }
            }
        }
    }
}