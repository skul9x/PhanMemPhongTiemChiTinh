namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000031 RID: 49
	public partial class frm_baocao_tonthuoc_trongkho : global::System.Windows.Forms.Form
	{
		// Token: 0x0600032A RID: 810 RVA: 0x00064A40 File Offset: 0x00062C40
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00064A78 File Offset: 0x00062C78
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_tonthuoc_trongkho));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.chkInbienbankiemke = new global::System.Windows.Forms.CheckBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.nmrSongay = new global::System.Windows.Forms.NumericUpDown();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtDrugID = new global::System.Windows.Forms.TextBox();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.label11 = new global::System.Windows.Forms.Label();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.radDaHetHan = new global::System.Windows.Forms.RadioButton();
			this.radChuaHetHan = new global::System.Windows.Forms.RadioButton();
			this.radTatCa = new global::System.Windows.Forms.RadioButton();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboKhoThuoc = new global::Janus.Windows.GridEX.EditControls.CheckedComboBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrSongay).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.groupBox1.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.groupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.groupBox2.Controls.Add(this.chkInbienbankiemke);
			this.groupBox2.Controls.Add(this.label4);
			this.groupBox2.Controls.Add(this.txtLoaithuoc);
			this.groupBox2.Controls.Add(this.label2);
			this.groupBox2.Controls.Add(this.nmrSongay);
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Controls.Add(this.txtDrugID);
			this.groupBox2.Controls.Add(this.txtthuoc);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.grdList);
			this.groupBox2.Controls.Add(this.radDaHetHan);
			this.groupBox2.Controls.Add(this.radChuaHetHan);
			this.groupBox2.Controls.Add(this.radTatCa);
			this.groupBox2.Controls.Add(this.label8);
			this.groupBox2.Controls.Add(this.cboKhoThuoc);
			this.groupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.groupBox2.Location = new global::System.Drawing.Point(0, 73);
			this.groupBox2.Margin = new global::System.Windows.Forms.Padding(0);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new global::System.Windows.Forms.Padding(0);
			this.groupBox2.Size = new global::System.Drawing.Size(781, 430);
			this.groupBox2.TabIndex = 42;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Thông tin tìm kiếm";
			this.chkInbienbankiemke.AutoSize = true;
			this.chkInbienbankiemke.Location = new global::System.Drawing.Point(128, 123);
			this.chkInbienbankiemke.Name = "chkInbienbankiemke";
			this.chkInbienbankiemke.Size = new global::System.Drawing.Size(264, 19);
			this.chkInbienbankiemke.TabIndex = 7;
			this.chkInbienbankiemke.Text = "In biên bản kiểm kê thuốc (MS: 11D/BV-01)?";
			this.chkInbienbankiemke.UseVisualStyleBackColor = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label4.Location = new global::System.Drawing.Point(5, 44);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(119, 18);
			this.label4.TabIndex = 119;
			this.label4.Text = "Nhóm thuốc";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoaithuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtLoaithuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaithuoc.AutoCompleteList");
			this.txtLoaithuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaithuoc.CaseSensitive = false;
			this.txtLoaithuoc.CompareNoID = true;
			this.txtLoaithuoc.DefaultCode = "-1";
			this.txtLoaithuoc.DefaultID = "-1";
			this.txtLoaithuoc.Drug_ID = null;
			this.txtLoaithuoc.ExtraWidth = 100;
			this.txtLoaithuoc.FillValueAfterSelect = false;
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(128, 41);
			this.txtLoaithuoc.MaxHeight = 300;
			this.txtLoaithuoc.MinTypedCharacters = 2;
			this.txtLoaithuoc.MyCode = "-1";
			this.txtLoaithuoc.MyID = "-1";
			this.txtLoaithuoc.Name = "txtLoaithuoc";
			this.txtLoaithuoc.RaiseEvent = true;
			this.txtLoaithuoc.RaiseEventEnter = true;
			this.txtLoaithuoc.RaiseEventEnterWhenEmpty = true;
			this.txtLoaithuoc.SelectedIndex = -1;
			this.txtLoaithuoc.Size = new global::System.Drawing.Size(589, 21);
			this.txtLoaithuoc.splitChar = '@';
			this.txtLoaithuoc.splitCharIDAndCode = '#';
			this.txtLoaithuoc.TabIndex = 1;
			this.txtLoaithuoc.TakeCode = false;
			this.txtLoaithuoc.txtMyCode = null;
			this.txtLoaithuoc.txtMyCode_Edit = null;
			this.txtLoaithuoc.txtMyID = null;
			this.txtLoaithuoc.txtMyID_Edit = null;
			this.txtLoaithuoc.txtMyName = null;
			this.txtLoaithuoc.txtMyName_Edit = null;
			this.txtLoaithuoc.txtNext = null;
			this.label2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.Location = new global::System.Drawing.Point(722, 95);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(43, 18);
			this.label2.TabIndex = 117;
			this.label2.Text = "(ngày)";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.nmrSongay.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.nmrSongay.Location = new global::System.Drawing.Point(649, 95);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.nmrSongay;
			int[] array = new int[4];
			array[0] = 1000;
			numericUpDown.Maximum = new decimal(array);
			this.nmrSongay.Name = "nmrSongay";
			this.nmrSongay.Size = new global::System.Drawing.Size(67, 21);
			this.nmrSongay.TabIndex = 6;
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nmrSongay;
			array = new int[4];
			array[0] = 30;
			numericUpDown2.Value = new decimal(array);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.Location = new global::System.Drawing.Point(491, 96);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(152, 18);
			this.label1.TabIndex = 115;
			this.label1.Text = "Cảnh báo hết hạn trước:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDrugID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrugID.Location = new global::System.Drawing.Point(723, 45);
			this.txtDrugID.Name = "txtDrugID";
			this.txtDrugID.Size = new global::System.Drawing.Size(21, 21);
			this.txtDrugID.TabIndex = 114;
			this.txtDrugID.Text = "-1";
			this.txtDrugID.Visible = false;
			this.txtthuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 0;
			this.txtthuoc.FillValueAfterSelect = true;
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(128, 68);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(589, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 2;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = this.txtDrugID;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label11.Location = new global::System.Drawing.Point(4, 71);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(119, 18);
			this.label11.TabIndex = 48;
			this.label11.Text = "Tên thuốc:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.AlternatingColors = true;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdList.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.grdList.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(7, 157);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(771, 268);
			this.grdList.TabIndex = 11;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdList.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.radDaHetHan.AutoSize = true;
			this.radDaHetHan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.radDaHetHan.Location = new global::System.Drawing.Point(298, 98);
			this.radDaHetHan.Name = "radDaHetHan";
			this.radDaHetHan.Size = new global::System.Drawing.Size(85, 19);
			this.radDaHetHan.TabIndex = 5;
			this.radDaHetHan.TabStop = true;
			this.radDaHetHan.Text = "Đã hết hạn";
			this.radDaHetHan.UseVisualStyleBackColor = true;
			this.radChuaHetHan.AutoSize = true;
			this.radChuaHetHan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.radChuaHetHan.Location = new global::System.Drawing.Point(192, 98);
			this.radChuaHetHan.Name = "radChuaHetHan";
			this.radChuaHetHan.Size = new global::System.Drawing.Size(100, 19);
			this.radChuaHetHan.TabIndex = 4;
			this.radChuaHetHan.TabStop = true;
			this.radChuaHetHan.Text = "Chưa hết hạn";
			this.radChuaHetHan.UseVisualStyleBackColor = true;
			this.radTatCa.AutoSize = true;
			this.radTatCa.Checked = true;
			this.radTatCa.Font = new global::System.Drawing.Font("Arial", 9f);
			this.radTatCa.Location = new global::System.Drawing.Point(128, 98);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(58, 19);
			this.radTatCa.TabIndex = 3;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.radTatCa.UseVisualStyleBackColor = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label8.Location = new global::System.Drawing.Point(5, 23);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(119, 13);
			this.label8.TabIndex = 37;
			this.label8.Text = "Kho thuốc";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoThuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout2.LayoutString = componentResourceManager.GetString("cboKhoThuoc_DesignTimeLayout.LayoutString");
			this.cboKhoThuoc.DesignTimeLayout = gridEXLayout2;
			this.cboKhoThuoc.DropDownDisplayMember = "TEN_KHO";
			this.cboKhoThuoc.DropDownValueMember = "ID_KHO";
			this.cboKhoThuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboKhoThuoc.Location = new global::System.Drawing.Point(128, 16);
			this.cboKhoThuoc.Name = "cboKhoThuoc";
			this.cboKhoThuoc.SaveSettings = false;
			this.cboKhoThuoc.Size = new global::System.Drawing.Size(588, 21);
			this.cboKhoThuoc.TabIndex = 0;
			this.cboKhoThuoc.ValueItemDataMember = "(None)";
			this.cboKhoThuoc.ValuesDataMember = null;
			this.groupBox1.Controls.Add(this.panel1);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(784, 70);
			this.groupBox1.TabIndex = 43;
			this.groupBox1.TabStop = false;
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(3, 17);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(778, 50);
			this.panel1.TabIndex = 88;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BC_SOLUONGTONTRONGKHO";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(778, 50);
			this.baocaO_TIEUDE1.TabIndex = 0;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO SỐ LƯỢNG TỒN TRONG KHO";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(361, 520);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 9;
			this.cmdExportToExcel.Text = "Xuất Excel (F5)";
			this.toolTip1.SetToolTip(this.cmdExportToExcel, "Nhấn vào đây để export dữ liệu ra file exel(Ctrl+E)");
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(76, 526);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(164, 21);
			this.dtNgayInPhieu.TabIndex = 12;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(12, 531);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(51, 15);
			this.label3.TabIndex = 122;
			this.label3.Text = "Ngày in:";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(500, 520);
			this.cmdInPhieuXN.Name = "cmdInPhieuXN";
			this.cmdInPhieuXN.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieuXN.TabIndex = 8;
			this.cmdInPhieuXN.Text = "In báo cáo (F4)";
			this.toolTip1.SetToolTip(this.cmdInPhieuXN, "Nhấn vào đây để thực hiện lấy dữ liệu và in báo cáo(Ctrl+P)");
			this.cmdInPhieuXN.Click += new global::System.EventHandler(this.cmdInPhieuXN_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(639, 520);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "Thoát (Esc)";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn vào đây để thoát khỏi chức năng(Esc)");
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.printDialog1.UseEXDialog = true;
			this.gridEXExporter1.GridEX = this.grdList;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp:";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdInPhieuXN);
			base.Controls.Add(this.label3);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_tonthuoc_trongkho";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO SỐ LƯỢNG TỒN TRONG KHO";
			base.Load += new global::System.EventHandler(this.frm_baocao_tonthuoc_trongkho_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_tonthuoc_trongkho_KeyDown);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrSongay).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000591 RID: 1425
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000592 RID: 1426
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000593 RID: 1427
		private global::System.Windows.Forms.RadioButton radDaHetHan;

		// Token: 0x04000594 RID: 1428
		private global::System.Windows.Forms.RadioButton radChuaHetHan;

		// Token: 0x04000595 RID: 1429
		private global::System.Windows.Forms.RadioButton radTatCa;

		// Token: 0x04000596 RID: 1430
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000597 RID: 1431
		private global::Janus.Windows.GridEX.EditControls.CheckedComboBox cboKhoThuoc;

		// Token: 0x04000598 RID: 1432
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000599 RID: 1433
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400059A RID: 1434
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x0400059B RID: 1435
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x0400059C RID: 1436
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400059D RID: 1437
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x0400059E RID: 1438
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400059F RID: 1439
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040005A0 RID: 1440
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040005A1 RID: 1441
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040005A2 RID: 1442
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040005A3 RID: 1443
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040005A4 RID: 1444
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x040005A5 RID: 1445
		private global::System.Windows.Forms.TextBox txtDrugID;

		// Token: 0x040005A6 RID: 1446
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040005A7 RID: 1447
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040005A8 RID: 1448
		private global::System.Windows.Forms.NumericUpDown nmrSongay;

		// Token: 0x040005A9 RID: 1449
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040005AA RID: 1450
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040005AB RID: 1451
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040005AC RID: 1452
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x040005AD RID: 1453
		private global::System.Windows.Forms.CheckBox chkInbienbankiemke;
	}
}
