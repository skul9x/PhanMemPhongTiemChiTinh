namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E6 RID: 230
	public partial class frm_Nhapvien : global::System.Windows.Forms.Form
	{
		// Token: 0x06001629 RID: 5673 RVA: 0x002BDF3C File Offset: 0x002BC13C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x002BDF74 File Offset: 0x002BC174
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Nhapvien));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtKhoanoitru = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtGhiChu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cmdTuSinh = new global::Janus.Windows.EditControls.UIButton();
			this.txtSoBenhAn = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtNgayNhapVien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdHUY_VAO_VIEN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPHIEU_VAOVIEN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.chkThoatngaysaukhinhapvien = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkInNgaySauKhiNhapVien = new global::Janus.Windows.EditControls.UICheckBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.chkInNgaySauKhiNhapVien);
			this.uiGroupBox1.Controls.Add(this.chkThoatngaysaukhinhapvien);
			this.uiGroupBox1.Controls.Add(this.txtKhoanoitru);
			this.uiGroupBox1.Controls.Add(this.lblMsg);
			this.uiGroupBox1.Controls.Add(this.txtGhiChu);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.cmdTuSinh);
			this.uiGroupBox1.Controls.Add(this.txtSoBenhAn);
			this.uiGroupBox1.Controls.Add(this.dtNgayNhapVien);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(583, 144);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Thông tin nhập viện nội trú";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtKhoanoitru._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhoanoitru._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoanoitru.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoanoitru.AutoCompleteList");
			this.txtKhoanoitru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoanoitru.CaseSensitive = false;
			this.txtKhoanoitru.CompareNoID = true;
			this.txtKhoanoitru.DefaultCode = "-1";
			this.txtKhoanoitru.DefaultID = "-1";
			this.txtKhoanoitru.Drug_ID = null;
			this.txtKhoanoitru.ExtraWidth = 0;
			this.txtKhoanoitru.FillValueAfterSelect = false;
			this.txtKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(99, 48);
			this.txtKhoanoitru.MaxHeight = 289;
			this.txtKhoanoitru.MinTypedCharacters = 2;
			this.txtKhoanoitru.MyCode = "-1";
			this.txtKhoanoitru.MyID = "-1";
			this.txtKhoanoitru.MyText = "";
			this.txtKhoanoitru.Name = "txtKhoanoitru";
			this.txtKhoanoitru.RaiseEvent = true;
			this.txtKhoanoitru.RaiseEventEnter = true;
			this.txtKhoanoitru.RaiseEventEnterWhenEmpty = true;
			this.txtKhoanoitru.SelectedIndex = -1;
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(471, 21);
			this.txtKhoanoitru.splitChar = '@';
			this.txtKhoanoitru.splitCharIDAndCode = '#';
			this.txtKhoanoitru.TabIndex = 2;
			this.txtKhoanoitru.TakeCode = false;
			this.txtKhoanoitru.txtMyCode = null;
			this.txtKhoanoitru.txtMyCode_Edit = null;
			this.txtKhoanoitru.txtMyID = null;
			this.txtKhoanoitru.txtMyID_Edit = null;
			this.txtKhoanoitru.txtMyName = null;
			this.txtKhoanoitru.txtMyName_Edit = null;
			this.txtKhoanoitru.txtNext = null;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Location = new global::System.Drawing.Point(3, 126);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(577, 15);
			this.lblMsg.TabIndex = 0;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtGhiChu.Location = new global::System.Drawing.Point(99, 76);
			this.txtGhiChu.Name = "txtGhiChu";
			this.txtGhiChu.Size = new global::System.Drawing.Size(471, 21);
			this.txtGhiChu.TabIndex = 3;
			this.txtGhiChu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(16, 78);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(83, 15);
			this.label4.TabIndex = 34;
			this.label4.Text = "Ghi chú thêm:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(291, 23);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(73, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Số bệnh án:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(5, 23);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(94, 15);
			this.label2.TabIndex = 3;
			this.label2.Text = "Ngày nhập viện:";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(23, 52);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(76, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "Khoa nội trú:";
			this.cmdTuSinh.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTuSinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTuSinh.Image");
			this.cmdTuSinh.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdTuSinh.Location = new global::System.Drawing.Point(477, 16);
			this.cmdTuSinh.Name = "cmdTuSinh";
			this.cmdTuSinh.Size = new global::System.Drawing.Size(93, 27);
			this.cmdTuSinh.TabIndex = 6;
			this.cmdTuSinh.TabStop = false;
			this.cmdTuSinh.Text = "Refresh";
			this.cmdTuSinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdTuSinh.Click += new global::System.EventHandler(this.cmdTuSinh_Click);
			this.txtSoBenhAn.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoBenhAn.Location = new global::System.Drawing.Point(367, 19);
			this.txtSoBenhAn.Name = "txtSoBenhAn";
			this.txtSoBenhAn.Size = new global::System.Drawing.Size(104, 23);
			this.txtSoBenhAn.TabIndex = 1;
			this.txtSoBenhAn.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtNgayNhapVien.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtNgayNhapVien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayNhapVien.DropDownCalendar.Name = "";
			this.dtNgayNhapVien.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayNhapVien.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhapVien.Location = new global::System.Drawing.Point(99, 19);
			this.dtNgayNhapVien.Name = "dtNgayNhapVien";
			this.dtNgayNhapVien.ShowUpDown = true;
			this.dtNgayNhapVien.Size = new global::System.Drawing.Size(186, 23);
			this.dtNgayNhapVien.TabIndex = 0;
			this.dtNgayNhapVien.Value = new global::System.DateTime(2013, 1, 16, 0, 0, 0, 0);
			this.dtNgayNhapVien.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.cmdHUY_VAO_VIEN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHUY_VAO_VIEN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHUY_VAO_VIEN.Image");
			this.cmdHUY_VAO_VIEN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHUY_VAO_VIEN.Location = new global::System.Drawing.Point(319, 152);
			this.cmdHUY_VAO_VIEN.Name = "cmdHUY_VAO_VIEN";
			this.cmdHUY_VAO_VIEN.Size = new global::System.Drawing.Size(104, 33);
			this.cmdHUY_VAO_VIEN.TabIndex = 7;
			this.cmdHUY_VAO_VIEN.Text = "Hủy vào viện";
			this.cmdHUY_VAO_VIEN.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdHUY_VAO_VIEN.Click += new global::System.EventHandler(this.cmdHUY_VAO_VIEN_Click);
			this.cmdPHIEU_VAOVIEN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPHIEU_VAOVIEN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPHIEU_VAOVIEN.Image");
			this.cmdPHIEU_VAOVIEN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPHIEU_VAOVIEN.Location = new global::System.Drawing.Point(209, 152);
			this.cmdPHIEU_VAOVIEN.Name = "cmdPHIEU_VAOVIEN";
			this.cmdPHIEU_VAOVIEN.Size = new global::System.Drawing.Size(104, 33);
			this.cmdPHIEU_VAOVIEN.TabIndex = 6;
			this.cmdPHIEU_VAOVIEN.Text = "In phiếu";
			this.cmdPHIEU_VAOVIEN.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPHIEU_VAOVIEN.Click += new global::System.EventHandler(this.cmdPHIEU_VAOVIEN_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(429, 152);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(104, 33);
			this.cmdExit.TabIndex = 8;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdAccept.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAccept.Location = new global::System.Drawing.Point(99, 152);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(104, 33);
			this.cmdAccept.TabIndex = 6;
			this.cmdAccept.Tag = "0";
			this.cmdAccept.Text = "Nhập viện";
			this.cmdAccept.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdAccept.Click += new global::System.EventHandler(this.cmdAccept_Click);
			this.errorProvider1.ContainerControl = this;
			this.chkThoatngaysaukhinhapvien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkThoatngaysaukhinhapvien.Checked = true;
			this.chkThoatngaysaukhinhapvien.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkThoatngaysaukhinhapvien.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkThoatngaysaukhinhapvien.Location = new global::System.Drawing.Point(99, 100);
			this.chkThoatngaysaukhinhapvien.Name = "chkThoatngaysaukhinhapvien";
			this.chkThoatngaysaukhinhapvien.Size = new global::System.Drawing.Size(190, 23);
			this.chkThoatngaysaukhinhapvien.TabIndex = 437;
			this.chkThoatngaysaukhinhapvien.TabStop = false;
			this.chkThoatngaysaukhinhapvien.Text = "Thoát ngay sau khi nhập viện?";
			this.chkThoatngaysaukhinhapvien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkInNgaySauKhiNhapVien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkInNgaySauKhiNhapVien.Checked = true;
			this.chkInNgaySauKhiNhapVien.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkInNgaySauKhiNhapVien.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkInNgaySauKhiNhapVien.Location = new global::System.Drawing.Point(367, 100);
			this.chkInNgaySauKhiNhapVien.Name = "chkInNgaySauKhiNhapVien";
			this.chkInNgaySauKhiNhapVien.Size = new global::System.Drawing.Size(167, 23);
			this.chkInNgaySauKhiNhapVien.TabIndex = 438;
			this.chkInNgaySauKhiNhapVien.TabStop = false;
			this.chkInNgaySauKhiNhapVien.Text = "In ngay sau khi nhập viện";
			this.chkInNgaySauKhiNhapVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(583, 193);
			base.Controls.Add(this.cmdPHIEU_VAOVIEN);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdAccept);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdHUY_VAO_VIEN);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Nhapvien";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Nhập viện nội trú";
			base.Load += new global::System.EventHandler(this.frm_Nhapvien_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400256A RID: 9578
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400256B RID: 9579
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400256C RID: 9580
		private global::Janus.Windows.EditControls.UIButton cmdHUY_VAO_VIEN;

		// Token: 0x0400256D RID: 9581
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400256E RID: 9582
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400256F RID: 9583
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002570 RID: 9584
		private global::Janus.Windows.EditControls.UIButton cmdTuSinh;

		// Token: 0x04002571 RID: 9585
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtSoBenhAn;

		// Token: 0x04002572 RID: 9586
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayNhapVien;

		// Token: 0x04002573 RID: 9587
		private global::Janus.Windows.EditControls.UIButton cmdPHIEU_VAOVIEN;

		// Token: 0x04002574 RID: 9588
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002575 RID: 9589
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x04002576 RID: 9590
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002577 RID: 9591
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002578 RID: 9592
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtGhiChu;

		// Token: 0x04002579 RID: 9593
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x0400257A RID: 9594
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoanoitru;

		// Token: 0x0400257B RID: 9595
		private global::Janus.Windows.EditControls.UICheckBox chkInNgaySauKhiNhapVien;

		// Token: 0x0400257C RID: 9596
		private global::Janus.Windows.EditControls.UICheckBox chkThoatngaysaukhinhapvien;
	}
}
