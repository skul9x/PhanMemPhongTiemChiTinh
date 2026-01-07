namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A2 RID: 162
	public partial class frm_ChotcapphatThuoc_ngoaitru : global::System.Windows.Forms.Form
	{
		// Token: 0x06000CC2 RID: 3266 RVA: 0x00198748 File Offset: 0x00196948
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00198780 File Offset: 0x00196980
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_ChotcapphatThuoc_ngoaitru));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.optTatca = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optChuachot = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optDachot = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromdate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboObjectType = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.chkDisplayPresdetail = new global::System.Windows.Forms.CheckBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.dtNgayPhatThuoc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdPhatThuoc = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPres = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuChotCurrent = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuHuychotCurrent = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuChotAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuHuychotAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 713);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "0";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Esc: Thoát Form hiện tại";
			uistatusBarPanel.Width = 148;
			uistatusBarPanel2.Alignment = global::System.Windows.Forms.HorizontalAlignment.Right;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.FormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uistatusBarPanel2.Key = "1";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Thông báo";
			uistatusBarPanel2.Width = 860;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1014, 23);
			this.uiStatusBar2.TabIndex = 3;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.uiGroupBox1.Controls.Add(this.panel2);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromdate);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboKho);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboObjectType);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1014, 81);
			this.uiGroupBox1.TabIndex = 4;
			this.uiGroupBox1.Text = "Thông tin tìm kiếm";
			this.panel2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.optTatca);
			this.panel2.Controls.Add(this.optChuachot);
			this.panel2.Controls.Add(this.optDachot);
			this.panel2.Location = new global::System.Drawing.Point(459, 44);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(284, 25);
			this.panel2.TabIndex = 462;
			this.optTatca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optTatca.Location = new global::System.Drawing.Point(12, 2);
			this.optTatca.Name = "optTatca";
			this.optTatca.Size = new global::System.Drawing.Size(82, 19);
			this.optTatca.TabIndex = 15;
			this.optTatca.Text = "Tất cả";
			this.optChuachot.Checked = true;
			this.optChuachot.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optChuachot.Location = new global::System.Drawing.Point(100, 2);
			this.optChuachot.Name = "optChuachot";
			this.optChuachot.Size = new global::System.Drawing.Size(95, 19);
			this.optChuachot.TabIndex = 13;
			this.optChuachot.TabStop = true;
			this.optChuachot.Text = "Chưa chốt";
			this.optDachot.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optDachot.Location = new global::System.Drawing.Point(201, 2);
			this.optDachot.Name = "optDachot";
			this.optDachot.Size = new global::System.Drawing.Size(82, 19);
			this.optDachot.TabIndex = 14;
			this.optDachot.Text = "Đã chốt";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(376, 47);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(65, 15);
			this.label2.TabIndex = 461;
			this.label2.Text = "Trạng thái:";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 22);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(93, 15);
			this.label1.TabIndex = 460;
			this.label1.Text = "Đối tượng KCB:";
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(639, 18);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(104, 21);
			this.dtToDate.TabIndex = 458;
			this.dtFromdate.CustomFormat = "dd/MM/yyyy";
			this.dtFromdate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromdate.DropDownCalendar.Name = "";
			this.dtFromdate.Location = new global::System.Drawing.Point(459, 18);
			this.dtFromdate.Name = "dtFromdate";
			this.dtFromdate.ShowUpDown = true;
			this.dtFromdate.Size = new global::System.Drawing.Size(116, 21);
			this.dtFromdate.TabIndex = 457;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(12, 44);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(65, 15);
			this.label4.TabIndex = 15;
			this.label4.Text = "Kho thuốc:";
			this.cboKho.Location = new global::System.Drawing.Point(116, 42);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(205, 21);
			this.cboKho.TabIndex = 14;
			this.cboKho.Text = "Kho";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(581, 21);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(57, 15);
			this.label3.TabIndex = 10;
			this.label3.Text = "đến ngày";
			this.cboObjectType.Location = new global::System.Drawing.Point(116, 19);
			this.cboObjectType.Name = "cboObjectType";
			this.cboObjectType.Size = new global::System.Drawing.Size(205, 21);
			this.cboObjectType.TabIndex = 9;
			this.cboObjectType.Text = "Đối tượng";
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(875, 18);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(133, 42);
			this.cmdSearch.TabIndex = 8;
			this.cmdSearch.Text = "Tìm kiếm";
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(332, 19);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(121, 23);
			this.chkByDate.TabIndex = 6;
			this.chkByDate.Text = "Ngày xác nhận từ:";
			this.uiGroupBox3.Controls.Add(this.cmdConfig);
			this.uiGroupBox3.Controls.Add(this.chkDisplayPresdetail);
			this.uiGroupBox3.Controls.Add(this.label9);
			this.uiGroupBox3.Controls.Add(this.dtNgayPhatThuoc);
			this.uiGroupBox3.Controls.Add(this.cmdPhatThuoc);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 579);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(1014, 53);
			this.uiGroupBox3.TabIndex = 0;
			this.uiGroupBox3.Text = "Chức năng";
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdConfig.Location = new global::System.Drawing.Point(192, 21);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(39, 25);
			this.cmdConfig.TabIndex = 460;
			this.chkDisplayPresdetail.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkDisplayPresdetail.AutoSize = true;
			this.chkDisplayPresdetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkDisplayPresdetail.Location = new global::System.Drawing.Point(15, 25);
			this.chkDisplayPresdetail.Name = "chkDisplayPresdetail";
			this.chkDisplayPresdetail.Size = new global::System.Drawing.Size(171, 19);
			this.chkDisplayPresdetail.TabIndex = 456;
			this.chkDisplayPresdetail.Text = "Hiển thị chi tiết đơn thuốc?";
			this.chkDisplayPresdetail.UseVisualStyleBackColor = true;
			this.label9.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(689, 28);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(61, 15);
			this.label9.TabIndex = 454;
			this.label9.Text = "Ngày chốt";
			this.dtNgayPhatThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtNgayPhatThuoc.CustomFormat = "dd/MM/yyyy";
			this.dtNgayPhatThuoc.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayPhatThuoc.DropDownCalendar.Name = "";
			this.dtNgayPhatThuoc.Enabled = false;
			this.dtNgayPhatThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayPhatThuoc.Location = new global::System.Drawing.Point(758, 24);
			this.dtNgayPhatThuoc.Name = "dtNgayPhatThuoc";
			this.dtNgayPhatThuoc.ShowUpDown = true;
			this.dtNgayPhatThuoc.Size = new global::System.Drawing.Size(107, 21);
			this.dtNgayPhatThuoc.TabIndex = 453;
			this.cmdPhatThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPhatThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPhatThuoc.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPhatThuoc.Image");
			this.cmdPhatThuoc.ImageHorizontalAlignment = global::Janus.Windows.EditControls.ImageHorizontalAlignment.Near;
			this.cmdPhatThuoc.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPhatThuoc.ImageVerticalAlignment = global::Janus.Windows.EditControls.ImageVerticalAlignment.Near;
			this.cmdPhatThuoc.Location = new global::System.Drawing.Point(884, 14);
			this.cmdPhatThuoc.Name = "cmdPhatThuoc";
			this.cmdPhatThuoc.Size = new global::System.Drawing.Size(124, 36);
			this.cmdPhatThuoc.TabIndex = 0;
			this.cmdPhatThuoc.Tag = "CHOT";
			this.cmdPhatThuoc.Text = "Chốt thuốc";
			this.toolTip1.SetToolTip(this.cmdPhatThuoc, "Bạn cần chọn ít nhất 1 đơn thuốc trước khi thực hiện chức năng Chốt/Hủy chốt thuốc( Phím tắt Ctrl+S)");
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Controls.Add(this.uiGroupBox3);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 81);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1014, 632);
			this.panel1.TabIndex = 6;
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel1MinSize = 0;
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Panel2MinSize = 0;
			this.splitContainer1.Size = new global::System.Drawing.Size(1014, 579);
			this.splitContainer1.SplitterDistance = 586;
			this.splitContainer1.TabIndex = 6;
			this.uiGroupBox2.Controls.Add(this.grdPres);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(584, 577);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Danh sách các đơn thuốc ";
			this.grdPres.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Tìm kiếm thông tin đơn thuốc</FilterRowInfoText></LocalizableData>";
			this.grdPres.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPres_DesignTimeLayout.LayoutString");
			this.grdPres.DesignTimeLayout = gridEXLayout;
			this.grdPres.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPres.DynamicFiltering = true;
			this.grdPres.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPres.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPres.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdPres.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPres.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPres.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPres.GroupByBoxVisible = false;
			this.grdPres.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPres.Location = new global::System.Drawing.Point(3, 17);
			this.grdPres.Name = "grdPres";
			this.grdPres.RecordNavigator = true;
			this.grdPres.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPres.Size = new global::System.Drawing.Size(578, 557);
			this.grdPres.TabIndex = 2;
			this.grdPres.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuChotCurrent,
				this.mnuHuychotCurrent,
				this.toolStripMenuItem1,
				this.mnuChotAll,
				this.mnuHuychotAll
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(345, 98);
			this.mnuChotCurrent.Name = "mnuChotCurrent";
			this.mnuChotCurrent.Size = new global::System.Drawing.Size(344, 22);
			this.mnuChotCurrent.Text = "Chốt đơn thuốc đang chọn";
			this.mnuHuychotCurrent.Name = "mnuHuychotCurrent";
			this.mnuHuychotCurrent.Size = new global::System.Drawing.Size(344, 22);
			this.mnuHuychotCurrent.Text = "Hủy chốt đơn thuốc đang chọn";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(341, 6);
			this.mnuChotAll.Name = "mnuChotAll";
			this.mnuChotAll.Size = new global::System.Drawing.Size(344, 22);
			this.mnuChotAll.Text = "Chốt tất cả các đơn thuốc chưa được chốt trên lưới";
			this.mnuHuychotAll.Name = "mnuHuychotAll";
			this.mnuHuychotAll.Size = new global::System.Drawing.Size(344, 22);
			this.mnuHuychotAll.Text = "Hủy chốt tất cả các đơn thuốc đã chốt trên lưới";
			this.uiGroupBox4.Controls.Add(this.grdPresDetail);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(422, 577);
			this.uiGroupBox4.TabIndex = 1;
			this.uiGroupBox4.Text = "Chi tiết đơn thuốc";
			this.grdPresDetail.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout2;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(3, 16);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.Size = new global::System.Drawing.Size(416, 558);
			this.grdPresDetail.TabIndex = 455;
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPresDetail.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UpdateMode = global::Janus.Windows.GridEX.UpdateMode.CellUpdate;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1014, 736);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.uiStatusBar2);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChotcapphatThuoc_ngoaitru";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chốt cấp phát thuốc ";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			this.uiGroupBox3.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400161C RID: 5660
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400161D RID: 5661
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x0400161E RID: 5662
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400161F RID: 5663
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04001620 RID: 5664
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04001621 RID: 5665
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001622 RID: 5666
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001623 RID: 5667
		private global::Janus.Windows.EditControls.UIComboBox cboObjectType;

		// Token: 0x04001624 RID: 5668
		private global::Janus.Windows.EditControls.UIButton cmdPhatThuoc;

		// Token: 0x04001625 RID: 5669
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001626 RID: 5670
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x04001627 RID: 5671
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04001628 RID: 5672
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromdate;

		// Token: 0x04001629 RID: 5673
		private global::System.Windows.Forms.Label label9;

		// Token: 0x0400162A RID: 5674
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayPhatThuoc;

		// Token: 0x0400162B RID: 5675
		private global::System.Windows.Forms.CheckBox chkDisplayPresdetail;

		// Token: 0x0400162C RID: 5676
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400162D RID: 5677
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400162E RID: 5678
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400162F RID: 5679
		private global::Janus.Windows.GridEX.GridEX grdPres;

		// Token: 0x04001630 RID: 5680
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001631 RID: 5681
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x04001632 RID: 5682
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001633 RID: 5683
		private global::Janus.Windows.EditControls.UIRadioButton optDachot;

		// Token: 0x04001634 RID: 5684
		private global::Janus.Windows.EditControls.UIRadioButton optChuachot;

		// Token: 0x04001635 RID: 5685
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04001636 RID: 5686
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001637 RID: 5687
		private global::Janus.Windows.EditControls.UIRadioButton optTatca;

		// Token: 0x04001638 RID: 5688
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001639 RID: 5689
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x0400163A RID: 5690
		private global::System.Windows.Forms.ToolStripMenuItem mnuChotCurrent;

		// Token: 0x0400163B RID: 5691
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuychotCurrent;

		// Token: 0x0400163C RID: 5692
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x0400163D RID: 5693
		private global::System.Windows.Forms.ToolStripMenuItem mnuChotAll;

		// Token: 0x0400163E RID: 5694
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuychotAll;

		// Token: 0x0400163F RID: 5695
		private global::System.Windows.Forms.ToolTip toolTip1;
	}
}
