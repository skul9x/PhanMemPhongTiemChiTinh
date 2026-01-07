namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x0200002F RID: 47
	public partial class frm_baocao_nhapkho_chitiet : global::System.Windows.Forms.Form
	{
		// Token: 0x06000310 RID: 784 RVA: 0x00060660 File Offset: 0x0005E860
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00060698 File Offset: 0x0005E898
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_nhapkho_chitiet));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtNhacungcap = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label7 = new global::System.Windows.Forms.Label();
			this.chkKieungaytimkiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.rdoChuaXacNhan = new global::System.Windows.Forms.RadioButton();
			this.rdoDaXacNhan = new global::System.Windows.Forms.RadioButton();
			this.rdoTatCa = new global::System.Windows.Forms.RadioButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.txtKho = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(739, 66);
			this.panel1.TabIndex = 0;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BC_NHAPKHOCHITIET";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt: Ctrl+P=In, Ctrl+S(Hoặc F3)=Tìm kiếm, ESC=Thoát...";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(739, 54);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO NHẬP KHO CHI TIẾT";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Controls.Add(this.txtKho);
			this.uiGroupBox1.Controls.Add(this.txtNhacungcap);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.chkKieungaytimkiem);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.rdoChuaXacNhan);
			this.uiGroupBox1.Controls.Add(this.rdoDaXacNhan);
			this.uiGroupBox1.Controls.Add(this.rdoTatCa);
			this.uiGroupBox1.Controls.Add(this.grdList);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboKho);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 66);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(739, 453);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Thông tin báo cáo";
			this.txtNhacungcap._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNhacungcap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhacungcap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhacungcap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhacungcap.AutoCompleteList");
			this.txtNhacungcap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhacungcap.CaseSensitive = false;
			this.txtNhacungcap.CompareNoID = true;
			this.txtNhacungcap.DefaultCode = "-1";
			this.txtNhacungcap.DefaultID = "-1";
			this.txtNhacungcap.Drug_ID = null;
			this.txtNhacungcap.ExtraWidth = 0;
			this.txtNhacungcap.FillValueAfterSelect = false;
			this.txtNhacungcap.LOAI_DANHMUC = "NHACUNGCAP";
			this.txtNhacungcap.Location = new global::System.Drawing.Point(133, 79);
			this.txtNhacungcap.MaxHeight = 300;
			this.txtNhacungcap.MinTypedCharacters = 2;
			this.txtNhacungcap.MyCode = "-1";
			this.txtNhacungcap.MyID = "-1";
			this.txtNhacungcap.Name = "txtNhacungcap";
			this.txtNhacungcap.RaiseEvent = false;
			this.txtNhacungcap.RaiseEventEnter = false;
			this.txtNhacungcap.RaiseEventEnterWhenEmpty = false;
			this.txtNhacungcap.SelectedIndex = -1;
			this.txtNhacungcap.Size = new global::System.Drawing.Size(546, 21);
			this.txtNhacungcap.splitChar = '@';
			this.txtNhacungcap.splitCharIDAndCode = '#';
			this.txtNhacungcap.TabIndex = 2;
			this.txtNhacungcap.TakeCode = false;
			this.txtNhacungcap.txtMyCode = null;
			this.txtNhacungcap.txtMyCode_Edit = null;
			this.txtNhacungcap.txtMyID = null;
			this.txtNhacungcap.txtMyID_Edit = null;
			this.txtNhacungcap.txtMyName = null;
			this.txtNhacungcap.txtMyName_Edit = null;
			this.txtNhacungcap.txtNext = null;
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(28, 78);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(100, 20);
			this.label7.TabIndex = 71;
			this.label7.Text = "Nhà cung cấp";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkKieungaytimkiem.Location = new global::System.Drawing.Point(531, 106);
			this.chkKieungaytimkiem.Name = "chkKieungaytimkiem";
			this.chkKieungaytimkiem.Size = new global::System.Drawing.Size(169, 23);
			this.chkKieungaytimkiem.TabIndex = 5;
			this.chkKieungaytimkiem.TabStop = false;
			this.chkKieungaytimkiem.Text = "Tìm theo ngày xác nhận?";
			this.toolTip1.SetToolTip(this.chkKieungaytimkiem, "Nếu bỏ chọn thì là tìm theo ngày lập");
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(39, 138);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(88, 15);
			this.label4.TabIndex = 40;
			this.label4.Text = "Trạng thái:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtthuoc._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.AllowedSelectPrice = false;
			this.txtthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 0;
			this.txtthuoc.ExtraWidth_Pre = 0;
			this.txtthuoc.FillValueAfterSelect = true;
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(133, 55);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.MyText = "";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(546, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 1;
			this.txtthuoc.TakeCode = false;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label6.Location = new global::System.Drawing.Point(39, 58);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(88, 15);
			this.label6.TabIndex = 39;
			this.label6.Text = "Tên thuốc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(279, 108);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(57, 15);
			this.label2.TabIndex = 13;
			this.label2.Text = "đến ngày";
			this.rdoChuaXacNhan.AutoSize = true;
			this.rdoChuaXacNhan.Location = new global::System.Drawing.Point(417, 137);
			this.rdoChuaXacNhan.Name = "rdoChuaXacNhan";
			this.rdoChuaXacNhan.Size = new global::System.Drawing.Size(108, 19);
			this.rdoChuaXacNhan.TabIndex = 8;
			this.rdoChuaXacNhan.TabStop = true;
			this.rdoChuaXacNhan.Text = "Chưa xác nhận";
			this.rdoChuaXacNhan.UseVisualStyleBackColor = true;
			this.rdoDaXacNhan.AutoSize = true;
			this.rdoDaXacNhan.Location = new global::System.Drawing.Point(225, 137);
			this.rdoDaXacNhan.Name = "rdoDaXacNhan";
			this.rdoDaXacNhan.Size = new global::System.Drawing.Size(147, 19);
			this.rdoDaXacNhan.TabIndex = 7;
			this.rdoDaXacNhan.TabStop = true;
			this.rdoDaXacNhan.Text = "Đã xác nhận nhập kho";
			this.rdoDaXacNhan.UseVisualStyleBackColor = true;
			this.rdoTatCa.AutoSize = true;
			this.rdoTatCa.Checked = true;
			this.rdoTatCa.Location = new global::System.Drawing.Point(133, 136);
			this.rdoTatCa.Name = "rdoTatCa";
			this.rdoTatCa.Size = new global::System.Drawing.Size(58, 19);
			this.rdoTatCa.TabIndex = 6;
			this.rdoTatCa.TabStop = true;
			this.rdoTatCa.Text = "Tất cả";
			this.rdoTatCa.UseVisualStyleBackColor = true;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(8, 174);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(725, 273);
			this.grdList.TabIndex = 12;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label3.Location = new global::System.Drawing.Point(39, 33);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(88, 15);
			this.label3.TabIndex = 8;
			this.label3.Text = "Chọn kho";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKho.Location = new global::System.Drawing.Point(694, 29);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(20, 21);
			this.cboKho.TabIndex = 0;
			this.cboKho.Text = "Kho";
			this.cboKho.Visible = false;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(345, 106);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(180, 21);
			this.dtToDate.TabIndex = 4;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 15, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(133, 106);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(140, 21);
			this.dtFromDate.TabIndex = 3;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 15, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(42, 106);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(92, 23);
			this.chkByDate.TabIndex = 3;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Từ ngày:";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(603, 525);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(130, 32);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "Thoát chức năng";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdBaoCao.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdBaoCao.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdBaoCao.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBaoCao.Image");
			this.cmdBaoCao.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdBaoCao.Location = new global::System.Drawing.Point(467, 525);
			this.cmdBaoCao.Name = "cmdBaoCao";
			this.cmdBaoCao.Size = new global::System.Drawing.Size(130, 32);
			this.cmdBaoCao.TabIndex = 9;
			this.cmdBaoCao.Text = "In báo cáo";
			this.cmdBaoCao.Click += new global::System.EventHandler(this.cmdBaoCao_Click);
			this.dtNgayIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayIn.Location = new global::System.Drawing.Point(59, 536);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(134, 21);
			this.dtNgayIn.TabIndex = 13;
			this.dtNgayIn.Value = new global::System.DateTime(2014, 9, 15, 0, 0, 0, 0);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.Location = new global::System.Drawing.Point(5, 538);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(48, 15);
			this.label1.TabIndex = 0;
			this.label1.Text = "Ngày in";
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(331, 527);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(130, 30);
			this.cmdExportToExcel.TabIndex = 10;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.gridEXExporter1.GridEX = this.grdList;
			this.printDialog1.UseEXDialog = true;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.txtKho._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKho._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKho._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKho.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKho.AutoCompleteList");
			this.txtKho.CaseSensitive = false;
			this.txtKho.CompareNoID = true;
			this.txtKho.DefaultCode = "-1";
			this.txtKho.DefaultID = "-1";
			this.txtKho.Drug_ID = null;
			this.txtKho.ExtraWidth = 0;
			this.txtKho.FillValueAfterSelect = false;
			this.txtKho.Location = new global::System.Drawing.Point(133, 31);
			this.txtKho.MaxHeight = 250;
			this.txtKho.MinTypedCharacters = 2;
			this.txtKho.MyCode = "-1";
			this.txtKho.MyID = "-1";
			this.txtKho.MyText = "";
			this.txtKho.Name = "txtKho";
			this.txtKho.RaiseEvent = false;
			this.txtKho.RaiseEventEnter = false;
			this.txtKho.RaiseEventEnterWhenEmpty = false;
			this.txtKho.SelectedIndex = -1;
			this.txtKho.Size = new global::System.Drawing.Size(546, 21);
			this.txtKho.splitChar = '@';
			this.txtKho.splitCharIDAndCode = '#';
			this.txtKho.TabIndex = 125;
			this.txtKho.TakeCode = false;
			this.txtKho.txtMyCode = null;
			this.txtKho.txtMyCode_Edit = null;
			this.txtKho.txtMyID = null;
			this.txtKho.txtMyID_Edit = null;
			this.txtKho.txtMyName = null;
			this.txtKho.txtMyName_Edit = null;
			this.txtKho.txtNext = null;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(739, 569);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.dtNgayIn);
			base.Controls.Add(this.cmdBaoCao);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_nhapkho_chitiet";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo nhập kho chi tiết";
			base.Load += new global::System.EventHandler(this.frm_baocao_nhapkho_chitiet_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_nhapkho_chitiet_KeyDown);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000551 RID: 1361
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000552 RID: 1362
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000553 RID: 1363
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000554 RID: 1364
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000555 RID: 1365
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x04000556 RID: 1366
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x04000557 RID: 1367
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000558 RID: 1368
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000559 RID: 1369
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x0400055A RID: 1370
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400055B RID: 1371
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400055C RID: 1372
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x0400055D RID: 1373
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400055E RID: 1374
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x0400055F RID: 1375
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000560 RID: 1376
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000561 RID: 1377
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000562 RID: 1378
		private global::System.Windows.Forms.RadioButton rdoChuaXacNhan;

		// Token: 0x04000563 RID: 1379
		private global::System.Windows.Forms.RadioButton rdoDaXacNhan;

		// Token: 0x04000564 RID: 1380
		private global::System.Windows.Forms.RadioButton rdoTatCa;

		// Token: 0x04000565 RID: 1381
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000566 RID: 1382
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000567 RID: 1383
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000568 RID: 1384
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x04000569 RID: 1385
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400056A RID: 1386
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400056B RID: 1387
		private global::Janus.Windows.EditControls.UICheckBox chkKieungaytimkiem;

		// Token: 0x0400056C RID: 1388
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhacungcap;

		// Token: 0x0400056D RID: 1389
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400056E RID: 1390
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKho;
	}
}
