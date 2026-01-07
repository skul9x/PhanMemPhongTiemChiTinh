namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000033 RID: 51
	public partial class frm_baocao_thuockedon_theobacsy : global::System.Windows.Forms.Form
	{
		// Token: 0x06000351 RID: 849 RVA: 0x00069670 File Offset: 0x00067870
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000696A8 File Offset: 0x000678A8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_thuockedon_theobacsy));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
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
			this.pnlHeader = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboTrangthai = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.label11 = new global::System.Windows.Forms.Label();
			this.cboBacSyChiDinh = new global::Janus.Windows.GridEX.EditControls.CheckedComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cboStock = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboDoiTuong = new global::Janus.Windows.EditControls.UIComboBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.pnlHeader.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(362, 520);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 9;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click_1);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(72, 526);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(165, 21);
			this.dtNgayInPhieu.TabIndex = 11;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(12, 529);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(54, 15);
			this.label3.TabIndex = 115;
			this.label3.Text = "Ngày in :";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(506, 520);
			this.cmdInPhieuXN.Name = "cmdInPhieuXN";
			this.cmdInPhieuXN.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieuXN.TabIndex = 8;
			this.cmdInPhieuXN.Text = "In báo cáo";
			this.cmdInPhieuXN.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(645, 520);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "Thoát (Esc)";
			this.printDialog1.UseEXDialog = true;
			this.pnlHeader.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlHeader.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Location = new global::System.Drawing.Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new global::System.Drawing.Size(784, 56);
			this.pnlHeader.TabIndex = 120;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BC_BSYKEDON";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(784, 54);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO KÊ THUỐC THEO BÁC SỸ";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Controls.Add(this.cboTrangthai);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.txtthuoc);
			this.uiGroupBox2.Controls.Add(this.label11);
			this.uiGroupBox2.Controls.Add(this.cboBacSyChiDinh);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.cboStock);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.cboDoiTuong);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 56);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(784, 448);
			this.uiGroupBox2.TabIndex = 121;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.cboTrangthai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Đã cấp phát";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Chưa cấp phát";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Tất cả";
			uicomboBoxItem3.Value = -1;
			this.cboTrangthai.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboTrangthai.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboTrangthai.Location = new global::System.Drawing.Point(543, 71);
			this.cboTrangthai.Name = "cboTrangthai";
			this.cboTrangthai.SelectedIndex = 0;
			this.cboTrangthai.SelectInDataSource = true;
			this.cboTrangthai.Size = new global::System.Drawing.Size(214, 21);
			this.cboTrangthai.TabIndex = 3;
			this.cboTrangthai.Text = "Đã cấp phát";
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(406, 74);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(131, 15);
			this.label4.TabIndex = 40;
			this.label4.Text = "Trạng thái đơn thuốc:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtthuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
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
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(138, 95);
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
			this.txtthuoc.Size = new global::System.Drawing.Size(619, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 4;
			this.txtthuoc.TakeCode = false;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(1, 98);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(131, 15);
			this.label11.TabIndex = 38;
			this.label11.Text = "Tên thuốc:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			gridEXLayout.LayoutString = componentResourceManager.GetString("cboBacSyChiDinh_DesignTimeLayout.LayoutString");
			this.cboBacSyChiDinh.DesignTimeLayout = gridEXLayout;
			this.cboBacSyChiDinh.DropDownDisplayMember = "ten_nhanvien";
			this.cboBacSyChiDinh.DropDownValueMember = "id_nhanvien";
			this.cboBacSyChiDinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboBacSyChiDinh.Location = new global::System.Drawing.Point(138, 71);
			this.cboBacSyChiDinh.Name = "cboBacSyChiDinh";
			this.cboBacSyChiDinh.SaveSettings = false;
			this.cboBacSyChiDinh.Size = new global::System.Drawing.Size(262, 21);
			this.cboBacSyChiDinh.TabIndex = 2;
			this.cboBacSyChiDinh.ValuesDataMember = null;
			this.cboBacSyChiDinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(1, 74);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(131, 15);
			this.label2.TabIndex = 35;
			this.label2.Text = "Tên bác sỹ chỉ định";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboStock.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboStock.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboStock.Location = new global::System.Drawing.Point(138, 47);
			this.cboStock.Name = "cboStock";
			this.cboStock.SelectInDataSource = true;
			this.cboStock.Size = new global::System.Drawing.Size(619, 21);
			this.cboStock.TabIndex = 1;
			this.cboStock.Text = "Kho thuốc";
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(1, 51);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(131, 15);
			this.label8.TabIndex = 32;
			this.label8.Text = "Kho thuốc";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDoiTuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoiTuong.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoiTuong.Location = new global::System.Drawing.Point(138, 22);
			this.cboDoiTuong.Name = "cboDoiTuong";
			this.cboDoiTuong.SelectInDataSource = true;
			this.cboDoiTuong.Size = new global::System.Drawing.Size(619, 21);
			this.cboDoiTuong.TabIndex = 0;
			this.cboDoiTuong.Text = "Đối tượng";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdList.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 165);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(775, 277);
			this.grdList.TabIndex = 20;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(1, 26);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(131, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Đối tượng Kcb";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(330, 125);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(200, 21);
			this.dtToDate.TabIndex = 7;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 125);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(187, 21);
			this.dtFromDate.TabIndex = 6;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkByDate.Location = new global::System.Drawing.Point(61, 125);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(71, 23);
			this.chkByDate.TabIndex = 5;
			this.chkByDate.Text = "Từ ngày";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.pnlHeader);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdInPhieuXN);
			base.Controls.Add(this.cmdExit);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_thuockedon_theobacsy";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO KÊ ĐƠN THUỐC THEO BÁC SĨ";
			base.Load += new global::System.EventHandler(this.frm_baocao_thuockedon_theobacsy_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_thuockedon_theobacsy_KeyDown);
			this.pnlHeader.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040005DA RID: 1498
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040005DB RID: 1499
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040005DC RID: 1500
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x040005DD RID: 1501
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040005DE RID: 1502
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x040005DF RID: 1503
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040005E0 RID: 1504
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040005E1 RID: 1505
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040005E2 RID: 1506
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040005E3 RID: 1507
		private global::System.Windows.Forms.Panel pnlHeader;

		// Token: 0x040005E4 RID: 1508
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040005E5 RID: 1509
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040005E6 RID: 1510
		private global::Janus.Windows.GridEX.EditControls.CheckedComboBox cboBacSyChiDinh;

		// Token: 0x040005E7 RID: 1511
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040005E8 RID: 1512
		private global::Janus.Windows.EditControls.UIComboBox cboStock;

		// Token: 0x040005E9 RID: 1513
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040005EA RID: 1514
		private global::Janus.Windows.EditControls.UIComboBox cboDoiTuong;

		// Token: 0x040005EB RID: 1515
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040005EC RID: 1516
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040005ED RID: 1517
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040005EE RID: 1518
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040005EF RID: 1519
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040005F0 RID: 1520
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040005F1 RID: 1521
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x040005F2 RID: 1522
		private global::Janus.Windows.EditControls.UIComboBox cboTrangthai;

		// Token: 0x040005F3 RID: 1523
		private global::System.Windows.Forms.Label label4;
	}
}
