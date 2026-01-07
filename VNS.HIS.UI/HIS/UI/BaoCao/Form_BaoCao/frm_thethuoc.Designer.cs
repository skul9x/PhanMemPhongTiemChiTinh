namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000037 RID: 55
	public partial class frm_thethuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x00074EF4 File Offset: 0x000730F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00074F2C File Offset: 0x0007312C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_thethuoc));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem7 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem8 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem9 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem10 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem11 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem12 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem13 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem14 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem15 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem16 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtkho = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkThekhoThang = new global::Janus.Windows.EditControls.UICheckBox();
			this.optNgay = new global::System.Windows.Forms.RadioButton();
			this.dtpNam = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.optNam = new global::System.Windows.Forms.RadioButton();
			this.cboQuy = new global::Janus.Windows.EditControls.UIComboBox();
			this.optQuy = new global::System.Windows.Forms.RadioButton();
			this.cboThang = new global::Janus.Windows.EditControls.UIComboBox();
			this.optThang = new global::System.Windows.Forms.RadioButton();
			this.chkSimple = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkChanle = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblLoaikho = new global::System.Windows.Forms.Label();
			this.chkThekhochitiet = new global::Janus.Windows.EditControls.UICheckBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdThethuoc = new global::Janus.Windows.GridEX.GridEX();
			this.grdListKhoChan = new global::Janus.Windows.GridEX.GridEX();
			this.grdThethuoctutruc = new global::Janus.Windows.GridEX.GridEX();
			this.grdListChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdListKhole = new global::Janus.Windows.GridEX.GridEX();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.chkBiendong = new global::Janus.Windows.EditControls.UICheckBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radThekhoThang = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radSimple = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radThekhochitiet = new global::Janus.Windows.EditControls.UIRadioButton();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.radThekhotheongay = new global::Janus.Windows.EditControls.UIRadioButton();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThethuoc).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoChan).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdThethuoctutruc).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhole).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1082, 66);
			this.panel1.TabIndex = 1;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_THETHUOC_KHOCHAN";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1082, 66);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "THẺ THUỐC KHO CHẴN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(6, 636);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(51, 15);
			this.label1.TabIndex = 7;
			this.label1.Text = "Ngày in ";
			this.dtNgayIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayIn.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayIn.Location = new global::System.Drawing.Point(69, 634);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(134, 21);
			this.dtNgayIn.TabIndex = 13;
			this.dtNgayIn.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.cmdBaoCao.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdBaoCao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdBaoCao.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBaoCao.Image");
			this.cmdBaoCao.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdBaoCao.Location = new global::System.Drawing.Point(520, 628);
			this.cmdBaoCao.Name = "cmdBaoCao";
			this.cmdBaoCao.Size = new global::System.Drawing.Size(124, 30);
			this.cmdBaoCao.TabIndex = 16;
			this.cmdBaoCao.Text = "In báo cáo";
			this.cmdBaoCao.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdBaoCao.Click += new global::System.EventHandler(this.cmdBaoCao_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(650, 628);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(124, 30);
			this.cmdExit.TabIndex = 18;
			this.cmdExit.Text = "Thoát ";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.uiGroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.txtkho);
			this.uiGroupBox1.Controls.Add(this.chkThekhoThang);
			this.uiGroupBox1.Controls.Add(this.optNgay);
			this.uiGroupBox1.Controls.Add(this.dtpNam);
			this.uiGroupBox1.Controls.Add(this.optNam);
			this.uiGroupBox1.Controls.Add(this.cboQuy);
			this.uiGroupBox1.Controls.Add(this.optQuy);
			this.uiGroupBox1.Controls.Add(this.cboThang);
			this.uiGroupBox1.Controls.Add(this.optThang);
			this.uiGroupBox1.Controls.Add(this.chkSimple);
			this.uiGroupBox1.Controls.Add(this.chkChanle);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.lblLoaikho);
			this.uiGroupBox1.Controls.Add(this.chkThekhochitiet);
			this.uiGroupBox1.Controls.Add(this.panel2);
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.txtLoaithuoc);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.chkBiendong);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboKho);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.uiGroupBox2);
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 63);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1082, 556);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin báo cáo";
			this.txtkho._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtkho._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtkho._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtkho.AutoCompleteList = null;
			this.txtkho.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtkho.CaseSensitive = false;
			this.txtkho.CompareNoID = true;
			this.txtkho.DefaultCode = "-1";
			this.txtkho.DefaultID = "-1";
			this.txtkho.Drug_ID = null;
			this.txtkho.ExtraWidth = 0;
			this.txtkho.FillValueAfterSelect = false;
			this.txtkho.Location = new global::System.Drawing.Point(312, 20);
			this.txtkho.MaxHeight = 289;
			this.txtkho.MinTypedCharacters = 2;
			this.txtkho.MyCode = "-1";
			this.txtkho.MyID = "-1";
			this.txtkho.MyText = "";
			this.txtkho.Name = "txtkho";
			this.txtkho.RaiseEvent = true;
			this.txtkho.RaiseEventEnter = true;
			this.txtkho.RaiseEventEnterWhenEmpty = true;
			this.txtkho.SelectedIndex = -1;
			this.txtkho.Size = new global::System.Drawing.Size(581, 21);
			this.txtkho.splitChar = '@';
			this.txtkho.splitCharIDAndCode = '#';
			this.txtkho.TabIndex = 465;
			this.txtkho.TakeCode = false;
			this.txtkho.txtMyCode = null;
			this.txtkho.txtMyCode_Edit = null;
			this.txtkho.txtMyID = null;
			this.txtkho.txtMyID_Edit = null;
			this.txtkho.txtMyName = null;
			this.txtkho.txtMyName_Edit = null;
			this.txtkho.txtNext = null;
			this.txtkho._OnSelectionChanged += new global::VNS.HIS.UCs.AutoCompleteTextbox.OnSelectionChanged(this.txtkho__OnSelectionChanged);
			this.txtkho._OnEnterMe += new global::VNS.HIS.UCs.AutoCompleteTextbox.OnEnterMe(this.txtkho__OnEnterMe);
			this.txtkho.TextChanged += new global::System.EventHandler(this.txtkho_TextChanged);
			this.chkThekhoThang.Location = new global::System.Drawing.Point(21, 31);
			this.chkThekhoThang.Name = "chkThekhoThang";
			this.chkThekhoThang.Size = new global::System.Drawing.Size(208, 23);
			this.chkThekhoThang.TabIndex = 41;
			this.chkThekhoThang.TabStop = false;
			this.chkThekhoThang.Text = "Thẻ xuất nhập tồn theo tháng";
			this.toolTip1.SetToolTip(this.chkThekhoThang, "Chọn mục này nếu muốn báo cáo chỉ quan tâm đến 4 yếu tố: Tồn đầu, Nhập, Xuất, Tồn cuối. Không chi tiết sâu đến các mức khác");
			this.chkThekhoThang.Visible = false;
			this.chkThekhoThang.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkThekhoThang.CheckedChanged += new global::System.EventHandler(this.chkThekhoThang_CheckedChanged);
			this.optNgay.AutoSize = true;
			this.optNgay.Checked = true;
			this.optNgay.Location = new global::System.Drawing.Point(237, 97);
			this.optNgay.Name = "optNgay";
			this.optNgay.Size = new global::System.Drawing.Size(72, 19);
			this.optNgay.TabIndex = 8;
			this.optNgay.TabStop = true;
			this.optNgay.Text = "Từ ngày:";
			this.optNgay.UseVisualStyleBackColor = true;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNam.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNam.Location = new global::System.Drawing.Point(780, 72);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new global::System.Drawing.Size(113, 21);
			this.dtpNam.TabIndex = 7;
			this.dtpNam.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.dtpNam.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.optNam.AutoSize = true;
			this.optNam.Location = new global::System.Drawing.Point(688, 73);
			this.optNam.Name = "optNam";
			this.optNam.Size = new global::System.Drawing.Size(86, 19);
			this.optNam.TabIndex = 6;
			this.optNam.Text = "Theo Năm:";
			this.optNam.UseVisualStyleBackColor = true;
			this.optNam.CheckedChanged += new global::System.EventHandler(this.optNam_CheckedChanged);
			this.cboQuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Quý 1";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Quý 2";
			uicomboBoxItem2.Value = 2;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Quý 3";
			uicomboBoxItem3.Value = 3;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Quý 4";
			uicomboBoxItem4.Value = 4;
			this.cboQuy.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboQuy.Location = new global::System.Drawing.Point(543, 72);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new global::System.Drawing.Size(139, 21);
			this.cboQuy.TabIndex = 5;
			this.cboQuy.Text = "Chọn Quý";
			this.cboQuy.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboQuy.SelectedIndexChanged += new global::System.EventHandler(this.cboQuy_SelectedIndexChanged);
			this.optQuy.AutoSize = true;
			this.optQuy.Location = new global::System.Drawing.Point(457, 72);
			this.optQuy.Name = "optQuy";
			this.optQuy.Size = new global::System.Drawing.Size(80, 19);
			this.optQuy.TabIndex = 4;
			this.optQuy.Text = "Theo Quý:";
			this.optQuy.UseVisualStyleBackColor = true;
			this.optQuy.CheckedChanged += new global::System.EventHandler(this.optQuy_CheckedChanged);
			this.cboThang.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Tháng 1";
			uicomboBoxItem5.Value = "1";
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Tháng 2";
			uicomboBoxItem6.Value = "2";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Tháng 3";
			uicomboBoxItem7.Value = "3";
			uicomboBoxItem8.FormatStyle.Alpha = 0;
			uicomboBoxItem8.IsSeparator = false;
			uicomboBoxItem8.Text = "Tháng 4";
			uicomboBoxItem8.Value = "4";
			uicomboBoxItem9.FormatStyle.Alpha = 0;
			uicomboBoxItem9.IsSeparator = false;
			uicomboBoxItem9.Text = "Tháng 5";
			uicomboBoxItem9.Value = "5";
			uicomboBoxItem10.FormatStyle.Alpha = 0;
			uicomboBoxItem10.IsSeparator = false;
			uicomboBoxItem10.Text = "Tháng 6";
			uicomboBoxItem10.Value = "6";
			uicomboBoxItem11.FormatStyle.Alpha = 0;
			uicomboBoxItem11.IsSeparator = false;
			uicomboBoxItem11.Text = "Tháng 7";
			uicomboBoxItem11.Value = "7";
			uicomboBoxItem12.FormatStyle.Alpha = 0;
			uicomboBoxItem12.IsSeparator = false;
			uicomboBoxItem12.Text = "Tháng 8";
			uicomboBoxItem12.Value = "8";
			uicomboBoxItem13.FormatStyle.Alpha = 0;
			uicomboBoxItem13.IsSeparator = false;
			uicomboBoxItem13.Text = "Tháng 9";
			uicomboBoxItem13.Value = "9";
			uicomboBoxItem14.FormatStyle.Alpha = 0;
			uicomboBoxItem14.IsSeparator = false;
			uicomboBoxItem14.Text = "Tháng 10";
			uicomboBoxItem14.Value = "10";
			uicomboBoxItem15.FormatStyle.Alpha = 0;
			uicomboBoxItem15.IsSeparator = false;
			uicomboBoxItem15.Text = "Tháng 11";
			uicomboBoxItem15.Value = "11";
			uicomboBoxItem16.FormatStyle.Alpha = 0;
			uicomboBoxItem16.IsSeparator = false;
			uicomboBoxItem16.Text = "Tháng 12";
			uicomboBoxItem16.Value = "12";
			this.cboThang.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem5,
				uicomboBoxItem6,
				uicomboBoxItem7,
				uicomboBoxItem8,
				uicomboBoxItem9,
				uicomboBoxItem10,
				uicomboBoxItem11,
				uicomboBoxItem12,
				uicomboBoxItem13,
				uicomboBoxItem14,
				uicomboBoxItem15,
				uicomboBoxItem16
			});
			this.cboThang.Location = new global::System.Drawing.Point(312, 72);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new global::System.Drawing.Size(139, 21);
			this.cboThang.TabIndex = 3;
			this.cboThang.Text = "Chọn tháng";
			this.cboThang.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboThang.SelectedIndexChanged += new global::System.EventHandler(this.cboThang_SelectedIndexChanged);
			this.optThang.AutoSize = true;
			this.optThang.Location = new global::System.Drawing.Point(215, 72);
			this.optThang.Name = "optThang";
			this.optThang.Size = new global::System.Drawing.Size(94, 19);
			this.optThang.TabIndex = 2;
			this.optThang.Text = "Theo Tháng:";
			this.optThang.UseVisualStyleBackColor = true;
			this.optThang.CheckedChanged += new global::System.EventHandler(this.optThang_CheckedChanged);
			this.chkSimple.Location = new global::System.Drawing.Point(21, 75);
			this.chkSimple.Name = "chkSimple";
			this.chkSimple.Size = new global::System.Drawing.Size(146, 23);
			this.chkSimple.TabIndex = 11;
			this.chkSimple.TabStop = false;
			this.chkSimple.Text = "Thẻ xuất nhập tồn?";
			this.toolTip1.SetToolTip(this.chkSimple, "Chọn mục này nếu muốn báo cáo chỉ quan tâm đến 4 yếu tố: Tồn đầu, Nhập, Xuất, Tồn cuối. Không chi tiết sâu đến các mức khác");
			this.chkSimple.Visible = false;
			this.chkSimple.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkChanle.Location = new global::System.Drawing.Point(780, 46);
			this.chkChanle.Name = "chkChanle";
			this.chkChanle.Size = new global::System.Drawing.Size(158, 23);
			this.chkChanle.TabIndex = 13;
			this.chkChanle.TabStop = false;
			this.chkChanle.Text = "Báo cáo theo kho chẵn?";
			this.toolTip1.SetToolTip(this.chkChanle, componentResourceManager.GetString("chkChanle.ToolTip"));
			this.chkChanle.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.Location = new global::System.Drawing.Point(485, 99);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(52, 20);
			this.label2.TabIndex = 40;
			this.label2.Text = "đến";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblLoaikho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblLoaikho.ForeColor = global::System.Drawing.Color.Navy;
			this.lblLoaikho.Location = new global::System.Drawing.Point(899, 20);
			this.lblLoaikho.Name = "lblLoaikho";
			this.lblLoaikho.Size = new global::System.Drawing.Size(114, 20);
			this.lblLoaikho.TabIndex = 39;
			this.lblLoaikho.Text = "(Kho chẵn)";
			this.lblLoaikho.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkThekhochitiet.Checked = true;
			this.chkThekhochitiet.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkThekhochitiet.Location = new global::System.Drawing.Point(21, 55);
			this.chkThekhochitiet.Name = "chkThekhochitiet";
			this.chkThekhochitiet.Size = new global::System.Drawing.Size(146, 23);
			this.chkThekhochitiet.TabIndex = 12;
			this.chkThekhochitiet.TabStop = false;
			this.chkThekhochitiet.Text = "Thẻ kho chi tiết?";
			this.toolTip1.SetToolTip(this.chkThekhochitiet, "Chọn mục này nếu muốn báo cáo theo mức chi tiết(Thông tư 22 MS: 04D/BV-01). Nếu không chọn mục này thì sẽ báo cáo theo mức tổng quát");
			this.chkThekhochitiet.Visible = false;
			this.chkThekhochitiet.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.grdThethuoc);
			this.panel2.Controls.Add(this.grdListKhoChan);
			this.panel2.Controls.Add(this.grdThethuoctutruc);
			this.panel2.Controls.Add(this.grdListChitiet);
			this.panel2.Controls.Add(this.grdListKhole);
			this.panel2.Location = new global::System.Drawing.Point(6, 153);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1072, 396);
			this.panel2.TabIndex = 37;
			this.grdThethuoc.AlternatingColors = true;
			this.grdThethuoc.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdThethuoc_DesignTimeLayout.LayoutString");
			this.grdThethuoc.DesignTimeLayout = gridEXLayout;
			this.grdThethuoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThethuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdThethuoc.GroupByBoxVisible = false;
			this.grdThethuoc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThethuoc.Location = new global::System.Drawing.Point(0, 0);
			this.grdThethuoc.Name = "grdThethuoc";
			this.grdThethuoc.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThethuoc.Size = new global::System.Drawing.Size(1072, 396);
			this.grdThethuoc.TabIndex = 12;
			this.grdThethuoc.TabStop = false;
			this.grdThethuoc.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThethuoc.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThethuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdListKhoChan.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdListKhoChan_DesignTimeLayout.LayoutString");
			this.grdListKhoChan.DesignTimeLayout = gridEXLayout2;
			this.grdListKhoChan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListKhoChan.GroupByBoxVisible = false;
			this.grdListKhoChan.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdListKhoChan.Location = new global::System.Drawing.Point(0, 0);
			this.grdListKhoChan.Name = "grdListKhoChan";
			this.grdListKhoChan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListKhoChan.Size = new global::System.Drawing.Size(1072, 396);
			this.grdListKhoChan.TabIndex = 12;
			this.grdListKhoChan.TabStop = false;
			this.grdListKhoChan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListKhoChan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdListKhoChan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdThethuoctutruc.AlternatingColors = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdThethuoctutruc_DesignTimeLayout.LayoutString");
			this.grdThethuoctutruc.DesignTimeLayout = gridEXLayout3;
			this.grdThethuoctutruc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThethuoctutruc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdThethuoctutruc.GroupByBoxVisible = false;
			this.grdThethuoctutruc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThethuoctutruc.Location = new global::System.Drawing.Point(0, 0);
			this.grdThethuoctutruc.Name = "grdThethuoctutruc";
			this.grdThethuoctutruc.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThethuoctutruc.Size = new global::System.Drawing.Size(1072, 396);
			this.grdThethuoctutruc.TabIndex = 13;
			this.grdThethuoctutruc.TabStop = false;
			this.grdThethuoctutruc.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThethuoctutruc.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThethuoctutruc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdListChitiet.AlternatingColors = true;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdListChitiet_DesignTimeLayout.LayoutString");
			this.grdListChitiet.DesignTimeLayout = gridEXLayout4;
			this.grdListChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListChitiet.GroupByBoxVisible = false;
			this.grdListChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdListChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdListChitiet.Name = "grdListChitiet";
			this.grdListChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListChitiet.Size = new global::System.Drawing.Size(1072, 396);
			this.grdListChitiet.TabIndex = 12;
			this.grdListChitiet.TabStop = false;
			this.grdListChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdListChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdListKhole.AlternatingColors = true;
			gridEXLayout5.LayoutString = componentResourceManager.GetString("grdListKhole_DesignTimeLayout.LayoutString");
			this.grdListKhole.DesignTimeLayout = gridEXLayout5;
			this.grdListKhole.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListKhole.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdListKhole.GroupByBoxVisible = false;
			this.grdListKhole.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdListKhole.Location = new global::System.Drawing.Point(0, 0);
			this.grdListKhole.Name = "grdListKhole";
			this.grdListKhole.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListKhole.Size = new global::System.Drawing.Size(1072, 396);
			this.grdListKhole.TabIndex = 12;
			this.grdListKhole.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListKhole.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdListKhole.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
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
			this.txtthuoc.FillValueAfterSelect = false;
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(312, 47);
			this.txtthuoc.MaxHeight = 278;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.MyText = "";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(370, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 1;
			this.txtthuoc.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtthuoc, "Chọn thuốc cần báo cáo");
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.txtLoaithuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtLoaithuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaithuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaithuoc.AutoCompleteList");
			this.txtLoaithuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaithuoc.CaseSensitive = false;
			this.txtLoaithuoc.CompareNoID = true;
			this.txtLoaithuoc.DefaultCode = "-1";
			this.txtLoaithuoc.DefaultID = "-1";
			this.txtLoaithuoc.Drug_ID = null;
			this.txtLoaithuoc.ExtraWidth = 0;
			this.txtLoaithuoc.FillValueAfterSelect = false;
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(6, 19);
			this.txtLoaithuoc.MaxHeight = -1;
			this.txtLoaithuoc.MinTypedCharacters = 2;
			this.txtLoaithuoc.MyCode = "-1";
			this.txtLoaithuoc.MyID = "-1";
			this.txtLoaithuoc.MyText = "";
			this.txtLoaithuoc.Name = "txtLoaithuoc";
			this.txtLoaithuoc.RaiseEvent = true;
			this.txtLoaithuoc.RaiseEventEnter = true;
			this.txtLoaithuoc.RaiseEventEnterWhenEmpty = true;
			this.txtLoaithuoc.SelectedIndex = -1;
			this.txtLoaithuoc.Size = new global::System.Drawing.Size(10, 21);
			this.txtLoaithuoc.splitChar = '@';
			this.txtLoaithuoc.splitCharIDAndCode = '#';
			this.txtLoaithuoc.TabIndex = 1;
			this.txtLoaithuoc.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtLoaithuoc, "Chọn nhóm thuốc(Có thể nhấn phím space(cách) để hiển thị tất cả các nhóm)");
			this.txtLoaithuoc.txtMyCode = null;
			this.txtLoaithuoc.txtMyCode_Edit = null;
			this.txtLoaithuoc.txtMyID = null;
			this.txtLoaithuoc.txtMyID_Edit = null;
			this.txtLoaithuoc.txtMyName = null;
			this.txtLoaithuoc.txtMyName_Edit = null;
			this.txtLoaithuoc.txtNext = null;
			this.txtLoaithuoc.Visible = false;
			this.label6.Location = new global::System.Drawing.Point(176, 48);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(130, 20);
			this.label6.TabIndex = 33;
			this.label6.Text = "Tên thuốc:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Location = new global::System.Drawing.Point(896, 53);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(23, 20);
			this.label7.TabIndex = 32;
			this.label7.Text = "Nhóm thuốc";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Visible = false;
			this.chkBiendong.Location = new global::System.Drawing.Point(780, 99);
			this.chkBiendong.Name = "chkBiendong";
			this.chkBiendong.Size = new global::System.Drawing.Size(220, 20);
			this.chkBiendong.TabIndex = 15;
			this.chkBiendong.TabStop = false;
			this.chkBiendong.Text = "Chỉ lấy dữ liệu thuốc có biến động?";
			this.toolTip1.SetToolTip(this.chkBiendong, "Nhấn vào đây nếu chỉ muốn lấy các thuốc có biến động: Nhập hoặc Xuất. Không check sẽ lấy tất cả các thuốc trong kho");
			this.chkBiendong.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label3.Location = new global::System.Drawing.Point(177, 20);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(130, 20);
			this.label3.TabIndex = 8;
			this.label3.Text = "Chọn Kho:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKho.Location = new global::System.Drawing.Point(883, 20);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(10, 21);
			this.cboKho.TabIndex = 0;
			this.cboKho.Text = "Kho";
			this.toolTip1.SetToolTip(this.cboKho, "Chọn kho để báo cáo");
			this.cboKho.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.dtToDate.CustomFormat = "dd/MM/yyyy ";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Location = new global::System.Drawing.Point(543, 98);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtToDate.TabIndex = 10;
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy ";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Location = new global::System.Drawing.Point(312, 97);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtFromDate.TabIndex = 9;
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.uiGroupBox2.Controls.Add(this.radThekhotheongay);
			this.uiGroupBox2.Controls.Add(this.radThekhoThang);
			this.uiGroupBox2.Controls.Add(this.radSimple);
			this.uiGroupBox2.Controls.Add(this.radThekhochitiet);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(141, 115);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(837, 32);
			this.uiGroupBox2.TabIndex = 42;
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.radThekhoThang.Location = new global::System.Drawing.Point(647, 8);
			this.radThekhoThang.Name = "radThekhoThang";
			this.radThekhoThang.Size = new global::System.Drawing.Size(182, 23);
			this.radThekhoThang.TabIndex = 2;
			this.radThekhoThang.Text = "Thẻ xuất nhập tồn theo tháng";
			this.radThekhoThang.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radSimple.Location = new global::System.Drawing.Point(425, 8);
			this.radSimple.Name = "radSimple";
			this.radSimple.Size = new global::System.Drawing.Size(129, 23);
			this.radSimple.TabIndex = 1;
			this.radSimple.Text = "Thẻ xuất nhập tồn";
			this.radSimple.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.radSimple.CheckedChanged += new global::System.EventHandler(this.radSimple_CheckedChanged);
			this.radThekhochitiet.Checked = true;
			this.radThekhochitiet.Location = new global::System.Drawing.Point(6, 8);
			this.radThekhochitiet.Name = "radThekhochitiet";
			this.radThekhochitiet.Size = new global::System.Drawing.Size(104, 23);
			this.radThekhochitiet.TabIndex = 0;
			this.radThekhochitiet.TabStop = true;
			this.radThekhochitiet.Text = "Thẻ kho chi tiết";
			this.radThekhochitiet.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(387, 628);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(124, 30);
			this.cmdExportToExcel.TabIndex = 17;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.gridEXExporter1.GridEX = this.grdListKhoChan;
			this.printDialog1.UseEXDialog = true;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.radThekhotheongay.Location = new global::System.Drawing.Point(203, 8);
			this.radThekhotheongay.Name = "radThekhotheongay";
			this.radThekhotheongay.Size = new global::System.Drawing.Size(129, 23);
			this.radThekhotheongay.TabIndex = 3;
			this.radThekhotheongay.Text = "Thẻ kho theo ngày";
			this.radThekhotheongay.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1082, 667);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.dtNgayIn);
			base.Controls.Add(this.cmdBaoCao);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_thethuoc";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thẻ thuốc kho chẵn";
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThethuoc).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoChan).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdThethuoctutruc).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhole).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400065D RID: 1629
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400065E RID: 1630
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400065F RID: 1631
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000660 RID: 1632
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x04000661 RID: 1633
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x04000662 RID: 1634
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000663 RID: 1635
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000664 RID: 1636
		private global::Janus.Windows.GridEX.GridEX grdListKhoChan;

		// Token: 0x04000665 RID: 1637
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000666 RID: 1638
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x04000667 RID: 1639
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000668 RID: 1640
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000669 RID: 1641
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x0400066A RID: 1642
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x0400066B RID: 1643
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x0400066C RID: 1644
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x0400066D RID: 1645
		private global::Janus.Windows.EditControls.UICheckBox chkBiendong;

		// Token: 0x0400066E RID: 1646
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x0400066F RID: 1647
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000670 RID: 1648
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000671 RID: 1649
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x04000672 RID: 1650
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x04000673 RID: 1651
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000674 RID: 1652
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000675 RID: 1653
		private global::System.Windows.Forms.Label lblLoaikho;

		// Token: 0x04000676 RID: 1654
		private global::Janus.Windows.EditControls.UICheckBox chkThekhochitiet;

		// Token: 0x04000677 RID: 1655
		private global::Janus.Windows.GridEX.GridEX grdListChitiet;

		// Token: 0x04000678 RID: 1656
		private global::Janus.Windows.GridEX.GridEX grdListKhole;

		// Token: 0x04000679 RID: 1657
		private global::Janus.Windows.EditControls.UICheckBox chkChanle;

		// Token: 0x0400067A RID: 1658
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400067B RID: 1659
		private global::Janus.Windows.EditControls.UICheckBox chkSimple;

		// Token: 0x0400067C RID: 1660
		private global::Janus.Windows.GridEX.GridEX grdThethuoc;

		// Token: 0x0400067D RID: 1661
		private global::Janus.Windows.GridEX.GridEX grdThethuoctutruc;

		// Token: 0x0400067E RID: 1662
		private global::System.Windows.Forms.RadioButton optNgay;

		// Token: 0x0400067F RID: 1663
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNam;

		// Token: 0x04000680 RID: 1664
		private global::System.Windows.Forms.RadioButton optNam;

		// Token: 0x04000681 RID: 1665
		private global::Janus.Windows.EditControls.UIComboBox cboQuy;

		// Token: 0x04000682 RID: 1666
		private global::System.Windows.Forms.RadioButton optQuy;

		// Token: 0x04000683 RID: 1667
		private global::Janus.Windows.EditControls.UIComboBox cboThang;

		// Token: 0x04000684 RID: 1668
		private global::System.Windows.Forms.RadioButton optThang;

		// Token: 0x04000685 RID: 1669
		private global::Janus.Windows.EditControls.UICheckBox chkThekhoThang;

		// Token: 0x04000686 RID: 1670
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000687 RID: 1671
		private global::Janus.Windows.EditControls.UIRadioButton radThekhoThang;

		// Token: 0x04000688 RID: 1672
		private global::Janus.Windows.EditControls.UIRadioButton radSimple;

		// Token: 0x04000689 RID: 1673
		private global::Janus.Windows.EditControls.UIRadioButton radThekhochitiet;

		// Token: 0x0400068B RID: 1675
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtkho;

		// Token: 0x0400068C RID: 1676
		private global::Janus.Windows.EditControls.UIRadioButton radThekhotheongay;
	}
}
