using System;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DKNotificationUI.Business;
using DKNotificationUI.Classes;
using DevExpress.XtraEditors.Mask;

namespace DKNotificationUI.Forms
{
    public partial class ErrorMailForm : XtraForm
    {
        public ErrorMailForm()
        {
            InitializeComponent();
        }
        private bool status = false;
        private async void btn_Update_Click(object sender, EventArgs e)
        {
            if (status)
            {
                if (EMailSettingLogic.EmailControl(txt_Email, txt_Email, txt_Password, txt_Server, txt_Port))
                {
                    if (string.IsNullOrEmpty(txt_CompanyName.Text.Trim()))
                    {
                        XtraMessageBox.Show("Şirket Adı Boş Geçilemez", "Hatalı Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_CompanyName.Focus();
                        return;
                    }
                    await SQLiteCrud.InserUpdateDelete(
      "UPDATE MailSettingsError SET MailAdress='" + txt_Email.Text.Trim() + "' , Password = '" + EncryptionHelper.Encrypt(txt_Password.Text) + "' , ServerName = '" + txt_Server.Text.Trim() + "', Port = " + txt_Port.Text.Trim() + ", SSl = " + (chk_SSL.Checked ? 1 : 0) + " , CompanyName ='" + txt_CompanyName.Text.Trim() + "'", "Hata Maili Güncelleme İşlemi Başarılı");
                    status = false;
                    this.Close();
                }
            }
            else
                XtraMessageBox.Show("Önce Mailinizi Test Ediniz !!", "Mail Test Et", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void btn_SendMail_Click(object sender, EventArgs e)
        {
            if (EMailSettingLogic.EmailControl(txt_Email, txt_Email, txt_Password, txt_Server, txt_Port))
            {
                try
                {
                    int port = int.Parse(txt_Port.Text);
                    status = await EMailManager.MailSendForm(txt_Email.Text.Trim(), txt_Email.Text.Trim(), txt_Password.Text.Trim(), txt_Server.Text.Trim(), port, chk_SSL.Checked);
                }
                catch (Exception ex)
                {
                    TextLog.TextLogging(ex.Message + " ---- " + ex.ToString());
                }
            }
        }

        private void ErrorMailForm_Load(object sender, EventArgs e)
        {
            txt_Port.Properties.Mask.MaskType = MaskType.Numeric;
            txt_Port.Properties.Mask.EditMask = "d";
            txt_Port.Properties.Mask.UseMaskAsDisplayFormat = true;
            DataTable dt = SQLiteCrud.GetDataFromSQLite("SELECT * FROM MailSettingsError LIMIT 1");
            if (dt.Rows is null || dt.Rows.Count <= 0)
                return;
            try
            {
                if (string.IsNullOrEmpty(dt.Rows[0][0].ToString()))
                    return;
            }
            catch (Exception)
            {
                return;
            }
            txt_Email.Text = dt.Rows[0]["MailAdress"].ToString();
            txt_Password.Text = EncryptionHelper.Decrypt(dt.Rows[0]["Password"].ToString());
            txt_Server.Text = dt.Rows[0]["ServerName"].ToString();
            txt_Port.Text = dt.Rows[0]["Port"].ToString();
            chk_SSL.Checked = Convert.ToBoolean(dt.Rows[0]["SSL"]);
            txt_CompanyName.Text = dt.Rows[0]["CompanyName"].ToString();
        }

        private void ErrorMailForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}