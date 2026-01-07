namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000014 RID: 20
	public partial class frm_baocaodoanhthutiemchung_khonglaisuat : global::System.Windows.Forms.Form
	{
		// Token: 0x0600011F RID: 287 RVA: 0x0001DA08 File Offset: 0x0001BC08
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0001DA40 File Offset: 0x0001BC40
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocaodoanhthutiemchung_khonglaisuat));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chktienxetnghiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.chktienvacxin = new global::Janus.Windows.EditControls.UICheckBox();
			this.chktientiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.chktienkham = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboLoaidichvu = new global::Janus.Windows.EditControls.UIComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.chkChitiet = new global::Janus.Windows.EditControls.UICheckBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboNhanvien = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(364, 606);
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
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(81, 609);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 11;
			this.dtNgayInPhieu.TabStop = false;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(3, 613);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(503, 606);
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
			this.cmdExit.Location = new global::System.Drawing.Point(642, 606);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "Thoát (Esc)";
			this.gridEXExporter1.GridEX = this.grdChitiet;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RecordNavigator = true;
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(996, 388);
			this.grdChitiet.TabIndex = 21;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.printDialog1.UseEXDialog = true;
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.uiGroupBox1);
			this.uiGroupBox2.Controls.Add(this.cboLoaidichvu);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.chkChitiet);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboKhoa);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.cboNhanvien);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 59);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 544);
			this.uiGroupBox2.TabIndex = 116;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.uiGroupBox1.Controls.Add(this.chktienxetnghiem);
			this.uiGroupBox1.Controls.Add(this.chktienvacxin);
			this.uiGroupBox1.Controls.Add(this.chktientiem);
			this.uiGroupBox1.Controls.Add(this.chktienkham);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(373, 103);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(382, 41);
			this.uiGroupBox1.TabIndex = 60;
			this.uiGroupBox1.Text = "Điều kiện";
			this.chktienxetnghiem.Checked = true;
			this.chktienxetnghiem.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chktienxetnghiem.Location = new global::System.Drawing.Point(275, 14);
			this.chktienxetnghiem.Name = "chktienxetnghiem";
			this.chktienxetnghiem.Size = new global::System.Drawing.Size(104, 23);
			this.chktienxetnghiem.TabIndex = 11;
			this.chktienxetnghiem.Text = "Tiền xét nghiệm";
			this.chktienxetnghiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chktienvacxin.Checked = true;
			this.chktienvacxin.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chktienvacxin.Location = new global::System.Drawing.Point(186, 14);
			this.chktienvacxin.Name = "chktienvacxin";
			this.chktienvacxin.Size = new global::System.Drawing.Size(92, 23);
			this.chktienvacxin.TabIndex = 10;
			this.chktienvacxin.Text = "Tiền vacxin";
			this.chktienvacxin.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chktientiem.Checked = true;
			this.chktientiem.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chktientiem.Location = new global::System.Drawing.Point(98, 14);
			this.chktientiem.Name = "chktientiem";
			this.chktientiem.Size = new global::System.Drawing.Size(84, 23);
			this.chktientiem.TabIndex = 9;
			this.chktientiem.Text = "Tiền tiêm";
			this.chktientiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chktienkham.Checked = true;
			this.chktienkham.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chktienkham.Location = new global::System.Drawing.Point(10, 14);
			this.chktienkham.Name = "chktienkham";
			this.chktienkham.Size = new global::System.Drawing.Size(84, 23);
			this.chktienkham.TabIndex = 8;
			this.chktienkham.Text = "Tiền khám";
			this.chktienkham.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cboLoaidichvu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Chọn hình thức thanh toán";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Tiền mặt";
			uicomboBoxItem2.Value = "TM";
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Chuyển khoản";
			uicomboBoxItem3.Value = "CK";
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Séc";
			uicomboBoxItem4.Value = "SEC";
			this.cboLoaidichvu.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboLoaidichvu.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboLoaidichvu.Location = new global::System.Drawing.Point(495, 54);
			this.cboLoaidichvu.Name = "cboLoaidichvu";
			this.cboLoaidichvu.SelectedIndex = 0;
			this.cboLoaidichvu.Size = new global::System.Drawing.Size(260, 21);
			this.cboLoaidichvu.TabIndex = 2;
			this.cboLoaidichvu.Text = "Chọn hình thức thanh toán";
			this.cboLoaidichvu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label2.Location = new global::System.Drawing.Point(385, 55);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(101, 19);
			this.label2.TabIndex = 59;
			this.label2.Text = "Loại thanh toán:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkChitiet.Checked = true;
			this.chkChitiet.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChitiet.Location = new global::System.Drawing.Point(495, 81);
			this.chkChitiet.Name = "chkChitiet";
			this.chkChitiet.Size = new global::System.Drawing.Size(209, 23);
			this.chkChitiet.TabIndex = 7;
			this.chkChitiet.Text = "Chi tiết theo từng Bệnh nhân?";
			this.chkChitiet.Visible = false;
			this.chkChitiet.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Location = new global::System.Drawing.Point(6, 150);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(996, 388);
			this.panel1.TabIndex = 46;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(996, 388);
			this.grdList.TabIndex = 20;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(123, 27);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(632, 21);
			this.cboKhoa.TabIndex = 0;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.cboKhoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label4.Location = new global::System.Drawing.Point(13, 29);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 44;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboNhanvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboNhanvien.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboNhanvien.Location = new global::System.Drawing.Point(123, 81);
			this.cboNhanvien.Name = "cboNhanvien";
			this.cboNhanvien.SelectInDataSource = true;
			this.cboNhanvien.Size = new global::System.Drawing.Size(240, 21);
			this.cboNhanvien.TabIndex = 3;
			this.cboNhanvien.Text = "Nhân viên";
			this.cboNhanvien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label8.Location = new global::System.Drawing.Point(13, 82);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(104, 15);
			this.label8.TabIndex = 30;
			this.label8.Text = "Thu ngân viên:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(123, 54);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(240, 21);
			this.cboDoituongKCB.TabIndex = 1;
			this.cboDoituongKCB.Text = "Đối tượng";
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label1.Location = new global::System.Drawing.Point(13, 57);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(104, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Đối tượng KCB:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(246, 114);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(117, 21);
			this.dtToDate.TabIndex = 6;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(123, 114);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(117, 21);
			this.dtFromDate.TabIndex = 5;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(48, 115);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 4;
			this.chkByDate.Text = "Từ ngày";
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
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1008, 53);
			this.baocaO_TIEUDE1.TabIndex = 115;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO THU TIỀN DỊCH VỤ KCB";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 641);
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
			base.Name = "frm_baocaodoanhthutiemchung_khonglaisuat";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO THU TIỀN DỊCH VỤ KCB";
			base.Load += new global::System.EventHandler(this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000142 RID: 322
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000143 RID: 323
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000144 RID: 324
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000145 RID: 325
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000146 RID: 326
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x04000147 RID: 327
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000148 RID: 328
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000149 RID: 329
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x0400014A RID: 330
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x0400014B RID: 331
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x0400014C RID: 332
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400014D RID: 333
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400014E RID: 334
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400014F RID: 335
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x04000150 RID: 336
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000151 RID: 337
		private global::Janus.Windows.EditControls.UIComboBox cboNhanvien;

		// Token: 0x04000152 RID: 338
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000153 RID: 339
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000154 RID: 340
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000155 RID: 341
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000156 RID: 342
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000157 RID: 343
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04000158 RID: 344
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x04000159 RID: 345
		private global::Janus.Windows.EditControls.UICheckBox chkChitiet;

		// Token: 0x0400015A RID: 346
		private global::Janus.Windows.EditControls.UIComboBox cboLoaidichvu;

		// Token: 0x0400015B RID: 347
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400015C RID: 348
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400015D RID: 349
		private global::Janus.Windows.EditControls.UICheckBox chktienvacxin;

		// Token: 0x0400015E RID: 350
		private global::Janus.Windows.EditControls.UICheckBox chktientiem;

		// Token: 0x0400015F RID: 351
		private global::Janus.Windows.EditControls.UICheckBox chktienkham;

		// Token: 0x04000160 RID: 352
		private global::Janus.Windows.EditControls.UICheckBox chktienxetnghiem;
	}
}
