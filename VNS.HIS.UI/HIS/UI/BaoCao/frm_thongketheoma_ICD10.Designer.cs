namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000059 RID: 89
	public partial class frm_thongketheoma_ICD10 : global::System.Windows.Forms.Form
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x000C3128 File Offset: 0x000C1328
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000C3160 File Offset: 0x000C1360
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_thongketheoma_ICD10));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.chkChitiet = new global::Janus.Windows.EditControls.UICheckBox();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel2 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel3 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel4 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdAdd = new global::Janus.Windows.EditControls.UIButton();
			this.txtListICD = new global::System.Windows.Forms.RichTextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtMaBenhICD10 = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.statusStrip1.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.gridEXExporter1.GridEX = this.grdChitiet;
			this.printDialog1.UseEXDialog = true;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.chkChitiet.Checked = true;
			this.chkChitiet.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChitiet.Location = new global::System.Drawing.Point(587, 54);
			this.chkChitiet.Name = "chkChitiet";
			this.chkChitiet.Size = new global::System.Drawing.Size(209, 23);
			this.chkChitiet.TabIndex = 7;
			this.chkChitiet.TabStop = false;
			this.chkChitiet.Text = "Chi tiết theo từng Bệnh nhân?";
			this.toolTip1.SetToolTip(this.chkChitiet, "Bỏ chọn mục này để báo cáo theo số lượng tổng hợp");
			this.chkChitiet.Visible = false;
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripStatusLabel1,
				this.toolStripStatusLabel2,
				this.toolStripStatusLabel3,
				this.toolStripStatusLabel4
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 540);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(909, 22);
			this.statusStrip1.TabIndex = 0;
			this.statusStrip1.Text = "Nhấn F3 (In Báo Cáo)";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(114, 17);
			this.toolStripStatusLabel1.Text = "Nhấn F3(In báo cáo)";
			this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
			this.toolStripStatusLabel2.Size = new global::System.Drawing.Size(112, 17);
			this.toolStripStatusLabel2.Text = "Nhấn F4(Xuất Excel)";
			this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
			this.toolStripStatusLabel3.Size = new global::System.Drawing.Size(95, 17);
			this.toolStripStatusLabel3.Text = "Nhấn Esc(Thoát)";
			this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
			this.toolStripStatusLabel4.Size = new global::System.Drawing.Size(224, 17);
			this.toolStripStatusLabel4.Text = "Nhấn Crtl+A (Thêm mã ICD để tìm kiếm)";
			this.panel1.Controls.Add(this.uiGroupBox2);
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Controls.Add(this.cmdExportToExcel);
			this.panel1.Controls.Add(this.dtNgayInPhieu);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.cmdInPhieuXN);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(909, 540);
			this.panel1.TabIndex = 1;
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.cmdAdd);
			this.uiGroupBox2.Controls.Add(this.txtListICD);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.txtMaBenhICD10);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.chkChitiet);
			this.uiGroupBox2.Controls.Add(this.panel2);
			this.uiGroupBox2.Controls.Add(this.cboKhoa);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 50);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(909, 443);
			this.uiGroupBox2.TabIndex = 123;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.cmdAdd.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAdd.Image");
			this.cmdAdd.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAdd.Location = new global::System.Drawing.Point(537, 82);
			this.cmdAdd.Name = "cmdAdd";
			this.cmdAdd.Size = new global::System.Drawing.Size(44, 27);
			this.cmdAdd.TabIndex = 1;
			this.cmdAdd.Click += new global::System.EventHandler(this.cmdAdd_Click);
			this.txtListICD.Location = new global::System.Drawing.Point(587, 82);
			this.txtListICD.Name = "txtListICD";
			this.txtListICD.Size = new global::System.Drawing.Size(310, 27);
			this.txtListICD.TabIndex = 2;
			this.txtListICD.Text = "";
			this.label2.Location = new global::System.Drawing.Point(13, 88);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(104, 15);
			this.label2.TabIndex = 62;
			this.label2.Text = "ICD-10";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaBenhICD10._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtMaBenhICD10._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBenhICD10._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMaBenhICD10.AutoCompleteList = null;
			this.txtMaBenhICD10.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBenhICD10.CaseSensitive = false;
			this.txtMaBenhICD10.CompareNoID = true;
			this.txtMaBenhICD10.DefaultCode = "-1";
			this.txtMaBenhICD10.DefaultID = "-1";
			this.txtMaBenhICD10.Drug_ID = null;
			this.txtMaBenhICD10.ExtraWidth = 0;
			this.txtMaBenhICD10.FillValueAfterSelect = false;
			this.txtMaBenhICD10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBenhICD10.Location = new global::System.Drawing.Point(123, 85);
			this.txtMaBenhICD10.MaxHeight = 289;
			this.txtMaBenhICD10.MaxLength = 100;
			this.txtMaBenhICD10.MinTypedCharacters = 2;
			this.txtMaBenhICD10.MyCode = "-1";
			this.txtMaBenhICD10.MyID = "-1";
			this.txtMaBenhICD10.MyText = "";
			this.txtMaBenhICD10.Name = "txtMaBenhICD10";
			this.txtMaBenhICD10.RaiseEvent = true;
			this.txtMaBenhICD10.RaiseEventEnter = false;
			this.txtMaBenhICD10.RaiseEventEnterWhenEmpty = true;
			this.txtMaBenhICD10.SelectedIndex = -1;
			this.txtMaBenhICD10.Size = new global::System.Drawing.Size(408, 21);
			this.txtMaBenhICD10.splitChar = '@';
			this.txtMaBenhICD10.splitCharIDAndCode = '#';
			this.txtMaBenhICD10.TabIndex = 0;
			this.txtMaBenhICD10.TakeCode = false;
			this.txtMaBenhICD10.txtMyCode = null;
			this.txtMaBenhICD10.txtMyCode_Edit = null;
			this.txtMaBenhICD10.txtMyID = null;
			this.txtMaBenhICD10.txtMyID_Edit = null;
			this.txtMaBenhICD10.txtMyName = null;
			this.txtMaBenhICD10.txtMyName_Edit = null;
			this.txtMaBenhICD10.txtNext = null;
			this.txtMaBenhICD10.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaBenhICD10_KeyDown);
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(587, 25);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(310, 23);
			this.cboDoituongKCB.TabIndex = 1;
			this.cboDoituongKCB.TabStop = false;
			this.cboDoituongKCB.Text = "Đối tượng";
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.grdChitiet);
			this.panel2.Controls.Add(this.grdList);
			this.panel2.Location = new global::System.Drawing.Point(6, 123);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(897, 314);
			this.panel2.TabIndex = 46;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(897, 314);
			this.grdChitiet.TabIndex = 21;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(897, 314);
			this.grdList.TabIndex = 20;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(123, 25);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(358, 23);
			this.cboKhoa.TabIndex = 0;
			this.cboKhoa.TabStop = false;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.label4.Location = new global::System.Drawing.Point(13, 28);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 44;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Location = new global::System.Drawing.Point(477, 28);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(104, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Đối tượng KCB:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.Visible = false;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(331, 54);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtToDate.TabIndex = 6;
			this.dtToDate.TabStop = false;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.Visible = false;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(123, 54);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtFromDate.TabIndex = 5;
			this.dtFromDate.TabStop = false;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(48, 54);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 4;
			this.chkByDate.Text = "Từ ngày";
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "baocao_thongketheomabenh_icd10_chitiet";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(909, 53);
			this.baocaO_TIEUDE1.TabIndex = 122;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO THỐNG KÊ THEO MÃ BỆNH ICD10";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(380, 499);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 118;
			this.cmdExportToExcel.TabStop = false;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(97, 504);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 120;
			this.dtNgayInPhieu.TabStop = false;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(19, 507);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 121;
			this.label3.Text = "Ngày in";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(519, 499);
			this.cmdInPhieuXN.Name = "cmdInPhieuXN";
			this.cmdInPhieuXN.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieuXN.TabIndex = 117;
			this.cmdInPhieuXN.TabStop = false;
			this.cmdInPhieuXN.Text = "In báo cáo";
			this.cmdInPhieuXN.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdInPhieuXN.Click += new global::System.EventHandler(this.cmdInPhieuXN_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(658, 499);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 119;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(909, 562);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.statusStrip1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_thongketheoma_ICD10";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO THỐNG KÊ THEO MÃ BỆNH ICD10";
			base.Load += new global::System.EventHandler(this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_thongketheoma_ICD10_KeyDown);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000A43 RID: 2627
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000A44 RID: 2628
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000A45 RID: 2629
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000A46 RID: 2630
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000A47 RID: 2631
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000A48 RID: 2632
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04000A49 RID: 2633
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000A4A RID: 2634
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000A4B RID: 2635
		private global::Janus.Windows.EditControls.UIButton cmdAdd;

		// Token: 0x04000A4C RID: 2636
		private global::System.Windows.Forms.RichTextBox txtListICD;

		// Token: 0x04000A4D RID: 2637
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000A4E RID: 2638
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtMaBenhICD10;

		// Token: 0x04000A4F RID: 2639
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000A50 RID: 2640
		private global::Janus.Windows.EditControls.UICheckBox chkChitiet;

		// Token: 0x04000A51 RID: 2641
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000A52 RID: 2642
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x04000A53 RID: 2643
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000A54 RID: 2644
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x04000A55 RID: 2645
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000A56 RID: 2646
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000A57 RID: 2647
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000A58 RID: 2648
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000A59 RID: 2649
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04000A5A RID: 2650
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000A5B RID: 2651
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000A5C RID: 2652
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000A5D RID: 2653
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000A5E RID: 2654
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x04000A5F RID: 2655
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000A60 RID: 2656
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x04000A61 RID: 2657
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;

		// Token: 0x04000A62 RID: 2658
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;

		// Token: 0x04000A63 RID: 2659
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
	}
}
