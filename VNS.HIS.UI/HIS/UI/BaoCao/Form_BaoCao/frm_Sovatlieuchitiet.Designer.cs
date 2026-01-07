namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000036 RID: 54
	public partial class frm_Sovatlieuchitiet : global::System.Windows.Forms.Form
	{
		// Token: 0x06000382 RID: 898 RVA: 0x0006F44C File Offset: 0x0006D64C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0006F484 File Offset: 0x0006D684
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_Sovatlieuchitiet));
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
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.optNgay = new global::System.Windows.Forms.RadioButton();
			this.dtpNam = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.optNam = new global::System.Windows.Forms.RadioButton();
			this.cboQuy = new global::Janus.Windows.EditControls.UIComboBox();
			this.optQuy = new global::System.Windows.Forms.RadioButton();
			this.cboThang = new global::Janus.Windows.EditControls.UIComboBox();
			this.optThang = new global::System.Windows.Forms.RadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblLoaikho = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdListChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.chkBiendong = new global::Janus.Windows.EditControls.UICheckBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdListChitiet).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(779, 66);
			this.panel1.TabIndex = 1;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_SOCHITIETVATLIEU";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(779, 66);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "SỔ CHI TIẾT VẬT LIỆU";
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
			this.dtNgayIn.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayIn.Location = new global::System.Drawing.Point(69, 634);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(134, 21);
			this.dtNgayIn.TabIndex = 13;
			this.cmdBaoCao.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdBaoCao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdBaoCao.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBaoCao.Image");
			this.cmdBaoCao.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdBaoCao.Location = new global::System.Drawing.Point(513, 628);
			this.cmdBaoCao.Name = "cmdBaoCao";
			this.cmdBaoCao.Size = new global::System.Drawing.Size(124, 30);
			this.cmdBaoCao.TabIndex = 16;
			this.cmdBaoCao.Text = "In báo cáo";
			this.cmdBaoCao.Click += new global::System.EventHandler(this.cmdBaoCao_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(643, 628);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(124, 30);
			this.cmdExit.TabIndex = 18;
			this.cmdExit.Text = "Thoát ";
			this.uiGroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.optNgay);
			this.uiGroupBox1.Controls.Add(this.dtpNam);
			this.uiGroupBox1.Controls.Add(this.optNam);
			this.uiGroupBox1.Controls.Add(this.cboQuy);
			this.uiGroupBox1.Controls.Add(this.optQuy);
			this.uiGroupBox1.Controls.Add(this.cboThang);
			this.uiGroupBox1.Controls.Add(this.optThang);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.lblLoaikho);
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
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 64);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(779, 555);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin báo cáo";
			this.optNgay.AutoSize = true;
			this.optNgay.Location = new global::System.Drawing.Point(39, 106);
			this.optNgay.Name = "optNgay";
			this.optNgay.Size = new global::System.Drawing.Size(72, 19);
			this.optNgay.TabIndex = 8;
			this.optNgay.Text = "Từ ngày:";
			this.optNgay.UseVisualStyleBackColor = true;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNam.Location = new global::System.Drawing.Point(609, 77);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new global::System.Drawing.Size(113, 21);
			this.dtpNam.TabIndex = 7;
			this.dtpNam.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.optNam.AutoSize = true;
			this.optNam.Location = new global::System.Drawing.Point(517, 80);
			this.optNam.Name = "optNam";
			this.optNam.Size = new global::System.Drawing.Size(86, 19);
			this.optNam.TabIndex = 6;
			this.optNam.Text = "Theo Năm:";
			this.optNam.UseVisualStyleBackColor = true;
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
			this.cboQuy.Location = new global::System.Drawing.Point(372, 79);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new global::System.Drawing.Size(139, 21);
			this.cboQuy.TabIndex = 5;
			this.cboQuy.Text = "Chọn Quý";
			this.optQuy.AutoSize = true;
			this.optQuy.Location = new global::System.Drawing.Point(286, 79);
			this.optQuy.Name = "optQuy";
			this.optQuy.Size = new global::System.Drawing.Size(80, 19);
			this.optQuy.TabIndex = 4;
			this.optQuy.Text = "Theo Quý:";
			this.optQuy.UseVisualStyleBackColor = true;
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
			this.cboThang.Location = new global::System.Drawing.Point(141, 79);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new global::System.Drawing.Size(139, 21);
			this.cboThang.TabIndex = 3;
			this.cboThang.Text = "Chọn tháng";
			this.optThang.AutoSize = true;
			this.optThang.Checked = true;
			this.optThang.Location = new global::System.Drawing.Point(39, 79);
			this.optThang.Name = "optThang";
			this.optThang.Size = new global::System.Drawing.Size(94, 19);
			this.optThang.TabIndex = 2;
			this.optThang.TabStop = true;
			this.optThang.Text = "Theo Tháng:";
			this.optThang.UseVisualStyleBackColor = true;
			this.label2.Location = new global::System.Drawing.Point(314, 106);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(52, 20);
			this.label2.TabIndex = 40;
			this.label2.Text = "đến";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblLoaikho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblLoaikho.ForeColor = global::System.Drawing.Color.Navy;
			this.lblLoaikho.Location = new global::System.Drawing.Point(517, 28);
			this.lblLoaikho.Name = "lblLoaikho";
			this.lblLoaikho.Size = new global::System.Drawing.Size(238, 20);
			this.lblLoaikho.TabIndex = 39;
			this.lblLoaikho.Text = "(Kho chẵn)";
			this.lblLoaikho.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.grdListChitiet);
			this.panel2.Location = new global::System.Drawing.Point(6, 160);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(769, 388);
			this.panel2.TabIndex = 37;
			this.grdListChitiet.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListChitiet_DesignTimeLayout.LayoutString");
			this.grdListChitiet.DesignTimeLayout = gridEXLayout;
			this.grdListChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListChitiet.GroupByBoxVisible = false;
			this.grdListChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdListChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdListChitiet.Name = "grdListChitiet";
			this.grdListChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListChitiet.Size = new global::System.Drawing.Size(769, 388);
			this.grdListChitiet.TabIndex = 12;
			this.grdListChitiet.TabStop = false;
			this.grdListChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdListChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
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
			this.txtthuoc.Location = new global::System.Drawing.Point(141, 54);
			this.txtthuoc.MaxHeight = -1;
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
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(754, 60);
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
			this.label6.Location = new global::System.Drawing.Point(5, 55);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(130, 20);
			this.label6.TabIndex = 33;
			this.label6.Text = "Tên thuốc:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Location = new global::System.Drawing.Point(725, 60);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(23, 20);
			this.label7.TabIndex = 32;
			this.label7.Text = "Nhóm thuốc";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Visible = false;
			this.chkBiendong.Location = new global::System.Drawing.Point(141, 131);
			this.chkBiendong.Name = "chkBiendong";
			this.chkBiendong.Size = new global::System.Drawing.Size(220, 23);
			this.chkBiendong.TabIndex = 15;
			this.chkBiendong.TabStop = false;
			this.chkBiendong.Text = "Chỉ lấy dữ liệu thuốc có biến động?";
			this.toolTip1.SetToolTip(this.chkBiendong, "Nhấn vào đây nếu chỉ muốn lấy các thuốc có biến động: Nhập hoặc Xuất. Không check sẽ lấy tất cả các thuốc trong kho");
			this.label3.Location = new global::System.Drawing.Point(6, 27);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(130, 20);
			this.label3.TabIndex = 8;
			this.label3.Text = "Chọn Kho:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKho.Location = new global::System.Drawing.Point(141, 27);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(370, 21);
			this.cboKho.TabIndex = 0;
			this.cboKho.Text = "Kho";
			this.toolTip1.SetToolTip(this.cboKho, "Chọn kho để báo cáo");
			this.dtToDate.CustomFormat = "dd/MM/yyyy ";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(372, 105);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtToDate.TabIndex = 10;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy ";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(141, 104);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtFromDate.TabIndex = 9;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(380, 628);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(124, 30);
			this.cmdExportToExcel.TabIndex = 17;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.printDialog1.UseEXDialog = true;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(779, 667);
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
			base.Name = "frm_Sovatlieuchitiet";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "SỔ CHI TIẾT VẬT LIỆU";
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Sovatlieuchitiet_KeyDown_1);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdListChitiet).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000637 RID: 1591
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000638 RID: 1592
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000639 RID: 1593
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400063A RID: 1594
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x0400063B RID: 1595
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x0400063C RID: 1596
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400063D RID: 1597
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400063E RID: 1598
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400063F RID: 1599
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x04000640 RID: 1600
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000641 RID: 1601
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000642 RID: 1602
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000643 RID: 1603
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000644 RID: 1604
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000645 RID: 1605
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000646 RID: 1606
		private global::Janus.Windows.EditControls.UICheckBox chkBiendong;

		// Token: 0x04000647 RID: 1607
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000648 RID: 1608
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000649 RID: 1609
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400064A RID: 1610
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x0400064B RID: 1611
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x0400064C RID: 1612
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400064D RID: 1613
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400064E RID: 1614
		private global::System.Windows.Forms.Label lblLoaikho;

		// Token: 0x0400064F RID: 1615
		private global::Janus.Windows.GridEX.GridEX grdListChitiet;

		// Token: 0x04000650 RID: 1616
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000651 RID: 1617
		private global::System.Windows.Forms.RadioButton optNgay;

		// Token: 0x04000652 RID: 1618
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNam;

		// Token: 0x04000653 RID: 1619
		private global::System.Windows.Forms.RadioButton optNam;

		// Token: 0x04000654 RID: 1620
		private global::Janus.Windows.EditControls.UIComboBox cboQuy;

		// Token: 0x04000655 RID: 1621
		private global::System.Windows.Forms.RadioButton optQuy;

		// Token: 0x04000656 RID: 1622
		private global::Janus.Windows.EditControls.UIComboBox cboThang;

		// Token: 0x04000657 RID: 1623
		private global::System.Windows.Forms.RadioButton optThang;
	}
}
