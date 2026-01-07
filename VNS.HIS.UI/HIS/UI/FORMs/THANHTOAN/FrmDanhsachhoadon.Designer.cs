namespace VNS.HIS.UI.Forms.THANHTOAN
{
	// Token: 0x02000119 RID: 281
	public partial class FrmDanhsachhoadon : global::System.Windows.Forms.Form
	{
		// Token: 0x06001DE9 RID: 7657 RVA: 0x003A5D98 File Offset: 0x003A3F98
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x003A5DD0 File Offset: 0x003A3FD0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.THANHTOAN.FrmDanhsachhoadon));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.prgBar = new global::System.Windows.Forms.ProgressBar();
			this.cmdSend = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radingop = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radinrieng = new global::Janus.Windows.EditControls.UIRadioButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radchuagui = new global::Janus.Windows.EditControls.UIRadioButton();
			this.raddagui = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radall = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label7 = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.dtDenNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtTuNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTenBN = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtPatient_Code = new global::System.Windows.Forms.TextBox();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.grdListIngop = new global::Janus.Windows.GridEX.GridEX();
			this.uiTabPage2 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.rtxtLogs = new global::System.Windows.Forms.RichTextBox();
			this.uiTabPage3 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.contextMenuStrip2 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuDelLog = new global::System.Windows.Forms.ToolStripMenuItem();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListIngop).BeginInit();
			this.uiTabPage2.SuspendLayout();
			this.contextMenuStrip2.SuspendLayout();
			base.SuspendLayout();
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 499);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.Empty;
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(1020, 27);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 0;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1020, 499);
			this.panel1.TabIndex = 1;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.prgBar);
			this.splitContainer1.Panel1.Controls.Add(this.cmdSend);
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.label7);
			this.splitContainer1.Panel1.Controls.Add(this.cmdTimKiem);
			this.splitContainer1.Panel1.Controls.Add(this.dtDenNgay);
			this.splitContainer1.Panel1.Controls.Add(this.label3);
			this.splitContainer1.Panel1.Controls.Add(this.dtTuNgay);
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			this.splitContainer1.Panel1.Controls.Add(this.txtTenBN);
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			this.splitContainer1.Panel1.Controls.Add(this.txtPatient_Code);
			this.splitContainer1.Panel2.Controls.Add(this.uiTab1);
			this.splitContainer1.Size = new global::System.Drawing.Size(1020, 499);
			this.splitContainer1.SplitterDistance = 118;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 0;
			this.prgBar.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.prgBar.Location = new global::System.Drawing.Point(0, 98);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new global::System.Drawing.Size(1020, 20);
			this.prgBar.TabIndex = 29;
			this.prgBar.Visible = false;
			this.cmdSend.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSend.Location = new global::System.Drawing.Point(911, 28);
			this.cmdSend.Name = "cmdSend";
			this.cmdSend.Size = new global::System.Drawing.Size(97, 48);
			this.cmdSend.TabIndex = 28;
			this.cmdSend.Text = "Send ";
			this.cmdSend.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdSend.Click += new global::System.EventHandler(this.cmdSend_Click);
			this.uiGroupBox2.Controls.Add(this.radingop);
			this.uiGroupBox2.Controls.Add(this.radinrieng);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(653, 7);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(101, 81);
			this.uiGroupBox2.TabIndex = 27;
			this.uiGroupBox2.Text = "Kiểu hóa đơn";
			this.radingop.Location = new global::System.Drawing.Point(14, 48);
			this.radingop.Name = "radingop";
			this.radingop.Size = new global::System.Drawing.Size(76, 18);
			this.radingop.TabIndex = 3;
			this.radingop.Text = "In gộp";
			this.radingop.CheckedChanged += new global::System.EventHandler(this.radingop_CheckedChanged);
			this.radinrieng.Checked = true;
			this.radinrieng.Location = new global::System.Drawing.Point(14, 24);
			this.radinrieng.Name = "radinrieng";
			this.radinrieng.Size = new global::System.Drawing.Size(76, 18);
			this.radinrieng.TabIndex = 2;
			this.radinrieng.TabStop = true;
			this.radinrieng.Text = "In riêng";
			this.radinrieng.CheckedChanged += new global::System.EventHandler(this.radinrieng_CheckedChanged);
			this.uiGroupBox1.Controls.Add(this.radchuagui);
			this.uiGroupBox1.Controls.Add(this.raddagui);
			this.uiGroupBox1.Controls.Add(this.radall);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(559, 7);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(88, 81);
			this.uiGroupBox1.TabIndex = 26;
			this.uiGroupBox1.Text = "Trạng thái";
			this.radchuagui.Location = new global::System.Drawing.Point(6, 57);
			this.radchuagui.Name = "radchuagui";
			this.radchuagui.Size = new global::System.Drawing.Size(76, 18);
			this.radchuagui.TabIndex = 3;
			this.radchuagui.Text = "Chưa gửi";
			this.raddagui.Location = new global::System.Drawing.Point(6, 37);
			this.raddagui.Name = "raddagui";
			this.raddagui.Size = new global::System.Drawing.Size(76, 18);
			this.raddagui.TabIndex = 1;
			this.raddagui.Text = "Đã gửi";
			this.radall.Checked = true;
			this.radall.Location = new global::System.Drawing.Point(6, 17);
			this.radall.Name = "radall";
			this.radall.Size = new global::System.Drawing.Size(76, 18);
			this.radall.TabIndex = 0;
			this.radall.TabStop = true;
			this.radall.Text = "Tất cả";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(310, 56);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(28, 15);
			this.label7.TabIndex = 25;
			this.label7.Text = "đến";
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(777, 28);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(128, 48);
			this.cmdTimKiem.TabIndex = 24;
			this.cmdTimKiem.Text = "Tìm kiếm(F3)";
			this.cmdTimKiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdTimKiem.Click += new global::System.EventHandler(this.cmdTimKiem_Click);
			this.dtDenNgay.CustomFormat = "dd/MM/yyyy";
			this.dtDenNgay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtDenNgay.DropDownCalendar.Name = "";
			this.dtDenNgay.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtDenNgay.Location = new global::System.Drawing.Point(364, 52);
			this.dtDenNgay.Name = "dtDenNgay";
			this.dtDenNgay.ShowUpDown = true;
			this.dtDenNgay.Size = new global::System.Drawing.Size(189, 21);
			this.dtDenNgay.TabIndex = 23;
			this.dtDenNgay.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(11, 52);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(51, 15);
			this.label3.TabIndex = 22;
			this.label3.Text = "Từ ngày";
			this.dtTuNgay.CustomFormat = "dd/MM/yyyy";
			this.dtTuNgay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtTuNgay.DropDownCalendar.Name = "";
			this.dtTuNgay.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtTuNgay.Location = new global::System.Drawing.Point(110, 52);
			this.dtTuNgay.Name = "dtTuNgay";
			this.dtTuNgay.ShowUpDown = true;
			this.dtTuNgay.Size = new global::System.Drawing.Size(169, 21);
			this.dtTuNgay.TabIndex = 21;
			this.dtTuNgay.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(285, 23);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(71, 15);
			this.label2.TabIndex = 20;
			this.label2.Text = "Số hóa đơn";
			this.txtTenBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenBN.Location = new global::System.Drawing.Point(364, 20);
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.Size = new global::System.Drawing.Size(188, 21);
			this.txtTenBN.TabIndex = 19;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(11, 21);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(77, 15);
			this.label1.TabIndex = 18;
			this.label1.Text = "Mã lần khám";
			this.txtPatient_Code.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPatient_Code.Location = new global::System.Drawing.Point(110, 21);
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.Size = new global::System.Drawing.Size(168, 21);
			this.txtPatient_Code.TabIndex = 17;
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTab1.Location = new global::System.Drawing.Point(0, 0);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(1020, 376);
			this.uiTab1.TabIndex = 1;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1,
				this.uiTabPage2,
				this.uiTabPage3
			});
			this.uiTab1.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage1.Controls.Add(this.grdList);
			this.uiTabPage1.Controls.Add(this.grdListIngop);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(1018, 352);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Thông tin thanh toán";
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin thanh toán</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1018, 352);
			this.grdList.TabIndex = 3;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdListIngop.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin thanh toán</FilterRowInfoText></LocalizableData>";
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdListIngop_DesignTimeLayout.LayoutString");
			this.grdListIngop.DesignTimeLayout = gridEXLayout2;
			this.grdListIngop.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListIngop.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdListIngop.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.grdListIngop.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdListIngop.GroupByBoxVisible = false;
			this.grdListIngop.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdListIngop.Location = new global::System.Drawing.Point(0, 0);
			this.grdListIngop.Name = "grdListIngop";
			this.grdListIngop.RecordNavigator = true;
			this.grdListIngop.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListIngop.Size = new global::System.Drawing.Size(1018, 352);
			this.grdListIngop.TabIndex = 4;
			this.grdListIngop.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListIngop.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.grdListIngop.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdListIngop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiTabPage2.Controls.Add(this.rtxtLogs);
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(1018, 352);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.Text = "Log";
			this.rtxtLogs.ContextMenuStrip = this.contextMenuStrip2;
			this.rtxtLogs.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtxtLogs.Location = new global::System.Drawing.Point(0, 0);
			this.rtxtLogs.Name = "rtxtLogs";
			this.rtxtLogs.Size = new global::System.Drawing.Size(1018, 352);
			this.rtxtLogs.TabIndex = 0;
			this.rtxtLogs.Text = "";
			this.uiTabPage3.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage3.Name = "uiTabPage3";
			this.uiTabPage3.Size = new global::System.Drawing.Size(1018, 376);
			this.uiTabPage3.TabStop = true;
			this.uiTabPage3.Text = "Thông tin cơ sở";
			this.contextMenuStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripSeparator4,
				this.mnuDelLog
			});
			this.contextMenuStrip2.Name = "contextMenuStrip1";
			this.contextMenuStrip2.Size = new global::System.Drawing.Size(153, 54);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(149, 6);
			this.mnuDelLog.Name = "mnuDelLog";
			this.mnuDelLog.Size = new global::System.Drawing.Size(152, 22);
			this.mnuDelLog.Text = "Xóa log";
			this.mnuDelLog.Click += new global::System.EventHandler(this.mnuDelLog_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1020, 526);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.ribbonStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f);
			base.Name = "FrmDanhsachhoadon";
			this.Text = "FrmDanhsachhoadon";
			base.Load += new global::System.EventHandler(this.FrmDanhsachhoadon_Load);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListIngop).EndInit();
			this.uiTabPage2.ResumeLayout(false);
			this.contextMenuStrip2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400309A RID: 12442
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400309B RID: 12443
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x0400309C RID: 12444
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400309D RID: 12445
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400309E RID: 12446
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400309F RID: 12447
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x040030A0 RID: 12448
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtDenNgay;

		// Token: 0x040030A1 RID: 12449
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040030A2 RID: 12450
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtTuNgay;

		// Token: 0x040030A3 RID: 12451
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040030A4 RID: 12452
		private global::System.Windows.Forms.TextBox txtTenBN;

		// Token: 0x040030A5 RID: 12453
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040030A6 RID: 12454
		private global::System.Windows.Forms.TextBox txtPatient_Code;

		// Token: 0x040030A7 RID: 12455
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040030A8 RID: 12456
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040030A9 RID: 12457
		private global::Janus.Windows.EditControls.UIRadioButton radingop;

		// Token: 0x040030AA RID: 12458
		private global::Janus.Windows.EditControls.UIRadioButton radinrieng;

		// Token: 0x040030AB RID: 12459
		private global::Janus.Windows.EditControls.UIRadioButton radchuagui;

		// Token: 0x040030AC RID: 12460
		private global::Janus.Windows.EditControls.UIRadioButton raddagui;

		// Token: 0x040030AD RID: 12461
		private global::Janus.Windows.EditControls.UIRadioButton radall;

		// Token: 0x040030AE RID: 12462
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x040030AF RID: 12463
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x040030B0 RID: 12464
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040030B1 RID: 12465
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x040030B2 RID: 12466
		private global::System.Windows.Forms.RichTextBox rtxtLogs;

		// Token: 0x040030B3 RID: 12467
		private global::Janus.Windows.GridEX.GridEX grdListIngop;

		// Token: 0x040030B4 RID: 12468
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage3;

		// Token: 0x040030B5 RID: 12469
		private global::Janus.Windows.EditControls.UIButton cmdSend;

		// Token: 0x040030B6 RID: 12470
		private global::System.Windows.Forms.ProgressBar prgBar;

		// Token: 0x040030B7 RID: 12471
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip2;

		// Token: 0x040030B8 RID: 12472
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x040030B9 RID: 12473
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelLog;
	}
}
