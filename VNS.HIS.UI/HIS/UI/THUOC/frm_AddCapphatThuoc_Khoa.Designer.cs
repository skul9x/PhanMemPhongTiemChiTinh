namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200009C RID: 156
	public partial class frm_AddCapphatThuoc_Khoa : global::System.Windows.Forms.Form
	{
		// Token: 0x06000C02 RID: 3074 RVA: 0x001807DC File Offset: 0x0017E9DC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00180814 File Offset: 0x0017EA14
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_AddCapphatThuoc_Khoa));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.cboKhoalinh = new global::Janus.Windows.EditControls.UIComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKhonhan = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtIDPhieuNhapKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cboKhoxuat = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboNhanVien = new global::Janus.Windows.EditControls.UIComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtNgayNhap = new global::System.Windows.Forms.DateTimePicker();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMaPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKhoXuat = new global::Janus.Windows.GridEX.GridEX();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.cmdGetData = new global::Janus.Windows.EditControls.UIButton();
			this.chkIsHetHan = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtFilterName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdTaoNhanh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrevius = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNext = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPhieuXuatChiTiet = new global::Janus.Windows.GridEX.GridEX();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdInPhieuNhap = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoXuat).BeginInit();
			this.panel3.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuXuatChiTiet).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.cboKhoalinh);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.cboKhonhan);
			this.grpControl.Controls.Add(this.txtIDPhieuNhapKho);
			this.grpControl.Controls.Add(this.cboKhoxuat);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.cboNhanVien);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.dtNgayNhap);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMaPhieu);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("grpControl.Image");
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(1092, 89);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "&Thông tin phiếu xuất thuốc, vật tư";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(346, 51);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(59, 15);
			this.label7.TabIndex = 49;
			this.label7.Text = "Khoa lĩnh";
			this.cboKhoalinh.Location = new global::System.Drawing.Point(418, 48);
			this.cboKhoalinh.MaxDropDownItems = 15;
			this.cboKhoalinh.Name = "cboKhoalinh";
			this.cboKhoalinh.Size = new global::System.Drawing.Size(214, 21);
			this.cboKhoalinh.TabIndex = 48;
			this.cboKhoalinh.Text = "Khoa lĩnh";
			this.cboKhoalinh.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoalinh_SelectedIndexChanged);
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(21, 53);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(55, 15);
			this.label6.TabIndex = 47;
			this.label6.Text = "Kho xuất";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(652, 50);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(54, 15);
			this.label5.TabIndex = 46;
			this.label5.Text = "Tủ thuốc";
			this.label4.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("label4.Image");
			this.label4.Location = new global::System.Drawing.Point(994, 23);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(86, 19);
			this.label4.TabIndex = 45;
			this.cboKhonhan.Location = new global::System.Drawing.Point(712, 48);
			this.cboKhonhan.MaxDropDownItems = 15;
			this.cboKhonhan.Name = "cboKhonhan";
			this.cboKhonhan.Size = new global::System.Drawing.Size(236, 21);
			this.cboKhonhan.TabIndex = 0;
			this.cboKhonhan.Text = "Tủ thuốc(kho nhận)";
			this.txtIDPhieuNhapKho.Enabled = false;
			this.txtIDPhieuNhapKho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPhieuNhapKho.Location = new global::System.Drawing.Point(112, 20);
			this.txtIDPhieuNhapKho.Name = "txtIDPhieuNhapKho";
			this.txtIDPhieuNhapKho.Size = new global::System.Drawing.Size(57, 23);
			this.txtIDPhieuNhapKho.TabIndex = 42;
			this.cboKhoxuat.Location = new global::System.Drawing.Point(112, 49);
			this.cboKhoxuat.MaxDropDownItems = 15;
			this.cboKhoxuat.Name = "cboKhoxuat";
			this.cboKhoxuat.Size = new global::System.Drawing.Size(228, 21);
			this.cboKhoxuat.TabIndex = 1;
			this.cboKhoxuat.Text = "Kho xuất";
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(644, 23);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(62, 15);
			this.label8.TabIndex = 39;
			this.label8.Text = "&Nhân viên";
			this.cboNhanVien.Enabled = false;
			this.cboNhanVien.Location = new global::System.Drawing.Point(712, 19);
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(236, 21);
			this.cboNhanVien.TabIndex = 32;
			this.cboNhanVien.Text = "Nhân viên";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(346, 25);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(66, 15);
			this.label3.TabIndex = 31;
			this.label3.Text = "&Ngày nhập";
			this.dtNgayNhap.CustomFormat = "dd/MM/yyyy";
			this.dtNgayNhap.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtNgayNhap.Location = new global::System.Drawing.Point(418, 21);
			this.dtNgayNhap.Name = "dtNgayNhap";
			this.dtNgayNhap.Size = new global::System.Drawing.Size(214, 21);
			this.dtNgayNhap.TabIndex = 24;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(21, 25);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 15);
			this.label1.TabIndex = 25;
			this.label1.Text = "Mã phiếu";
			this.txtMaPhieu.Enabled = false;
			this.txtMaPhieu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaPhieu.Location = new global::System.Drawing.Point(170, 20);
			this.txtMaPhieu.Name = "txtMaPhieu";
			this.txtMaPhieu.Size = new global::System.Drawing.Size(170, 23);
			this.txtMaPhieu.TabIndex = 23;
			this.txtMaPhieu.Text = "Tự sinh.....";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 89);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.panel2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Panel2.Controls.Add(this.panel1);
			this.splitContainer1.Size = new global::System.Drawing.Size(1092, 593);
			this.splitContainer1.SplitterDistance = 600;
			this.splitContainer1.TabIndex = 69;
			this.uiGroupBox1.Controls.Add(this.grdKhoXuat);
			this.uiGroupBox1.Controls.Add(this.panel3);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(524, 593);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "&Thông tin thuốc, vật tư trong kho cần chuyển";
			this.grdKhoXuat.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdKhoXuat_DesignTimeLayout.LayoutString");
			this.grdKhoXuat.DesignTimeLayout = gridEXLayout;
			this.grdKhoXuat.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKhoXuat.DynamicFiltering = true;
			this.grdKhoXuat.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKhoXuat.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdKhoXuat.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKhoXuat.FlatBorderColor = global::System.Drawing.Color.FromArgb(255, 128, 0);
			this.grdKhoXuat.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 128, 0);
			this.grdKhoXuat.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdKhoXuat.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grdKhoXuat.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdKhoXuat.FrozenColumns = 3;
			this.grdKhoXuat.GroupByBoxVisible = false;
			this.grdKhoXuat.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdKhoXuat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoXuat.Location = new global::System.Drawing.Point(3, 61);
			this.grdKhoXuat.Name = "grdKhoXuat";
			this.grdKhoXuat.RecordNavigator = true;
			this.grdKhoXuat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoXuat.Size = new global::System.Drawing.Size(518, 529);
			this.grdKhoXuat.TabIndex = 3;
			this.grdKhoXuat.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoXuat.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKhoXuat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel3.Controls.Add(this.cmdGetData);
			this.panel3.Controls.Add(this.chkIsHetHan);
			this.panel3.Controls.Add(this.txtFilterName);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(3, 16);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(518, 45);
			this.panel3.TabIndex = 1;
			this.cmdGetData.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGetData.Image");
			this.cmdGetData.Location = new global::System.Drawing.Point(478, 12);
			this.cmdGetData.Name = "cmdGetData";
			this.cmdGetData.Size = new global::System.Drawing.Size(37, 23);
			this.cmdGetData.TabIndex = 3;
			this.cmdGetData.Click += new global::System.EventHandler(this.cmdGetData_Click);
			this.chkIsHetHan.Location = new global::System.Drawing.Point(3, 12);
			this.chkIsHetHan.Name = "chkIsHetHan";
			this.chkIsHetHan.Size = new global::System.Drawing.Size(100, 23);
			this.chkIsHetHan.TabIndex = 3;
			this.chkIsHetHan.Text = "&Bỏ thuốc hết hạn";
			this.chkIsHetHan.CheckedChanged += new global::System.EventHandler(this.chkIsHetHan_CheckedChanged);
			this.txtFilterName.Location = new global::System.Drawing.Point(109, 14);
			this.txtFilterName.Name = "txtFilterName";
			this.txtFilterName.Size = new global::System.Drawing.Size(363, 20);
			this.txtFilterName.TabIndex = 0;
			this.txtFilterName.TextChanged += new global::System.EventHandler(this.txtFilterName_TextChanged);
			this.txtFilterName.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtFilterName_KeyDown);
			this.panel2.Controls.Add(this.cmdTaoNhanh);
			this.panel2.Controls.Add(this.cmdPrevius);
			this.panel2.Controls.Add(this.cmdNext);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new global::System.Drawing.Point(524, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(76, 593);
			this.panel2.TabIndex = 0;
			this.cmdTaoNhanh.Enabled = false;
			this.cmdTaoNhanh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTaoNhanh.Image");
			this.cmdTaoNhanh.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdTaoNhanh.Location = new global::System.Drawing.Point(1, 6);
			this.cmdTaoNhanh.Name = "cmdTaoNhanh";
			this.cmdTaoNhanh.Size = new global::System.Drawing.Size(72, 89);
			this.cmdTaoNhanh.TabIndex = 3;
			this.cmdTaoNhanh.Text = "Tạo nhanh từ phiếu dự trù";
			this.cmdTaoNhanh.Click += new global::System.EventHandler(this.cmdTaoNhanh_Click);
			this.cmdPrevius.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrevius.Image");
			this.cmdPrevius.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdPrevius.Location = new global::System.Drawing.Point(1, 202);
			this.cmdPrevius.Name = "cmdPrevius";
			this.cmdPrevius.Size = new global::System.Drawing.Size(75, 37);
			this.cmdPrevius.TabIndex = 1;
			this.cmdPrevius.Click += new global::System.EventHandler(this.cmdPrevius_Click);
			this.cmdNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNext.Image");
			this.cmdNext.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdNext.Location = new global::System.Drawing.Point(1, 159);
			this.cmdNext.Name = "cmdNext";
			this.cmdNext.Size = new global::System.Drawing.Size(75, 37);
			this.cmdNext.TabIndex = 0;
			this.cmdNext.Click += new global::System.EventHandler(this.cmdNext_Click);
			this.uiGroupBox4.Controls.Add(this.grdPhieuXuatChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox4.Image");
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(488, 544);
			this.uiGroupBox4.TabIndex = 69;
			this.uiGroupBox4.Text = "&Thông tin phiếu nhập";
			this.grdPhieuXuatChiTiet.AlternatingColors = true;
			this.grdPhieuXuatChiTiet.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPhieuXuatChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuXuatChiTiet.DesignTimeLayout = gridEXLayout2;
			this.grdPhieuXuatChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuXuatChiTiet.DynamicFiltering = true;
			this.grdPhieuXuatChiTiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieuXuatChiTiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuXuatChiTiet.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdPhieuXuatChiTiet.GroupByBoxVisible = false;
			this.grdPhieuXuatChiTiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPhieuXuatChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuXuatChiTiet.Location = new global::System.Drawing.Point(3, 18);
			this.grdPhieuXuatChiTiet.Name = "grdPhieuXuatChiTiet";
			this.grdPhieuXuatChiTiet.RecordNavigator = true;
			this.grdPhieuXuatChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.Size = new global::System.Drawing.Size(482, 523);
			this.grdPhieuXuatChiTiet.TabIndex = 1;
			this.grdPhieuXuatChiTiet.TabStop = false;
			this.grdPhieuXuatChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuXuatChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel1.Controls.Add(this.cmdInPhieuNhap);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 544);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(488, 49);
			this.panel1.TabIndex = 70;
			this.cmdInPhieuNhap.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuNhap.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhap.Image");
			this.cmdInPhieuNhap.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuNhap.Location = new global::System.Drawing.Point(126, 7);
			this.cmdInPhieuNhap.Name = "cmdInPhieuNhap";
			this.cmdInPhieuNhap.Size = new global::System.Drawing.Size(127, 33);
			this.cmdInPhieuNhap.TabIndex = 5;
			this.cmdInPhieuNhap.TabStop = false;
			this.cmdInPhieuNhap.Text = "&In phiếu";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(256, 7);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(118, 33);
			this.cmdSave.TabIndex = 4;
			this.cmdSave.TabStop = false;
			this.cmdSave.Text = "&Lưu lại";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(375, 7);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 33);
			this.cmdExit.TabIndex = 3;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "&Thoát Form";
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1092, 682);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.grpControl);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_AddCapphatThuoc_Khoa";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu cấp phát thuốc cho Khoa";
			base.Load += new global::System.EventHandler(this.frm_AddCapphatThuoc_Khoa_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoXuat).EndInit();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuXuatChiTiet).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040014C3 RID: 5315
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040014C4 RID: 5316
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x040014C6 RID: 5318
		private global::Janus.Windows.EditControls.UIComboBox cboKhonhan;

		// Token: 0x040014C7 RID: 5319
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuNhapKho;

		// Token: 0x040014C9 RID: 5321
		private global::Janus.Windows.EditControls.UIComboBox cboKhoxuat;

		// Token: 0x040014CA RID: 5322
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040014CB RID: 5323
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x040014CC RID: 5324
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040014CD RID: 5325
		private global::System.Windows.Forms.DateTimePicker dtNgayNhap;

		// Token: 0x040014CE RID: 5326
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040014CF RID: 5327
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaPhieu;

		// Token: 0x040014D0 RID: 5328
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040014D1 RID: 5329
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040014D2 RID: 5330
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x040014D3 RID: 5331
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040014D4 RID: 5332
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuNhap;

		// Token: 0x040014D5 RID: 5333
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040014D6 RID: 5334
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040014D7 RID: 5335
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040014D8 RID: 5336
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040014D9 RID: 5337
		private global::Janus.Windows.EditControls.UIButton cmdPrevius;

		// Token: 0x040014DA RID: 5338
		private global::Janus.Windows.EditControls.UIButton cmdNext;

		// Token: 0x040014DB RID: 5339
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x040014DC RID: 5340
		private global::Janus.Windows.GridEX.EditControls.EditBox txtFilterName;

		// Token: 0x040014DD RID: 5341
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040014DE RID: 5342
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x040014DF RID: 5343
		private global::Janus.Windows.EditControls.UICheckBox chkIsHetHan;

		// Token: 0x040014E0 RID: 5344
		private global::Janus.Windows.EditControls.UIButton cmdGetData;

		// Token: 0x040014E1 RID: 5345
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040014E2 RID: 5346
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040014E3 RID: 5347
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040014E4 RID: 5348
		private global::Janus.Windows.EditControls.UIComboBox cboKhoalinh;

		// Token: 0x040014E5 RID: 5349
		private global::Janus.Windows.EditControls.UIButton cmdTaoNhanh;

		// Token: 0x040014E6 RID: 5350
		private global::Janus.Windows.GridEX.GridEX grdKhoXuat;

		// Token: 0x040014E7 RID: 5351
		private global::Janus.Windows.GridEX.GridEX grdPhieuXuatChiTiet;
	}
}
