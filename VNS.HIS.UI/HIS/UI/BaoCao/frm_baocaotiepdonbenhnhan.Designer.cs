namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000019 RID: 25
	public partial class frm_baocaotiepdonbenhnhan : global::System.Windows.Forms.Form
	{
		// Token: 0x0600016A RID: 362 RVA: 0x00027ED4 File Offset: 0x000260D4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00027F0C File Offset: 0x0002610C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocaotiepdonbenhnhan));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPhongkham = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtLoaikham = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtNhanvientiepdon = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkChitiet = new global::Janus.Windows.EditControls.UICheckBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(364, 530);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 9;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(81, 530);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 11;
			this.dtNgayInPhieu.TabStop = false;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(3, 534);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(503, 530);
			this.cmdInPhieuXN.Name = "cmdInPhieuXN";
			this.cmdInPhieuXN.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieuXN.TabIndex = 8;
			this.cmdInPhieuXN.Text = "In báo cáo";
			this.cmdInPhieuXN.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdInPhieuXN.Click += new global::System.EventHandler(this.cmdInPhieuXN_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(642, 530);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "Thoát (Esc)";
			this.printDialog1.UseEXDialog = true;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BCDSACH_BNHANLINHTHUOC";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1025, 53);
			this.baocaO_TIEUDE1.TabIndex = 115;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO TÌNH HÌNH TIẾP ĐÓN BỆNH NHÂN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.txtPhongkham);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label19);
			this.uiGroupBox2.Controls.Add(this.txtLoaikham);
			this.uiGroupBox2.Controls.Add(this.txtNhanvientiepdon);
			this.uiGroupBox2.Controls.Add(this.chkChitiet);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboKhoa);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 59);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1025, 465);
			this.uiGroupBox2.TabIndex = 116;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.label2.Location = new global::System.Drawing.Point(367, 84);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(65, 18);
			this.label2.TabIndex = 605;
			this.label2.Text = "Phòng";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhongkham._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtPhongkham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhongkham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtPhongkham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPhongkham.AutoCompleteList");
			this.txtPhongkham.BackColor = global::System.Drawing.Color.White;
			this.txtPhongkham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhongkham.CaseSensitive = false;
			this.txtPhongkham.CompareNoID = true;
			this.txtPhongkham.DefaultCode = "-1";
			this.txtPhongkham.DefaultID = "-1";
			this.txtPhongkham.Drug_ID = null;
			this.txtPhongkham.ExtraWidth = 0;
			this.txtPhongkham.FillValueAfterSelect = false;
			this.txtPhongkham.Location = new global::System.Drawing.Point(440, 82);
			this.txtPhongkham.MaxHeight = -1;
			this.txtPhongkham.MinTypedCharacters = 2;
			this.txtPhongkham.MyCode = "-1";
			this.txtPhongkham.MyID = "-1";
			this.txtPhongkham.MyText = "";
			this.txtPhongkham.Name = "txtPhongkham";
			this.txtPhongkham.RaiseEvent = false;
			this.txtPhongkham.RaiseEventEnter = false;
			this.txtPhongkham.RaiseEventEnterWhenEmpty = false;
			this.txtPhongkham.SelectedIndex = -1;
			this.txtPhongkham.Size = new global::System.Drawing.Size(315, 21);
			this.txtPhongkham.splitChar = '@';
			this.txtPhongkham.splitCharIDAndCode = '#';
			this.txtPhongkham.TabIndex = 604;
			this.txtPhongkham.TakeCode = false;
			this.txtPhongkham.txtMyCode = null;
			this.txtPhongkham.txtMyCode_Edit = null;
			this.txtPhongkham.txtMyID = null;
			this.txtPhongkham.txtMyID_Edit = null;
			this.txtPhongkham.txtMyName = null;
			this.txtPhongkham.txtMyName_Edit = null;
			this.txtPhongkham.txtNext = null;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(118, 54);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(226, 21);
			this.cboDoituongKCB.TabIndex = 1;
			this.cboDoituongKCB.Text = "Đối tượng";
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.Color.Black;
			this.label19.Location = new global::System.Drawing.Point(346, 27);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(87, 21);
			this.label19.TabIndex = 603;
			this.label19.Text = "Loại BN";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoaikham._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaikham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaikham.AddValues = true;
			this.txtLoaikham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaikham.AutoCompleteList");
			this.txtLoaikham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaikham.CaseSensitive = false;
			this.txtLoaikham.CompareNoID = true;
			this.txtLoaikham.DefaultCode = "-1";
			this.txtLoaikham.DefaultID = "-1";
			this.txtLoaikham.Drug_ID = null;
			this.txtLoaikham.ExtraWidth = 0;
			this.txtLoaikham.FillValueAfterSelect = false;
			this.txtLoaikham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham.LOAI_DANHMUC = "KIEUKHAM";
			this.txtLoaikham.Location = new global::System.Drawing.Point(440, 27);
			this.txtLoaikham.MaxHeight = -1;
			this.txtLoaikham.MinTypedCharacters = 2;
			this.txtLoaikham.MyCode = "-1";
			this.txtLoaikham.MyID = "-1";
			this.txtLoaikham.Name = "txtLoaikham";
			this.txtLoaikham.RaiseEvent = false;
			this.txtLoaikham.RaiseEventEnter = false;
			this.txtLoaikham.RaiseEventEnterWhenEmpty = false;
			this.txtLoaikham.SelectedIndex = -1;
			this.txtLoaikham.Size = new global::System.Drawing.Size(315, 21);
			this.txtLoaikham.splitChar = '@';
			this.txtLoaikham.splitCharIDAndCode = '#';
			this.txtLoaikham.TabIndex = 1;
			this.txtLoaikham.TakeCode = false;
			this.txtLoaikham.txtMyCode = null;
			this.txtLoaikham.txtMyCode_Edit = null;
			this.txtLoaikham.txtMyID = null;
			this.txtLoaikham.txtMyID_Edit = null;
			this.txtLoaikham.txtMyName = null;
			this.txtLoaikham.txtMyName_Edit = null;
			this.txtLoaikham.txtNext = null;
			this.txtNhanvientiepdon._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNhanvientiepdon._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvientiepdon._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhanvientiepdon.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvientiepdon.AutoCompleteList");
			this.txtNhanvientiepdon.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhanvientiepdon.CaseSensitive = false;
			this.txtNhanvientiepdon.CompareNoID = true;
			this.txtNhanvientiepdon.DefaultCode = "-1";
			this.txtNhanvientiepdon.DefaultID = "-1";
			this.txtNhanvientiepdon.Drug_ID = null;
			this.txtNhanvientiepdon.ExtraWidth = 0;
			this.txtNhanvientiepdon.FillValueAfterSelect = false;
			this.txtNhanvientiepdon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvientiepdon.Location = new global::System.Drawing.Point(440, 54);
			this.txtNhanvientiepdon.MaxHeight = 289;
			this.txtNhanvientiepdon.MaxLength = 100;
			this.txtNhanvientiepdon.MinTypedCharacters = 2;
			this.txtNhanvientiepdon.MyCode = "-1";
			this.txtNhanvientiepdon.MyID = "-1";
			this.txtNhanvientiepdon.MyText = "";
			this.txtNhanvientiepdon.Name = "txtNhanvientiepdon";
			this.txtNhanvientiepdon.RaiseEvent = true;
			this.txtNhanvientiepdon.RaiseEventEnter = false;
			this.txtNhanvientiepdon.RaiseEventEnterWhenEmpty = true;
			this.txtNhanvientiepdon.SelectedIndex = -1;
			this.txtNhanvientiepdon.Size = new global::System.Drawing.Size(315, 21);
			this.txtNhanvientiepdon.splitChar = '@';
			this.txtNhanvientiepdon.splitCharIDAndCode = '#';
			this.txtNhanvientiepdon.TabIndex = 60;
			this.txtNhanvientiepdon.TakeCode = false;
			this.txtNhanvientiepdon.txtMyCode = null;
			this.txtNhanvientiepdon.txtMyCode_Edit = null;
			this.txtNhanvientiepdon.txtMyID = null;
			this.txtNhanvientiepdon.txtMyID_Edit = null;
			this.txtNhanvientiepdon.txtMyName = null;
			this.txtNhanvientiepdon.txtMyName_Edit = null;
			this.txtNhanvientiepdon.txtNext = null;
			this.chkChitiet.Checked = true;
			this.chkChitiet.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChitiet.Location = new global::System.Drawing.Point(761, 25);
			this.chkChitiet.Name = "chkChitiet";
			this.chkChitiet.Size = new global::System.Drawing.Size(252, 23);
			this.chkChitiet.TabIndex = 7;
			this.chkChitiet.Text = "Chi tiết theo từng Bệnh nhân?";
			this.toolTip1.SetToolTip(this.chkChitiet, "Bỏ chọn mục này để báo cáo theo số lượng tổng hợp");
			this.chkChitiet.Visible = false;
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Location = new global::System.Drawing.Point(6, 123);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1013, 336);
			this.panel1.TabIndex = 46;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdChitiet.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(1013, 336);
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
			this.grdList.Size = new global::System.Drawing.Size(1013, 336);
			this.grdList.TabIndex = 20;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(118, 27);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(226, 21);
			this.cboKhoa.TabIndex = 0;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.label4.Location = new global::System.Drawing.Point(13, 30);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 44;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Location = new global::System.Drawing.Point(338, 57);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(95, 15);
			this.label8.TabIndex = 30;
			this.label8.Text = "Người tiếp đón";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Location = new global::System.Drawing.Point(13, 57);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(104, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Đối tượng KCB:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(231, 83);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 6;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(118, 83);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(107, 21);
			this.dtFromDate.TabIndex = 5;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(48, 82);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 4;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1025, 562);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.baocaO_TIEUDE1);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdInPhieuXN);
			base.Controls.Add(this.cmdExit);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocaotiepdonbenhnhan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO TÌNH HÌNH TIẾP ĐÓN BỆNH NHÂN";
			base.Load += new global::System.EventHandler(this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001F8 RID: 504
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001F9 RID: 505
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040001FA RID: 506
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x040001FB RID: 507
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040001FC RID: 508
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x040001FD RID: 509
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040001FE RID: 510
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040001FF RID: 511
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000200 RID: 512
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000201 RID: 513
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000202 RID: 514
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000203 RID: 515
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000204 RID: 516
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000205 RID: 517
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x04000206 RID: 518
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000207 RID: 519
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000208 RID: 520
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000209 RID: 521
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400020A RID: 522
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x0400020B RID: 523
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400020C RID: 524
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x0400020D RID: 525
		private global::Janus.Windows.EditControls.UICheckBox chkChitiet;

		// Token: 0x0400020E RID: 526
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtNhanvientiepdon;

		// Token: 0x0400020F RID: 527
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000210 RID: 528
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000211 RID: 529
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04000212 RID: 530
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoaikham;

		// Token: 0x04000213 RID: 531
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000214 RID: 532
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtPhongkham;
	}
}
