namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000127 RID: 295
	public partial class frm_DM_ConfigPaymentPrint : global::System.Windows.Forms.Form
	{
		// Token: 0x06001F5F RID: 8031 RVA: 0x003D5460 File Offset: 0x003D3660
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x003D5498 File Offset: 0x003D3698
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_DM_ConfigPaymentPrint));
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtGiamdinhbaohiem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtDaidienkhamchuabenh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtKetoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtLapBangKe = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtQuantity = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.cboListPrint = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiTab1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTab1.Location = new global::System.Drawing.Point(0, 0);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(686, 267);
			this.uiTab1.TabIndex = 0;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1
			});
			this.uiTabPage1.Controls.Add(this.uiGroupBox2);
			this.uiTabPage1.Controls.Add(this.uiGroupBox1);
			this.uiTabPage1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(682, 241);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Cấu hình máy in";
			this.uiGroupBox2.Controls.Add(this.txtGiamdinhbaohiem);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.txtDaidienkhamchuabenh);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.txtKetoan);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.txtLapBangKe);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(273, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(406, 241);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "&Thông tin cấu hình báo cáo";
			this.txtGiamdinhbaohiem.Location = new global::System.Drawing.Point(199, 125);
			this.txtGiamdinhbaohiem.Name = "txtGiamdinhbaohiem";
			this.txtGiamdinhbaohiem.Size = new global::System.Drawing.Size(201, 23);
			this.txtGiamdinhbaohiem.TabIndex = 8;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(6, 130);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(134, 17);
			this.label6.TabIndex = 7;
			this.label6.Text = "&Giám định bảo hiểm";
			this.txtDaidienkhamchuabenh.Location = new global::System.Drawing.Point(199, 96);
			this.txtDaidienkhamchuabenh.Name = "txtDaidienkhamchuabenh";
			this.txtDaidienkhamchuabenh.Size = new global::System.Drawing.Size(201, 23);
			this.txtDaidienkhamchuabenh.TabIndex = 6;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(6, 101);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(191, 17);
			this.label5.TabIndex = 5;
			this.label5.Text = "&Đại diện CS khám chữa bệnh";
			this.txtKetoan.Location = new global::System.Drawing.Point(199, 67);
			this.txtKetoan.Name = "txtKetoan";
			this.txtKetoan.Size = new global::System.Drawing.Size(201, 23);
			this.txtKetoan.TabIndex = 4;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(6, 72);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(110, 17);
			this.label4.TabIndex = 3;
			this.label4.Text = "&Kế toán viện phí";
			this.txtLapBangKe.Location = new global::System.Drawing.Point(199, 38);
			this.txtLapBangKe.Name = "txtLapBangKe";
			this.txtLapBangKe.Size = new global::System.Drawing.Size(201, 23);
			this.txtLapBangKe.TabIndex = 2;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(6, 41);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(123, 17);
			this.label3.TabIndex = 1;
			this.label3.Text = "&Người lập bảng kê";
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtQuantity);
			this.uiGroupBox1.Controls.Add(this.cboListPrint);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(273, 241);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin cấu hình máy in";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(6, 66);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(79, 17);
			this.label2.TabIndex = 3;
			this.label2.Text = "&Số lượng in";
			this.txtQuantity.Location = new global::System.Drawing.Point(93, 66);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new global::System.Drawing.Size(65, 23);
			this.txtQuantity.TabIndex = 2;
			this.cboListPrint.Location = new global::System.Drawing.Point(93, 37);
			this.cboListPrint.Name = "cboListPrint";
			this.cboListPrint.Size = new global::System.Drawing.Size(174, 23);
			this.cboListPrint.TabIndex = 1;
			this.cboListPrint.Text = "Tên máy in ";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(6, 37);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(53, 17);
			this.label1.TabIndex = 0;
			this.label1.Text = "&Máy in ";
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(341, 277);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(94, 23);
			this.cmdExit.TabIndex = 1;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(235, 277);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(100, 23);
			this.cmdSave.TabIndex = 2;
			this.cmdSave.Text = "&Ghi lại";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(686, 307);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiTab1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.Name = "frm_DM_ConfigPaymentPrint";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cấu hình máy in thanh toán";
			base.Load += new global::System.EventHandler(this.frm_DM_ConfigPaymentPrint_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04003306 RID: 13062
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04003307 RID: 13063
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x04003308 RID: 13064
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04003309 RID: 13065
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400330A RID: 13066
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400330B RID: 13067
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400330C RID: 13068
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400330D RID: 13069
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400330E RID: 13070
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txtQuantity;

		// Token: 0x0400330F RID: 13071
		private global::Janus.Windows.EditControls.UIComboBox cboListPrint;

		// Token: 0x04003310 RID: 13072
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04003311 RID: 13073
		private global::Janus.Windows.GridEX.EditControls.EditBox txtLapBangKe;

		// Token: 0x04003312 RID: 13074
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04003313 RID: 13075
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKetoan;

		// Token: 0x04003314 RID: 13076
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04003315 RID: 13077
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDaidienkhamchuabenh;

		// Token: 0x04003316 RID: 13078
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04003317 RID: 13079
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGiamdinhbaohiem;

		// Token: 0x04003318 RID: 13080
		private global::System.Windows.Forms.Label label6;
	}
}
