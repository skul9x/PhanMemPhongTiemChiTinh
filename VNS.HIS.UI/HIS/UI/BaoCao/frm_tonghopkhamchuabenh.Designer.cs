namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001E RID: 30
	public partial class frm_tonghopkhamchuabenh : global::System.Windows.Forms.Form
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x0003379C File Offset: 0x0003199C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000337D4 File Offset: 0x000319D4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_tonghopkhamchuabenh));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radTongHop = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radChitiet = new global::Janus.Windows.EditControls.UIRadioButton();
			this.cboGT = new global::Janus.Windows.EditControls.UIComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien();
			this.label8 = new global::System.Windows.Forms.Label();
			this.chkLoaitimkiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.cbokhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboNTNT = new global::Janus.Windows.EditControls.UIComboBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.panel2.SuspendLayout();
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
			this.cmdExportToExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click_1);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(88, 19);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 12;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtNgayInPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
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
			this.cmdPrint.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(639, 13);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.uiGroupBox2.Controls.Add(this.cboNTNT);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.radTongHop);
			this.uiGroupBox2.Controls.Add(this.radChitiet);
			this.uiGroupBox2.Controls.Add(this.cboGT);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.txtNhanvien);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.chkLoaitimkiem);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label10);
			this.uiGroupBox2.Controls.Add(this.cbokhoa);
			this.uiGroupBox2.Controls.Add(this.label11);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(3, 56);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1058, 488);
			this.uiGroupBox2.TabIndex = 115;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.radTongHop.Location = new global::System.Drawing.Point(587, 103);
			this.radTongHop.Name = "radTongHop";
			this.radTongHop.Size = new global::System.Drawing.Size(106, 30);
			this.radTongHop.TabIndex = 130;
			this.radTongHop.Text = "Tổng hợp";
			this.radTongHop.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.radChitiet.Checked = true;
			this.radChitiet.Location = new global::System.Drawing.Point(486, 103);
			this.radChitiet.Name = "radChitiet";
			this.radChitiet.Size = new global::System.Drawing.Size(72, 30);
			this.radChitiet.TabIndex = 129;
			this.radChitiet.TabStop = true;
			this.radChitiet.Text = "Chi tiết";
			this.radChitiet.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cboGT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Giới tính";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nam";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nữ";
			uicomboBoxItem3.Value = 1;
			this.cboGT.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboGT.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboGT.Location = new global::System.Drawing.Point(849, 53);
			this.cboGT.Name = "cboGT";
			this.cboGT.SelectedIndex = 0;
			this.cboGT.SelectInDataSource = true;
			this.cboGT.Size = new global::System.Drawing.Size(92, 21);
			this.cboGT.TabIndex = 128;
			this.cboGT.Text = "Giới tính";
			this.cboGT.Visible = false;
			this.cboGT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label6.Location = new global::System.Drawing.Point(767, 52);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(75, 22);
			this.label6.TabIndex = 127;
			this.label6.Text = "Giới tính: ";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.Visible = false;
			this.txtNhanvien._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNhanvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvien.AutoCompleteList");
			this.txtNhanvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhanvien.CaseSensitive = false;
			this.txtNhanvien.CompareNoID = true;
			this.txtNhanvien.DefaultCode = "-1";
			this.txtNhanvien.DefaultID = "-1";
			this.txtNhanvien.Drug_ID = null;
			this.txtNhanvien.ExtraWidth = 0;
			this.txtNhanvien.FillValueAfterSelect = false;
			this.txtNhanvien.LOAI_NHANVIEN = null;
			this.txtNhanvien.Location = new global::System.Drawing.Point(138, 76);
			this.txtNhanvien.MaxHeight = 100;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = false;
			this.txtNhanvien.RaiseEventEnter = false;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = false;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(315, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 59;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.label8.Location = new global::System.Drawing.Point(11, 81);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(121, 15);
			this.label8.TabIndex = 60;
			this.label8.Text = "Thu ngân viên:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkLoaitimkiem.Checked = true;
			this.chkLoaitimkiem.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkLoaitimkiem.ForeColor = global::System.Drawing.Color.Navy;
			this.chkLoaitimkiem.Location = new global::System.Drawing.Point(744, 35);
			this.chkLoaitimkiem.Name = "chkLoaitimkiem";
			this.chkLoaitimkiem.Size = new global::System.Drawing.Size(183, 23);
			this.chkLoaitimkiem.TabIndex = 8;
			this.chkLoaitimkiem.Text = "Dịch vụ chưa thanh toán";
			this.toolTip1.SetToolTip(this.chkLoaitimkiem, "Bỏ check sẽ tìm theo ngày chốt viện phí");
			this.chkLoaitimkiem.Visible = false;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(284, 108);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(28, 15);
			this.label2.TabIndex = 58;
			this.label2.Text = "đến";
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Location = new global::System.Drawing.Point(6, 147);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1046, 283);
			this.panel1.TabIndex = 56;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdChitiet.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdChitiet.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdChitiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdChitiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RecordNavigator = true;
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(1046, 283);
			this.grdChitiet.TabIndex = 21;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdChitiet.FormattingRow += new global::Janus.Windows.GridEX.RowLoadEventHandler(this.grdChitiet_FormattingRow);
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(138, 49);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(600, 21);
			this.cboDoituongKCB.TabIndex = 2;
			this.cboDoituongKCB.Text = "Chọn loại đối tượng KCB";
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label10.Location = new global::System.Drawing.Point(11, 53);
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
			this.cbokhoa.Size = new global::System.Drawing.Size(600, 21);
			this.cbokhoa.TabIndex = 0;
			this.cbokhoa.Text = "Chọn khoa KCB";
			this.cbokhoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label11.Location = new global::System.Drawing.Point(11, 25);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(121, 15);
			this.label11.TabIndex = 52;
			this.label11.Text = "Khoa KCB:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtToDate.Location = new global::System.Drawing.Point(326, 106);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(127, 21);
			this.dtToDate.TabIndex = 7;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 106);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(140, 21);
			this.dtFromDate.TabIndex = 6;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.ForeColor = global::System.Drawing.Color.Navy;
			this.chkByDate.Location = new global::System.Drawing.Point(67, 106);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(65, 23);
			this.chkByDate.TabIndex = 5;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1072, 573);
			this.tabControl1.TabIndex = 116;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.panel2);
			this.tabPage1.Controls.Add(this.uiGroupBox2);
			this.tabPage1.Controls.Add(this.baocaO_TIEUDE1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(1064, 547);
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
			this.panel2.Size = new global::System.Drawing.Size(1058, 52);
			this.panel2.TabIndex = 115;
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
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1058, 53);
			this.baocaO_TIEUDE1.TabIndex = 114;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO THỐNG KÊ KHÁM CHỮA BỆNH";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(468, 77);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(75, 22);
			this.label1.TabIndex = 131;
			this.label1.Text = "Trạng thái:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboNTNT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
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
			this.cboNTNT.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboNTNT.Location = new global::System.Drawing.Point(540, 76);
			this.cboNTNT.Name = "cboNTNT";
			this.cboNTNT.SelectInDataSource = true;
			this.cboNTNT.Size = new global::System.Drawing.Size(198, 21);
			this.cboNTNT.TabIndex = 132;
			this.cboNTNT.Text = "Tất cả";
			this.cboNTNT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1072, 573);
			base.Controls.Add(this.tabControl1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_tonghopkhamchuabenh";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo thu viện phí";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040002C5 RID: 709
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040002C6 RID: 710
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040002C7 RID: 711
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040002C8 RID: 712
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040002C9 RID: 713
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040002CA RID: 714
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x040002CB RID: 715
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040002CC RID: 716
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x040002CD RID: 717
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040002CE RID: 718
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040002CF RID: 719
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040002D0 RID: 720
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x040002D1 RID: 721
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040002D2 RID: 722
		private global::Janus.Windows.EditControls.UIComboBox cbokhoa;

		// Token: 0x040002D3 RID: 723
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040002D4 RID: 724
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040002D5 RID: 725
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040002D6 RID: 726
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040002D7 RID: 727
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040002D8 RID: 728
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040002D9 RID: 729
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040002DA RID: 730
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x040002DB RID: 731
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x040002DC RID: 732
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x040002DD RID: 733
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040002DE RID: 734
		private global::Janus.Windows.EditControls.UICheckBox chkLoaitimkiem;

		// Token: 0x040002DF RID: 735
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien txtNhanvien;

		// Token: 0x040002E0 RID: 736
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040002E1 RID: 737
		private global::Janus.Windows.EditControls.UIComboBox cboGT;

		// Token: 0x040002E2 RID: 738
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040002E3 RID: 739
		private global::Janus.Windows.EditControls.UIRadioButton radTongHop;

		// Token: 0x040002E4 RID: 740
		private global::Janus.Windows.EditControls.UIRadioButton radChitiet;

		// Token: 0x040002E5 RID: 741
		private global::Janus.Windows.EditControls.UIComboBox cboNTNT;

		// Token: 0x040002E6 RID: 742
		private global::System.Windows.Forms.Label label1;
	}
}
