namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000076 RID: 118
	public partial class frm_ChonTrangthai : global::System.Windows.Forms.Form
	{
		// Token: 0x060007DF RID: 2015 RVA: 0x0010E438 File Offset: 0x0010C638
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0010E470 File Offset: 0x0010C670
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Cauhinh.frm_ChonTrangthai));
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.optCahai = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optChitiet = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optTonghop = new global::Janus.Windows.EditControls.UIRadioButton();
			this.pnlheader = new global::System.Windows.Forms.Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.label3 = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.pnlheader.SuspendLayout();
			base.SuspendLayout();
			this.cmdAccept.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAccept.Location = new global::System.Drawing.Point(149, 178);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(99, 33);
			this.cmdAccept.TabIndex = 4;
			this.cmdAccept.Text = "Chấp nhận";
			this.toolTip1.SetToolTip(this.cmdAccept, "Có thể nhấn tổ hợp phím Ctrl+A hoặc Ctrl+S để chấp nhận ngày thanh toán đang chọn");
			this.cmdAccept.Click += new global::System.EventHandler(this.cmdAccept_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(263, 178);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(100, 33);
			this.cmdExit.TabIndex = 5;
			this.cmdExit.Text = "Thoát(Esc)";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn phím Escape để thoát");
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.panel1.Controls.Add(this.uiGroupBox1);
			this.panel1.Controls.Add(this.cmdAccept);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Controls.Add(this.pnlheader);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(500, 221);
			this.panel1.TabIndex = 3;
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.dtCreateDate);
			this.uiGroupBox1.Controls.Add(this.optCahai);
			this.uiGroupBox1.Controls.Add(this.optChitiet);
			this.uiGroupBox1.Controls.Add(this.optTonghop);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 55);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(500, 117);
			this.uiGroupBox1.TabIndex = 1;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(18, 65);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(89, 15);
			this.label1.TabIndex = 4;
			this.label1.Text = "Ngày in:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.Enabled = false;
			this.dtCreateDate.Location = new global::System.Drawing.Point(123, 62);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(227, 21);
			this.dtCreateDate.TabIndex = 3;
			this.optCahai.Location = new global::System.Drawing.Point(369, 24);
			this.optCahai.Name = "optCahai";
			this.optCahai.Size = new global::System.Drawing.Size(96, 23);
			this.optCahai.TabIndex = 2;
			this.optCahai.TabStop = true;
			this.optCahai.Text = "Cả hai";
			this.optChitiet.Location = new global::System.Drawing.Point(233, 24);
			this.optChitiet.Name = "optChitiet";
			this.optChitiet.Size = new global::System.Drawing.Size(91, 23);
			this.optChitiet.TabIndex = 1;
			this.optChitiet.Text = "In chi tiết";
			this.optTonghop.Checked = true;
			this.optTonghop.Location = new global::System.Drawing.Point(123, 24);
			this.optTonghop.Name = "optTonghop";
			this.optTonghop.Size = new global::System.Drawing.Size(104, 23);
			this.optTonghop.TabIndex = 0;
			this.optTonghop.TabStop = true;
			this.optTonghop.Text = "In tổng hợp";
			this.pnlheader.Controls.Add(this.label2);
			this.pnlheader.Controls.Add(this.panel2);
			this.pnlheader.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlheader.Location = new global::System.Drawing.Point(0, 0);
			this.pnlheader.Name = "pnlheader";
			this.pnlheader.Size = new global::System.Drawing.Size(500, 55);
			this.pnlheader.TabIndex = 0;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label2.Location = new global::System.Drawing.Point(73, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(427, 55);
			this.label2.TabIndex = 5;
			this.label2.Text = "Mời bạn chọn mẫu in phiếu";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(73, 55);
			this.panel2.TabIndex = 1;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(18, 29);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(89, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Trạng thái";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AcceptButton = this.cmdAccept;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(500, 221);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChonTrangthai";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chọn loại phiếu in";
			base.Load += new global::System.EventHandler(this.frm_ChonTrangthai_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChonTrangthai_KeyDown);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.pnlheader.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000EF3 RID: 3827
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000EF4 RID: 3828
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000EF5 RID: 3829
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x04000EF6 RID: 3830
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000EF7 RID: 3831
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000EF8 RID: 3832
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000EF9 RID: 3833
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x04000EFA RID: 3834
		private global::Janus.Windows.EditControls.UIRadioButton optCahai;

		// Token: 0x04000EFB RID: 3835
		private global::Janus.Windows.EditControls.UIRadioButton optChitiet;

		// Token: 0x04000EFC RID: 3836
		private global::Janus.Windows.EditControls.UIRadioButton optTonghop;

		// Token: 0x04000EFD RID: 3837
		private global::System.Windows.Forms.Panel pnlheader;

		// Token: 0x04000EFE RID: 3838
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000EFF RID: 3839
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000F00 RID: 3840
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000F01 RID: 3841
		private global::System.Windows.Forms.Label label3;
	}
}
