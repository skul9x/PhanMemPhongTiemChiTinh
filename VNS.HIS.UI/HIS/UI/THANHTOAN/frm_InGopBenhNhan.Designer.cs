namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200011D RID: 285
	public partial class frm_InGopBenhNhan : global::System.Windows.Forms.Form
	{
		// Token: 0x06001E31 RID: 7729 RVA: 0x003B1E80 File Offset: 0x003B0080
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x003B1EB8 File Offset: 0x003B00B8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_InGopBenhNhan));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.radTatCa = new global::System.Windows.Forms.RadioButton();
			this.radNgoaiTru = new global::System.Windows.Forms.RadioButton();
			this.radNoiTru = new global::System.Windows.Forms.RadioButton();
			this.radDaHoaDon = new global::System.Windows.Forms.RadioButton();
			this.radChuaHoaDon = new global::System.Windows.Forms.RadioButton();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.dtDenNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtTuNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTenBN = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtPatient_Code = new global::System.Windows.Forms.TextBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.prgBar = new global::System.Windows.Forms.ProgressBar();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiTabPage2 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.rtxtLogs = new global::System.Windows.Forms.RichTextBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.grpThongTinHoaDon = new global::System.Windows.Forms.GroupBox();
			this.grdHoaDonCapPhat = new global::Janus.Windows.GridEX.GridEX();
			this.pHoaDonDo = new global::System.Windows.Forms.Panel();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtLydo = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.cmdLoadHoaDon = new global::System.Windows.Forms.Button();
			this.label45 = new global::System.Windows.Forms.Label();
			this.label22 = new global::System.Windows.Forms.Label();
			this.txtSerieCuoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSerieDau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSerie = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label44 = new global::System.Windows.Forms.Label();
			this.txtMaQuyen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label43 = new global::System.Windows.Forms.Label();
			this.txtKiHieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label42 = new global::System.Windows.Forms.Label();
			this.txtMauHD = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label41 = new global::System.Windows.Forms.Label();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.groupBox1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.uiTabPage2.SuspendLayout();
			this.panel2.SuspendLayout();
			this.grpThongTinHoaDon.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdHoaDonCapPhat).BeginInit();
			this.pHoaDonDo.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.panel3);
			this.groupBox1.Controls.Add(this.radDaHoaDon);
			this.groupBox1.Controls.Add(this.radChuaHoaDon);
			this.groupBox1.Controls.Add(this.cmdTimKiem);
			this.groupBox1.Controls.Add(this.dtDenNgay);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.dtTuNgay);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.txtTenBN);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.txtPatient_Code);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(977, 73);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Tìm kiếm thông tin ";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(268, 49);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(28, 15);
			this.label7.TabIndex = 16;
			this.label7.Text = "đến";
			this.panel3.Controls.Add(this.radTatCa);
			this.panel3.Controls.Add(this.radNgoaiTru);
			this.panel3.Controls.Add(this.radNoiTru);
			this.panel3.Location = new global::System.Drawing.Point(498, 46);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(255, 26);
			this.panel3.TabIndex = 13;
			this.radTatCa.AutoSize = true;
			this.radTatCa.Checked = true;
			this.radTatCa.Location = new global::System.Drawing.Point(3, 4);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(58, 19);
			this.radTatCa.TabIndex = 12;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.radTatCa.UseVisualStyleBackColor = true;
			this.radNgoaiTru.AutoSize = true;
			this.radNgoaiTru.Location = new global::System.Drawing.Point(81, 4);
			this.radNgoaiTru.Name = "radNgoaiTru";
			this.radNgoaiTru.Size = new global::System.Drawing.Size(75, 19);
			this.radNgoaiTru.TabIndex = 11;
			this.radNgoaiTru.Text = "Ngoại trú";
			this.radNgoaiTru.UseVisualStyleBackColor = true;
			this.radNoiTru.AutoSize = true;
			this.radNoiTru.Location = new global::System.Drawing.Point(174, 4);
			this.radNoiTru.Name = "radNoiTru";
			this.radNoiTru.Size = new global::System.Drawing.Size(61, 19);
			this.radNoiTru.TabIndex = 10;
			this.radNoiTru.Text = "Nội trú";
			this.radNoiTru.UseVisualStyleBackColor = true;
			this.radDaHoaDon.AutoSize = true;
			this.radDaHoaDon.Location = new global::System.Drawing.Point(620, 21);
			this.radDaHoaDon.Name = "radDaHoaDon";
			this.radDaHoaDon.Size = new global::System.Drawing.Size(113, 19);
			this.radDaHoaDon.TabIndex = 9;
			this.radDaHoaDon.Text = "Đã hóa đơn gộp";
			this.radDaHoaDon.UseVisualStyleBackColor = true;
			this.radChuaHoaDon.AutoSize = true;
			this.radChuaHoaDon.Checked = true;
			this.radChuaHoaDon.Location = new global::System.Drawing.Point(501, 21);
			this.radChuaHoaDon.Name = "radChuaHoaDon";
			this.radChuaHoaDon.Size = new global::System.Drawing.Size(102, 19);
			this.radChuaHoaDon.TabIndex = 8;
			this.radChuaHoaDon.TabStop = true;
			this.radChuaHoaDon.Text = "Chưa hóa đơn";
			this.radChuaHoaDon.UseVisualStyleBackColor = true;
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(824, 24);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(110, 42);
			this.cmdTimKiem.TabIndex = 7;
			this.cmdTimKiem.Text = "Tìm kiếm(F3)";
			this.cmdTimKiem.Click += new global::System.EventHandler(this.cmdTimKiem_Click);
			this.dtDenNgay.CustomFormat = "dd/MM/yyyy";
			this.dtDenNgay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtDenNgay.DropDownCalendar.Name = "";
			this.dtDenNgay.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtDenNgay.Location = new global::System.Drawing.Point(314, 46);
			this.dtDenNgay.Name = "dtDenNgay";
			this.dtDenNgay.ShowUpDown = true;
			this.dtDenNgay.Size = new global::System.Drawing.Size(162, 21);
			this.dtDenNgay.TabIndex = 6;
			this.dtDenNgay.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 46);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(50, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Từ ngày";
			this.dtTuNgay.CustomFormat = "dd/MM/yyyy";
			this.dtTuNgay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtTuNgay.DropDownCalendar.Name = "";
			this.dtTuNgay.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtTuNgay.Location = new global::System.Drawing.Point(97, 46);
			this.dtTuNgay.Name = "dtTuNgay";
			this.dtTuNgay.ShowUpDown = true;
			this.dtTuNgay.Size = new global::System.Drawing.Size(145, 21);
			this.dtTuNgay.TabIndex = 4;
			this.dtTuNgay.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(258, 19);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(48, 15);
			this.label2.TabIndex = 3;
			this.label2.Text = "Tên BN";
			this.txtTenBN.Location = new global::System.Drawing.Point(314, 18);
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.Size = new global::System.Drawing.Size(162, 21);
			this.txtTenBN.TabIndex = 2;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 19);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(79, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã lần khám";
			this.txtPatient_Code.Location = new global::System.Drawing.Point(97, 19);
			this.txtPatient_Code.Name = "txtPatient_Code";
			this.txtPatient_Code.Size = new global::System.Drawing.Size(145, 21);
			this.txtPatient_Code.TabIndex = 0;
			this.txtPatient_Code.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtPatient_Code_KeyDown);
			this.panel1.Controls.Add(this.prgBar);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 73);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(977, 20);
			this.panel1.TabIndex = 1;
			this.prgBar.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.prgBar.Location = new global::System.Drawing.Point(0, 0);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new global::System.Drawing.Size(977, 20);
			this.prgBar.TabIndex = 20;
			this.prgBar.Visible = false;
			this.groupBox2.Controls.Add(this.uiTab1);
			this.groupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox2.Location = new global::System.Drawing.Point(0, 223);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(977, 403);
			this.groupBox2.TabIndex = 2;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Thông tin hóa đơn";
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTab1.Location = new global::System.Drawing.Point(3, 17);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(971, 383);
			this.uiTab1.TabIndex = 0;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1,
				this.uiTabPage2
			});
			this.uiTab1.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage1.Controls.Add(this.grdList);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(969, 359);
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
			this.grdList.Size = new global::System.Drawing.Size(969, 359);
			this.grdList.TabIndex = 3;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiTabPage2.Controls.Add(this.rtxtLogs);
			this.uiTabPage2.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage2.Name = "uiTabPage2";
			this.uiTabPage2.Size = new global::System.Drawing.Size(969, 359);
			this.uiTabPage2.TabStop = true;
			this.uiTabPage2.Text = "Log";
			this.rtxtLogs.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtxtLogs.Location = new global::System.Drawing.Point(0, 0);
			this.rtxtLogs.Name = "rtxtLogs";
			this.rtxtLogs.Size = new global::System.Drawing.Size(969, 359);
			this.rtxtLogs.TabIndex = 0;
			this.rtxtLogs.Text = "";
			this.panel2.Controls.Add(this.cmdSave);
			this.panel2.Controls.Add(this.cmdExit);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(0, 626);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(977, 43);
			this.panel2.TabIndex = 3;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Location = new global::System.Drawing.Point(315, 3);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(161, 36);
			this.cmdSave.TabIndex = 9;
			this.cmdSave.Text = "Cập nhập hóa đơn";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Location = new global::System.Drawing.Point(482, 4);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(161, 36);
			this.cmdExit.TabIndex = 8;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.grpThongTinHoaDon.Controls.Add(this.grdHoaDonCapPhat);
			this.grpThongTinHoaDon.Controls.Add(this.pHoaDonDo);
			this.grpThongTinHoaDon.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpThongTinHoaDon.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grpThongTinHoaDon.Location = new global::System.Drawing.Point(0, 93);
			this.grpThongTinHoaDon.Name = "grpThongTinHoaDon";
			this.grpThongTinHoaDon.Size = new global::System.Drawing.Size(977, 130);
			this.grpThongTinHoaDon.TabIndex = 5;
			this.grpThongTinHoaDon.TabStop = false;
			this.grpThongTinHoaDon.Text = "Thông tin hóa đơn";
			this.grdHoaDonCapPhat.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdHoaDonCapPhat.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdHoaDonCapPhat_DesignTimeLayout.LayoutString");
			this.grdHoaDonCapPhat.DesignTimeLayout = gridEXLayout2;
			this.grdHoaDonCapPhat.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdHoaDonCapPhat.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdHoaDonCapPhat.GridLines = global::Janus.Windows.GridEX.GridLines.Default;
			this.grdHoaDonCapPhat.GroupByBoxVisible = false;
			this.grdHoaDonCapPhat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdHoaDonCapPhat.Location = new global::System.Drawing.Point(597, 17);
			this.grdHoaDonCapPhat.Name = "grdHoaDonCapPhat";
			this.grdHoaDonCapPhat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdHoaDonCapPhat.Size = new global::System.Drawing.Size(377, 110);
			this.grdHoaDonCapPhat.TabIndex = 514;
			this.grdHoaDonCapPhat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdHoaDonCapPhat.SelectionChanged += new global::System.EventHandler(this.grdHoaDonCapPhat_SelectionChanged);
			this.pHoaDonDo.Controls.Add(this.label4);
			this.pHoaDonDo.Controls.Add(this.txtLydo);
			this.pHoaDonDo.Controls.Add(this.cmdLoadHoaDon);
			this.pHoaDonDo.Controls.Add(this.label45);
			this.pHoaDonDo.Controls.Add(this.label22);
			this.pHoaDonDo.Controls.Add(this.txtSerieCuoi);
			this.pHoaDonDo.Controls.Add(this.txtSerieDau);
			this.pHoaDonDo.Controls.Add(this.txtSerie);
			this.pHoaDonDo.Controls.Add(this.label44);
			this.pHoaDonDo.Controls.Add(this.txtMaQuyen);
			this.pHoaDonDo.Controls.Add(this.label43);
			this.pHoaDonDo.Controls.Add(this.txtKiHieu);
			this.pHoaDonDo.Controls.Add(this.label42);
			this.pHoaDonDo.Controls.Add(this.txtMauHD);
			this.pHoaDonDo.Controls.Add(this.label41);
			this.pHoaDonDo.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pHoaDonDo.Location = new global::System.Drawing.Point(3, 17);
			this.pHoaDonDo.Name = "pHoaDonDo";
			this.pHoaDonDo.Size = new global::System.Drawing.Size(594, 110);
			this.pHoaDonDo.TabIndex = 513;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(44, 85);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(36, 15);
			this.label4.TabIndex = 516;
			this.label4.Text = "Lý do";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLydo._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLydo._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydo._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLydo.AddValues = false;
			this.txtLydo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtLydo.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydo.AutoCompleteList");
			this.txtLydo.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydo.CaseSensitive = false;
			this.txtLydo.CompareNoID = true;
			this.txtLydo.DefaultCode = "\"\"";
			this.txtLydo.DefaultID = "-1";
			this.txtLydo.Drug_ID = null;
			this.txtLydo.ExtraWidth = 0;
			this.txtLydo.FillValueAfterSelect = false;
			this.txtLydo.LOAI_DANHMUC = "LYDO_GOPHOADON";
			this.txtLydo.Location = new global::System.Drawing.Point(86, 82);
			this.txtLydo.MaxHeight = 300;
			this.txtLydo.MinTypedCharacters = 2;
			this.txtLydo.MyCode = "-1";
			this.txtLydo.MyID = "-1";
			this.txtLydo.Name = "txtLydo";
			this.txtLydo.RaiseEvent = false;
			this.txtLydo.RaiseEventEnter = false;
			this.txtLydo.RaiseEventEnterWhenEmpty = false;
			this.txtLydo.SelectedIndex = -1;
			this.txtLydo.Size = new global::System.Drawing.Size(403, 21);
			this.txtLydo.splitChar = '@';
			this.txtLydo.splitCharIDAndCode = '#';
			this.txtLydo.TabIndex = 515;
			this.txtLydo.TakeCode = false;
			this.txtLydo.txtMyCode = null;
			this.txtLydo.txtMyCode_Edit = null;
			this.txtLydo.txtMyID = null;
			this.txtLydo.txtMyID_Edit = null;
			this.txtLydo.txtMyName = null;
			this.txtLydo.txtMyName_Edit = null;
			this.txtLydo.txtNext = null;
			this.cmdLoadHoaDon.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdLoadHoaDon.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdLoadHoaDon.Location = new global::System.Drawing.Point(495, 27);
			this.cmdLoadHoaDon.Name = "cmdLoadHoaDon";
			this.cmdLoadHoaDon.Size = new global::System.Drawing.Size(95, 29);
			this.cmdLoadHoaDon.TabIndex = 514;
			this.cmdLoadHoaDon.Text = "Lấy hóa đơn";
			this.cmdLoadHoaDon.UseVisualStyleBackColor = false;
			this.cmdLoadHoaDon.Click += new global::System.EventHandler(this.cmdLoadHoaDon_Click);
			this.label45.AutoSize = true;
			this.label45.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label45.Location = new global::System.Drawing.Point(267, 33);
			this.label45.Name = "label45";
			this.label45.Size = new global::System.Drawing.Size(64, 15);
			this.label45.TabIndex = 63;
			this.label45.Text = "Serie Cuối";
			this.label22.AutoSize = true;
			this.label22.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(269, 10);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(62, 15);
			this.label22.TabIndex = 62;
			this.label22.Text = "Serie Đầu";
			this.txtSerieCuoi.Location = new global::System.Drawing.Point(334, 30);
			this.txtSerieCuoi.Name = "txtSerieCuoi";
			this.txtSerieCuoi.ReadOnly = true;
			this.txtSerieCuoi.Size = new global::System.Drawing.Size(155, 21);
			this.txtSerieCuoi.TabIndex = 61;
			this.txtSerieCuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerieDau.Location = new global::System.Drawing.Point(334, 6);
			this.txtSerieDau.Name = "txtSerieDau";
			this.txtSerieDau.ReadOnly = true;
			this.txtSerieDau.Size = new global::System.Drawing.Size(155, 21);
			this.txtSerieDau.TabIndex = 60;
			this.txtSerieDau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerie.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtSerie.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie.Location = new global::System.Drawing.Point(334, 54);
			this.txtSerie.Name = "txtSerie";
			this.txtSerie.ReadOnly = true;
			this.txtSerie.Size = new global::System.Drawing.Size(155, 26);
			this.txtSerie.TabIndex = 59;
			this.txtSerie.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSerie.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label44.AutoSize = true;
			this.label44.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label44.Location = new global::System.Drawing.Point(249, 60);
			this.label44.Name = "label44";
			this.label44.Size = new global::System.Drawing.Size(82, 13);
			this.label44.TabIndex = 58;
			this.label44.Text = "Serie hiện tại";
			this.txtMaQuyen.Location = new global::System.Drawing.Point(86, 54);
			this.txtMaQuyen.Name = "txtMaQuyen";
			this.txtMaQuyen.ReadOnly = true;
			this.txtMaQuyen.Size = new global::System.Drawing.Size(155, 21);
			this.txtMaQuyen.TabIndex = 57;
			this.txtMaQuyen.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label43.AutoSize = true;
			this.label43.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label43.Location = new global::System.Drawing.Point(22, 57);
			this.label43.Name = "label43";
			this.label43.Size = new global::System.Drawing.Size(61, 15);
			this.label43.TabIndex = 56;
			this.label43.Text = "Mã quyển";
			this.txtKiHieu.Location = new global::System.Drawing.Point(86, 30);
			this.txtKiHieu.Name = "txtKiHieu";
			this.txtKiHieu.ReadOnly = true;
			this.txtKiHieu.Size = new global::System.Drawing.Size(155, 21);
			this.txtKiHieu.TabIndex = 55;
			this.txtKiHieu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label42.AutoSize = true;
			this.label42.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label42.Location = new global::System.Drawing.Point(36, 33);
			this.label42.Name = "label42";
			this.label42.Size = new global::System.Drawing.Size(47, 15);
			this.label42.TabIndex = 54;
			this.label42.Text = "Ký hiệu";
			this.txtMauHD.Location = new global::System.Drawing.Point(86, 6);
			this.txtMauHD.Name = "txtMauHD";
			this.txtMauHD.ReadOnly = true;
			this.txtMauHD.Size = new global::System.Drawing.Size(155, 21);
			this.txtMauHD.TabIndex = 53;
			this.txtMauHD.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label41.AutoSize = true;
			this.label41.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label41.Location = new global::System.Drawing.Point(3, 9);
			this.label41.Name = "label41";
			this.label41.Size = new global::System.Drawing.Size(80, 15);
			this.label41.TabIndex = 52;
			this.label41.Text = "Mẫu hóa đơn";
			this.errorProvider1.ContainerControl = this;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(977, 669);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.grpThongTinHoaDon);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.groupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_InGopBenhNhan";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chức năng in gộp hóa đơn nhiều bệnh nhân";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_InGopBenhNhan_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_InGopBenhNhan_KeyDown);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.uiTabPage2.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.grpThongTinHoaDon.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdHoaDonCapPhat).EndInit();
			this.pHoaDonDo.ResumeLayout(false);
			this.pHoaDonDo.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400310C RID: 12556
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400310D RID: 12557
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400310E RID: 12558
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtDenNgay;

		// Token: 0x0400310F RID: 12559
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04003110 RID: 12560
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtTuNgay;

		// Token: 0x04003111 RID: 12561
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04003112 RID: 12562
		private global::System.Windows.Forms.TextBox txtTenBN;

		// Token: 0x04003113 RID: 12563
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04003114 RID: 12564
		private global::System.Windows.Forms.TextBox txtPatient_Code;

		// Token: 0x04003115 RID: 12565
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x04003116 RID: 12566
		private global::System.Windows.Forms.RadioButton radDaHoaDon;

		// Token: 0x04003117 RID: 12567
		private global::System.Windows.Forms.RadioButton radChuaHoaDon;

		// Token: 0x04003118 RID: 12568
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04003119 RID: 12569
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x0400311A RID: 12570
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400311B RID: 12571
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400311C RID: 12572
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400311D RID: 12573
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x0400311E RID: 12574
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x0400311F RID: 12575
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage2;

		// Token: 0x04003120 RID: 12576
		private global::System.Windows.Forms.RichTextBox rtxtLogs;

		// Token: 0x04003121 RID: 12577
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04003122 RID: 12578
		private global::System.Windows.Forms.RadioButton radTatCa;

		// Token: 0x04003123 RID: 12579
		private global::System.Windows.Forms.RadioButton radNgoaiTru;

		// Token: 0x04003124 RID: 12580
		private global::System.Windows.Forms.RadioButton radNoiTru;

		// Token: 0x04003125 RID: 12581
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04003126 RID: 12582
		private global::System.Windows.Forms.GroupBox grpThongTinHoaDon;

		// Token: 0x04003127 RID: 12583
		private global::System.Windows.Forms.Panel pHoaDonDo;

		// Token: 0x04003128 RID: 12584
		private global::System.Windows.Forms.Label label45;

		// Token: 0x04003129 RID: 12585
		private global::System.Windows.Forms.Label label22;

		// Token: 0x0400312A RID: 12586
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieCuoi;

		// Token: 0x0400312B RID: 12587
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerieDau;

		// Token: 0x0400312C RID: 12588
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerie;

		// Token: 0x0400312D RID: 12589
		private global::System.Windows.Forms.Label label44;

		// Token: 0x0400312E RID: 12590
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaQuyen;

		// Token: 0x0400312F RID: 12591
		private global::System.Windows.Forms.Label label43;

		// Token: 0x04003130 RID: 12592
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKiHieu;

		// Token: 0x04003131 RID: 12593
		private global::System.Windows.Forms.Label label42;

		// Token: 0x04003132 RID: 12594
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMauHD;

		// Token: 0x04003133 RID: 12595
		private global::System.Windows.Forms.Label label41;

		// Token: 0x04003134 RID: 12596
		private global::Janus.Windows.GridEX.GridEX grdHoaDonCapPhat;

		// Token: 0x04003135 RID: 12597
		private global::System.Windows.Forms.Button cmdLoadHoaDon;

		// Token: 0x04003136 RID: 12598
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04003137 RID: 12599
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04003138 RID: 12600
		private global::System.Windows.Forms.ProgressBar prgBar;

		// Token: 0x04003139 RID: 12601
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydo;

		// Token: 0x0400313A RID: 12602
		private global::System.Windows.Forms.Label label4;
	}
}
