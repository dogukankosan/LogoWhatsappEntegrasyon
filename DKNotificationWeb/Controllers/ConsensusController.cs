using DKNotificationWeb.Classes;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace DKNotificationWeb.Controllers
{
    public class ConsensusController : Controller
    {
        public ActionResult Approve(string token)
        {
            int customerID = -1;
            try
            {
                string decodedCode = HttpUtility.UrlDecode(token);
                string[] parts = decodedCode.Split('|');
                if (parts.Length != 3)
                {
                    Session["Message"] = "Geçersiz Token Formatı";
                    TextLog.TextLogging("Geçersiz Token Formatı", -1);
                    return RedirectToAction("General", "Error");
                }
                string rawTokenEncrypted = parts[0];
                string passwordEncrypted = parts[1];
                string conseusID = parts[2];
                if (string.IsNullOrWhiteSpace(conseusID))
                {
                    Session["Message"] = "Mutabakat numarası boş olamaz";
                    TextLog.TextLogging("Mutabakat numarası Boş", -1);
                    return RedirectToAction("General", "Error");
                }
                TokenGenerateConsen tokenGenerate = new TokenGenerateConsen();
                customerID = tokenGenerate.GetCustomerIdIfValid(rawTokenEncrypted, passwordEncrypted);
                if (customerID == -1)
                {
                    Session["Message"] = "Geçersiz Yetkili Müşteri";
                    TextLog.TextLogging("Geçersiz Yetkili Müşteri", customerID);
                    return RedirectToAction("General", "Error");
                }
                DataTable CustomerList = SQLCrud.LoadDataIntoGridView("SELECT TOP 1 * FROM Conseus WITH (NOLOCK) WHERE ID="+ conseusID + " AND CustomerID="+customerID+"", customerID);
                if (CustomerList.Rows.Count <= 0)
                {
                    Session["Message"] = "İlgili İşleminiz Bulunamamıştır.";
                    TextLog.TextLogging("İlgili İşleminiz Bulunamamıştır.", customerID);
                    return RedirectToAction("General", "Error");
                }
                try
                {
                    object msgObj = CustomerList.Rows[0]["ResponseMessage"];
                    if (msgObj != DBNull.Value && !string.IsNullOrWhiteSpace(msgObj.ToString()))
                    {
                        if (msgObj.ToString().Contains("Red"))
                            Session["Message"] = $"Bu Mutabakata Daha Önceden Red Verdiniz: {msgObj}";
                        else
                            Session["Message"] = $"Bu Mutabakata Daha Önceden Onay Verdiniz: {msgObj}";
                        return RedirectToAction("General", "Error");
                    }
                }
                catch (Exception ex)
                {
                    Session["Message"] = "Geçersiz Yetkili Müşteri";
                    TextLog.TextLogging(ex.Message + " -- " + ex.ToString(), customerID);
                    return RedirectToAction("General", "Error");
                }
                ViewBag.Consensus = conseusID;
                ViewBag.Token = rawTokenEncrypted;
                ViewBag.Password = passwordEncrypted;
                return View();
            }
            catch (Exception ex)
            {
                TextLog.TextLogging(ex.Message + " -- " + ex.ToString(), customerID);
                Session["Message"] = "Geçersiz Yetkili Müşteri";
                return RedirectToAction("General", "Error");
            }
        }
        [HttpPost]
        public async Task<ActionResult> ConfirmOrder(
    string token,
    string password,
    string conseusID,
    string action,
    string reason,
    string fullname,
    string phone)
        {
            TokenGenerateConsen tokenGenerate = new TokenGenerateConsen();
            int customerID = tokenGenerate.GetCustomerIdIfValid(token, password);
            if (customerID == -1)
            {
                Session["Message"] = "Geçersiz Yetkili Müşteri";
                TextLog.TextLogging("Geçersiz Yetkili Müşteri", customerID);
                return RedirectToAction("General", "Error");
            }
            if (string.IsNullOrEmpty(conseusID) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(password))
            {
                Session["Message"] = "Geçersiz Yetkili Müşteri";
                TextLog.TextLogging("Geçersiz Yetkili Müşteri", customerID);
                return RedirectToAction("General", "Error");
            }
            DataTable CustomerList = SQLCrud.LoadDataIntoGridView("SELECT TOP 1 * FROM Conseus WITH (NOLOCK) WHERE ID="+conseusID+" AND CustomerID=" + customerID + "", customerID);
            if (CustomerList.Rows.Count <= 0)
            {
                Session["Message"] = "İlgili İşleminiz Bulunamamıştır.";
                TextLog.TextLogging("İlgili İşleminiz Bulunamamıştır.", customerID);
                return RedirectToAction("General", "Error");
            }
            string message = "", updateMessage = "";
            if (action == "approve")
            {
                message = $"✅ Mutabakat {conseusID} başarıyla onaylandı!";
                updateMessage = "Onaylandı";
            }
            else if (action == "reject")
            {
                message = $"❌ Mutabakat {conseusID} reddedildi!";
                updateMessage = $"Reddedildi: {reason}";
            }
            else
            {
                Session["Message"] = "Hatalı Onay Süreci.";
                TextLog.TextLogging("Hatalı Onay Süreci.", customerID);
                return RedirectToAction("General", "Error");
            }
            string nowStr = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            bool statusDB = await SQLCrud.InserUpdateDelete("UPDATE Conseus SET ResponsePerson='"+fullname+"', ResponsePhone='"+phone+"' , ResponseMessage = '" + updateMessage + "', ResponseDate = '" + nowStr + "' WHERE CustomerID="+customerID+" AND ID=" + CustomerList.Rows[0]["ID"] + "", customerID);
            if (!statusDB)
            {
                Session["Message"] = "Hatalı İşlem.";
                TextLog.TextLogging("Conseus TABLOSUNDA HATALI İŞLEM", customerID);
                return RedirectToAction("General", "Error");
            }
            Session["Message"] = "Mutabakat İşlemi Tamamlandı.";
            return RedirectToAction("General", "Error");
        }
        [HttpGet]
        public async Task<ActionResult> PDF(string code)
        {
            string decodedCode = HttpUtility.UrlDecode(code);
            string[] parts = decodedCode.Split('|');
            if (parts.Length != 3)
            {
                Session["Message"] = "Geçersiz Token Formatı";
                TextLog.TextLogging("Geçersiz Token Formatı", -1);
                return RedirectToAction("General", "Error");
            }
            string rawTokenEncrypted = parts[0];
            string passwordEncrypted = parts[1];
            string conseusID = parts[2];
            TokenGenerateConsen tokenGenerate = new TokenGenerateConsen();
            int customerID = tokenGenerate.GetCustomerIdIfValid(rawTokenEncrypted, passwordEncrypted);
            if (customerID == -1)
            {
                Session["Message"] = "Geçersiz Yetkili Müşteri";
                TextLog.TextLogging("Geçersiz Yetkili Müşteri", customerID);
                return RedirectToAction("General", "Error");
            }
            DataTable dt = SQLCrud.LoadDataIntoGridView(
                "SELECT TOP 1 PDFFile FROM Conseus WITH (NOLOCK) WHERE CustomerID=" + customerID +
                " AND ID="+conseusID+" "
            , customerID);
            if (dt == null || dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value)
            {
                Session["Message"] = "PDF Bulunamadı";
                TextLog.TextLogging("PDF BULUNAMADI", customerID);
                return RedirectToAction("General", "Error");
            }
            try
            {
                if (string.IsNullOrEmpty(dt.Rows[0][0].ToString()))
                {
                    Session["Message"] = "PDF Bulunamadı";
                    TextLog.TextLogging("PDF BULUNAMADI", customerID);
                    return RedirectToAction("General", "Error");
                }
            }
            catch (Exception ex)
            {
                Session["Message"] = "PDF Bulunamadı";
                TextLog.TextLogging(ex.Message + " -- " + ex.ToString(), customerID);
                return RedirectToAction("General", "Error");
            }
            byte[] pdfBytes = (byte[])dt.Rows[0][0];
            Response.AppendHeader("Content-Disposition", $"inline; filename=mutabakat_{conseusID}.pdf");
            return File(pdfBytes, "application/pdf");
        }
    }
}