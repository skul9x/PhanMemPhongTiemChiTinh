namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001F RID: 31
	public partial class frm_thongkechuyenvien : global::System.Windows.Forms.Form
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00035C04 File Offset: 0x00033E04
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00035C3C File Offset: 0x00033E3C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_thongkechuyenvien));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtBacSy = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtBenhVien = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.radChuyenDi = new global::System.Windows.Forms.RadioButton();
			this.txtTenBenh = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.radChuyenDen = new global::System.Windows.Forms.RadioButton();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboNTNT = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChuyendi = new global::Janus.Windows.GridEX.GridEX();
			this.grdChuyenDen = new global::Janus.Windows.GridEX.GridEX();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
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
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChuyendi).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChuyenDen).BeginInit();
			this.panel2.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			base.SuspendLayout();
			this.printDialog1.UseEXDialog = true;
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.txtBacSy);
			this.uiGroupBox2.Controls.Add(this.txtBenhVien);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.radChuyenDi);
			this.uiGroupBox2.Controls.Add(this.txtTenBenh);
			this.uiGroupBox2.Controls.Add(this.radChuyenDen);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.cboNTNT);
			this.uiGroupBox2.Controls.Add(this.label1);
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
			this.uiGroupBox2.Location = new global::System.Drawing.Point(3, 39);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1006, 505);
			this.uiGroupBox2.TabIndex = 115;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label6.Location = new global::System.Drawing.Point(491, 27);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(97, 15);
			this.label6.TabIndex = 611;
			this.label6.Text = "Bác sỹ chuyển:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBacSy._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtBacSy._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBacSy._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBacSy.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBacSy.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBacSy.AutoCompleteList");
			this.txtBacSy.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBacSy.CaseSensitive = false;
			this.txtBacSy.CompareNoID = true;
			this.txtBacSy.DefaultCode = "-1";
			this.txtBacSy.DefaultID = "-1";
			this.txtBacSy.Drug_ID = null;
			this.txtBacSy.ExtraWidth = 0;
			this.txtBacSy.FillValueAfterSelect = false;
			this.txtBacSy.Location = new global::System.Drawing.Point(594, 25);
			this.txtBacSy.MaxHeight = 289;
			this.txtBacSy.MinTypedCharacters = 2;
			this.txtBacSy.MyCode = "-1";
			this.txtBacSy.MyID = "-1";
			this.txtBacSy.MyText = "";
			this.txtBacSy.Name = "txtBacSy";
			this.txtBacSy.RaiseEvent = false;
			this.txtBacSy.RaiseEventEnter = false;
			this.txtBacSy.RaiseEventEnterWhenEmpty = false;
			this.txtBacSy.SelectedIndex = -1;
			this.txtBacSy.Size = new global::System.Drawing.Size(352, 21);
			this.txtBacSy.splitChar = '@';
			this.txtBacSy.splitCharIDAndCode = '#';
			this.txtBacSy.TabIndex = 610;
			this.txtBacSy.TakeCode = false;
			this.txtBacSy.txtMyCode = null;
			this.txtBacSy.txtMyCode_Edit = null;
			this.txtBacSy.txtMyID = null;
			this.txtBacSy.txtMyID_Edit = null;
			this.txtBacSy.txtMyName = null;
			this.txtBacSy.txtMyName_Edit = null;
			this.txtBacSy.txtNext = null;
			this.txtBenhVien._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtBenhVien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhVien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBenhVien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBenhVien.AutoCompleteList");
			this.txtBenhVien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBenhVien.CaseSensitive = false;
			this.txtBenhVien.CompareNoID = true;
			this.txtBenhVien.DefaultCode = "-1";
			this.txtBenhVien.DefaultID = "-1";
			this.txtBenhVien.Drug_ID = null;
			this.txtBenhVien.ExtraWidth = 0;
			this.txtBenhVien.FillValueAfterSelect = false;
			this.txtBenhVien.Location = new global::System.Drawing.Point(138, 78);
			this.txtBenhVien.MaxHeight = -1;
			this.txtBenhVien.MinTypedCharacters = 2;
			this.txtBenhVien.MyCode = "-1";
			this.txtBenhVien.MyID = "-1";
			this.txtBenhVien.MyText = "";
			this.txtBenhVien.Name = "txtBenhVien";
			this.txtBenhVien.RaiseEvent = false;
			this.txtBenhVien.RaiseEventEnter = false;
			this.txtBenhVien.RaiseEventEnterWhenEmpty = false;
			this.txtBenhVien.SelectedIndex = -1;
			this.txtBenhVien.Size = new global::System.Drawing.Size(352, 21);
			this.txtBenhVien.splitChar = '@';
			this.txtBenhVien.splitCharIDAndCode = '#';
			this.txtBenhVien.TabIndex = 609;
			this.txtBenhVien.TakeCode = false;
			this.txtBenhVien.txtMyCode = null;
			this.txtBenhVien.txtMyCode_Edit = null;
			this.txtBenhVien.txtMyID = null;
			this.txtBenhVien.txtMyID_Edit = null;
			this.txtBenhVien.txtMyName = null;
			this.txtBenhVien.txtMyName_Edit = null;
			this.txtBenhVien.txtNext = null;
			this.label5.Location = new global::System.Drawing.Point(496, 81);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(92, 15);
			this.label5.TabIndex = 608;
			this.label5.Text = "Tên bệnh:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.radChuyenDi.AutoSize = true;
			this.radChuyenDi.Checked = true;
			this.radChuyenDi.Location = new global::System.Drawing.Point(598, 108);
			this.radChuyenDi.Name = "radChuyenDi";
			this.radChuyenDi.Size = new global::System.Drawing.Size(80, 19);
			this.radChuyenDi.TabIndex = 1;
			this.radChuyenDi.TabStop = true;
			this.radChuyenDi.Text = "Chuyển đi";
			this.radChuyenDi.UseVisualStyleBackColor = true;
			this.radChuyenDi.CheckedChanged += new global::System.EventHandler(this.radChuyenDi_CheckedChanged);
			this.txtTenBenh._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtTenBenh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBenh._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTenBenh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTenBenh.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTenBenh.AutoCompleteList");
			this.txtTenBenh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenBenh.CaseSensitive = false;
			this.txtTenBenh.CompareNoID = true;
			this.txtTenBenh.DefaultCode = "-1";
			this.txtTenBenh.DefaultID = "-1";
			this.txtTenBenh.Drug_ID = null;
			this.txtTenBenh.ExtraWidth = 0;
			this.txtTenBenh.FillValueAfterSelect = false;
			this.txtTenBenh.Location = new global::System.Drawing.Point(594, 78);
			this.txtTenBenh.MaxHeight = 289;
			this.txtTenBenh.MinTypedCharacters = 2;
			this.txtTenBenh.MyCode = "-1";
			this.txtTenBenh.MyID = "-1";
			this.txtTenBenh.MyText = "";
			this.txtTenBenh.Name = "txtTenBenh";
			this.txtTenBenh.RaiseEvent = false;
			this.txtTenBenh.RaiseEventEnter = false;
			this.txtTenBenh.RaiseEventEnterWhenEmpty = false;
			this.txtTenBenh.SelectedIndex = -1;
			this.txtTenBenh.Size = new global::System.Drawing.Size(352, 21);
			this.txtTenBenh.splitChar = '@';
			this.txtTenBenh.splitCharIDAndCode = '#';
			this.txtTenBenh.TabIndex = 607;
			this.txtTenBenh.TakeCode = false;
			this.txtTenBenh.txtMyCode = null;
			this.txtTenBenh.txtMyCode_Edit = null;
			this.txtTenBenh.txtMyID = null;
			this.txtTenBenh.txtMyID_Edit = null;
			this.txtTenBenh.txtMyName = null;
			this.txtTenBenh.txtMyName_Edit = null;
			this.txtTenBenh.txtNext = null;
			this.radChuyenDen.AutoSize = true;
			this.radChuyenDen.Location = new global::System.Drawing.Point(733, 108);
			this.radChuyenDen.Name = "radChuyenDen";
			this.radChuyenDen.Size = new global::System.Drawing.Size(91, 19);
			this.radChuyenDen.TabIndex = 0;
			this.radChuyenDen.Text = "Chuyển đến";
			this.radChuyenDen.UseVisualStyleBackColor = true;
			this.radChuyenDen.CheckedChanged += new global::System.EventHandler(this.radChuyenDen_CheckedChanged);
			this.label4.Location = new global::System.Drawing.Point(11, 80);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(121, 16);
			this.label4.TabIndex = 270;
			this.label4.Text = "Bệnh viện:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboNTNT.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Ngoại trú";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nội trú";
			uicomboBoxItem3.Value = 1;
			this.cboNTNT.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboNTNT.Location = new global::System.Drawing.Point(138, 48);
			this.cboNTNT.Name = "cboNTNT";
			this.cboNTNT.Size = new global::System.Drawing.Size(352, 21);
			this.cboNTNT.TabIndex = 1;
			this.cboNTNT.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label1.Location = new global::System.Drawing.Point(11, 50);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(121, 16);
			this.label1.TabIndex = 269;
			this.label1.Text = "Loại điều trị:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(292, 111);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(57, 15);
			this.label2.TabIndex = 58;
			this.label2.Text = "đến ngày";
			this.panel1.Controls.Add(this.grdChuyendi);
			this.panel1.Controls.Add(this.grdChuyenDen);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Location = new global::System.Drawing.Point(3, 152);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1000, 350);
			this.panel1.TabIndex = 56;
			this.grdChuyendi.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChuyendi_DesignTimeLayout.LayoutString");
			this.grdChuyendi.DesignTimeLayout = gridEXLayout;
			this.grdChuyendi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChuyendi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChuyendi.GroupByBoxVisible = false;
			this.grdChuyendi.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChuyendi.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdChuyendi.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdChuyendi.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdChuyendi.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChuyendi.Location = new global::System.Drawing.Point(0, 0);
			this.grdChuyendi.Name = "grdChuyendi";
			this.grdChuyendi.RecordNavigator = true;
			this.grdChuyendi.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChuyendi.Size = new global::System.Drawing.Size(1000, 298);
			this.grdChuyendi.TabIndex = 120;
			this.grdChuyendi.TabStop = false;
			this.grdChuyendi.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChuyendi.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChuyendi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdChuyenDen.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdChuyenDen_DesignTimeLayout.LayoutString");
			this.grdChuyenDen.DesignTimeLayout = gridEXLayout2;
			this.grdChuyenDen.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChuyenDen.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChuyenDen.GroupByBoxVisible = false;
			this.grdChuyenDen.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChuyenDen.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdChuyenDen.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdChuyenDen.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdChuyenDen.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChuyenDen.Location = new global::System.Drawing.Point(0, 0);
			this.grdChuyenDen.Name = "grdChuyenDen";
			this.grdChuyenDen.RecordNavigator = true;
			this.grdChuyenDen.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChuyenDen.Size = new global::System.Drawing.Size(1000, 298);
			this.grdChuyenDen.TabIndex = 118;
			this.grdChuyenDen.TabStop = false;
			this.grdChuyenDen.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChuyenDen.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChuyenDen.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.panel2.Controls.Add(this.cmdExportToExcel);
			this.panel2.Controls.Add(this.dtNgayInPhieu);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.cmdExit);
			this.panel2.Controls.Add(this.cmdPrint);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(0, 298);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1000, 52);
			this.panel2.TabIndex = 119;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(389, 10);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(119, 34);
			this.cmdExportToExcel.TabIndex = 10;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(65, 16);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(106, 21);
			this.dtNgayInPhieu.TabIndex = 12;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtNgayInPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(11, 19);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(639, 10);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(119, 34);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(514, 10);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(119, 34);
			this.cmdPrint.TabIndex = 9;
			this.cmdPrint.Text = "In báo cáo";
			this.cmdPrint.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdPrint.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cboDoituongKCB.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(594, 50);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(352, 21);
			this.cboDoituongKCB.TabIndex = 2;
			this.cboDoituongKCB.Text = "Chọn loại đối tượng KCB";
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label10.Location = new global::System.Drawing.Point(493, 53);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(97, 15);
			this.label10.TabIndex = 54;
			this.label10.Text = "Đối tượng KCB:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbokhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbokhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbokhoa.Location = new global::System.Drawing.Point(138, 22);
			this.cbokhoa.Name = "cbokhoa";
			this.cbokhoa.SelectInDataSource = true;
			this.cbokhoa.Size = new global::System.Drawing.Size(352, 21);
			this.cbokhoa.TabIndex = 0;
			this.cbokhoa.Text = "Chọn khoa KCB";
			this.cbokhoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label11.Location = new global::System.Drawing.Point(11, 25);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(121, 15);
			this.label11.TabIndex = 52;
			this.label11.Text = "Khoa KCB:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Location = new global::System.Drawing.Point(355, 108);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(135, 21);
			this.dtToDate.TabIndex = 7;
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 106);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(150, 21);
			this.dtFromDate.TabIndex = 6;
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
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
			this.tabControl1.Size = new global::System.Drawing.Size(1020, 573);
			this.tabControl1.TabIndex = 116;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.uiGroupBox2);
			this.tabPage1.Controls.Add(this.baocaO_TIEUDE1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(1012, 547);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Thông kê chuyển viện";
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
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1006, 36);
			this.baocaO_TIEUDE1.TabIndex = 114;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO  CÁO THỐNG KÊ CHUYỂN VIỆN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1020, 573);
			base.Controls.Add(this.tabControl1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_thongkechuyenvien";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo thu viện phí";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChuyendi).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdChuyenDen).EndInit();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040002EF RID: 751
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040002F0 RID: 752
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040002F1 RID: 753
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040002F2 RID: 754
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040002F3 RID: 755
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040002F4 RID: 756
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040002F5 RID: 757
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x040002F6 RID: 758
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040002F7 RID: 759
		private global::Janus.Windows.EditControls.UIComboBox cbokhoa;

		// Token: 0x040002F8 RID: 760
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040002F9 RID: 761
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040002FA RID: 762
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040002FB RID: 763
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040002FC RID: 764
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040002FD RID: 765
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040002FE RID: 766
		private global::Janus.Windows.EditControls.UIComboBox cboNTNT;

		// Token: 0x040002FF RID: 767
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000300 RID: 768
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000301 RID: 769
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04000302 RID: 770
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04000303 RID: 771
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000304 RID: 772
		private global::System.Windows.Forms.RadioButton radChuyenDi;

		// Token: 0x04000305 RID: 773
		private global::System.Windows.Forms.RadioButton radChuyenDen;

		// Token: 0x04000306 RID: 774
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtTenBenh;

		// Token: 0x04000307 RID: 775
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBenhVien;

		// Token: 0x04000308 RID: 776
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000309 RID: 777
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400030A RID: 778
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBacSy;

		// Token: 0x0400030B RID: 779
		private global::Janus.Windows.GridEX.GridEX grdChuyenDen;

		// Token: 0x0400030C RID: 780
		private global::Janus.Windows.GridEX.GridEX grdChuyendi;

		// Token: 0x0400030D RID: 781
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400030E RID: 782
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x0400030F RID: 783
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000310 RID: 784
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000311 RID: 785
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000312 RID: 786
		private global::Janus.Windows.EditControls.UIButton cmdPrint;
	}
}
