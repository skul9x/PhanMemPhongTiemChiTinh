namespace VMS.HIS.BHYT
{
	// Token: 0x02000004 RID: 4
	public partial class FrmDanhsachBenhnhanInphoiBhyt : global::System.Windows.Forms.Form
	{
		// Token: 0x06000034 RID: 52 RVA: 0x0000C1EC File Offset: 0x0000A3EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000C224 File Offset: 0x0000A424
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.BHYT.FrmDanhsachBenhnhanInphoiBhyt));
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.contextMenuStrip2 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuDelLog = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuTaoDuLieu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuKiemtradulieu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuXuatDuLieu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuXuatExcel = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.uiTabPage2 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.rtxtLogs = new global::System.Windows.Forms.RichTextBox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdOpenFolder = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPath = new global::Janus.Windows.EditControls.UIButton();
			this.chkDuLieuDaTao = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkAllTrangThai = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radChuaduyet = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radDaduyet = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkAllTinhTrang = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radNoiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radNgoaiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.txtPath = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblChuaKetThuc = new global::System.Windows.Forms.Label();
			this.lblDaKetThuc = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkChuaKetThuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtMaLanKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdXuatExcel = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox6 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radTongHop = new global::System.Windows.Forms.RadioButton();
			this.radChitiet = new global::System.Windows.Forms.RadioButton();
			this.grpKieu = new global::Janus.Windows.EditControls.UIGroupBox();
			this.rad4210 = new global::System.Windows.Forms.RadioButton();
			this.rad9324 = new global::System.Windows.Forms.RadioButton();
			this.rad917 = new global::System.Windows.Forms.RadioButton();
			this.cmdTaoDuLieu = new global::Janus.Windows.EditControls.UIButton();
			this.prgBar = new global::System.Windows.Forms.ProgressBar();
			this.lblmsg = new global::System.Windows.Forms.Label();
			this.cmdExportXML = new global::Janus.Windows.EditControls.UIButton();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.folderBrowserDialog1 = new global::System.Windows.Forms.FolderBrowserDialog();
			this.cmdkiemtradulieuthe = new global::Janus.Windows.EditControls.UIButton();
			this.contextMenuStrip2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			this.uiTabPage2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox6).BeginInit();
			this.uiGroupBox6.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpKieu).BeginInit();
			this.grpKieu.SuspendLayout();
			base.SuspendLayout();
			this.contextMenuStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripSeparator4,
				this.mnuDelLog
			});
			this.contextMenuStrip2.Name = "contextMenuStrip1";
			this.contextMenuStrip2.Size = new global::System.Drawing.Size(115, 32);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(111, 6);
			this.mnuDelLog.Name = "mnuDelLog";
			this.mnuDelLog.Size = new global::System.Drawing.Size(114, 22);
			this.mnuDelLog.Text = "Xóa log";
			this.mnuDelLog.Click += new global::System.EventHandler(this.mnuDelLog_Click);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 681);
			this.uiStatusBar1.Name = "uiStatusBar1";
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1238, 23);
			this.uiStatusBar1.TabIndex = 1;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1238, 681);
			this.panel1.TabIndex = 2;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiTab1);
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1238, 681);
			this.splitContainer1.SplitterDistance = 599;
			this.splitContainer1.TabIndex = 0;
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTab1.Location = new global::System.Drawing.Point(0, 122);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(1238, 477);
			this.uiTab1.TabIndex = 5;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1,
				this.uiTabPage2
			});
			this.uiTab1.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage1.Controls.Add(this.grdList);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(1236, 453);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Thông tin hồ sơ";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin tìm kiếm trên lưới</FilterRowInfoText></LocalizableData>";
			this.grdList.ContextMenuStrip = this.contextMenuStrip1;
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1236, 453);
			this.grdList.TabIndex = 7;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdList.DoubleClick += new global::System.EventHandler(this.grdList_DoubleClick);
			this.contextMenuStrip1.Font = new global::System.Drawing.Font("Arial", 12f);
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuTaoDuLieu,
				this.toolStripMenuItem1,
				this.mnuKiemtradulieu,
				this.toolStripMenuItem2,
				this.mnuXuatDuLieu,
				this.toolStripMenuItem3,
				this.mnuXuatExcel,
				this.toolStripMenuItem4
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(188, 116);
			this.mnuTaoDuLieu.Name = "mnuTaoDuLieu";
			this.mnuTaoDuLieu.Size = new global::System.Drawing.Size(187, 22);
			this.mnuTaoDuLieu.Text = "Tạo dữ liệu";
			this.mnuTaoDuLieu.Click += new global::System.EventHandler(this.mnuTaoDuLieu_Click);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(184, 6);
			this.mnuKiemtradulieu.Name = "mnuKiemtradulieu";
			this.mnuKiemtradulieu.Size = new global::System.Drawing.Size(187, 22);
			this.mnuKiemtradulieu.Text = "Kiểm tra dữ liệu";
			this.mnuKiemtradulieu.Click += new global::System.EventHandler(this.mnuKiemtradulieu_Click);
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new global::System.Drawing.Size(184, 6);
			this.mnuXuatDuLieu.Name = "mnuXuatDuLieu";
			this.mnuXuatDuLieu.Size = new global::System.Drawing.Size(187, 22);
			this.mnuXuatDuLieu.Text = "Xuất dữ liệu";
			this.mnuXuatDuLieu.Click += new global::System.EventHandler(this.mnuXuatDuLieu_Click);
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new global::System.Drawing.Size(184, 6);
			this.mnuXuatExcel.Name = "mnuXuatExcel";
			this.mnuXuatExcel.Size = new global::System.Drawing.Size(187, 22);
			this.mnuXuatExcel.Text = "Xuất Excel";
			this.mnuXuatExcel.Click += new global::System.EventHandler(this.mnuXuatExcel_Click);
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			this.toolStripMenuItem4.Size = new global::System.Drawing.Size(184, 6);
			this.uiTabPage2.Controls.Add(this.rtxtLogs);
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(1006, 343);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.Text = "Tab Log";
			this.rtxtLogs.BackColor = global::System.Drawing.SystemColors.InactiveBorder;
			this.rtxtLogs.ContextMenuStrip = this.contextMenuStrip2;
			this.rtxtLogs.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtxtLogs.Location = new global::System.Drawing.Point(0, 0);
			this.rtxtLogs.Name = "rtxtLogs";
			this.rtxtLogs.Size = new global::System.Drawing.Size(1006, 343);
			this.rtxtLogs.TabIndex = 2;
			this.rtxtLogs.Text = "";
			this.uiGroupBox1.Controls.Add(this.cmdOpenFolder);
			this.uiGroupBox1.Controls.Add(this.cmdPath);
			this.uiGroupBox1.Controls.Add(this.chkDuLieuDaTao);
			this.uiGroupBox1.Controls.Add(this.uiGroupBox3);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.uiGroupBox2);
			this.uiGroupBox1.Controls.Add(this.txtPath);
			this.uiGroupBox1.Controls.Add(this.lblChuaKetThuc);
			this.uiGroupBox1.Controls.Add(this.lblDaKetThuc);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.chkChuaKetThuc);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtMaLanKham);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1238, 122);
			this.uiGroupBox1.TabIndex = 4;
			this.uiGroupBox1.Text = "&Thông tin tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cmdOpenFolder.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdOpenFolder.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdOpenFolder.Image");
			this.cmdOpenFolder.ImageSize = new global::System.Drawing.Size(23, 23);
			this.cmdOpenFolder.Location = new global::System.Drawing.Point(609, 86);
			this.cmdOpenFolder.Name = "cmdOpenFolder";
			this.cmdOpenFolder.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdOpenFolder.Office2007CustomColor = global::System.Drawing.Color.DodgerBlue;
			this.cmdOpenFolder.Size = new global::System.Drawing.Size(30, 26);
			this.cmdOpenFolder.TabIndex = 381;
			this.cmdOpenFolder.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdOpenFolder.Click += new global::System.EventHandler(this.cmdOpenFolder_Click);
			this.cmdPath.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPath.ImageSize = new global::System.Drawing.Size(23, 23);
			this.cmdPath.Location = new global::System.Drawing.Point(572, 86);
			this.cmdPath.Name = "cmdPath";
			this.cmdPath.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdPath.Office2007CustomColor = global::System.Drawing.Color.DodgerBlue;
			this.cmdPath.Size = new global::System.Drawing.Size(31, 26);
			this.cmdPath.TabIndex = 380;
			this.cmdPath.Text = "..........";
			this.cmdPath.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPath.Click += new global::System.EventHandler(this.cmdPath_Click);
			this.chkDuLieuDaTao.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkDuLieuDaTao.Location = new global::System.Drawing.Point(464, 60);
			this.chkDuLieuDaTao.Name = "chkDuLieuDaTao";
			this.chkDuLieuDaTao.Size = new global::System.Drawing.Size(145, 22);
			this.chkDuLieuDaTao.TabIndex = 19;
			this.chkDuLieuDaTao.Text = "Dữ liệu đã được tạo";
			this.chkDuLieuDaTao.Visible = false;
			this.chkDuLieuDaTao.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.uiGroupBox3.Controls.Add(this.chkAllTrangThai);
			this.uiGroupBox3.Controls.Add(this.radChuaduyet);
			this.uiGroupBox3.Controls.Add(this.radDaduyet);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(609, 14);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(237, 44);
			this.uiGroupBox3.TabIndex = 18;
			this.uiGroupBox3.Text = "Trạng thái";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.chkAllTrangThai.Checked = true;
			this.chkAllTrangThai.Location = new global::System.Drawing.Point(9, 15);
			this.chkAllTrangThai.Name = "chkAllTrangThai";
			this.chkAllTrangThai.Size = new global::System.Drawing.Size(55, 22);
			this.chkAllTrangThai.TabIndex = 13;
			this.chkAllTrangThai.TabStop = true;
			this.chkAllTrangThai.Text = "Tất cả";
			this.radChuaduyet.Location = new global::System.Drawing.Point(67, 15);
			this.radChuaduyet.Name = "radChuaduyet";
			this.radChuaduyet.Size = new global::System.Drawing.Size(85, 22);
			this.radChuaduyet.TabIndex = 15;
			this.radChuaduyet.Text = "Chưa duyệt";
			this.radChuaduyet.CheckedChanged += new global::System.EventHandler(this.radChuaduyet_CheckedChanged);
			this.radDaduyet.Location = new global::System.Drawing.Point(158, 15);
			this.radDaduyet.Name = "radDaduyet";
			this.radDaduyet.Size = new global::System.Drawing.Size(73, 22);
			this.radDaduyet.TabIndex = 16;
			this.radDaduyet.Text = "Đã duyệt";
			this.radDaduyet.CheckedChanged += new global::System.EventHandler(this.radDaduyet_CheckedChanged);
			this.label1.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(12, 91);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(93, 19);
			this.label1.TabIndex = 379;
			this.label1.Text = "Đường dẫn:";
			this.uiGroupBox2.Controls.Add(this.chkAllTinhTrang);
			this.uiGroupBox2.Controls.Add(this.radNoiTru);
			this.uiGroupBox2.Controls.Add(this.radNgoaiTru);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(354, 14);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(249, 44);
			this.uiGroupBox2.TabIndex = 17;
			this.uiGroupBox2.Text = "Tình trạng";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.chkAllTinhTrang.Checked = true;
			this.chkAllTinhTrang.Location = new global::System.Drawing.Point(23, 16);
			this.chkAllTinhTrang.Name = "chkAllTinhTrang";
			this.chkAllTinhTrang.Size = new global::System.Drawing.Size(63, 22);
			this.chkAllTinhTrang.TabIndex = 12;
			this.chkAllTinhTrang.TabStop = true;
			this.chkAllTinhTrang.Text = "Tất cả";
			this.radNoiTru.Location = new global::System.Drawing.Point(171, 16);
			this.radNoiTru.Name = "radNoiTru";
			this.radNoiTru.Size = new global::System.Drawing.Size(66, 22);
			this.radNoiTru.TabIndex = 11;
			this.radNoiTru.Text = "Nội trú";
			this.radNoiTru.CheckedChanged += new global::System.EventHandler(this.radNoiTru_CheckedChanged);
			this.radNgoaiTru.Location = new global::System.Drawing.Point(89, 16);
			this.radNgoaiTru.Name = "radNgoaiTru";
			this.radNgoaiTru.Size = new global::System.Drawing.Size(78, 22);
			this.radNgoaiTru.TabIndex = 10;
			this.radNgoaiTru.Text = "Ngoại trú";
			this.radNgoaiTru.CheckedChanged += new global::System.EventHandler(this.radNgoaiTru_CheckedChanged);
			this.txtPath.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPath.Location = new global::System.Drawing.Point(107, 86);
			this.txtPath.Name = "txtPath";
			this.txtPath.ReadOnly = true;
			this.txtPath.Size = new global::System.Drawing.Size(496, 26);
			this.txtPath.TabIndex = 378;
			this.txtPath.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblChuaKetThuc.AutoSize = true;
			this.lblChuaKetThuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblChuaKetThuc.ForeColor = global::System.Drawing.Color.Navy;
			this.lblChuaKetThuc.Location = new global::System.Drawing.Point(619, 62);
			this.lblChuaKetThuc.Name = "lblChuaKetThuc";
			this.lblChuaKetThuc.Size = new global::System.Drawing.Size(96, 15);
			this.lblChuaKetThuc.TabIndex = 14;
			this.lblChuaKetThuc.Text = "lblChuaKetThuc";
			this.lblChuaKetThuc.Visible = false;
			this.lblDaKetThuc.AutoSize = true;
			this.lblDaKetThuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDaKetThuc.ForeColor = global::System.Drawing.Color.Navy;
			this.lblDaKetThuc.Location = new global::System.Drawing.Point(759, 62);
			this.lblDaKetThuc.Name = "lblDaKetThuc";
			this.lblDaKetThuc.Size = new global::System.Drawing.Size(82, 15);
			this.lblDaKetThuc.TabIndex = 13;
			this.lblDaKetThuc.Text = "lblDaKetThuc";
			this.lblDaKetThuc.Visible = false;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Location = new global::System.Drawing.Point(226, 55);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 7;
			this.dtToDate.Value = new global::System.DateTime(2015, 11, 2, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(31, 53);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(70, 27);
			this.chkByDate.TabIndex = 6;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.chkChuaKetThuc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChuaKetThuc.Location = new global::System.Drawing.Point(354, 60);
			this.chkChuaKetThuc.Name = "chkChuaKetThuc";
			this.chkChuaKetThuc.Size = new global::System.Drawing.Size(104, 22);
			this.chkChuaKetThuc.TabIndex = 5;
			this.chkChuaKetThuc.Text = "Chưa in phôi";
			this.chkChuaKetThuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(852, 21);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(153, 63);
			this.cmdTimKiem.TabIndex = 4;
			this.cmdTimKiem.Text = "Tìm kiếm";
			this.cmdTimKiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdTimKiem.Click += new global::System.EventHandler(this.cmdTimKiem_Click);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(24, 27);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(77, 15);
			this.label2.TabIndex = 3;
			this.label2.Text = "Mã lần khám";
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(107, 21);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new global::System.Drawing.Size(232, 26);
			this.txtMaLanKham.TabIndex = 2;
			this.txtMaLanKham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaLanKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Location = new global::System.Drawing.Point(107, 55);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtFromDate.TabIndex = 0;
			this.dtFromDate.Value = new global::System.DateTime(2015, 11, 2, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.uiGroupBox4.Controls.Add(this.cmdkiemtradulieuthe);
			this.uiGroupBox4.Controls.Add(this.cmdXuatExcel);
			this.uiGroupBox4.Controls.Add(this.uiGroupBox6);
			this.uiGroupBox4.Controls.Add(this.grpKieu);
			this.uiGroupBox4.Controls.Add(this.cmdTaoDuLieu);
			this.uiGroupBox4.Controls.Add(this.prgBar);
			this.uiGroupBox4.Controls.Add(this.lblmsg);
			this.uiGroupBox4.Controls.Add(this.cmdExportXML);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, -3);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(1238, 81);
			this.uiGroupBox4.TabIndex = 0;
			this.uiGroupBox4.Text = "Chức năng";
			this.cmdXuatExcel.Font = new global::System.Drawing.Font("Tahoma", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXuatExcel.Location = new global::System.Drawing.Point(746, 42);
			this.cmdXuatExcel.Name = "cmdXuatExcel";
			this.cmdXuatExcel.Size = new global::System.Drawing.Size(99, 35);
			this.cmdXuatExcel.TabIndex = 13;
			this.cmdXuatExcel.Text = "Xuất Excel";
			this.cmdXuatExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdXuatExcel.Click += new global::System.EventHandler(this.cmdXuatExcel_Click);
			this.uiGroupBox6.Controls.Add(this.radTongHop);
			this.uiGroupBox6.Controls.Add(this.radChitiet);
			this.uiGroupBox6.Location = new global::System.Drawing.Point(824, 38);
			this.uiGroupBox6.Name = "uiGroupBox6";
			this.uiGroupBox6.Size = new global::System.Drawing.Size(10, 41);
			this.uiGroupBox6.TabIndex = 34;
			this.uiGroupBox6.Text = "Kiểu file xuất";
			this.uiGroupBox6.Visible = false;
			this.uiGroupBox6.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.radTongHop.AutoSize = true;
			this.radTongHop.Location = new global::System.Drawing.Point(81, 20);
			this.radTongHop.Name = "radTongHop";
			this.radTongHop.Size = new global::System.Drawing.Size(78, 19);
			this.radTongHop.TabIndex = 1;
			this.radTongHop.Text = "Tổng hợp";
			this.radTongHop.UseVisualStyleBackColor = true;
			this.radTongHop.Visible = false;
			this.radTongHop.CheckedChanged += new global::System.EventHandler(this.radTongHop_CheckedChanged);
			this.radChitiet.AutoSize = true;
			this.radChitiet.Checked = true;
			this.radChitiet.Location = new global::System.Drawing.Point(12, 19);
			this.radChitiet.Name = "radChitiet";
			this.radChitiet.Size = new global::System.Drawing.Size(63, 19);
			this.radChitiet.TabIndex = 0;
			this.radChitiet.TabStop = true;
			this.radChitiet.Text = "Chi tiết";
			this.radChitiet.UseVisualStyleBackColor = true;
			this.grpKieu.Controls.Add(this.rad4210);
			this.grpKieu.Controls.Add(this.rad9324);
			this.grpKieu.Controls.Add(this.rad917);
			this.grpKieu.Location = new global::System.Drawing.Point(886, 38);
			this.grpKieu.Name = "grpKieu";
			this.grpKieu.Size = new global::System.Drawing.Size(187, 40);
			this.grpKieu.TabIndex = 33;
			this.grpKieu.Text = "Kiểu";
			this.grpKieu.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.rad4210.AutoSize = true;
			this.rad4210.Location = new global::System.Drawing.Point(126, 15);
			this.rad4210.Name = "rad4210";
			this.rad4210.Size = new global::System.Drawing.Size(53, 19);
			this.rad4210.TabIndex = 2;
			this.rad4210.Text = "4210";
			this.rad4210.UseVisualStyleBackColor = true;
			this.rad9324.AutoSize = true;
			this.rad9324.Location = new global::System.Drawing.Point(20, 15);
			this.rad9324.Name = "rad9324";
			this.rad9324.Size = new global::System.Drawing.Size(53, 19);
			this.rad9324.TabIndex = 1;
			this.rad9324.Text = "9324";
			this.rad9324.UseVisualStyleBackColor = true;
			this.rad917.AutoSize = true;
			this.rad917.Checked = true;
			this.rad917.Location = new global::System.Drawing.Point(74, 16);
			this.rad917.Name = "rad917";
			this.rad917.Size = new global::System.Drawing.Size(46, 19);
			this.rad917.TabIndex = 0;
			this.rad917.TabStop = true;
			this.rad917.Text = "917";
			this.rad917.UseVisualStyleBackColor = true;
			this.cmdTaoDuLieu.Font = new global::System.Drawing.Font("Tahoma", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTaoDuLieu.Location = new global::System.Drawing.Point(540, 42);
			this.cmdTaoDuLieu.Name = "cmdTaoDuLieu";
			this.cmdTaoDuLieu.Size = new global::System.Drawing.Size(99, 35);
			this.cmdTaoDuLieu.TabIndex = 20;
			this.cmdTaoDuLieu.Text = "Tạo dữ liệu";
			this.cmdTaoDuLieu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdTaoDuLieu.Click += new global::System.EventHandler(this.cmdTaoDuLieu_Click);
			this.prgBar.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.prgBar.Location = new global::System.Drawing.Point(7, 18);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new global::System.Drawing.Size(1224, 20);
			this.prgBar.TabIndex = 19;
			this.prgBar.Visible = false;
			this.lblmsg.Font = new global::System.Drawing.Font("Arial", 12.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblmsg.ForeColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.lblmsg.Location = new global::System.Drawing.Point(12, 46);
			this.lblmsg.Name = "lblmsg";
			this.lblmsg.Size = new global::System.Drawing.Size(386, 27);
			this.lblmsg.TabIndex = 15;
			this.lblmsg.Text = "lblmsg";
			this.lblmsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdExportXML.Font = new global::System.Drawing.Font("Tahoma", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportXML.Location = new global::System.Drawing.Point(643, 42);
			this.cmdExportXML.Name = "cmdExportXML";
			this.cmdExportXML.Size = new global::System.Drawing.Size(99, 35);
			this.cmdExportXML.TabIndex = 14;
			this.cmdExportXML.Text = "Xuất XML";
			this.cmdExportXML.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExportXML.Click += new global::System.EventHandler(this.cmdExportXML_Click);
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdConfig.Location = new global::System.Drawing.Point(1210, 681);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(28, 23);
			this.cmdConfig.TabIndex = 31;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			this.cmdkiemtradulieuthe.Font = new global::System.Drawing.Font("Tahoma", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdkiemtradulieuthe.Location = new global::System.Drawing.Point(410, 42);
			this.cmdkiemtradulieuthe.Name = "cmdkiemtradulieuthe";
			this.cmdkiemtradulieuthe.Size = new global::System.Drawing.Size(128, 35);
			this.cmdkiemtradulieuthe.TabIndex = 35;
			this.cmdkiemtradulieuthe.Text = "Check dữ liệu thẻ";
			this.cmdkiemtradulieuthe.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdkiemtradulieuthe.Click += new global::System.EventHandler(this.cmdkiemtradulieuthe_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1238, 704);
			base.Controls.Add(this.cmdConfig);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmDanhsachBenhnhanInphoiBhyt";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách thông tin phôi bảo hiểm y tế";
			base.Load += new global::System.EventHandler(this.frm_Danhsach_benhnhan_inphoi_BHYT_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Danhsach_benhnhan_inphoi_BHYT_KeyDown);
			this.contextMenuStrip2.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			this.uiTabPage2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox6).EndInit();
			this.uiGroupBox6.ResumeLayout(false);
			this.uiGroupBox6.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpKieu).EndInit();
			this.grpKieu.ResumeLayout(false);
			this.grpKieu.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000025 RID: 37
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000026 RID: 38
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000027 RID: 39
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000028 RID: 40
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip2;

		// Token: 0x04000029 RID: 41
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x0400002A RID: 42
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelLog;

		// Token: 0x0400002B RID: 43
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x0400002C RID: 44
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400002D RID: 45
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400002E RID: 46
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400002F RID: 47
		private global::Janus.Windows.EditControls.UICheckBox chkDuLieuDaTao;

		// Token: 0x04000030 RID: 48
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000031 RID: 49
		private global::Janus.Windows.EditControls.UIRadioButton chkAllTrangThai;

		// Token: 0x04000032 RID: 50
		private global::Janus.Windows.EditControls.UIRadioButton radChuaduyet;

		// Token: 0x04000033 RID: 51
		private global::Janus.Windows.EditControls.UIRadioButton radDaduyet;

		// Token: 0x04000034 RID: 52
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000035 RID: 53
		private global::Janus.Windows.EditControls.UIRadioButton chkAllTinhTrang;

		// Token: 0x04000036 RID: 54
		private global::Janus.Windows.EditControls.UIRadioButton radNoiTru;

		// Token: 0x04000037 RID: 55
		private global::Janus.Windows.EditControls.UIRadioButton radNgoaiTru;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.Label lblChuaKetThuc;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.Label lblDaKetThuc;

		// Token: 0x0400003A RID: 58
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400003B RID: 59
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400003C RID: 60
		private global::Janus.Windows.EditControls.UICheckBox chkChuaKetThuc;

		// Token: 0x0400003D RID: 61
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400003F RID: 63
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x04000040 RID: 64
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000041 RID: 65
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.RadioButton rad9324;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.RadioButton rad917;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.RadioButton radTongHop;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.RadioButton radChitiet;

		// Token: 0x04000046 RID: 70
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04000047 RID: 71
		private global::Janus.Windows.EditControls.UIButton cmdTaoDuLieu;

		// Token: 0x04000048 RID: 72
		private global::System.Windows.Forms.ProgressBar prgBar;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.Label lblmsg;

		// Token: 0x0400004A RID: 74
		private global::Janus.Windows.EditControls.UIButton cmdExportXML;

		// Token: 0x0400004B RID: 75
		private global::Janus.Windows.EditControls.UIButton cmdXuatExcel;

		// Token: 0x0400004C RID: 76
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x0400004D RID: 77
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x0400004E RID: 78
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400004F RID: 79
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x04000050 RID: 80
		private global::System.Windows.Forms.RichTextBox rtxtLogs;

		// Token: 0x04000051 RID: 81
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox6;

		// Token: 0x04000052 RID: 82
		private global::Janus.Windows.EditControls.UIGroupBox grpKieu;

		// Token: 0x04000053 RID: 83
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000054 RID: 84
		private global::System.Windows.Forms.ToolStripMenuItem mnuTaoDuLieu;

		// Token: 0x04000055 RID: 85
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04000056 RID: 86
		private global::System.Windows.Forms.ToolStripMenuItem mnuKiemtradulieu;

		// Token: 0x04000057 RID: 87
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;

		// Token: 0x04000058 RID: 88
		private global::System.Windows.Forms.ToolStripMenuItem mnuXuatDuLieu;

		// Token: 0x04000059 RID: 89
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;

		// Token: 0x0400005A RID: 90
		private global::System.Windows.Forms.ToolStripMenuItem mnuXuatExcel;

		// Token: 0x0400005B RID: 91
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;

		// Token: 0x0400005C RID: 92
		private global::System.Windows.Forms.RadioButton rad4210;

		// Token: 0x0400005D RID: 93
		private global::Janus.Windows.EditControls.UIButton cmdOpenFolder;

		// Token: 0x0400005E RID: 94
		private global::Janus.Windows.EditControls.UIButton cmdPath;

		// Token: 0x0400005F RID: 95
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000060 RID: 96
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPath;

		// Token: 0x04000061 RID: 97
		private global::System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;

		// Token: 0x04000062 RID: 98
		private global::Janus.Windows.EditControls.UIButton cmdkiemtradulieuthe;
	}
}
