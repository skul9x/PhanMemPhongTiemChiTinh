namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000091 RID: 145
	public partial class frm_themmoi_NhaptraKhoaveKholeNoitru : global::System.Windows.Forms.Form
	{
		// Token: 0x06000A4E RID: 2638 RVA: 0x0014A640 File Offset: 0x00148840
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0014A678 File Offset: 0x00148878
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_themmoi_NhaptraKhoaveKholeNoitru));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.cboKhoaTra = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtNguoigiao = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label16 = new global::System.Windows.Forms.Label();
			this.chkIsHetHan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.txtSoluongdutru = new global::MaskedTextBox.MaskedTextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtSoCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.cboNhanVien = new global::Janus.Windows.EditControls.UIComboBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtCo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtNo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtNguoinhan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtSoHd = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtLyDoXuat = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboKhoNhan = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtIDPhieuNhapKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cboKhoXuat = new global::Janus.Windows.EditControls.UIComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtNgayNhap = new global::System.Windows.Forms.DateTimePicker();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMaPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKhoXuat = new global::Janus.Windows.GridEX.GridEX();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.txtFilterName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdPrevius = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNext = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPhieuXuatChiTiet = new global::Janus.Windows.GridEX.GridEX();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cmdInPhieuNhap = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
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
			base.SuspendLayout();
			this.grpControl.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpControl.Controls.Add(this.label17);
			this.grpControl.Controls.Add(this.cboKhoaTra);
			this.grpControl.Controls.Add(this.txtNguoigiao);
			this.grpControl.Controls.Add(this.label16);
			this.grpControl.Controls.Add(this.chkIsHetHan);
			this.grpControl.Controls.Add(this.cmdAddDetail);
			this.grpControl.Controls.Add(this.txtSoluongdutru);
			this.grpControl.Controls.Add(this.label14);
			this.grpControl.Controls.Add(this.label15);
			this.grpControl.Controls.Add(this.txtthuoc);
			this.grpControl.Controls.Add(this.txtSoCT);
			this.grpControl.Controls.Add(this.label13);
			this.grpControl.Controls.Add(this.cboNhanVien);
			this.grpControl.Controls.Add(this.label12);
			this.grpControl.Controls.Add(this.txtCo);
			this.grpControl.Controls.Add(this.label11);
			this.grpControl.Controls.Add(this.txtNo);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.txtNguoinhan);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.txtSoHd);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txtLyDoXuat);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.cboKhoNhan);
			this.grpControl.Controls.Add(this.txtIDPhieuNhapKho);
			this.grpControl.Controls.Add(this.cboKhoXuat);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.dtNgayNhap);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMaPhieu);
			this.grpControl.Controls.Add(this.groupBox1);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("grpControl.Image");
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(1008, 156);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "Thông tin phiếu xuất kho";
			this.label17.AutoSize = true;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.label17.Location = new global::System.Drawing.Point(16, 70);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(55, 15);
			this.label17.TabIndex = 490;
			this.label17.Text = "Khoa trả";
			this.cboKhoaTra.Location = new global::System.Drawing.Point(88, 67);
			this.cboKhoaTra.MaxDropDownItems = 15;
			this.cboKhoaTra.Name = "cboKhoaTra";
			this.cboKhoaTra.Size = new global::System.Drawing.Size(228, 22);
			this.cboKhoaTra.TabIndex = 7;
			this.cboKhoaTra.Text = "Khoa lĩnh";
			this.txtNguoigiao._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNguoigiao._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoigiao._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoigiao.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoigiao.AutoCompleteList");
			this.txtNguoigiao.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoigiao.CaseSensitive = false;
			this.txtNguoigiao.CompareNoID = true;
			this.txtNguoigiao.DefaultCode = "\"\"";
			this.txtNguoigiao.DefaultID = "-1";
			this.txtNguoigiao.Drug_ID = null;
			this.txtNguoigiao.ExtraWidth = 0;
			this.txtNguoigiao.FillValueAfterSelect = false;
			this.txtNguoigiao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoigiao.LOAI_DANHMUC = "NVGIAO";
			this.txtNguoigiao.Location = new global::System.Drawing.Point(88, 44);
			this.txtNguoigiao.MaxHeight = 300;
			this.txtNguoigiao.MinTypedCharacters = 2;
			this.txtNguoigiao.MyCode = "-1";
			this.txtNguoigiao.MyID = "-1";
			this.txtNguoigiao.Name = "txtNguoigiao";
			this.txtNguoigiao.RaiseEvent = false;
			this.txtNguoigiao.RaiseEventEnter = false;
			this.txtNguoigiao.RaiseEventEnterWhenEmpty = false;
			this.txtNguoigiao.SelectedIndex = -1;
			this.txtNguoigiao.Size = new global::System.Drawing.Size(228, 21);
			this.txtNguoigiao.splitChar = '@';
			this.txtNguoigiao.splitCharIDAndCode = '#';
			this.txtNguoigiao.TabIndex = 3;
			this.txtNguoigiao.TakeCode = false;
			this.txtNguoigiao.txtMyCode = null;
			this.txtNguoigiao.txtMyCode_Edit = null;
			this.txtNguoigiao.txtMyID = null;
			this.txtNguoigiao.txtMyID_Edit = null;
			this.txtNguoigiao.txtMyName = null;
			this.txtNguoigiao.txtMyName_Edit = null;
			this.txtNguoigiao.txtNext = null;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = global::System.Drawing.Color.Black;
			this.label16.Location = new global::System.Drawing.Point(2, 44);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(86, 20);
			this.label16.TabIndex = 488;
			this.label16.Text = "Người giao:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkIsHetHan.Checked = true;
			this.chkIsHetHan.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkIsHetHan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkIsHetHan.Location = new global::System.Drawing.Point(88, 92);
			this.chkIsHetHan.Name = "chkIsHetHan";
			this.chkIsHetHan.Size = new global::System.Drawing.Size(121, 19);
			this.chkIsHetHan.TabIndex = 10;
			this.chkIsHetHan.TabStop = false;
			this.chkIsHetHan.Text = "Bỏ thuốc hết hạn";
			this.chkIsHetHan.CheckedChanged += new global::System.EventHandler(this.chkIsHetHan_CheckedChanged);
			this.cmdAddDetail.Enabled = false;
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(959, 120);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(43, 30);
			this.cmdAddDetail.TabIndex = 17;
			this.txtSoluongdutru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluongdutru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluongdutru.Location = new global::System.Drawing.Point(779, 127);
			this.txtSoluongdutru.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluongdutru.Name = "txtSoluongdutru";
			this.txtSoluongdutru.Size = new global::System.Drawing.Size(174, 21);
			this.txtSoluongdutru.TabIndex = 16;
			this.txtSoluongdutru.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label14.Location = new global::System.Drawing.Point(690, 128);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(83, 20);
			this.label14.TabIndex = 485;
			this.label14.Text = "S.L chuyển:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label15.Location = new global::System.Drawing.Point(12, 128);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(65, 20);
			this.label15.TabIndex = 484;
			this.label15.Text = "Tên thuốc:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtthuoc.Location = new global::System.Drawing.Point(88, 127);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = true;
			this.txtthuoc.RaiseEventEnter = true;
			this.txtthuoc.RaiseEventEnterWhenEmpty = true;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(596, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 15;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.txtSoCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSoCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoCT.Location = new global::System.Drawing.Point(784, 14);
			this.txtSoCT.Name = "txtSoCT";
			this.txtSoCT.Size = new global::System.Drawing.Size(10, 21);
			this.txtSoCT.TabIndex = 4;
			this.txtSoCT.TabStop = false;
			this.txtSoCT.Visible = false;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(916, 14);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(10, 20);
			this.label13.TabIndex = 478;
			this.label13.Text = "Nhân viên";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Visible = false;
			this.cboNhanVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboNhanVien.Location = new global::System.Drawing.Point(932, 17);
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(10, 21);
			this.cboNhanVien.TabIndex = 1;
			this.cboNhanVien.Text = "Nhân viên";
			this.cboNhanVien.Visible = false;
			this.label12.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(690, 17);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(98, 22);
			this.label12.TabIndex = 476;
			this.label12.Text = "Số CT kèm theo:";
			this.label12.Visible = false;
			this.txtCo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCo.Location = new global::System.Drawing.Point(900, 14);
			this.txtCo.Name = "txtCo";
			this.txtCo.Size = new global::System.Drawing.Size(10, 21);
			this.txtCo.TabIndex = 6;
			this.txtCo.TabStop = false;
			this.txtCo.Visible = false;
			this.label11.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(868, 15);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(26, 20);
			this.label11.TabIndex = 474;
			this.label11.Text = "TK Có:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Visible = false;
			this.txtNo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNo.Location = new global::System.Drawing.Point(852, 13);
			this.txtNo.Name = "txtNo";
			this.txtNo.Size = new global::System.Drawing.Size(10, 21);
			this.txtNo.TabIndex = 5;
			this.txtNo.TabStop = false;
			this.txtNo.Visible = false;
			this.label10.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(794, 15);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(52, 20);
			this.label10.TabIndex = 472;
			this.label10.Text = "TK Nợ:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Visible = false;
			this.txtNguoinhan._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtNguoinhan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoinhan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoinhan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoinhan.AutoCompleteList");
			this.txtNguoinhan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoinhan.CaseSensitive = false;
			this.txtNguoinhan.CompareNoID = true;
			this.txtNguoinhan.DefaultCode = "\"\"";
			this.txtNguoinhan.DefaultID = "-1";
			this.txtNguoinhan.Drug_ID = null;
			this.txtNguoinhan.ExtraWidth = 0;
			this.txtNguoinhan.FillValueAfterSelect = false;
			this.txtNguoinhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoinhan.LOAI_DANHMUC = "NVNHAN";
			this.txtNguoinhan.Location = new global::System.Drawing.Point(410, 45);
			this.txtNguoinhan.MaxHeight = 300;
			this.txtNguoinhan.MinTypedCharacters = 2;
			this.txtNguoinhan.MyCode = "-1";
			this.txtNguoinhan.MyID = "-1";
			this.txtNguoinhan.Name = "txtNguoinhan";
			this.txtNguoinhan.RaiseEvent = false;
			this.txtNguoinhan.RaiseEventEnter = false;
			this.txtNguoinhan.RaiseEventEnterWhenEmpty = false;
			this.txtNguoinhan.SelectedIndex = -1;
			this.txtNguoinhan.Size = new global::System.Drawing.Size(274, 21);
			this.txtNguoinhan.splitChar = '@';
			this.txtNguoinhan.splitCharIDAndCode = '#';
			this.txtNguoinhan.TabIndex = 4;
			this.txtNguoinhan.TakeCode = false;
			this.txtNguoinhan.txtMyCode = null;
			this.txtNguoinhan.txtMyCode_Edit = null;
			this.txtNguoinhan.txtMyID = null;
			this.txtNguoinhan.txtMyID_Edit = null;
			this.txtNguoinhan.txtMyName = null;
			this.txtNguoinhan.txtMyName_Edit = null;
			this.txtNguoinhan.txtNext = null;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Black;
			this.label8.Location = new global::System.Drawing.Point(324, 45);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(86, 20);
			this.label8.TabIndex = 470;
			this.label8.Text = "Người nhận:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoHd.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoHd.Location = new global::System.Drawing.Point(590, 20);
			this.txtSoHd.Name = "txtSoHd";
			this.txtSoHd.Size = new global::System.Drawing.Size(94, 21);
			this.txtSoHd.TabIndex = 3;
			this.txtSoHd.TabStop = false;
			this.txtSoHd.Visible = false;
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(534, 24);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(46, 15);
			this.label7.TabIndex = 62;
			this.label7.Text = "Số HĐ:";
			this.label7.Visible = false;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label4.Location = new global::System.Drawing.Point(916, 15);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(83, 20);
			this.label4.TabIndex = 61;
			this.label4.Text = "Lý do xuất:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Visible = false;
			this.txtLyDoXuat._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtLyDoXuat._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLyDoXuat._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLyDoXuat.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLyDoXuat.AutoCompleteList");
			this.txtLyDoXuat.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLyDoXuat.CaseSensitive = false;
			this.txtLyDoXuat.CompareNoID = true;
			this.txtLyDoXuat.DefaultCode = "-1";
			this.txtLyDoXuat.DefaultID = "-1";
			this.txtLyDoXuat.Drug_ID = null;
			this.txtLyDoXuat.ExtraWidth = 0;
			this.txtLyDoXuat.FillValueAfterSelect = false;
			this.txtLyDoXuat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLyDoXuat.LOAI_DANHMUC = "LYDOXUAT";
			this.txtLyDoXuat.Location = new global::System.Drawing.Point(1005, 15);
			this.txtLyDoXuat.MaxHeight = 300;
			this.txtLyDoXuat.MinTypedCharacters = 2;
			this.txtLyDoXuat.MyCode = "-1";
			this.txtLyDoXuat.MyID = "-1";
			this.txtLyDoXuat.Name = "txtLyDoXuat";
			this.txtLyDoXuat.RaiseEvent = false;
			this.txtLyDoXuat.RaiseEventEnter = false;
			this.txtLyDoXuat.RaiseEventEnterWhenEmpty = false;
			this.txtLyDoXuat.SelectedIndex = -1;
			this.txtLyDoXuat.Size = new global::System.Drawing.Size(10, 21);
			this.txtLyDoXuat.splitChar = '@';
			this.txtLyDoXuat.splitCharIDAndCode = '#';
			this.txtLyDoXuat.TabIndex = 5;
			this.txtLyDoXuat.TakeCode = false;
			this.txtLyDoXuat.txtMyCode = null;
			this.txtLyDoXuat.txtMyCode_Edit = null;
			this.txtLyDoXuat.txtMyID = null;
			this.txtLyDoXuat.txtMyID_Edit = null;
			this.txtLyDoXuat.txtMyName = null;
			this.txtLyDoXuat.txtMyName_Edit = null;
			this.txtLyDoXuat.txtNext = null;
			this.txtLyDoXuat.Visible = false;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label6.Location = new global::System.Drawing.Point(324, 69);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(86, 20);
			this.label6.TabIndex = 47;
			this.label6.Text = "Tủ thuốc/VT:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label5.Location = new global::System.Drawing.Point(688, 69);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(86, 20);
			this.label5.TabIndex = 46;
			this.label5.Text = "Kho nhận:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoNhan.Location = new global::System.Drawing.Point(774, 69);
			this.cboKhoNhan.MaxDropDownItems = 15;
			this.cboKhoNhan.Name = "cboKhoNhan";
			this.cboKhoNhan.Size = new global::System.Drawing.Size(228, 21);
			this.cboKhoNhan.TabIndex = 6;
			this.cboKhoNhan.Text = "Kho xuất";
			this.cboKhoNhan.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoXuat_SelectedIndexChanged);
			this.txtIDPhieuNhapKho.Enabled = false;
			this.txtIDPhieuNhapKho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPhieuNhapKho.Location = new global::System.Drawing.Point(88, 20);
			this.txtIDPhieuNhapKho.Name = "txtIDPhieuNhapKho";
			this.txtIDPhieuNhapKho.Size = new global::System.Drawing.Size(57, 21);
			this.txtIDPhieuNhapKho.TabIndex = 0;
			this.txtIDPhieuNhapKho.TabStop = false;
			this.cboKhoXuat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoXuat.Location = new global::System.Drawing.Point(410, 69);
			this.cboKhoXuat.MaxDropDownItems = 15;
			this.cboKhoXuat.Name = "cboKhoXuat";
			this.cboKhoXuat.Size = new global::System.Drawing.Size(274, 21);
			this.cboKhoXuat.TabIndex = 8;
			this.cboKhoXuat.Text = "Kho lĩnh";
			this.cboKhoXuat.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoXuat_SelectedIndexChanged);
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label3.Location = new global::System.Drawing.Point(324, 19);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(86, 20);
			this.label3.TabIndex = 31;
			this.label3.Text = "Ngày HĐ:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtNgayNhap.CustomFormat = "dd/MM/yyyy";
			this.dtNgayNhap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhap.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtNgayNhap.Location = new global::System.Drawing.Point(410, 20);
			this.dtNgayNhap.Name = "dtNgayNhap";
			this.dtNgayNhap.Size = new global::System.Drawing.Size(118, 21);
			this.dtNgayNhap.TabIndex = 2;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(9, 20);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(73, 20);
			this.label1.TabIndex = 25;
			this.label1.Text = "Mã phiếu:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaPhieu.Enabled = false;
			this.txtMaPhieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaPhieu.Location = new global::System.Drawing.Point(146, 20);
			this.txtMaPhieu.Name = "txtMaPhieu";
			this.txtMaPhieu.Size = new global::System.Drawing.Size(170, 21);
			this.txtMaPhieu.TabIndex = 1;
			this.txtMaPhieu.TabStop = false;
			this.txtMaPhieu.Text = "Tự sinh.....";
			this.groupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.groupBox1.Location = new global::System.Drawing.Point(0, 117);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1020, 2);
			this.groupBox1.TabIndex = 486;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "groupBox1";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 156);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.panel2);
			this.splitContainer1.Panel1.RightToLeft = global::System.Windows.Forms.RightToLeft.No;
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Panel2.Controls.Add(this.panel1);
			this.splitContainer1.Panel2.RightToLeft = global::System.Windows.Forms.RightToLeft.No;
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 526);
			this.splitContainer1.SplitterDistance = 228;
			this.splitContainer1.TabIndex = 69;
			this.uiGroupBox1.Controls.Add(this.grdKhoXuat);
			this.uiGroupBox1.Controls.Add(this.panel3);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 185);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Danh sách thuốc trong tủ trực khoa nội trú";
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
			this.grdKhoXuat.Size = new global::System.Drawing.Size(1002, 164);
			this.grdKhoXuat.TabIndex = 2;
			this.grdKhoXuat.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKhoXuat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdKhoXuat.UpdatingCell += new global::Janus.Windows.GridEX.UpdatingCellEventHandler(this.grdKhoXuat_UpdatingCell);
			this.panel3.Controls.Add(this.txtFilterName);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel3.Location = new global::System.Drawing.Point(3, 18);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(1002, 0);
			this.panel3.TabIndex = 1;
			this.txtFilterName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtFilterName.Location = new global::System.Drawing.Point(130, 14);
			this.txtFilterName.Name = "txtFilterName";
			this.txtFilterName.Size = new global::System.Drawing.Size(320, 22);
			this.txtFilterName.TabIndex = 27;
			this.txtFilterName.TabStop = false;
			this.txtFilterName.TextChanged += new global::System.EventHandler(this.txtFilterName_TextChanged);
			this.txtFilterName.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtFilterName_KeyDown);
			this.panel2.Controls.Add(this.cmdPrevius);
			this.panel2.Controls.Add(this.cmdNext);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(0, 185);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1008, 43);
			this.panel2.TabIndex = 0;
			this.cmdPrevius.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrevius.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrevius.Image");
			this.cmdPrevius.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdPrevius.Location = new global::System.Drawing.Point(442, 4);
			this.cmdPrevius.Name = "cmdPrevius";
			this.cmdPrevius.Size = new global::System.Drawing.Size(72, 37);
			this.cmdPrevius.TabIndex = 24;
			this.cmdPrevius.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdPrevius, "Nhấn nút này khi cần hủy chuyển các thuốc được chọn trên lưới bên tay phải( phím tắt Ctrl+Delete)");
			this.cmdPrevius.Click += new global::System.EventHandler(this.cmdPrevius_Click);
			this.cmdNext.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNext.Image");
			this.cmdNext.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdNext.Location = new global::System.Drawing.Point(522, 4);
			this.cmdNext.Name = "cmdNext";
			this.cmdNext.Size = new global::System.Drawing.Size(72, 37);
			this.cmdNext.TabIndex = 23;
			this.cmdNext.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdNext, "Sau khi nhập số lượng thuốc cần chuyển có thể nhấn nút này để chuyển thuốc sang kho nhận(Phím tắt Ctrl+Enter)");
			this.cmdNext.Click += new global::System.EventHandler(this.cmdNext_Click);
			this.uiGroupBox4.Controls.Add(this.grdPhieuXuatChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(1008, 245);
			this.uiGroupBox4.TabIndex = 69;
			this.uiGroupBox4.Text = "Chi tiết trả kho lẻ nội trú";
			this.grdPhieuXuatChiTiet.AlternatingColors = true;
			this.grdPhieuXuatChiTiet.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPhieuXuatChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuXuatChiTiet.DesignTimeLayout = gridEXLayout2;
			this.grdPhieuXuatChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuXuatChiTiet.DynamicFiltering = true;
			this.grdPhieuXuatChiTiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieuXuatChiTiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuXuatChiTiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhieuXuatChiTiet.GroupByBoxVisible = false;
			this.grdPhieuXuatChiTiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPhieuXuatChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuXuatChiTiet.Location = new global::System.Drawing.Point(3, 18);
			this.grdPhieuXuatChiTiet.Name = "grdPhieuXuatChiTiet";
			this.grdPhieuXuatChiTiet.RecordNavigator = true;
			this.grdPhieuXuatChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.Size = new global::System.Drawing.Size(1002, 224);
			this.grdPhieuXuatChiTiet.TabIndex = 0;
			this.grdPhieuXuatChiTiet.TabStop = false;
			this.grdPhieuXuatChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuXuatChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel1.Controls.Add(this.lblMsg);
			this.panel1.Controls.Add(this.cmdInPhieuNhap);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 245);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 49);
			this.panel1.TabIndex = 70;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Black;
			this.lblMsg.Location = new global::System.Drawing.Point(0, 0);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(628, 49);
			this.lblMsg.TabIndex = 481;
			this.lblMsg.Text = "Thông báo";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdInPhieuNhap.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuNhap.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhap.Image");
			this.cmdInPhieuNhap.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuNhap.Location = new global::System.Drawing.Point(646, 7);
			this.cmdInPhieuNhap.Name = "cmdInPhieuNhap";
			this.cmdInPhieuNhap.Size = new global::System.Drawing.Size(127, 33);
			this.cmdInPhieuNhap.TabIndex = 21;
			this.cmdInPhieuNhap.Text = "In phiếu trả";
			this.cmdInPhieuNhap.Click += new global::System.EventHandler(this.cmdInPhieuNhap_Click);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(776, 7);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(118, 33);
			this.cmdSave.TabIndex = 20;
			this.cmdSave.Text = "Lưu lại";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(895, 7);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 33);
			this.cmdExit.TabIndex = 22;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát Form";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 682);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.grpControl);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_NhaptraKhoaveKholeNoitru";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Trả thuốc từ khoa nội trú(tủ trực) về kho lẻ nội trú";
			base.Load += new global::System.EventHandler(this.frm_themmoi_NhaptraKhoaveKholeNoitru_Load);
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
			base.ResumeLayout(false);
		}

		// Token: 0x04001273 RID: 4723
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001274 RID: 4724
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04001276 RID: 4726
		private global::Janus.Windows.EditControls.UIComboBox cboKhoNhan;

		// Token: 0x04001277 RID: 4727
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuNhapKho;

		// Token: 0x04001279 RID: 4729
		private global::Janus.Windows.EditControls.UIComboBox cboKhoXuat;

		// Token: 0x0400127A RID: 4730
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400127B RID: 4731
		private global::System.Windows.Forms.DateTimePicker dtNgayNhap;

		// Token: 0x0400127C RID: 4732
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400127D RID: 4733
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaPhieu;

		// Token: 0x0400127E RID: 4734
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400127F RID: 4735
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001280 RID: 4736
		private global::Janus.Windows.GridEX.GridEX grdPhieuXuatChiTiet;

		// Token: 0x04001281 RID: 4737
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001282 RID: 4738
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuNhap;

		// Token: 0x04001283 RID: 4739
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001284 RID: 4740
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001285 RID: 4741
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001286 RID: 4742
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001287 RID: 4743
		private global::Janus.Windows.EditControls.UIButton cmdPrevius;

		// Token: 0x04001288 RID: 4744
		private global::Janus.Windows.EditControls.UIButton cmdNext;

		// Token: 0x04001289 RID: 4745
		private global::Janus.Windows.GridEX.GridEX grdKhoXuat;

		// Token: 0x0400128A RID: 4746
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x0400128B RID: 4747
		private global::Janus.Windows.GridEX.EditControls.EditBox txtFilterName;

		// Token: 0x0400128C RID: 4748
		private global::Janus.Windows.EditControls.UICheckBox chkIsHetHan;

		// Token: 0x0400128D RID: 4749
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400128E RID: 4750
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400128F RID: 4751
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001290 RID: 4752
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoHd;

		// Token: 0x04001291 RID: 4753
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04001292 RID: 4754
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001293 RID: 4755
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLyDoXuat;

		// Token: 0x04001294 RID: 4756
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoCT;

		// Token: 0x04001295 RID: 4757
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04001296 RID: 4758
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCo;

		// Token: 0x04001297 RID: 4759
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04001298 RID: 4760
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNo;

		// Token: 0x04001299 RID: 4761
		private global::System.Windows.Forms.Label label10;

		// Token: 0x0400129A RID: 4762
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNguoinhan;

		// Token: 0x0400129B RID: 4763
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400129C RID: 4764
		private global::System.Windows.Forms.Label label13;

		// Token: 0x0400129D RID: 4765
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x0400129E RID: 4766
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x0400129F RID: 4767
		private global::MaskedTextBox.MaskedTextBox txtSoluongdutru;

		// Token: 0x040012A0 RID: 4768
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040012A1 RID: 4769
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040012A2 RID: 4770
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x040012A3 RID: 4771
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040012A4 RID: 4772
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNguoigiao;

		// Token: 0x040012A5 RID: 4773
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040012A6 RID: 4774
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040012A7 RID: 4775
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaTra;

		// Token: 0x040012A8 RID: 4776
		private global::System.Windows.Forms.Label lblMsg;
	}
}
