namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000124 RID: 292
	public partial class frm_ChonngayThanhtoan : global::System.Windows.Forms.Form
	{
		// Token: 0x06001F31 RID: 7985 RVA: 0x003D0EA4 File Offset: 0x003CF0A4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x003D0EDC File Offset: 0x003CF0DC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Cauhinh.frm_ChonngayThanhtoan));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.radEditDate = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radRegisterDate = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radCurrentDate = new global::Janus.Windows.EditControls.UIRadioButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(482, 222);
			this.panel1.TabIndex = 3;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			this.splitContainer1.Panel1.Controls.Add(this.panel2);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(482, 222);
			this.splitContainer1.SplitterDistance = 61;
			this.splitContainer1.TabIndex = 0;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label2.Location = new global::System.Drawing.Point(85, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(397, 61);
			this.label2.TabIndex = 7;
			this.label2.Text = "Hệ thống phát hiện ngày thanh toán khác với ngày đăng ký khám chữa bệnh của Bệnh nhân. Mời bạn xác nhận ngày thanh toán thực tế";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(85, 61);
			this.panel2.TabIndex = 6;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer2.Size = new global::System.Drawing.Size(482, 157);
			this.splitContainer2.SplitterDistance = 85;
			this.splitContainer2.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.dtCreateDate);
			this.uiGroupBox1.Controls.Add(this.radEditDate);
			this.uiGroupBox1.Controls.Add(this.radRegisterDate);
			this.uiGroupBox1.Controls.Add(this.radCurrentDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(482, 85);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(71, 50);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(116, 16);
			this.label1.TabIndex = 9;
			this.label1.Text = "Ngày thanh toán:";
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtCreateDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtCreateDate.Location = new global::System.Drawing.Point(194, 47);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ReadOnly = true;
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(195, 23);
			this.dtCreateDate.TabIndex = 8;
			this.dtCreateDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.radEditDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radEditDate.Location = new global::System.Drawing.Point(352, 14);
			this.radEditDate.Name = "radEditDate";
			this.radEditDate.Size = new global::System.Drawing.Size(97, 27);
			this.radEditDate.TabIndex = 7;
			this.radEditDate.TabStop = true;
			this.radEditDate.Text = "Tùy chỉnh";
			this.radEditDate.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.radRegisterDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radRegisterDate.Location = new global::System.Drawing.Point(194, 14);
			this.radRegisterDate.Name = "radRegisterDate";
			this.radRegisterDate.Size = new global::System.Drawing.Size(152, 27);
			this.radRegisterDate.TabIndex = 6;
			this.radRegisterDate.Text = "Ngày đăng ký KCB";
			this.radRegisterDate.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.radCurrentDate.Checked = true;
			this.radCurrentDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radCurrentDate.Location = new global::System.Drawing.Point(65, 14);
			this.radCurrentDate.Name = "radCurrentDate";
			this.radCurrentDate.Size = new global::System.Drawing.Size(121, 27);
			this.radCurrentDate.TabIndex = 5;
			this.radCurrentDate.TabStop = true;
			this.radCurrentDate.Text = "Ngày hiện tại";
			this.radCurrentDate.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.uiGroupBox2.Controls.Add(this.cmdAccept);
			this.uiGroupBox2.Controls.Add(this.cmdExit);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(482, 68);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cmdAccept.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAccept.Location = new global::System.Drawing.Point(132, 20);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(115, 39);
			this.cmdAccept.TabIndex = 553;
			this.cmdAccept.Text = "Chấp nhận";
			this.cmdAccept.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdAccept.Click += new global::System.EventHandler(this.cmdAccept_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(265, 20);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(117, 39);
			this.cmdExit.TabIndex = 554;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(482, 222);
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChonngayThanhtoan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin cấu hình ngày thanh toán";
			base.Load += new global::System.EventHandler(this.frm_ChonngayThanhtoan_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChonngayThanhtoan_KeyDown);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040032BA RID: 12986
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040032BB RID: 12987
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040032BC RID: 12988
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040032BD RID: 12989
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040032BE RID: 12990
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x040032BF RID: 12991
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040032C0 RID: 12992
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040032C1 RID: 12993
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040032C2 RID: 12994
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040032C3 RID: 12995
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x040032C4 RID: 12996
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040032C5 RID: 12997
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040032C6 RID: 12998
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x040032C7 RID: 12999
		private global::Janus.Windows.EditControls.UIRadioButton radEditDate;

		// Token: 0x040032C8 RID: 13000
		private global::Janus.Windows.EditControls.UIRadioButton radRegisterDate;

		// Token: 0x040032C9 RID: 13001
		private global::Janus.Windows.EditControls.UIRadioButton radCurrentDate;
	}
}
