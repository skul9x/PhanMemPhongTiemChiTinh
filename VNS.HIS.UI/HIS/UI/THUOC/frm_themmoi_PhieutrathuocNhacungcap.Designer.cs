namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A5 RID: 165
	public partial class frm_themmoi_PhieutrathuocNhacungcap : global::System.Windows.Forms.Form
	{
		// Token: 0x06000D47 RID: 3399 RVA: 0x001A4A18 File Offset: 0x001A2C18
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x001A4A50 File Offset: 0x001A2C50
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_themmoi_PhieutrathuocNhacungcap));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtSoluongdutru = new global::MaskedTextBox.MaskedTextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtLyDoNhap = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtNhacungcap = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboKhoXuat = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtIDPhieuNhapKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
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
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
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
			this.grpControl.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpControl.Controls.Add(this.lblMsg);
			this.grpControl.Controls.Add(this.cmdAddDetail);
			this.grpControl.Controls.Add(this.groupBox1);
			this.grpControl.Controls.Add(this.txtSoluongdutru);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.txtthuoc);
			this.grpControl.Controls.Add(this.txtLyDoNhap);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.txtNhacungcap);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.cboKhoXuat);
			this.grpControl.Controls.Add(this.txtIDPhieuNhapKho);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.cboNhanVien);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.dtNgayNhap);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMaPhieu);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(1008, 175);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "Thông tin phiếu trả thuốc";
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(3, 156);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(1002, 16);
			this.lblMsg.TabIndex = 488;
			this.lblMsg.Text = "Thông báo";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdAddDetail.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAddDetail.Enabled = false;
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(959, 114);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(43, 30);
			this.cmdAddDetail.TabIndex = 484;
			this.toolTip1.SetToolTip(this.cmdAddDetail, "Nhấn vào đây để thực hiện chuyển thuốc");
			this.groupBox1.Location = new global::System.Drawing.Point(4, 106);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1320, 2);
			this.groupBox1.TabIndex = 487;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "groupBox1";
			this.txtSoluongdutru.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSoluongdutru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluongdutru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluongdutru.Location = new global::System.Drawing.Point(704, 118);
			this.txtSoluongdutru.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluongdutru.Name = "txtSoluongdutru";
			this.txtSoluongdutru.Size = new global::System.Drawing.Size(249, 21);
			this.txtSoluongdutru.TabIndex = 483;
			this.txtSoluongdutru.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label10.Location = new global::System.Drawing.Point(633, 118);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(65, 20);
			this.label10.TabIndex = 486;
			this.label10.Text = "S.L trả:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label7.Location = new global::System.Drawing.Point(10, 121);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(96, 20);
			this.label7.TabIndex = 485;
			this.label7.Text = "Tên thuốc:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtthuoc._backcolor = global::System.Drawing.SystemColors.Control;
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
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(112, 120);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = true;
			this.txtthuoc.RaiseEventEnter = true;
			this.txtthuoc.RaiseEventEnterWhenEmpty = true;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(493, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 482;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.txtLyDoNhap._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtLyDoNhap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLyDoNhap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLyDoNhap.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtLyDoNhap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLyDoNhap.AutoCompleteList");
			this.txtLyDoNhap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLyDoNhap.CaseSensitive = false;
			this.txtLyDoNhap.CompareNoID = true;
			this.txtLyDoNhap.DefaultCode = "-1";
			this.txtLyDoNhap.DefaultID = "-1";
			this.txtLyDoNhap.Drug_ID = null;
			this.txtLyDoNhap.ExtraWidth = 0;
			this.txtLyDoNhap.FillValueAfterSelect = false;
			this.txtLyDoNhap.LOAI_DANHMUC = "LYDOTRA";
			this.txtLyDoNhap.Location = new global::System.Drawing.Point(455, 75);
			this.txtLyDoNhap.MaxHeight = 300;
			this.txtLyDoNhap.MinTypedCharacters = 2;
			this.txtLyDoNhap.MyCode = "-1";
			this.txtLyDoNhap.MyID = "-1";
			this.txtLyDoNhap.Name = "txtLyDoNhap";
			this.txtLyDoNhap.RaiseEvent = false;
			this.txtLyDoNhap.RaiseEventEnter = false;
			this.txtLyDoNhap.RaiseEventEnterWhenEmpty = false;
			this.txtLyDoNhap.SelectedIndex = -1;
			this.txtLyDoNhap.Size = new global::System.Drawing.Size(547, 22);
			this.txtLyDoNhap.splitChar = '@';
			this.txtLyDoNhap.splitCharIDAndCode = '#';
			this.txtLyDoNhap.TabIndex = 59;
			this.txtLyDoNhap.TakeCode = false;
			this.txtLyDoNhap.txtMyCode = null;
			this.txtLyDoNhap.txtMyCode_Edit = null;
			this.txtLyDoNhap.txtMyID = null;
			this.txtLyDoNhap.txtMyID_Edit = null;
			this.txtLyDoNhap.txtMyName = null;
			this.txtLyDoNhap.txtMyName_Edit = null;
			this.txtLyDoNhap.txtNext = null;
			this.label6.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label6.Location = new global::System.Drawing.Point(389, 79);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(40, 16);
			this.label6.TabIndex = 58;
			this.label6.Text = "Lý do";
			this.txtNhacungcap._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNhacungcap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhacungcap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhacungcap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhacungcap.AutoCompleteList");
			this.txtNhacungcap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhacungcap.CaseSensitive = false;
			this.txtNhacungcap.CompareNoID = true;
			this.txtNhacungcap.DefaultCode = "-1";
			this.txtNhacungcap.DefaultID = "-1";
			this.txtNhacungcap.Drug_ID = null;
			this.txtNhacungcap.ExtraWidth = 0;
			this.txtNhacungcap.FillValueAfterSelect = false;
			this.txtNhacungcap.LOAI_DANHMUC = "NHACUNGCAP";
			this.txtNhacungcap.Location = new global::System.Drawing.Point(112, 75);
			this.txtNhacungcap.MaxHeight = 300;
			this.txtNhacungcap.MinTypedCharacters = 2;
			this.txtNhacungcap.MyCode = "-1";
			this.txtNhacungcap.MyID = "-1";
			this.txtNhacungcap.Name = "txtNhacungcap";
			this.txtNhacungcap.RaiseEvent = false;
			this.txtNhacungcap.RaiseEventEnter = true;
			this.txtNhacungcap.RaiseEventEnterWhenEmpty = true;
			this.txtNhacungcap.SelectedIndex = -1;
			this.txtNhacungcap.Size = new global::System.Drawing.Size(271, 22);
			this.txtNhacungcap.splitChar = '@';
			this.txtNhacungcap.splitCharIDAndCode = '#';
			this.txtNhacungcap.TabIndex = 57;
			this.txtNhacungcap.TakeCode = false;
			this.txtNhacungcap.txtMyCode = null;
			this.txtNhacungcap.txtMyCode_Edit = null;
			this.txtNhacungcap.txtMyID = null;
			this.txtNhacungcap.txtMyID_Edit = null;
			this.txtNhacungcap.txtMyName = null;
			this.txtNhacungcap.txtMyName_Edit = null;
			this.txtNhacungcap.txtNext = null;
			this.label4.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label4.Location = new global::System.Drawing.Point(10, 81);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(96, 16);
			this.label4.TabIndex = 56;
			this.label4.Text = "Nhà CC";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label5.Location = new global::System.Drawing.Point(10, 55);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(96, 16);
			this.label5.TabIndex = 46;
			this.label5.Text = "Kho trả";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoXuat.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoXuat.Location = new global::System.Drawing.Point(112, 49);
			this.cboKhoXuat.MaxDropDownItems = 15;
			this.cboKhoXuat.Name = "cboKhoXuat";
			this.cboKhoXuat.Size = new global::System.Drawing.Size(271, 22);
			this.cboKhoXuat.TabIndex = 0;
			this.cboKhoXuat.Text = "Kho trả";
			this.cboKhoXuat.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoXuat_SelectedIndexChanged);
			this.txtIDPhieuNhapKho.Enabled = false;
			this.txtIDPhieuNhapKho.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPhieuNhapKho.Location = new global::System.Drawing.Point(112, 20);
			this.txtIDPhieuNhapKho.Name = "txtIDPhieuNhapKho";
			this.txtIDPhieuNhapKho.Size = new global::System.Drawing.Size(57, 22);
			this.txtIDPhieuNhapKho.TabIndex = 42;
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(634, 24);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(64, 16);
			this.label8.TabIndex = 39;
			this.label8.Text = "Nhân viên";
			this.cboNhanVien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboNhanVien.Enabled = false;
			this.cboNhanVien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboNhanVien.Location = new global::System.Drawing.Point(704, 19);
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(298, 22);
			this.cboNhanVien.TabIndex = 32;
			this.cboNhanVien.Text = "Nhân viên";
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label3.Location = new global::System.Drawing.Point(389, 24);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(57, 16);
			this.label3.TabIndex = 31;
			this.label3.Text = "Ngày lập";
			this.dtNgayNhap.CustomFormat = "dd/MM/yyyy";
			this.dtNgayNhap.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhap.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtNgayNhap.Location = new global::System.Drawing.Point(455, 20);
			this.dtNgayNhap.Name = "dtNgayNhap";
			this.dtNgayNhap.Size = new global::System.Drawing.Size(150, 22);
			this.dtNgayNhap.TabIndex = 24;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(10, 25);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(96, 16);
			this.label1.TabIndex = 25;
			this.label1.Text = "ID-Mã phiếu";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaPhieu.Enabled = false;
			this.txtMaPhieu.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaPhieu.Location = new global::System.Drawing.Point(170, 20);
			this.txtMaPhieu.Name = "txtMaPhieu";
			this.txtMaPhieu.Size = new global::System.Drawing.Size(213, 22);
			this.txtMaPhieu.TabIndex = 23;
			this.txtMaPhieu.Text = "Tự sinh.....";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 175);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.panel2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Panel2.Controls.Add(this.panel1);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 507);
			this.splitContainer1.SplitterDistance = 577;
			this.splitContainer1.TabIndex = 69;
			this.uiGroupBox1.Controls.Add(this.grdKhoXuat);
			this.uiGroupBox1.Controls.Add(this.panel3);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(524, 507);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Danh sách thuốc trong kho trả";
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
			this.grdKhoXuat.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdKhoXuat.FrozenColumns = 3;
			this.grdKhoXuat.GroupByBoxVisible = false;
			this.grdKhoXuat.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdKhoXuat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoXuat.Location = new global::System.Drawing.Point(3, 18);
			this.grdKhoXuat.Name = "grdKhoXuat";
			this.grdKhoXuat.RecordNavigator = true;
			this.grdKhoXuat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoXuat.Size = new global::System.Drawing.Size(518, 486);
			this.grdKhoXuat.TabIndex = 2;
			this.grdKhoXuat.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoXuat.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKhoXuat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdKhoXuat.UpdatingCell += new global::Janus.Windows.GridEX.UpdatingCellEventHandler(this.grdKhoXuat_UpdatingCell);
			this.panel3.Controls.Add(this.cmdGetData);
			this.panel3.Controls.Add(this.chkIsHetHan);
			this.panel3.Controls.Add(this.txtFilterName);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(3, 18);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(518, 0);
			this.panel3.TabIndex = 1;
			this.cmdGetData.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGetData.Image");
			this.cmdGetData.Location = new global::System.Drawing.Point(478, 12);
			this.cmdGetData.Name = "cmdGetData";
			this.cmdGetData.Size = new global::System.Drawing.Size(37, 23);
			this.cmdGetData.TabIndex = 3;
			this.cmdGetData.TabStop = false;
			this.cmdGetData.Click += new global::System.EventHandler(this.cmdGetData_Click);
			this.chkIsHetHan.Checked = true;
			this.chkIsHetHan.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkIsHetHan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkIsHetHan.Location = new global::System.Drawing.Point(3, 14);
			this.chkIsHetHan.Name = "chkIsHetHan";
			this.chkIsHetHan.Size = new global::System.Drawing.Size(123, 23);
			this.chkIsHetHan.TabIndex = 3;
			this.chkIsHetHan.TabStop = false;
			this.chkIsHetHan.Text = "&Bỏ thuốc hết hạn";
			this.chkIsHetHan.CheckedChanged += new global::System.EventHandler(this.chkIsHetHan_CheckedChanged);
			this.txtFilterName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtFilterName.Location = new global::System.Drawing.Point(132, 14);
			this.txtFilterName.Name = "txtFilterName";
			this.txtFilterName.Size = new global::System.Drawing.Size(340, 22);
			this.txtFilterName.TabIndex = 0;
			this.txtFilterName.TabStop = false;
			this.txtFilterName.TextChanged += new global::System.EventHandler(this.txtFilterName_TextChanged);
			this.txtFilterName.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtFilterName_KeyDown);
			this.panel2.Controls.Add(this.cmdPrevius);
			this.panel2.Controls.Add(this.cmdNext);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new global::System.Drawing.Point(524, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(53, 507);
			this.panel2.TabIndex = 0;
			this.cmdPrevius.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrevius.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrevius.Image");
			this.cmdPrevius.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdPrevius.Location = new global::System.Drawing.Point(2, 262);
			this.cmdPrevius.Name = "cmdPrevius";
			this.cmdPrevius.Size = new global::System.Drawing.Size(48, 89);
			this.cmdPrevius.TabIndex = 1;
			this.toolTip1.SetToolTip(this.cmdPrevius, "Nhấn nút này khi cần hủy chuyển các thuốc được chọn trên lưới bên tay phải( phím tắt Ctrl+Delete)");
			this.cmdPrevius.Click += new global::System.EventHandler(this.cmdPrevius_Click);
			this.cmdNext.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNext.Image");
			this.cmdNext.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdNext.Location = new global::System.Drawing.Point(2, 172);
			this.cmdNext.Name = "cmdNext";
			this.cmdNext.Size = new global::System.Drawing.Size(48, 84);
			this.cmdNext.TabIndex = 0;
			this.toolTip1.SetToolTip(this.cmdNext, "Sau khi nhập số lượng thuốc cần chuyển có thể nhấn nút này để chuyển thuốc sang kho nhận(Phím tắt Ctrl+Enter)");
			this.cmdNext.Click += new global::System.EventHandler(this.cmdNext_Click);
			this.uiGroupBox4.Controls.Add(this.grdPhieuXuatChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(427, 458);
			this.uiGroupBox4.TabIndex = 69;
			this.uiGroupBox4.Text = "Chi tiết phiếu chuyển kho";
			this.grdPhieuXuatChiTiet.AlternatingColors = true;
			this.grdPhieuXuatChiTiet.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPhieuXuatChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuXuatChiTiet.DesignTimeLayout = gridEXLayout2;
			this.grdPhieuXuatChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuXuatChiTiet.DynamicFiltering = true;
			this.grdPhieuXuatChiTiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieuXuatChiTiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuXuatChiTiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhieuXuatChiTiet.FrozenColumns = 3;
			this.grdPhieuXuatChiTiet.GroupByBoxVisible = false;
			this.grdPhieuXuatChiTiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPhieuXuatChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuXuatChiTiet.Location = new global::System.Drawing.Point(3, 18);
			this.grdPhieuXuatChiTiet.Name = "grdPhieuXuatChiTiet";
			this.grdPhieuXuatChiTiet.RecordNavigator = true;
			this.grdPhieuXuatChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.Size = new global::System.Drawing.Size(421, 437);
			this.grdPhieuXuatChiTiet.TabIndex = 0;
			this.grdPhieuXuatChiTiet.TabStop = false;
			this.grdPhieuXuatChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuXuatChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel1.Controls.Add(this.cmdInPhieuNhap);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 458);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(427, 49);
			this.panel1.TabIndex = 70;
			this.cmdInPhieuNhap.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuNhap.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhap.Image");
			this.cmdInPhieuNhap.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuNhap.Location = new global::System.Drawing.Point(65, 7);
			this.cmdInPhieuNhap.Name = "cmdInPhieuNhap";
			this.cmdInPhieuNhap.Size = new global::System.Drawing.Size(127, 33);
			this.cmdInPhieuNhap.TabIndex = 5;
			this.cmdInPhieuNhap.TabStop = false;
			this.cmdInPhieuNhap.Text = "In phiếu";
			this.cmdInPhieuNhap.Click += new global::System.EventHandler(this.cmdInPhieuNhap_Click);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(195, 7);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(118, 33);
			this.cmdSave.TabIndex = 4;
			this.cmdSave.TabStop = false;
			this.cmdSave.Text = "&Lưu lại";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(314, 7);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 33);
			this.cmdExit.TabIndex = 3;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "&Thoát Form";
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 682);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.grpControl);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_PhieutrathuocNhacungcap";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu xuất từ kho chẵn sang kho lẻ";
			base.Load += new global::System.EventHandler(this.frm_themmoi_PhieutrathuocNhacungcap_Load);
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

		// Token: 0x040016B4 RID: 5812
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040016B5 RID: 5813
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x040016B7 RID: 5815
		private global::Janus.Windows.EditControls.UIComboBox cboKhoXuat;

		// Token: 0x040016B8 RID: 5816
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuNhapKho;

		// Token: 0x040016BA RID: 5818
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040016BB RID: 5819
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x040016BC RID: 5820
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040016BD RID: 5821
		private global::System.Windows.Forms.DateTimePicker dtNgayNhap;

		// Token: 0x040016BE RID: 5822
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040016BF RID: 5823
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaPhieu;

		// Token: 0x040016C0 RID: 5824
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040016C1 RID: 5825
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x040016C2 RID: 5826
		private global::Janus.Windows.GridEX.GridEX grdPhieuXuatChiTiet;

		// Token: 0x040016C3 RID: 5827
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040016C4 RID: 5828
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuNhap;

		// Token: 0x040016C5 RID: 5829
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040016C6 RID: 5830
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040016C7 RID: 5831
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040016C8 RID: 5832
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040016C9 RID: 5833
		private global::Janus.Windows.EditControls.UIButton cmdPrevius;

		// Token: 0x040016CA RID: 5834
		private global::Janus.Windows.EditControls.UIButton cmdNext;

		// Token: 0x040016CB RID: 5835
		private global::Janus.Windows.GridEX.GridEX grdKhoXuat;

		// Token: 0x040016CC RID: 5836
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x040016CD RID: 5837
		private global::Janus.Windows.GridEX.EditControls.EditBox txtFilterName;

		// Token: 0x040016CE RID: 5838
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040016CF RID: 5839
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x040016D0 RID: 5840
		private global::Janus.Windows.EditControls.UICheckBox chkIsHetHan;

		// Token: 0x040016D1 RID: 5841
		private global::Janus.Windows.EditControls.UIButton cmdGetData;

		// Token: 0x040016D2 RID: 5842
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040016D3 RID: 5843
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040016D4 RID: 5844
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040016D5 RID: 5845
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhacungcap;

		// Token: 0x040016D6 RID: 5846
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040016D7 RID: 5847
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLyDoNhap;

		// Token: 0x040016D8 RID: 5848
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040016D9 RID: 5849
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x040016DA RID: 5850
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040016DB RID: 5851
		private global::MaskedTextBox.MaskedTextBox txtSoluongdutru;

		// Token: 0x040016DC RID: 5852
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040016DD RID: 5853
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040016DE RID: 5854
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;
	}
}
