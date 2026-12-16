namespace Chatbot
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnYenile = new Button();
            lblRol = new Label();
            cmbRol = new ComboBox();
            lblTalimat = new Label();
            txtTalimat = new TextBox();
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            btnAc = new Button();
            lblIpucu = new Label();
            durumCubugu = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            lblMesajSayisi = new ToolStripStatusLabel();
            pbIslem = new ToolStripProgressBar();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new Point(12, 16);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model:";
            //
            // cmbModel
            //
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Location = new Point(70, 12);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(200, 23);
            cmbModel.TabIndex = 0;
            cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
            //
            // btnYenile
            //
            btnYenile.Location = new Point(276, 11);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(75, 25);
            btnYenile.TabIndex = 1;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = true;
            btnYenile.Click += btnYenile_Click;
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.Location = new Point(372, 16);
            lblRol.Name = "lblRol";
            lblRol.Text = "Bot rolü:";
            //
            // cmbRol
            //
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Location = new Point(432, 12);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(300, 23);
            cmbRol.TabIndex = 2;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            //
            // lblTalimat
            //
            lblTalimat.AutoSize = true;
            lblTalimat.Location = new Point(12, 50);
            lblTalimat.Name = "lblTalimat";
            lblTalimat.Text = "Sistem talimatı:";
            //
            // txtTalimat
            //
            txtTalimat.Location = new Point(110, 46);
            txtTalimat.Multiline = true;
            txtTalimat.Name = "txtTalimat";
            txtTalimat.ScrollBars = ScrollBars.Vertical;
            txtTalimat.Size = new Size(838, 44);
            txtTalimat.TabIndex = 3;
            txtTalimat.TextChanged += txtTalimat_TextChanged;
            //
            // rtbSohbet
            //
            rtbSohbet.BackColor = SystemColors.Window;
            rtbSohbet.DetectUrls = false;
            rtbSohbet.Font = new Font("Segoe UI", 10.5F);
            rtbSohbet.Location = new Point(12, 100);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(936, 420);
            rtbSohbet.TabIndex = 4;
            rtbSohbet.TabStop = false;
            rtbSohbet.Text = "";
            //
            // txtMesaj
            //
            txtMesaj.Font = new Font("Segoe UI", 10.5F);
            txtMesaj.Location = new Point(12, 530);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajınızı yazın... (Enter: gönder, Shift+Enter: yeni satır)";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(762, 66);
            txtMesaj.TabIndex = 5;
            //
            // btnGonder
            //
            btnGonder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGonder.Location = new Point(782, 530);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(166, 32);
            btnGonder.TabIndex = 6;
            btnGonder.Text = "&Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            //
            // btnDurdur
            //
            btnDurdur.Location = new Point(782, 566);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(166, 30);
            btnDurdur.TabIndex = 7;
            btnDurdur.Text = "&Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(12, 606);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(140, 30);
            btnTemizle.TabIndex = 8;
            btnTemizle.Text = "Geçmişi &Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(158, 606);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(140, 30);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Sohbeti &Kaydet...";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnAc
            //
            btnAc.Location = new Point(304, 606);
            btnAc.Name = "btnAc";
            btnAc.Size = new Size(140, 30);
            btnAc.TabIndex = 10;
            btnAc.Text = "Sohbet &Aç...";
            btnAc.UseVisualStyleBackColor = true;
            btnAc.Click += btnAc_Click;
            //
            // lblIpucu
            //
            lblIpucu.ForeColor = SystemColors.GrayText;
            lblIpucu.Location = new Point(452, 612);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new Size(496, 18);
            lblIpucu.Text = "/temizle yazarak da geçmişi silebilirsiniz";
            lblIpucu.TextAlign = ContentAlignment.MiddleRight;
            //
            // durumCubugu
            //
            durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, lblMesajSayisi, pbIslem });
            durumCubugu.Location = new Point(0, 646);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Size = new Size(960, 24);
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMesajSayisi
            //
            lblMesajSayisi.Name = "lblMesajSayisi";
            //
            // pbIslem
            //
            pbIslem.MarqueeAnimationSpeed = 30;
            pbIslem.Name = "pbIslem";
            pbIslem.Size = new Size(120, 18);
            pbIslem.Style = ProgressBarStyle.Marquee;
            pbIslem.Visible = false;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 670);
            Controls.Add(lblModel);
            Controls.Add(cmbModel);
            Controls.Add(btnYenile);
            Controls.Add(lblRol);
            Controls.Add(cmbRol);
            Controls.Add(lblTalimat);
            Controls.Add(txtTalimat);
            Controls.Add(rtbSohbet);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Controls.Add(btnDurdur);
            Controls.Add(btnTemizle);
            Controls.Add(btnKaydet);
            Controls.Add(btnAc);
            Controls.Add(lblIpucu);
            Controls.Add(durumCubugu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnYenile;
        private Label lblRol;
        private ComboBox cmbRol;
        private Label lblTalimat;
        private TextBox txtTalimat;
        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private Button btnAc;
        private Label lblIpucu;
        private StatusStrip durumCubugu;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblMesajSayisi;
        private ToolStripProgressBar pbIslem;
    }
}
