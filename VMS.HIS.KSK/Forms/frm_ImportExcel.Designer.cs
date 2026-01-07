namespace VMS.HIS.KSK.Forms
{
	// Token: 0x02000006 RID: 6
	public partial class frm_ImportExcel : global::System.Windows.Forms.Form
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00007FFC File Offset: 0x000061FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00008034 File Offset: 0x00006234
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KSK.Forms.frm_ImportExcel));
			global::Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout grdServiceDetail_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout grdChiDinh_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout cboKieuKham_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout grdPhongkham_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout grdDanhSachCLS_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout grdThongtinChidinh_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtDoanhNghiep = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdThemMoiKH = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSeachByLo = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDeletebyLo = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChooseFile = new global::Janus.Windows.EditControls.UIButton();
			this.dtpNgayNhap = new global::System.Windows.Forms.DateTimePicker();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtSolo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSourceFile = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.tabKSK = new global::Janus.Windows.UI.Tab.UITab();
			this.tabDanhSach = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.tabLog = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.splitContainer5 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer6 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer7 = new global::System.Windows.Forms.SplitContainer();
			this.grdServiceDetail = new global::Janus.Windows.GridEX.GridEX();
			this.cmdInPhieu = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDeleteDichVu = new global::Janus.Windows.EditControls.UIButton();
			this.cmdAddChiDinh = new global::Janus.Windows.EditControls.UIButton();
			this.grdChiDinh = new global::Janus.Windows.GridEX.GridEX();
			this.splitContainer8 = new global::System.Windows.Forms.SplitContainer();
			this.cboKieuKham = new global::Janus.Windows.GridEX.EditControls.MultiColumnCombo();
			this.txtIDKieuKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtIDPkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkChiDinhNhanh = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdAddDvuKCB = new global::Janus.Windows.EditControls.UIButton();
			this.txtExamtypeCode = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.grdPhongkham = new global::Janus.Windows.GridEX.GridEX();
			this.tabChiDinh = new global::Janus.Windows.UI.Tab.UITabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.splitContainer3 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer4 = new global::System.Windows.Forms.SplitContainer();
			this.txtNhomCD = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.cmdTaonhom = new global::Janus.Windows.EditControls.UIButton();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtFilterName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdDanhSachCLS = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdThongtinChidinh = new global::Janus.Windows.GridEX.GridEX();
			this.tabChiDinhOld = new global::Janus.Windows.UI.Tab.UITabPage();
			this.rtxtLogs = new global::System.Windows.Forms.RichTextBox();
			this.contextMenuStrip2 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuDelLog = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.prgBar = new global::System.Windows.Forms.ProgressBar();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThoat = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSentToLis = new global::Janus.Windows.EditControls.UIButton();
			this.cmdImportToHis = new global::Janus.Windows.EditControls.UIButton();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.tabKSK).BeginInit();
			this.tabKSK.SuspendLayout();
			this.tabDanhSach.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.tabLog.SuspendLayout();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer5).BeginInit();
			this.splitContainer5.Panel1.SuspendLayout();
			this.splitContainer5.Panel2.SuspendLayout();
			this.splitContainer5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer6).BeginInit();
			this.splitContainer6.Panel1.SuspendLayout();
			this.splitContainer6.Panel2.SuspendLayout();
			this.splitContainer6.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer7).BeginInit();
			this.splitContainer7.Panel1.SuspendLayout();
			this.splitContainer7.Panel2.SuspendLayout();
			this.splitContainer7.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChiDinh).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer8).BeginInit();
			this.splitContainer8.Panel1.SuspendLayout();
			this.splitContainer8.Panel2.SuspendLayout();
			this.splitContainer8.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhongkham).BeginInit();
			this.tabChiDinh.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).BeginInit();
			this.splitContainer4.Panel1.SuspendLayout();
			this.splitContainer4.Panel2.SuspendLayout();
			this.splitContainer4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDanhSachCLS).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongtinChidinh).BeginInit();
			this.tabChiDinhOld.SuspendLayout();
			this.contextMenuStrip2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 619);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Padding = new global::System.Windows.Forms.Padding(1, 0, 19, 0);
			this.statusStrip1.Size = new global::System.Drawing.Size(1036, 22);
			this.statusStrip1.TabIndex = 0;
			this.statusStrip1.Text = "statusStrip1";
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(4);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1036, 619);
			this.panel1.TabIndex = 2;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Margin = new global::System.Windows.Forms.Padding(4);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(1036, 619);
			this.splitContainer1.SplitterDistance = 107;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.txtDoanhNghiep);
			this.uiGroupBox1.Controls.Add(this.cmdThemMoiKH);
			this.uiGroupBox1.Controls.Add(this.cmdSeachByLo);
			this.uiGroupBox1.Controls.Add(this.cmdDeletebyLo);
			this.uiGroupBox1.Controls.Add(this.cmdChooseFile);
			this.uiGroupBox1.Controls.Add(this.dtpNgayNhap);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtSolo);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtSourceFile);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Margin = new global::System.Windows.Forms.Padding(4);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1036, 107);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin import";
			this.txtDoanhNghiep._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtDoanhNghiep._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDoanhNghiep._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDoanhNghiep.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtDoanhNghiep.AutoCompleteList");
			this.txtDoanhNghiep.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDoanhNghiep.CaseSensitive = true;
			this.txtDoanhNghiep.CompareNoID = true;
			this.txtDoanhNghiep.DefaultCode = "-1";
			this.txtDoanhNghiep.DefaultID = "-1";
			this.txtDoanhNghiep.Drug_ID = null;
			this.txtDoanhNghiep.ExtraWidth = 0;
			this.txtDoanhNghiep.FillValueAfterSelect = false;
			this.txtDoanhNghiep.Location = new global::System.Drawing.Point(163, 80);
			this.txtDoanhNghiep.MaxHeight = 289;
			this.txtDoanhNghiep.MinTypedCharacters = 2;
			this.txtDoanhNghiep.Multiline = true;
			this.txtDoanhNghiep.MyCode = "-1";
			this.txtDoanhNghiep.MyID = "-1";
			this.txtDoanhNghiep.MyText = "";
			this.txtDoanhNghiep.Name = "txtDoanhNghiep";
			this.txtDoanhNghiep.RaiseEvent = true;
			this.txtDoanhNghiep.RaiseEventEnter = true;
			this.txtDoanhNghiep.RaiseEventEnterWhenEmpty = true;
			this.txtDoanhNghiep.SelectedIndex = -1;
			this.txtDoanhNghiep.Size = new global::System.Drawing.Size(457, 23);
			this.txtDoanhNghiep.splitChar = '@';
			this.txtDoanhNghiep.splitCharIDAndCode = '#';
			this.txtDoanhNghiep.TabIndex = 13;
			this.txtDoanhNghiep.TakeCode = false;
			this.txtDoanhNghiep.txtMyCode = null;
			this.txtDoanhNghiep.txtMyCode_Edit = null;
			this.txtDoanhNghiep.txtMyID = null;
			this.txtDoanhNghiep.txtMyID_Edit = null;
			this.txtDoanhNghiep.txtMyName = null;
			this.txtDoanhNghiep.txtMyName_Edit = null;
			this.txtDoanhNghiep.txtNext = null;
			this.cmdThemMoiKH.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemMoiKH.Image = (global::System.Drawing.Image)resources.GetObject("cmdThemMoiKH.Image");
			this.cmdThemMoiKH.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdThemMoiKH.Location = new global::System.Drawing.Point(621, 79);
			this.cmdThemMoiKH.Name = "cmdThemMoiKH";
			this.cmdThemMoiKH.Size = new global::System.Drawing.Size(25, 25);
			this.cmdThemMoiKH.TabIndex = 12;
			this.cmdThemMoiKH.TabStop = false;
			this.cmdThemMoiKH.Click += new global::System.EventHandler(this.cmdThemMoiKH_Click);
			this.cmdSeachByLo.Image = (global::System.Drawing.Image)resources.GetObject("cmdSeachByLo.Image");
			this.cmdSeachByLo.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSeachByLo.Location = new global::System.Drawing.Point(805, 69);
			this.cmdSeachByLo.Name = "cmdSeachByLo";
			this.cmdSeachByLo.Size = new global::System.Drawing.Size(109, 32);
			this.cmdSeachByLo.TabIndex = 10;
			this.cmdSeachByLo.Text = "Tìm kiếm";
			this.cmdSeachByLo.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSeachByLo.Click += new global::System.EventHandler(this.cmdSeachByLo_Click);
			this.cmdDeletebyLo.Image = (global::System.Drawing.Image)resources.GetObject("cmdDeletebyLo.Image");
			this.cmdDeletebyLo.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdDeletebyLo.Location = new global::System.Drawing.Point(920, 69);
			this.cmdDeletebyLo.Name = "cmdDeletebyLo";
			this.cmdDeletebyLo.Size = new global::System.Drawing.Size(109, 32);
			this.cmdDeletebyLo.TabIndex = 9;
			this.cmdDeletebyLo.Text = "Xóa lô";
			this.cmdDeletebyLo.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdDeletebyLo.Click += new global::System.EventHandler(this.cmdDeletebyLo_Click);
			this.cmdChooseFile.Image = (global::System.Drawing.Image)resources.GetObject("cmdChooseFile.Image");
			this.cmdChooseFile.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChooseFile.Location = new global::System.Drawing.Point(920, 32);
			this.cmdChooseFile.Name = "cmdChooseFile";
			this.cmdChooseFile.Size = new global::System.Drawing.Size(109, 32);
			this.cmdChooseFile.TabIndex = 8;
			this.cmdChooseFile.Text = "Chọn file";
			this.cmdChooseFile.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdChooseFile.Click += new global::System.EventHandler(this.cmdChooseFile_Click);
			this.dtpNgayNhap.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayNhap.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayNhap.Location = new global::System.Drawing.Point(482, 53);
			this.dtpNgayNhap.Name = "dtpNgayNhap";
			this.dtpNgayNhap.Size = new global::System.Drawing.Size(138, 23);
			this.dtpNgayNhap.TabIndex = 7;
			this.dtpNgayNhap.Value = new global::System.DateTime(2016, 1, 25, 23, 14, 56, 0);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(374, 56);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(102, 16);
			this.label4.TabIndex = 6;
			this.label4.Text = "Ngày đăng ký: ";
			this.txtSolo.Location = new global::System.Drawing.Point(163, 54);
			this.txtSolo.Name = "txtSolo";
			this.txtSolo.Size = new global::System.Drawing.Size(205, 23);
			this.txtSolo.TabIndex = 4;
			this.txtSolo.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(38, 82);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(132, 16);
			this.label3.TabIndex = 3;
			this.label3.Text = "Tên doanh nghiệp: ";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(38, 58);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(110, 16);
			this.label2.TabIndex = 2;
			this.label2.Text = "Thông tin số lô: ";
			this.txtSourceFile.Location = new global::System.Drawing.Point(163, 28);
			this.txtSourceFile.Name = "txtSourceFile";
			this.txtSourceFile.ReadOnly = true;
			this.txtSourceFile.Size = new global::System.Drawing.Size(457, 23);
			this.txtSourceFile.TabIndex = 1;
			this.txtSourceFile.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(38, 32);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(124, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Chọn đường dẫn: ";
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Margin = new global::System.Windows.Forms.Padding(4);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.tabKSK);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer2.Size = new global::System.Drawing.Size(1036, 507);
			this.splitContainer2.SplitterDistance = 397;
			this.splitContainer2.SplitterWidth = 5;
			this.splitContainer2.TabIndex = 0;
			this.tabKSK.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabKSK.Location = new global::System.Drawing.Point(0, 0);
			this.tabKSK.Margin = new global::System.Windows.Forms.Padding(4);
			this.tabKSK.Name = "tabKSK";
			this.tabKSK.Size = new global::System.Drawing.Size(1036, 397);
			this.tabKSK.TabIndex = 0;
			this.tabKSK.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.tabDanhSach,
				this.tabLog,
				this.tabChiDinh,
				this.tabChiDinhOld
			});
			this.tabDanhSach.Controls.Add(this.grdList);
			this.tabDanhSach.Location = new global::System.Drawing.Point(1, 25);
			this.tabDanhSach.Margin = new global::System.Windows.Forms.Padding(4);
			this.tabDanhSach.Name = "tabDanhSach";
			this.tabDanhSach.Size = new global::System.Drawing.Size(1032, 369);
			this.tabDanhSach.TabStop = true;
			this.tabDanhSach.Text = "Danh sách bệnh nhân (F1)";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1032, 369);
			this.grdList.TabIndex = 0;
			this.tabLog.Controls.Add(this.panel3);
			this.tabLog.Location = new global::System.Drawing.Point(1, 25);
			this.tabLog.Name = "tabLog";
			this.tabLog.Size = new global::System.Drawing.Size(1032, 369);
			this.tabLog.TabStop = true;
			this.tabLog.Text = "Thông tin chỉ định(F2)";
			this.panel3.Controls.Add(this.splitContainer5);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(1032, 369);
			this.panel3.TabIndex = 0;
			this.splitContainer5.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer5.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer5.Name = "splitContainer5";
			this.splitContainer5.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer5.Panel1.Controls.Add(this.splitContainer6);
			this.splitContainer5.Panel2.Controls.Add(this.splitContainer8);
			this.splitContainer5.Size = new global::System.Drawing.Size(1032, 369);
			this.splitContainer5.SplitterDistance = 240;
			this.splitContainer5.TabIndex = 0;
			this.splitContainer6.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer6.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer6.Name = "splitContainer6";
			this.splitContainer6.Panel1.Controls.Add(this.splitContainer7);
			this.splitContainer6.Panel2.Controls.Add(this.grdChiDinh);
			this.splitContainer6.Size = new global::System.Drawing.Size(1032, 240);
			this.splitContainer6.SplitterDistance = 477;
			this.splitContainer6.TabIndex = 0;
			this.splitContainer7.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer7.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer7.Name = "splitContainer7";
			this.splitContainer7.Panel1.Controls.Add(this.grdServiceDetail);
			this.splitContainer7.Panel2.Controls.Add(this.cmdInPhieu);
			this.splitContainer7.Panel2.Controls.Add(this.cmdDeleteDichVu);
			this.splitContainer7.Panel2.Controls.Add(this.cmdAddChiDinh);
			this.splitContainer7.Size = new global::System.Drawing.Size(477, 240);
			this.splitContainer7.SplitterDistance = 423;
			this.splitContainer7.TabIndex = 0;
			this.grdServiceDetail.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdServiceDetail.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			grdServiceDetail_DesignTimeLayout.LayoutString = resources.GetString("grdServiceDetail_DesignTimeLayout.LayoutString");
			this.grdServiceDetail.DesignTimeLayout = grdServiceDetail_DesignTimeLayout;
			this.grdServiceDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdServiceDetail.DynamicFiltering = true;
			this.grdServiceDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdServiceDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdServiceDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdServiceDetail.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.LightCyan;
			this.grdServiceDetail.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdServiceDetail.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdServiceDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdServiceDetail.GroupByBoxVisible = false;
			this.grdServiceDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdServiceDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdServiceDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdServiceDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdServiceDetail.Location = new global::System.Drawing.Point(0, 0);
			this.grdServiceDetail.Name = "grdServiceDetail";
			this.grdServiceDetail.RecordNavigator = true;
			this.grdServiceDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdServiceDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdServiceDetail.Size = new global::System.Drawing.Size(423, 240);
			this.grdServiceDetail.TabIndex = 8;
			this.grdServiceDetail.TableSpacing = 0;
			this.grdServiceDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdServiceDetail.UseGroupRowSelector = true;
			this.grdServiceDetail.CellValueChanged += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdServiceDetail_CellValueChanged);
			this.grdServiceDetail.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grdServiceDetail_KeyDown);
			this.cmdInPhieu.Image = (global::System.Drawing.Image)resources.GetObject("cmdInPhieu.Image");
			this.cmdInPhieu.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdInPhieu.Location = new global::System.Drawing.Point(2, 158);
			this.cmdInPhieu.Name = "cmdInPhieu";
			this.cmdInPhieu.Size = new global::System.Drawing.Size(47, 41);
			this.cmdInPhieu.TabIndex = 2;
			this.cmdDeleteDichVu.Image = (global::System.Drawing.Image)resources.GetObject("cmdDeleteDichVu.Image");
			this.cmdDeleteDichVu.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdDeleteDichVu.Location = new global::System.Drawing.Point(2, 105);
			this.cmdDeleteDichVu.Name = "cmdDeleteDichVu";
			this.cmdDeleteDichVu.Size = new global::System.Drawing.Size(47, 41);
			this.cmdDeleteDichVu.TabIndex = 1;
			this.cmdAddChiDinh.Image = (global::System.Drawing.Image)resources.GetObject("cmdAddChiDinh.Image");
			this.cmdAddChiDinh.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdAddChiDinh.Location = new global::System.Drawing.Point(2, 52);
			this.cmdAddChiDinh.Name = "cmdAddChiDinh";
			this.cmdAddChiDinh.Size = new global::System.Drawing.Size(47, 41);
			this.cmdAddChiDinh.TabIndex = 0;
			this.cmdAddChiDinh.Click += new global::System.EventHandler(this.cmdAddChiDinh_Click);
			this.grdChiDinh.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdChiDinh.ColumnAutoResize = true;
			this.grdChiDinh.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			grdChiDinh_DesignTimeLayout.LayoutString = resources.GetString("grdChiDinh_DesignTimeLayout.LayoutString");
			this.grdChiDinh.DesignTimeLayout = grdChiDinh_DesignTimeLayout;
			this.grdChiDinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChiDinh.DynamicFiltering = true;
			this.grdChiDinh.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdChiDinh.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdChiDinh.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdChiDinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdChiDinh.GroupByBoxVisible = false;
			this.grdChiDinh.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChiDinh.Location = new global::System.Drawing.Point(0, 0);
			this.grdChiDinh.Name = "grdChiDinh";
			this.grdChiDinh.RecordNavigator = true;
			this.grdChiDinh.Size = new global::System.Drawing.Size(551, 240);
			this.grdChiDinh.TabIndex = 3;
			this.grdChiDinh.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChiDinh.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdChiDinh.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.splitContainer8.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer8.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer8.Name = "splitContainer8";
			this.splitContainer8.Panel1.Controls.Add(this.cboKieuKham);
			this.splitContainer8.Panel1.Controls.Add(this.txtIDKieuKham);
			this.splitContainer8.Panel1.Controls.Add(this.txtIDPkham);
			this.splitContainer8.Panel1.Controls.Add(this.chkChiDinhNhanh);
			this.splitContainer8.Panel1.Controls.Add(this.cmdAddDvuKCB);
			this.splitContainer8.Panel1.Controls.Add(this.txtExamtypeCode);
			this.splitContainer8.Panel2.Controls.Add(this.grdPhongkham);
			this.splitContainer8.Size = new global::System.Drawing.Size(1032, 125);
			this.splitContainer8.SplitterDistance = 474;
			this.splitContainer8.TabIndex = 0;
			this.cboKieuKham.AllowDrop = true;
			this.cboKieuKham.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKieuKham.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			cboKieuKham_DesignTimeLayout.LayoutString = resources.GetString("cboKieuKham_DesignTimeLayout.LayoutString");
			this.cboKieuKham.DesignTimeLayout = cboKieuKham_DesignTimeLayout;
			this.cboKieuKham.DisplayMember = "_name";
			this.cboKieuKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKieuKham.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.cboKieuKham.Location = new global::System.Drawing.Point(11, 13);
			this.cboKieuKham.Name = "cboKieuKham";
			this.cboKieuKham.SelectedIndex = -1;
			this.cboKieuKham.SelectedItem = null;
			this.cboKieuKham.Size = new global::System.Drawing.Size(409, 21);
			this.cboKieuKham.TabIndex = 26;
			this.cboKieuKham.Text = "CHỌN DỊCH VỤ KCB";
			this.cboKieuKham.ValueMember = "ID";
			this.cboKieuKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtIDKieuKham.BackColor = global::System.Drawing.Color.White;
			this.txtIDKieuKham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDKieuKham.Location = new global::System.Drawing.Point(22, 73);
			this.txtIDKieuKham.Name = "txtIDKieuKham";
			this.txtIDKieuKham.Size = new global::System.Drawing.Size(12, 23);
			this.txtIDKieuKham.TabIndex = 541;
			this.txtIDKieuKham.TabStop = false;
			this.txtIDKieuKham.Visible = false;
			this.txtIDPkham.BackColor = global::System.Drawing.Color.White;
			this.txtIDPkham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPkham.Location = new global::System.Drawing.Point(40, 73);
			this.txtIDPkham.Name = "txtIDPkham";
			this.txtIDPkham.Size = new global::System.Drawing.Size(10, 23);
			this.txtIDPkham.TabIndex = 542;
			this.txtIDPkham.TabStop = false;
			this.txtIDPkham.Visible = false;
			this.chkChiDinhNhanh.Checked = true;
			this.chkChiDinhNhanh.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChiDinhNhanh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChiDinhNhanh.Location = new global::System.Drawing.Point(11, 40);
			this.chkChiDinhNhanh.Name = "chkChiDinhNhanh";
			this.chkChiDinhNhanh.Size = new global::System.Drawing.Size(457, 27);
			this.chkChiDinhNhanh.TabIndex = 28;
			this.chkChiDinhNhanh.TabStop = false;
			this.chkChiDinhNhanh.Text = "Thêm ngay dịch vụ sau khi chọn?";
			this.cmdAddDvuKCB.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAddDvuKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddDvuKCB.Image = (global::System.Drawing.Image)resources.GetObject("cmdAddDvuKCB.Image");
			this.cmdAddDvuKCB.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAddDvuKCB.Location = new global::System.Drawing.Point(435, 10);
			this.cmdAddDvuKCB.Name = "cmdAddDvuKCB";
			this.cmdAddDvuKCB.Size = new global::System.Drawing.Size(29, 27);
			this.cmdAddDvuKCB.TabIndex = 27;
			this.txtExamtypeCode._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtExamtypeCode._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtExamtypeCode._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtExamtypeCode.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtExamtypeCode.AutoCompleteList");
			this.txtExamtypeCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtExamtypeCode.CaseSensitive = false;
			this.txtExamtypeCode.CompareNoID = true;
			this.txtExamtypeCode.DefaultCode = "-1";
			this.txtExamtypeCode.DefaultID = "-1";
			this.txtExamtypeCode.Drug_ID = null;
			this.txtExamtypeCode.ExtraWidth = 400;
			this.txtExamtypeCode.FillValueAfterSelect = false;
			this.txtExamtypeCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtExamtypeCode.Location = new global::System.Drawing.Point(11, 13);
			this.txtExamtypeCode.MaxHeight = 289;
			this.txtExamtypeCode.MinTypedCharacters = 2;
			this.txtExamtypeCode.MyCode = "-1";
			this.txtExamtypeCode.MyID = "-1";
			this.txtExamtypeCode.MyText = "";
			this.txtExamtypeCode.Name = "txtExamtypeCode";
			this.txtExamtypeCode.RaiseEvent = true;
			this.txtExamtypeCode.RaiseEventEnter = false;
			this.txtExamtypeCode.RaiseEventEnterWhenEmpty = false;
			this.txtExamtypeCode.SelectedIndex = -1;
			this.txtExamtypeCode.Size = new global::System.Drawing.Size(53, 21);
			this.txtExamtypeCode.splitChar = '@';
			this.txtExamtypeCode.splitCharIDAndCode = '#';
			this.txtExamtypeCode.TabIndex = 25;
			this.txtExamtypeCode.TakeCode = true;
			this.txtExamtypeCode.txtMyCode = null;
			this.txtExamtypeCode.txtMyCode_Edit = null;
			this.txtExamtypeCode.txtMyID = null;
			this.txtExamtypeCode.txtMyID_Edit = null;
			this.txtExamtypeCode.txtMyName = null;
			this.txtExamtypeCode.txtMyName_Edit = null;
			this.txtExamtypeCode.txtNext = null;
			this.grdPhongkham.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdPhongkham.AlternatingColors = true;
			grdPhongkham_DesignTimeLayout.LayoutString = resources.GetString("grdPhongkham_DesignTimeLayout.LayoutString");
			this.grdPhongkham.DesignTimeLayout = grdPhongkham_DesignTimeLayout;
			this.grdPhongkham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhongkham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhongkham.GroupByBoxVisible = false;
			this.grdPhongkham.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhongkham.Location = new global::System.Drawing.Point(0, 0);
			this.grdPhongkham.Name = "grdPhongkham";
			this.grdPhongkham.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhongkham.SelectedInactiveFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.grdPhongkham.Size = new global::System.Drawing.Size(554, 125);
			this.grdPhongkham.TabIndex = 596;
			this.grdPhongkham.TabStop = false;
			this.grdPhongkham.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhongkham.TotalRowFormatStyle.BackColor = global::System.Drawing.SystemColors.Control;
			this.grdPhongkham.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhongkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabChiDinh.Controls.Add(this.panel2);
			this.tabChiDinh.Location = new global::System.Drawing.Point(1, 25);
			this.tabChiDinh.Margin = new global::System.Windows.Forms.Padding(4);
			this.tabChiDinh.Name = "tabChiDinh";
			this.tabChiDinh.Size = new global::System.Drawing.Size(1032, 375);
			this.tabChiDinh.TabStop = true;
			this.tabChiDinh.TabVisible = false;
			this.tabChiDinh.Text = "Chỉ định";
			this.panel2.Controls.Add(this.splitContainer3);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1032, 375);
			this.panel2.TabIndex = 0;
			this.splitContainer3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer3.IsSplitterFixed = true;
			this.splitContainer3.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer3.Name = "splitContainer3";
			this.splitContainer3.Panel1.Controls.Add(this.splitContainer4);
			this.splitContainer3.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer3.Size = new global::System.Drawing.Size(1032, 375);
			this.splitContainer3.SplitterDistance = 462;
			this.splitContainer3.TabIndex = 0;
			this.splitContainer4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer4.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer4.Name = "splitContainer4";
			this.splitContainer4.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer4.Panel1.Controls.Add(this.txtNhomCD);
			this.splitContainer4.Panel1.Controls.Add(this.cmdTaonhom);
			this.splitContainer4.Panel1.Controls.Add(this.cmdAccept);
			this.splitContainer4.Panel1.Controls.Add(this.label6);
			this.splitContainer4.Panel1.Controls.Add(this.label5);
			this.splitContainer4.Panel1.Controls.Add(this.txtFilterName);
			this.splitContainer4.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer4.Size = new global::System.Drawing.Size(462, 375);
			this.splitContainer4.SplitterDistance = 54;
			this.splitContainer4.TabIndex = 0;
			this.txtNhomCD._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNhomCD._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhomCD._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhomCD.AutoCompleteList = (global::System.Collections.Generic.List<string>)resources.GetObject("txtNhomCD.AutoCompleteList");
			this.txtNhomCD.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhomCD.CaseSensitive = false;
			this.txtNhomCD.CompareNoID = true;
			this.txtNhomCD.DefaultCode = "-1";
			this.txtNhomCD.DefaultID = "-1";
			this.txtNhomCD.Drug_ID = null;
			this.txtNhomCD.ExtraWidth = 0;
			this.txtNhomCD.FillValueAfterSelect = false;
			this.txtNhomCD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhomCD.Location = new global::System.Drawing.Point(45, 3);
			this.txtNhomCD.MaxHeight = 289;
			this.txtNhomCD.MinTypedCharacters = 2;
			this.txtNhomCD.Multiline = true;
			this.txtNhomCD.MyCode = "-1";
			this.txtNhomCD.MyID = "-1";
			this.txtNhomCD.MyText = "";
			this.txtNhomCD.Name = "txtNhomCD";
			this.txtNhomCD.RaiseEvent = false;
			this.txtNhomCD.RaiseEventEnter = true;
			this.txtNhomCD.RaiseEventEnterWhenEmpty = false;
			this.txtNhomCD.SelectedIndex = -1;
			this.txtNhomCD.Size = new global::System.Drawing.Size(274, 26);
			this.txtNhomCD.splitChar = '@';
			this.txtNhomCD.splitCharIDAndCode = '#';
			this.txtNhomCD.TabIndex = 516;
			this.txtNhomCD.TakeCode = true;
			this.txtNhomCD.txtMyCode = null;
			this.txtNhomCD.txtMyCode_Edit = null;
			this.txtNhomCD.txtMyID = null;
			this.txtNhomCD.txtMyID_Edit = null;
			this.txtNhomCD.txtMyName = null;
			this.txtNhomCD.txtMyName_Edit = null;
			this.txtNhomCD.txtNext = this.cmdAccept;
			this.cmdAccept.Image = (global::System.Drawing.Image)resources.GetObject("cmdAccept.Image");
			this.cmdAccept.Location = new global::System.Drawing.Point(328, 3);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(31, 27);
			this.cmdAccept.TabIndex = 514;
			this.cmdTaonhom.Image = (global::System.Drawing.Image)resources.GetObject("cmdTaonhom.Image");
			this.cmdTaonhom.Location = new global::System.Drawing.Point(328, 29);
			this.cmdTaonhom.Name = "cmdTaonhom";
			this.cmdTaonhom.Size = new global::System.Drawing.Size(31, 27);
			this.cmdTaonhom.TabIndex = 515;
			this.cmdTaonhom.Click += new global::System.EventHandler(this.cmdTaonhom_Click);
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(10, 32);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(32, 17);
			this.label6.TabIndex = 15;
			this.label6.Text = "F2: ";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(10, 8);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(32, 17);
			this.label5.TabIndex = 14;
			this.label5.Text = "F3: ";
			this.txtFilterName.Location = new global::System.Drawing.Point(45, 30);
			this.txtFilterName.Name = "txtFilterName";
			this.txtFilterName.Size = new global::System.Drawing.Size(274, 23);
			this.txtFilterName.TabIndex = 13;
			this.txtFilterName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtFilterName.TextChanged += new global::System.EventHandler(this.txtFilterName_TextChanged);
			this.txtFilterName.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtFilterName_KeyDown);
			this.uiGroupBox3.Controls.Add(this.grdDanhSachCLS);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(462, 317);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Danh mục chỉ định";
			this.grdDanhSachCLS.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			grdDanhSachCLS_DesignTimeLayout.LayoutString = resources.GetString("grdDanhSachCLS_DesignTimeLayout.LayoutString");
			this.grdDanhSachCLS.DesignTimeLayout = grdDanhSachCLS_DesignTimeLayout;
			this.grdDanhSachCLS.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDanhSachCLS.DynamicFiltering = true;
			this.grdDanhSachCLS.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDanhSachCLS.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdDanhSachCLS.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdDanhSachCLS.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDanhSachCLS.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdDanhSachCLS.GroupByBoxVisible = false;
			this.grdDanhSachCLS.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDanhSachCLS.Location = new global::System.Drawing.Point(3, 19);
			this.grdDanhSachCLS.Name = "grdDanhSachCLS";
			this.grdDanhSachCLS.RecordNavigator = true;
			this.grdDanhSachCLS.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDanhSachCLS.Size = new global::System.Drawing.Size(456, 295);
			this.grdDanhSachCLS.TabIndex = 1;
			this.grdDanhSachCLS.CellValueChanged += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdDanhSachCLS_CellValueChanged);
			this.uiGroupBox4.Controls.Add(this.grdThongtinChidinh);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(566, 375);
			this.uiGroupBox4.TabIndex = 1;
			this.uiGroupBox4.Text = "Thông tin chỉ định ";
			this.grdThongtinChidinh.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdThongtinChidinh.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			grdThongtinChidinh_DesignTimeLayout.LayoutString = resources.GetString("grdThongtinChidinh_DesignTimeLayout.LayoutString");
			this.grdThongtinChidinh.DesignTimeLayout = grdThongtinChidinh_DesignTimeLayout;
			this.grdThongtinChidinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThongtinChidinh.DynamicFiltering = true;
			this.grdThongtinChidinh.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdThongtinChidinh.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdThongtinChidinh.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdThongtinChidinh.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdThongtinChidinh.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdThongtinChidinh.GroupByBoxVisible = false;
			this.grdThongtinChidinh.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThongtinChidinh.Location = new global::System.Drawing.Point(3, 19);
			this.grdThongtinChidinh.Name = "grdThongtinChidinh";
			this.grdThongtinChidinh.RecordNavigator = true;
			this.grdThongtinChidinh.Size = new global::System.Drawing.Size(560, 353);
			this.grdThongtinChidinh.TabIndex = 1;
			this.grdThongtinChidinh.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongtinChidinh.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdThongtinChidinh.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.tabChiDinhOld.Controls.Add(this.rtxtLogs);
			this.tabChiDinhOld.Location = new global::System.Drawing.Point(1, 25);
			this.tabChiDinhOld.Margin = new global::System.Windows.Forms.Padding(4);
			this.tabChiDinhOld.Name = "tabChiDinhOld";
			this.tabChiDinhOld.Size = new global::System.Drawing.Size(1032, 370);
			this.tabChiDinhOld.TabStop = true;
			this.tabChiDinhOld.Text = "Tab log (F3)";
			this.rtxtLogs.ContextMenuStrip = this.contextMenuStrip2;
			this.rtxtLogs.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtxtLogs.Location = new global::System.Drawing.Point(0, 0);
			this.rtxtLogs.Name = "rtxtLogs";
			this.rtxtLogs.Size = new global::System.Drawing.Size(1032, 370);
			this.rtxtLogs.TabIndex = 0;
			this.rtxtLogs.Text = "";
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
			this.uiGroupBox2.Controls.Add(this.prgBar);
			this.uiGroupBox2.Controls.Add(this.cmdConfig);
			this.uiGroupBox2.Controls.Add(this.cmdThoat);
			this.uiGroupBox2.Controls.Add(this.cmdSentToLis);
			this.uiGroupBox2.Controls.Add(this.cmdImportToHis);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Margin = new global::System.Windows.Forms.Padding(4);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1036, 105);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Chức năng";
			this.prgBar.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.prgBar.Location = new global::System.Drawing.Point(3, 22);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new global::System.Drawing.Size(1030, 27);
			this.prgBar.TabIndex = 32;
			this.prgBar.Visible = false;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)resources.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(993, 70);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(43, 34);
			this.cmdConfig.TabIndex = 31;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.Click += new global::System.EventHandler(this.cmdConfig_Click);
			this.cmdThoat.Image = (global::System.Drawing.Image)resources.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThoat.Location = new global::System.Drawing.Point(608, 55);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(109, 32);
			this.cmdThoat.TabIndex = 11;
			this.cmdThoat.Text = "Exit";
			this.cmdThoat.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.cmdSentToLis.Image = (global::System.Drawing.Image)resources.GetObject("cmdSentToLis.Image");
			this.cmdSentToLis.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSentToLis.Location = new global::System.Drawing.Point(467, 55);
			this.cmdSentToLis.Name = "cmdSentToLis";
			this.cmdSentToLis.Size = new global::System.Drawing.Size(109, 32);
			this.cmdSentToLis.TabIndex = 10;
			this.cmdSentToLis.Text = "Sent to Lis";
			this.cmdSentToLis.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSentToLis.Click += new global::System.EventHandler(this.cmdSentToLis_Click);
			this.cmdImportToHis.Image = (global::System.Drawing.Image)resources.GetObject("cmdImportToHis.Image");
			this.cmdImportToHis.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdImportToHis.Location = new global::System.Drawing.Point(329, 55);
			this.cmdImportToHis.Name = "cmdImportToHis";
			this.cmdImportToHis.Size = new global::System.Drawing.Size(109, 32);
			this.cmdImportToHis.TabIndex = 9;
			this.cmdImportToHis.Text = "Import";
			this.cmdImportToHis.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdImportToHis.Click += new global::System.EventHandler(this.cmdImportToHis_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(8f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1036, 641);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.statusStrip1);
			this.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "frm_ImportExcel";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Chức năng import bệnh nhân khám sức khỏe";
			base.Load += new global::System.EventHandler(this.frm_ImportExcel_Load);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.tabKSK).EndInit();
			this.tabKSK.ResumeLayout(false);
			this.tabDanhSach.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.tabLog.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.splitContainer5.Panel1.ResumeLayout(false);
			this.splitContainer5.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer5).EndInit();
			this.splitContainer5.ResumeLayout(false);
			this.splitContainer6.Panel1.ResumeLayout(false);
			this.splitContainer6.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer6).EndInit();
			this.splitContainer6.ResumeLayout(false);
			this.splitContainer7.Panel1.ResumeLayout(false);
			this.splitContainer7.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer7).EndInit();
			this.splitContainer7.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChiDinh).EndInit();
			this.splitContainer8.Panel1.ResumeLayout(false);
			this.splitContainer8.Panel1.PerformLayout();
			this.splitContainer8.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer8).EndInit();
			this.splitContainer8.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhongkham).EndInit();
			this.tabChiDinh.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
			this.splitContainer3.ResumeLayout(false);
			this.splitContainer4.Panel1.ResumeLayout(false);
			this.splitContainer4.Panel1.PerformLayout();
			this.splitContainer4.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer4).EndInit();
			this.splitContainer4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDanhSachCLS).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThongtinChidinh).EndInit();
			this.tabChiDinhOld.ResumeLayout(false);
			this.contextMenuStrip2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400003A RID: 58
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400003E RID: 62
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x04000040 RID: 64
		private global::Janus.Windows.UI.Tab.UITab tabKSK;

		// Token: 0x04000041 RID: 65
		private global::Janus.Windows.UI.Tab.UITabPage tabDanhSach;

		// Token: 0x04000042 RID: 66
		private global::Janus.Windows.UI.Tab.UITabPage tabChiDinh;

		// Token: 0x04000043 RID: 67
		private global::Janus.Windows.UI.Tab.UITabPage tabChiDinhOld;

		// Token: 0x04000044 RID: 68
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000045 RID: 69
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000048 RID: 72
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSourceFile;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400004A RID: 74
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400004B RID: 75
		private global::System.Windows.Forms.SplitContainer splitContainer3;

		// Token: 0x0400004C RID: 76
		private global::Janus.Windows.EditControls.UIButton cmdDeletebyLo;

		// Token: 0x0400004D RID: 77
		private global::Janus.Windows.EditControls.UIButton cmdChooseFile;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.DateTimePicker dtpNgayNhap;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000050 RID: 80
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSolo;

		// Token: 0x04000051 RID: 81
		private global::Janus.Windows.EditControls.UIButton cmdThoat;

		// Token: 0x04000052 RID: 82
		private global::Janus.Windows.EditControls.UIButton cmdSentToLis;

		// Token: 0x04000053 RID: 83
		private global::Janus.Windows.EditControls.UIButton cmdImportToHis;

		// Token: 0x04000054 RID: 84
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04000055 RID: 85
		private global::System.Windows.Forms.SplitContainer splitContainer4;

		// Token: 0x04000056 RID: 86
		private global::Janus.Windows.GridEX.EditControls.EditBox txtFilterName;

		// Token: 0x04000057 RID: 87
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000058 RID: 88
		private global::Janus.Windows.GridEX.GridEX grdDanhSachCLS;

		// Token: 0x04000059 RID: 89
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400005A RID: 90
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400005B RID: 91
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x0400005C RID: 92
		private global::Janus.Windows.EditControls.UIButton cmdTaonhom;

		// Token: 0x0400005D RID: 93
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x0400005E RID: 94
		private global::Janus.Windows.GridEX.GridEX grdThongtinChidinh;

		// Token: 0x0400005F RID: 95
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNhomCD;

		// Token: 0x04000060 RID: 96
		private global::System.Windows.Forms.ProgressBar prgBar;

		// Token: 0x04000061 RID: 97
		private global::Janus.Windows.UI.Tab.UITabPage tabLog;

		// Token: 0x04000062 RID: 98
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04000063 RID: 99
		private global::System.Windows.Forms.SplitContainer splitContainer5;

		// Token: 0x04000064 RID: 100
		private global::Janus.Windows.EditControls.UIButton cmdSeachByLo;

		// Token: 0x04000065 RID: 101
		private global::System.Windows.Forms.RichTextBox rtxtLogs;

		// Token: 0x04000066 RID: 102
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip2;

		// Token: 0x04000067 RID: 103
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04000068 RID: 104
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelLog;

		// Token: 0x04000069 RID: 105
		private global::System.Windows.Forms.SplitContainer splitContainer6;

		// Token: 0x0400006A RID: 106
		private global::System.Windows.Forms.SplitContainer splitContainer7;

		// Token: 0x0400006B RID: 107
		private global::Janus.Windows.GridEX.GridEX grdChiDinh;

		// Token: 0x0400006C RID: 108
		private global::Janus.Windows.GridEX.GridEX grdServiceDetail;

		// Token: 0x0400006D RID: 109
		private global::Janus.Windows.EditControls.UIButton cmdInPhieu;

		// Token: 0x0400006E RID: 110
		private global::Janus.Windows.EditControls.UIButton cmdDeleteDichVu;

		// Token: 0x0400006F RID: 111
		private global::Janus.Windows.EditControls.UIButton cmdAddChiDinh;

		// Token: 0x04000070 RID: 112
		private global::System.Windows.Forms.SplitContainer splitContainer8;

		// Token: 0x04000071 RID: 113
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtExamtypeCode;

		// Token: 0x04000072 RID: 114
		private global::Janus.Windows.GridEX.EditControls.MultiColumnCombo cboKieuKham;

		// Token: 0x04000073 RID: 115
		private global::Janus.Windows.EditControls.UIButton cmdAddDvuKCB;

		// Token: 0x04000074 RID: 116
		private global::Janus.Windows.EditControls.UICheckBox chkChiDinhNhanh;

		// Token: 0x04000075 RID: 117
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDKieuKham;

		// Token: 0x04000076 RID: 118
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDPkham;

		// Token: 0x04000077 RID: 119
		private global::Janus.Windows.GridEX.GridEX grdPhongkham;

		// Token: 0x04000078 RID: 120
		private global::Janus.Windows.EditControls.UIButton cmdThemMoiKH;

		// Token: 0x04000079 RID: 121
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtDoanhNghiep;
	}
}
