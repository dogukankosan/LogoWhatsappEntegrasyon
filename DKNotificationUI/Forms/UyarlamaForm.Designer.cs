namespace DKNotificationUI.Forms
{
    partial class UyarlamaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UyarlamaForm));
            this.label1 = new System.Windows.Forms.Label();
            this.txt_TableName = new DevExpress.XtraEditors.TextEdit();
            this.btn_Save = new DevExpress.XtraEditors.SimpleButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_ColumnName = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_TableName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ColumnName.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 21);
            this.label1.TabIndex = 18;
            this.label1.Text = "Uyarlama Tablosu Adı:";
            // 
            // txt_TableName
            // 
            this.txt_TableName.Location = new System.Drawing.Point(196, 8);
            this.txt_TableName.Name = "txt_TableName";
            this.txt_TableName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.txt_TableName.Properties.Appearance.Options.UseFont = true;
            this.txt_TableName.Properties.MaxLength = 50;
            this.txt_TableName.Size = new System.Drawing.Size(195, 24);
            this.txt_TableName.TabIndex = 0;
            // 
            // btn_Save
            // 
            this.btn_Save.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Success;
            this.btn_Save.Appearance.Font = new System.Drawing.Font("Tahoma", 15.25F);
            this.btn_Save.Appearance.Options.UseBackColor = true;
            this.btn_Save.Appearance.Options.UseFont = true;
            this.btn_Save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Save.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_Save.ImageOptions.Image")));
            this.btn_Save.Location = new System.Drawing.Point(196, 96);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(195, 44);
            this.btn_Save.TabIndex = 2;
            this.btn_Save.Text = "Kaydet";
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12.25F);
            this.label2.Location = new System.Drawing.Point(12, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 21);
            this.label2.TabIndex = 21;
            this.label2.Text = "Uyarlama Kolon Adı:";
            // 
            // txt_ColumnName
            // 
            this.txt_ColumnName.Location = new System.Drawing.Point(196, 46);
            this.txt_ColumnName.Name = "txt_ColumnName";
            this.txt_ColumnName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.txt_ColumnName.Properties.Appearance.Options.UseFont = true;
            this.txt_ColumnName.Properties.MaxLength = 50;
            this.txt_ColumnName.Size = new System.Drawing.Size(195, 24);
            this.txt_ColumnName.TabIndex = 1;
            // 
            // UyarlamaForm
            // 
            this.AcceptButton = this.btn_Save;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(804, 494);
            this.Controls.Add(this.txt_ColumnName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_TableName);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("UyarlamaForm.IconOptions.Image")));
            this.KeyPreview = true;
            this.Name = "UyarlamaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gelen Mesajın Basılacağı Tablo";
            this.Load += new System.EventHandler(this.UyarlamaForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UyarlamaForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.txt_TableName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ColumnName.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.TextEdit txt_TableName;
        private DevExpress.XtraEditors.SimpleButton btn_Save;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.TextEdit txt_ColumnName;
    }
}