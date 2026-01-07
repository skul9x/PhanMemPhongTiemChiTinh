namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000032 RID: 50
	public partial class frm_baocao_nhapxuaton : global::System.Windows.Forms.Form
	{
		// Token: 0x06000345 RID: 837 RVA: 0x0006717C File Offset: 0x0006537C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000671B4 File Offset: 0x000653B4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_nhapxuaton));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkChanle = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblLoaikho = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdListKhoChan = new global::Janus.Windows.GridEX.GridEX();
			this.grdListKhole = new global::Janus.Windows.GridEX.GridEX();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.chkBiendong = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkTheoNhomThuoc = new global::Janus.Windows.EditControls.UICheckBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.txtKho = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoChan).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhole).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(784, 66);
			this.panel1.TabIndex = 1;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BC_NHAPXUATTON_KHOCHAN";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(784, 66);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO NHẬP XUẤT TỒN KHO CHẴN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(5, 534);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(51, 15);
			this.label1.TabIndex = 7;
			this.label1.Text = "Ngày in ";
			this.dtNgayIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayIn.Location = new global::System.Drawing.Point(62, 531);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(134, 21);
			this.dtNgayIn.TabIndex = 10;
			this.dtNgayIn.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.cmdBaoCao.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdBaoCao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdBaoCao.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBaoCao.Image");
			this.cmdBaoCao.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdBaoCao.Location = new global::System.Drawing.Point(522, 525);
			this.cmdBaoCao.Name = "cmdBaoCao";
			this.cmdBaoCao.Size = new global::System.Drawing.Size(122, 30);
			this.cmdBaoCao.TabIndex = 8;
			this.cmdBaoCao.Text = "In Báo cáo";
			this.cmdBaoCao.Click += new global::System.EventHandler(this.cmdBaoCao_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdExit.Location = new global::System.Drawing.Point(650, 525);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(122, 30);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "Thoát ";
			this.uiGroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.txtKho);
			this.uiGroupBox1.Controls.Add(this.chkChanle);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.lblLoaikho);
			this.uiGroupBox1.Controls.Add(this.panel2);
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.txtLoaithuoc);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.chkBiendong);
			this.uiGroupBox1.Controls.Add(this.chkTheoNhomThuoc);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboKho);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 72);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(784, 442);
			this.uiGroupBox1.TabIndex = 13;
			this.uiGroupBox1.Text = "Điều kiện báo cáo";
			this.chkChanle.Location = new global::System.Drawing.Point(375, 142);
			this.chkChanle.Name = "chkChanle";
			this.chkChanle.Size = new global::System.Drawing.Size(179, 23);
			this.chkChanle.TabIndex = 6;
			this.chkChanle.Text = "Báo cáo theo kho chẵn?";
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(352, 112);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(37, 23);
			this.label2.TabIndex = 41;
			this.label2.Text = "đến";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblLoaikho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblLoaikho.ForeColor = global::System.Drawing.Color.Navy;
			this.lblLoaikho.Location = new global::System.Drawing.Point(696, 28);
			this.lblLoaikho.Name = "lblLoaikho";
			this.lblLoaikho.Size = new global::System.Drawing.Size(76, 20);
			this.lblLoaikho.TabIndex = 40;
			this.lblLoaikho.Text = "(Kho chẵn)";
			this.lblLoaikho.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.grdListKhoChan);
			this.panel2.Controls.Add(this.grdListKhole);
			this.panel2.Location = new global::System.Drawing.Point(6, 170);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(772, 266);
			this.panel2.TabIndex = 37;
			this.grdListKhoChan.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListKhoChan_DesignTimeLayout.LayoutString");
			this.grdListKhoChan.DesignTimeLayout = gridEXLayout;
			this.grdListKhoChan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListKhoChan.DynamicFiltering = true;
			this.grdListKhoChan.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdListKhoChan.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdListKhoChan.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdListKhoChan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdListKhoChan.GroupByBoxVisible = false;
			this.grdListKhoChan.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdListKhoChan.Location = new global::System.Drawing.Point(0, 0);
			this.grdListKhoChan.Name = "grdListKhoChan";
			this.grdListKhoChan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListKhoChan.Size = new global::System.Drawing.Size(772, 266);
			this.grdListKhoChan.TabIndex = 12;
			this.grdListKhoChan.TabStop = false;
			this.grdListKhoChan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListKhoChan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdListKhoChan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdListKhole.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdListKhole_DesignTimeLayout.LayoutString");
			this.grdListKhole.DesignTimeLayout = gridEXLayout2;
			this.grdListKhole.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListKhole.DynamicFiltering = true;
			this.grdListKhole.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdListKhole.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdListKhole.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdListKhole.GroupByBoxVisible = false;
			this.grdListKhole.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdListKhole.Location = new global::System.Drawing.Point(0, 0);
			this.grdListKhole.Name = "grdListKhole";
			this.grdListKhole.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListKhole.Size = new global::System.Drawing.Size(772, 266);
			this.grdListKhole.TabIndex = 13;
			this.grdListKhole.TabStop = false;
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
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(140, 83);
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
			this.txtthuoc.Size = new global::System.Drawing.Size(632, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 2;
			this.txtthuoc.TakeCode = false;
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
			this.txtLoaithuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(140, 56);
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
			this.txtLoaithuoc.Size = new global::System.Drawing.Size(632, 21);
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
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(7, 83);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(126, 23);
			this.label6.TabIndex = 33;
			this.label6.Text = "Tên thuốc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(7, 56);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(126, 23);
			this.label7.TabIndex = 32;
			this.label7.Text = "Nhóm thuốc";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkBiendong.Checked = true;
			this.chkBiendong.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkBiendong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkBiendong.Location = new global::System.Drawing.Point(140, 142);
			this.chkBiendong.Name = "chkBiendong";
			this.chkBiendong.Size = new global::System.Drawing.Size(220, 23);
			this.chkBiendong.TabIndex = 5;
			this.chkBiendong.Text = "Chỉ lấy dữ liệu thuốc có biến động?";
			this.chkTheoNhomThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTheoNhomThuoc.Location = new global::System.Drawing.Point(578, 142);
			this.chkTheoNhomThuoc.Name = "chkTheoNhomThuoc";
			this.chkTheoNhomThuoc.Size = new global::System.Drawing.Size(176, 23);
			this.chkTheoNhomThuoc.TabIndex = 7;
			this.chkTheoNhomThuoc.Text = "Báo cáo theo nhóm?";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(7, 27);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(126, 23);
			this.label3.TabIndex = 8;
			this.label3.Text = "Chọn kho";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKho.Location = new global::System.Drawing.Point(680, 29);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(10, 21);
			this.cboKho.TabIndex = 0;
			this.cboKho.Text = "Kho";
			this.cboKho.Visible = false;
			this.dtToDate.CustomFormat = "dd/MM/yyyy ";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(395, 112);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(200, 21);
			this.dtToDate.TabIndex = 4;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy ";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(140, 112);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(179, 21);
			this.dtFromDate.TabIndex = 3;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkByDate.Location = new global::System.Drawing.Point(7, 113);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(126, 23);
			this.chkByDate.TabIndex = 2;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Ngày biến động từ:";
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(394, 525);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(122, 30);
			this.cmdExportToExcel.TabIndex = 9;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.gridEXExporter1.GridEX = this.grdListKhoChan;
			this.printDialog1.UseEXDialog = true;
			this.txtKho._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKho._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKho._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKho.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKho.AutoCompleteList");
			this.txtKho.CaseSensitive = false;
			this.txtKho.CompareNoID = true;
			this.txtKho.DefaultCode = "-1";
			this.txtKho.DefaultID = "-1";
			this.txtKho.Drug_ID = null;
			this.txtKho.ExtraWidth = 0;
			this.txtKho.FillValueAfterSelect = false;
			this.txtKho.Location = new global::System.Drawing.Point(140, 29);
			this.txtKho.MaxHeight = 250;
			this.txtKho.MinTypedCharacters = 2;
			this.txtKho.MyCode = "-1";
			this.txtKho.MyID = "-1";
			this.txtKho.MyText = "";
			this.txtKho.Name = "txtKho";
			this.txtKho.RaiseEvent = false;
			this.txtKho.RaiseEventEnter = false;
			this.txtKho.RaiseEventEnterWhenEmpty = false;
			this.txtKho.SelectedIndex = -1;
			this.txtKho.Size = new global::System.Drawing.Size(546, 21);
			this.txtKho.splitChar = '@';
			this.txtKho.splitCharIDAndCode = '#';
			this.txtKho.TabIndex = 126;
			this.txtKho.TakeCode = false;
			this.txtKho.txtMyCode = null;
			this.txtKho.txtMyCode_Edit = null;
			this.txtKho.txtMyID = null;
			this.txtKho.txtMyID_Edit = null;
			this.txtKho.txtMyName = null;
			this.txtKho.txtMyName_Edit = null;
			this.txtKho.txtNext = null;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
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
			base.Name = "frm_baocao_nhapxuaton";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo biến động thuốc trong kho";
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_nhapxuaton_KeyDown_1);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhoChan).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdListKhole).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040005B6 RID: 1462
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040005B7 RID: 1463
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040005B8 RID: 1464
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040005B9 RID: 1465
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x040005BA RID: 1466
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x040005BB RID: 1467
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040005BC RID: 1468
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040005BD RID: 1469
		private global::Janus.Windows.GridEX.GridEX grdListKhoChan;

		// Token: 0x040005BE RID: 1470
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040005BF RID: 1471
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x040005C0 RID: 1472
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040005C1 RID: 1473
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040005C2 RID: 1474
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040005C3 RID: 1475
		private global::Janus.Windows.EditControls.UICheckBox chkTheoNhomThuoc;

		// Token: 0x040005C4 RID: 1476
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040005C5 RID: 1477
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040005C6 RID: 1478
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040005C7 RID: 1479
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040005C8 RID: 1480
		private global::Janus.Windows.EditControls.UICheckBox chkBiendong;

		// Token: 0x040005C9 RID: 1481
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040005CA RID: 1482
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040005CB RID: 1483
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040005CC RID: 1484
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x040005CD RID: 1485
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x040005CE RID: 1486
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040005CF RID: 1487
		private global::Janus.Windows.GridEX.GridEX grdListKhole;

		// Token: 0x040005D0 RID: 1488
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040005D1 RID: 1489
		private global::System.Windows.Forms.Label lblLoaikho;

		// Token: 0x040005D2 RID: 1490
		private global::Janus.Windows.EditControls.UICheckBox chkChanle;

		// Token: 0x040005D3 RID: 1491
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKho;
	}
}
