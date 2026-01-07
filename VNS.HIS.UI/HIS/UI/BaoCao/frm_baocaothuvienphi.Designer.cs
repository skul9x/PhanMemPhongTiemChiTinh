namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001A RID: 26
	public partial class frm_baocaothuvienphi : global::System.Windows.Forms.Form
	{
		// Token: 0x0600017A RID: 378 RVA: 0x0002A308 File Offset: 0x00028508
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0002A340 File Offset: 0x00028540
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocaothuvienphi));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkChitiet = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboHoadon = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.chkLoaitimkiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboNTNT = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.cbokhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.cbonhanvien = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.label5 = new global::System.Windows.Forms.Label();
			this.dtpNgayThanhToan = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.radChotVet = new global::System.Windows.Forms.RadioButton();
			this.radoChotMoi = new global::System.Windows.Forms.RadioButton();
			this.cmdChotDanhSach = new global::Janus.Windows.EditControls.UIButton();
			this.label7 = new global::System.Windows.Forms.Label();
			this.dtpNgayChot = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.tabPage2.SuspendLayout();
			base.SuspendLayout();
			this.printDialog1.UseEXDialog = true;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(389, 13);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExportToExcel.TabIndex = 10;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(88, 19);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 12;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(10, 23);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(514, 13);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(119, 30);
			this.cmdPrint.TabIndex = 9;
			this.cmdPrint.Text = "In báo cáo";
			this.cmdPrint.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(639, 13);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.uiGroupBox2.Controls.Add(this.chkChitiet);
			this.uiGroupBox2.Controls.Add(this.cboHoadon);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.chkLoaitimkiem);
			this.uiGroupBox2.Controls.Add(this.cboNTNT);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label10);
			this.uiGroupBox2.Controls.Add(this.cbokhoa);
			this.uiGroupBox2.Controls.Add(this.label11);
			this.uiGroupBox2.Controls.Add(this.cbonhanvien);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(3, 56);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(785, 488);
			this.uiGroupBox2.TabIndex = 115;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.chkChitiet.Checked = true;
			this.chkChitiet.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChitiet.ForeColor = global::System.Drawing.Color.Navy;
			this.chkChitiet.Location = new global::System.Drawing.Point(645, 104);
			this.chkChitiet.Name = "chkChitiet";
			this.chkChitiet.Size = new global::System.Drawing.Size(119, 23);
			this.chkChitiet.TabIndex = 273;
			this.chkChitiet.Text = "In chi tiết?";
			this.toolTip1.SetToolTip(this.chkChitiet, "Bỏ check sẽ tìm theo ngày chốt viện phí");
			this.cboHoadon.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Không lấy hóa đơn";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Có lấy hóa đơn";
			uicomboBoxItem3.Value = 1;
			this.cboHoadon.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboHoadon.Location = new global::System.Drawing.Point(550, 77);
			this.cboHoadon.Name = "cboHoadon";
			this.cboHoadon.Size = new global::System.Drawing.Size(214, 21);
			this.cboHoadon.TabIndex = 4;
			this.label4.Location = new global::System.Drawing.Point(423, 79);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(121, 16);
			this.label4.TabIndex = 272;
			this.label4.Text = "Trạng thái hóa đơn:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkLoaitimkiem.Checked = true;
			this.chkLoaitimkiem.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkLoaitimkiem.ForeColor = global::System.Drawing.Color.Navy;
			this.chkLoaitimkiem.Location = new global::System.Drawing.Point(450, 104);
			this.chkLoaitimkiem.Name = "chkLoaitimkiem";
			this.chkLoaitimkiem.Size = new global::System.Drawing.Size(183, 23);
			this.chkLoaitimkiem.TabIndex = 8;
			this.chkLoaitimkiem.Text = "Tìm theo ngày thanh toán?";
			this.toolTip1.SetToolTip(this.chkLoaitimkiem, "Bỏ check sẽ tìm theo ngày chốt viện phí");
			this.cboNTNT.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Tất cả";
			uicomboBoxItem4.Value = -1;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Ngoại trú";
			uicomboBoxItem5.Value = 0;
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Nội trú";
			uicomboBoxItem6.Value = 1;
			this.cboNTNT.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6
			});
			this.cboNTNT.Location = new global::System.Drawing.Point(138, 48);
			this.cboNTNT.Name = "cboNTNT";
			this.cboNTNT.Size = new global::System.Drawing.Size(279, 21);
			this.cboNTNT.TabIndex = 1;
			this.label1.Location = new global::System.Drawing.Point(11, 50);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(121, 16);
			this.label1.TabIndex = 269;
			this.label1.Text = "Loại điều trị";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(270, 108);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(28, 15);
			this.label2.TabIndex = 58;
			this.label2.Text = "đến";
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Location = new global::System.Drawing.Point(6, 147);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(773, 283);
			this.panel1.TabIndex = 56;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdChitiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(773, 283);
			this.grdChitiet.TabIndex = 21;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdList.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(773, 283);
			this.grdList.TabIndex = 20;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.FormattingRow += new global::Janus.Windows.GridEX.RowLoadEventHandler(this.grdList_FormattingRow);
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(550, 50);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(214, 21);
			this.cboDoituongKCB.TabIndex = 2;
			this.cboDoituongKCB.Text = "Chọn loại đối tượng KCB";
			this.label10.Location = new global::System.Drawing.Point(423, 54);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(121, 15);
			this.label10.TabIndex = 54;
			this.label10.Text = "Đối tượng KCB:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbokhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbokhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbokhoa.Location = new global::System.Drawing.Point(138, 22);
			this.cbokhoa.Name = "cbokhoa";
			this.cbokhoa.SelectInDataSource = true;
			this.cbokhoa.Size = new global::System.Drawing.Size(626, 21);
			this.cbokhoa.TabIndex = 0;
			this.cbokhoa.Text = "Chọn khoa KCB";
			this.label11.Location = new global::System.Drawing.Point(11, 25);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(121, 15);
			this.label11.TabIndex = 52;
			this.label11.Text = "Khoa KCB:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhanvien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbonhanvien.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbonhanvien.Location = new global::System.Drawing.Point(138, 75);
			this.cbonhanvien.Name = "cbonhanvien";
			this.cbonhanvien.SelectInDataSource = true;
			this.cbonhanvien.Size = new global::System.Drawing.Size(279, 21);
			this.cbonhanvien.TabIndex = 3;
			this.cbonhanvien.Text = "Chọn thu ngân viên";
			this.label8.Location = new global::System.Drawing.Point(11, 81);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(121, 15);
			this.label8.TabIndex = 36;
			this.label8.Text = "Thu ngân viên:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(304, 106);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 7;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 106);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(126, 21);
			this.dtFromDate.TabIndex = 6;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.ForeColor = global::System.Drawing.Color.Navy;
			this.chkByDate.Location = new global::System.Drawing.Point(67, 106);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(65, 23);
			this.chkByDate.TabIndex = 5;
			this.chkByDate.Text = "Từ ngày";
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(3, 3);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BCDSACH_BNHANLINHTHUOC";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(785, 53);
			this.baocaO_TIEUDE1.TabIndex = 114;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO CHỐT VIỆN PHÍ";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(799, 573);
			this.tabControl1.TabIndex = 116;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.panel2);
			this.tabPage1.Controls.Add(this.uiGroupBox2);
			this.tabPage1.Controls.Add(this.baocaO_TIEUDE1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(791, 547);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Báo cáo thu viện phí";
			this.panel2.Controls.Add(this.cmdExportToExcel);
			this.panel2.Controls.Add(this.dtNgayInPhieu);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.cmdExit);
			this.panel2.Controls.Add(this.cmdPrint);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(3, 492);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(785, 52);
			this.panel2.TabIndex = 115;
			this.tabPage2.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage2.Controls.Add(this.label5);
			this.tabPage2.Controls.Add(this.dtpNgayThanhToan);
			this.tabPage2.Controls.Add(this.radChotVet);
			this.tabPage2.Controls.Add(this.radoChotMoi);
			this.tabPage2.Controls.Add(this.cmdChotDanhSach);
			this.tabPage2.Controls.Add(this.label7);
			this.tabPage2.Controls.Add(this.dtpNgayChot);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(791, 547);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Chốt viện phí";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(20, 24);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(96, 15);
			this.label5.TabIndex = 17;
			this.label5.Text = "Ngày thanh toán";
			this.dtpNgayThanhToan.DropDownCalendar.Name = "";
			this.dtpNgayThanhToan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayThanhToan.Location = new global::System.Drawing.Point(136, 21);
			this.dtpNgayThanhToan.Name = "dtpNgayThanhToan";
			this.dtpNgayThanhToan.ShowUpDown = true;
			this.dtpNgayThanhToan.Size = new global::System.Drawing.Size(202, 21);
			this.dtpNgayThanhToan.TabIndex = 16;
			this.radChotVet.AutoSize = true;
			this.radChotVet.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radChotVet.Location = new global::System.Drawing.Point(71, 161);
			this.radChotVet.Name = "radChotVet";
			this.radChotVet.Size = new global::System.Drawing.Size(271, 19);
			this.radChotVet.TabIndex = 15;
			this.radChotVet.Text = "Chốt vét (Chốt các bản ghi còn lại trong ngày)";
			this.radChotVet.UseVisualStyleBackColor = true;
			this.radoChotMoi.AutoSize = true;
			this.radoChotMoi.Checked = true;
			this.radoChotMoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radoChotMoi.Location = new global::System.Drawing.Point(71, 135);
			this.radoChotMoi.Name = "radoChotMoi";
			this.radoChotMoi.Size = new global::System.Drawing.Size(346, 19);
			this.radoChotMoi.TabIndex = 14;
			this.radoChotMoi.TabStop = true;
			this.radoChotMoi.Text = "Chốt danh sách(Chốt tất cả các bản ghi chưa được chốt)";
			this.radoChotMoi.UseVisualStyleBackColor = true;
			this.cmdChotDanhSach.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChotDanhSach.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChotDanhSach.Image");
			this.cmdChotDanhSach.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdChotDanhSach.Location = new global::System.Drawing.Point(136, 49);
			this.cmdChotDanhSach.Name = "cmdChotDanhSach";
			this.cmdChotDanhSach.Size = new global::System.Drawing.Size(202, 39);
			this.cmdChotDanhSach.TabIndex = 13;
			this.cmdChotDanhSach.Text = "Chốt danh sách ";
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(52, 99);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(61, 15);
			this.label7.TabIndex = 12;
			this.label7.Text = "Ngày chốt";
			this.dtpNgayChot.DropDownCalendar.Name = "";
			this.dtpNgayChot.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayChot.Location = new global::System.Drawing.Point(136, 94);
			this.dtpNgayChot.Name = "dtpNgayChot";
			this.dtpNgayChot.ShowUpDown = true;
			this.dtpNgayChot.Size = new global::System.Drawing.Size(202, 21);
			this.dtpNgayChot.TabIndex = 11;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(799, 573);
			base.Controls.Add(this.tabControl1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocaothuvienphi";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo thu viện phí";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.tabPage2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400021E RID: 542
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400021F RID: 543
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000220 RID: 544
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000221 RID: 545
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000222 RID: 546
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000223 RID: 547
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000224 RID: 548
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000225 RID: 549
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000226 RID: 550
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000227 RID: 551
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000228 RID: 552
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000229 RID: 553
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x0400022A RID: 554
		private global::System.Windows.Forms.Label label10;

		// Token: 0x0400022B RID: 555
		private global::Janus.Windows.EditControls.UIComboBox cbokhoa;

		// Token: 0x0400022C RID: 556
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400022D RID: 557
		private global::Janus.Windows.EditControls.UIComboBox cbonhanvien;

		// Token: 0x0400022E RID: 558
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400022F RID: 559
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000230 RID: 560
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000231 RID: 561
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000232 RID: 562
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04000233 RID: 563
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000234 RID: 564
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000235 RID: 565
		private global::Janus.Windows.EditControls.UIComboBox cboNTNT;

		// Token: 0x04000236 RID: 566
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000237 RID: 567
		private global::Janus.Windows.EditControls.UICheckBox chkLoaitimkiem;

		// Token: 0x04000238 RID: 568
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000239 RID: 569
		private global::Janus.Windows.EditControls.UIComboBox cboHoadon;

		// Token: 0x0400023A RID: 570
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400023B RID: 571
		private global::Janus.Windows.EditControls.UICheckBox chkChitiet;

		// Token: 0x0400023C RID: 572
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x0400023D RID: 573
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x0400023E RID: 574
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x0400023F RID: 575
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000240 RID: 576
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04000241 RID: 577
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000242 RID: 578
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayThanhToan;

		// Token: 0x04000243 RID: 579
		private global::System.Windows.Forms.RadioButton radChotVet;

		// Token: 0x04000244 RID: 580
		private global::System.Windows.Forms.RadioButton radoChotMoi;

		// Token: 0x04000245 RID: 581
		private global::Janus.Windows.EditControls.UIButton cmdChotDanhSach;

		// Token: 0x04000246 RID: 582
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000247 RID: 583
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayChot;
	}
}
