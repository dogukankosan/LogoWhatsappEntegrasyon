using System;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DKNotificationUI.Classes;

namespace DKNotificationUI.Forms
{
    public partial class UyarlamaForm : XtraForm
    {
        public UyarlamaForm()
        {
            InitializeComponent();
        }

        private async void btn_Save_Click(object sender, EventArgs e)
        {
            DataTable dt = SQLiteCrud.GetDataFromSQLite("SELECT SQLConnectString FROM SqlConnectionString LIMIT 1");
            if (dt is null)
            {
                XtraMessageBox.Show("SQL Bağlantı Bilgileri Hatalı", "Hatalı Bağlantı İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dt.Rows.Count <= 0)
            {
                XtraMessageBox.Show("SQL Bağlantı Bilgileri Hatalı", "Hatalı Bağlantı İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(dt.Rows[0][0].ToString()))
            {
                XtraMessageBox.Show("SQL Bağlantı Bilgileri Hatalı", "Hatalı Bağlantı İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           DataTable result =SQLCrud.LoadDataIntoGridView($"SELECT {txt_ColumnName.Text.Trim()} FROM {txt_TableName.Text.Trim()}", dt.Rows[0][0].ToString());
            if (!(result is null))
            {
               await SQLiteCrud.InserUpdateDelete("UPDATE UyarlamaTable SET TableName='"+ txt_TableName.Text.Trim() + "', ColumnName='"+ txt_ColumnName.Text.Trim() + "' ","Mesajın Basılacağı Uyarlama Tablosu Güncelleme Başarılı");
                this.Close();
            }
            else
            {
                XtraMessageBox.Show("Hatalı Tablo Veya Kolon Adı", "Hatalı Bağlantı İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void UyarlamaForm_Load(object sender, EventArgs e)
        {
            txt_ColumnName.Text = "";
            DataTable dt = SQLiteCrud.GetDataFromSQLite("SELECT SQLConnectString FROM SqlConnectionString LIMIT 1");
            if (dt is null)
            {
                XtraMessageBox.Show("SQL Bağlantı Bilgileri Hatalı", "Hatalı Bağlantı İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dt.Rows.Count <= 0)
            {
                XtraMessageBox.Show("SQL Bağlantı Bilgileri Hatalı", "Hatalı Bağlantı İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(dt.Rows[0][0].ToString()))
            {
                XtraMessageBox.Show("SQL Bağlantı Bilgileri Hatalı", "Hatalı Bağlantı İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DataTable uyarlama = SQLiteCrud.GetDataFromSQLite("SELECT * FROM UyarlamaTable LIMIT 1");
            txt_TableName.Text = uyarlama.Rows[0][0].ToString();
            txt_ColumnName.Text = uyarlama.Rows[0][1].ToString();
        }

        private void UyarlamaForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Escape)
                this.Close();
        }
    }
}