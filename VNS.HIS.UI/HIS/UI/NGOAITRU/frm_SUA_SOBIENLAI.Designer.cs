namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F9 RID: 249
	public partial class frm_SUA_SOBIENLAI : global::System.Windows.Forms.Form
	{
		// Token: 0x06001A64 RID: 6756 RVA: 0x00340CDC File Offset: 0x0033EEDC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00340D14 File Offset: 0x0033EF14
		private void InitializeComponent()
		{
			this.txtMauSoCu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtKyHieuCu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtmaquyencu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSoBienLaiCu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtmaquyenmoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtSoBienLaiMoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtMauSoMoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKyHieuMoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdLuuThongTin = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThoat = new global::Janus.Windows.EditControls.UIButton();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.txtMauSoCu.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtMauSoCu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauSoCu.Location = new global::System.Drawing.Point(263, 21);
			this.txtMauSoCu.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtMauSoCu.Name = "txtMauSoCu";
			this.txtMauSoCu.ReadOnly = true;
			this.txtMauSoCu.Size = new global::System.Drawing.Size(100, 24);
			this.txtMauSoCu.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(189, 24);
			this.label1.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(62, 18);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mẫu số ";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(375, 24);
			this.label2.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(56, 18);
			this.label2.TabIndex = 2;
			this.label2.Text = "Ký hiệu";
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(555, 24);
			this.label3.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(76, 18);
			this.label3.TabIndex = 3;
			this.label3.Text = "Số biên lai";
			this.txtKyHieuCu.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtKyHieuCu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKyHieuCu.Location = new global::System.Drawing.Point(443, 21);
			this.txtKyHieuCu.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtKyHieuCu.Name = "txtKyHieuCu";
			this.txtKyHieuCu.ReadOnly = true;
			this.txtKyHieuCu.Size = new global::System.Drawing.Size(100, 24);
			this.txtKyHieuCu.TabIndex = 4;
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.txtmaquyencu);
			this.uiGroupBox1.Controls.Add(this.txtSoBienLaiCu);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtMauSoCu);
			this.uiGroupBox1.Controls.Add(this.txtKyHieuCu);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(757, 61);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "Thông tin biên lai cũ";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(9, 25);
			this.label7.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(72, 18);
			this.label7.TabIndex = 7;
			this.label7.Text = "Mã quyển";
			this.txtmaquyencu.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtmaquyencu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtmaquyencu.Location = new global::System.Drawing.Point(83, 22);
			this.txtmaquyencu.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtmaquyencu.Name = "txtmaquyencu";
			this.txtmaquyencu.ReadOnly = true;
			this.txtmaquyencu.Size = new global::System.Drawing.Size(100, 24);
			this.txtmaquyencu.TabIndex = 6;
			this.txtSoBienLaiCu.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.txtSoBienLaiCu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBienLaiCu.Location = new global::System.Drawing.Point(643, 21);
			this.txtSoBienLaiCu.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtSoBienLaiCu.Name = "txtSoBienLaiCu";
			this.txtSoBienLaiCu.ReadOnly = true;
			this.txtSoBienLaiCu.Size = new global::System.Drawing.Size(100, 24);
			this.txtSoBienLaiCu.TabIndex = 5;
			this.uiGroupBox2.Controls.Add(this.txtmaquyenmoi);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.txtSoBienLaiMoi);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.txtMauSoMoi);
			this.uiGroupBox2.Controls.Add(this.txtKyHieuMoi);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 61);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(757, 67);
			this.uiGroupBox2.TabIndex = 6;
			this.uiGroupBox2.Text = "Thông tin biên lai mới";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.txtmaquyenmoi.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtmaquyenmoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtmaquyenmoi.Location = new global::System.Drawing.Point(83, 25);
			this.txtmaquyenmoi.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtmaquyenmoi.Name = "txtmaquyenmoi";
			this.txtmaquyenmoi.Size = new global::System.Drawing.Size(100, 24);
			this.txtmaquyenmoi.TabIndex = 10;
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(9, 29);
			this.label8.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(72, 18);
			this.label8.TabIndex = 9;
			this.label8.Text = "Mã quyển";
			this.txtSoBienLaiMoi.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtSoBienLaiMoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBienLaiMoi.Location = new global::System.Drawing.Point(643, 25);
			this.txtSoBienLaiMoi.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtSoBienLaiMoi.Name = "txtSoBienLaiMoi";
			this.txtSoBienLaiMoi.Size = new global::System.Drawing.Size(100, 24);
			this.txtSoBienLaiMoi.TabIndex = 5;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(555, 28);
			this.label4.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(76, 18);
			this.label4.TabIndex = 3;
			this.label4.Text = "Số biên lai";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(189, 28);
			this.label5.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(62, 18);
			this.label5.TabIndex = 1;
			this.label5.Text = "Mẫu số ";
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(375, 28);
			this.label6.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(56, 18);
			this.label6.TabIndex = 2;
			this.label6.Text = "Ký hiệu";
			this.txtMauSoMoi.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtMauSoMoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauSoMoi.Location = new global::System.Drawing.Point(263, 25);
			this.txtMauSoMoi.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtMauSoMoi.Name = "txtMauSoMoi";
			this.txtMauSoMoi.Size = new global::System.Drawing.Size(100, 24);
			this.txtMauSoMoi.TabIndex = 0;
			this.txtKyHieuMoi.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtKyHieuMoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKyHieuMoi.Location = new global::System.Drawing.Point(443, 25);
			this.txtKyHieuMoi.Margin = new global::System.Windows.Forms.Padding(4);
			this.txtKyHieuMoi.Name = "txtKyHieuMoi";
			this.txtKyHieuMoi.Size = new global::System.Drawing.Size(100, 24);
			this.txtKyHieuMoi.TabIndex = 4;
			this.cmdLuuThongTin.FlatBorderColor = global::System.Drawing.SystemColors.ButtonShadow;
			this.cmdLuuThongTin.Location = new global::System.Drawing.Point(245, 134);
			this.cmdLuuThongTin.Name = "cmdLuuThongTin";
			this.cmdLuuThongTin.Office2007CustomColor = global::System.Drawing.Color.DodgerBlue;
			this.cmdLuuThongTin.Size = new global::System.Drawing.Size(127, 41);
			this.cmdLuuThongTin.TabIndex = 7;
			this.cmdLuuThongTin.Text = "Lưu thông tin";
			this.cmdLuuThongTin.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdLuuThongTin.Click += new global::System.EventHandler(this.cmdLuuThongTin_Click);
			this.cmdThoat.ActiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 192, 255);
			this.cmdThoat.Location = new global::System.Drawing.Point(378, 134);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(127, 41);
			this.cmdThoat.TabIndex = 8;
			this.cmdThoat.Text = "Thoát";
			this.cmdThoat.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(757, 183);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdLuuThongTin);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			this.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "frm_SUA_SOBIENLAI";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Sửa số biên lai hóa đơn";
			base.Load += new global::System.EventHandler(this.frm_SUA_SOBIENLAI_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_SUA_SOBIENLAI_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04002B14 RID: 11028
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002B15 RID: 11029
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMauSoCu;

		// Token: 0x04002B16 RID: 11030
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002B17 RID: 11031
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002B18 RID: 11032
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002B19 RID: 11033
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKyHieuCu;

		// Token: 0x04002B1A RID: 11034
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002B1B RID: 11035
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoBienLaiCu;

		// Token: 0x04002B1C RID: 11036
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04002B1D RID: 11037
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002B1E RID: 11038
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002B1F RID: 11039
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002B20 RID: 11040
		private global::Janus.Windows.EditControls.UIButton cmdLuuThongTin;

		// Token: 0x04002B21 RID: 11041
		private global::Janus.Windows.EditControls.UIButton cmdThoat;

		// Token: 0x04002B22 RID: 11042
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002B23 RID: 11043
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmaquyencu;

		// Token: 0x04002B24 RID: 11044
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002B25 RID: 11045
		public global::Janus.Windows.GridEX.EditControls.EditBox txtSoBienLaiMoi;

		// Token: 0x04002B26 RID: 11046
		public global::Janus.Windows.GridEX.EditControls.EditBox txtMauSoMoi;

		// Token: 0x04002B27 RID: 11047
		public global::Janus.Windows.GridEX.EditControls.EditBox txtKyHieuMoi;

		// Token: 0x04002B28 RID: 11048
		public global::Janus.Windows.GridEX.EditControls.EditBox txtmaquyenmoi;
	}
}
