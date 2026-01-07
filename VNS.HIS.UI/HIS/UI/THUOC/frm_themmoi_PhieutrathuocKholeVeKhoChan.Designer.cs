namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000093 RID: 147
	public partial class frm_themmoi_PhieutrathuocKholeVeKhoChan : global::System.Windows.Forms.Form
	{
		// Token: 0x06000AB7 RID: 2743 RVA: 0x001583B0 File Offset: 0x001565B0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x001583E8 File Offset: 0x001565E8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_themmoi_PhieutrathuocKholeVeKhoChan));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.prg1 = new global::System.Windows.Forms.ProgressBar();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtLydotra = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtKhonhan = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtKhoXuat = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNguoigiao = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label16 = new global::System.Windows.Forms.Label();
			this.chkIsHetHan = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.txtSoluongdutru = new global::MaskedTextBox.MaskedTextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtSoCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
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
			this.txtIDPhieuNhapKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMaPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKhoXuat = new global::Janus.Windows.GridEX.GridEX();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdSendAll = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrevius = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNext = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPhieuXuatChiTiet = new global::Janus.Windows.GridEX.GridEX();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdInPhieuNhap = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.dtNgayNhap = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoXuat).BeginInit();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuXuatChiTiet).BeginInit();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.grpControl.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpControl.Controls.Add(this.dtNgayNhap);
			this.grpControl.Controls.Add(this.prg1);
			this.grpControl.Controls.Add(this.txtNhanvien);
			this.grpControl.Controls.Add(this.label17);
			this.grpControl.Controls.Add(this.txtLydotra);
			this.grpControl.Controls.Add(this.txtKhonhan);
			this.grpControl.Controls.Add(this.txtKhoXuat);
			this.grpControl.Controls.Add(this.txtNguoigiao);
			this.grpControl.Controls.Add(this.label16);
			this.grpControl.Controls.Add(this.chkIsHetHan);
			this.grpControl.Controls.Add(this.cmdAddDetail);
			this.grpControl.Controls.Add(this.txtSoluongdutru);
			this.grpControl.Controls.Add(this.label14);
			this.grpControl.Controls.Add(this.label15);
			this.grpControl.Controls.Add(this.txtthuoc);
			this.grpControl.Controls.Add(this.lblMsg);
			this.grpControl.Controls.Add(this.txtSoCT);
			this.grpControl.Controls.Add(this.label13);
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
			this.grpControl.Controls.Add(this.txtIDPhieuNhapKho);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMaPhieu);
			this.grpControl.Controls.Add(this.groupBox1);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(1008, 175);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "Thông tin phiếu trả thuốc";
			this.grpControl.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.prg1.Location = new global::System.Drawing.Point(88, 154);
			this.prg1.Name = "prg1";
			this.prg1.Size = new global::System.Drawing.Size(596, 15);
			this.prg1.Step = 1;
			this.prg1.TabIndex = 23;
			this.prg1.Visible = false;
			this.txtNhanvien._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNhanvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhanvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvien.AutoCompleteList");
			this.txtNhanvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhanvien.CaseSensitive = false;
			this.txtNhanvien.CompareNoID = true;
			this.txtNhanvien.DefaultCode = "-1";
			this.txtNhanvien.DefaultID = "-1";
			this.txtNhanvien.Drug_ID = null;
			this.txtNhanvien.ExtraWidth = 0;
			this.txtNhanvien.FillValueAfterSelect = false;
			this.txtNhanvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien.Location = new global::System.Drawing.Point(779, 18);
			this.txtNhanvien.MaxHeight = 289;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.MyText = "";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = true;
			this.txtNhanvien.RaiseEventEnter = true;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = true;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(223, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 491;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.txtNhanvien.Visible = false;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.Color.Black;
			this.label17.Location = new global::System.Drawing.Point(1, 93);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(83, 20);
			this.label17.TabIndex = 490;
			this.label17.Text = "Mô tả thêm";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLydotra._backcolor = global::System.Drawing.SystemColors.Info;
			this.txtLydotra._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydotra._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLydotra.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydotra.AutoCompleteList");
			this.txtLydotra.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydotra.CaseSensitive = false;
			this.txtLydotra.CompareNoID = true;
			this.txtLydotra.DefaultCode = "-1";
			this.txtLydotra.DefaultID = "-1";
			this.txtLydotra.Drug_ID = null;
			this.txtLydotra.ExtraWidth = 0;
			this.txtLydotra.FillValueAfterSelect = false;
			this.txtLydotra.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydotra.LOAI_DANHMUC = "LYDONHAPTRA";
			this.txtLydotra.Location = new global::System.Drawing.Point(88, 93);
			this.txtLydotra.MaxHeight = 300;
			this.txtLydotra.MinTypedCharacters = 2;
			this.txtLydotra.MyCode = "-1";
			this.txtLydotra.MyID = "-1";
			this.txtLydotra.Name = "txtLydotra";
			this.txtLydotra.RaiseEvent = false;
			this.txtLydotra.RaiseEventEnter = false;
			this.txtLydotra.RaiseEventEnterWhenEmpty = false;
			this.txtLydotra.SelectedIndex = -1;
			this.txtLydotra.Size = new global::System.Drawing.Size(596, 21);
			this.txtLydotra.splitChar = '@';
			this.txtLydotra.splitCharIDAndCode = '#';
			this.txtLydotra.TabIndex = 9;
			this.txtLydotra.TakeCode = false;
			this.txtLydotra.txtMyCode = null;
			this.txtLydotra.txtMyCode_Edit = null;
			this.txtLydotra.txtMyID = null;
			this.txtLydotra.txtMyID_Edit = null;
			this.txtLydotra.txtMyName = null;
			this.txtLydotra.txtMyName_Edit = null;
			this.txtLydotra.txtNext = null;
			this.txtKhonhan._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhonhan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhonhan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhonhan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhonhan.AutoCompleteList");
			this.txtKhonhan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhonhan.CaseSensitive = false;
			this.txtKhonhan.CompareNoID = true;
			this.txtKhonhan.DefaultCode = "-1";
			this.txtKhonhan.DefaultID = "-1";
			this.txtKhonhan.Drug_ID = null;
			this.txtKhonhan.ExtraWidth = 0;
			this.txtKhonhan.FillValueAfterSelect = false;
			this.txtKhonhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhonhan.Location = new global::System.Drawing.Point(410, 69);
			this.txtKhonhan.MaxHeight = 289;
			this.txtKhonhan.MinTypedCharacters = 2;
			this.txtKhonhan.MyCode = "-1";
			this.txtKhonhan.MyID = "-1";
			this.txtKhonhan.MyText = "";
			this.txtKhonhan.Name = "txtKhonhan";
			this.txtKhonhan.RaiseEvent = true;
			this.txtKhonhan.RaiseEventEnter = true;
			this.txtKhonhan.RaiseEventEnterWhenEmpty = true;
			this.txtKhonhan.SelectedIndex = -1;
			this.txtKhonhan.Size = new global::System.Drawing.Size(274, 21);
			this.txtKhonhan.splitChar = '@';
			this.txtKhonhan.splitCharIDAndCode = '#';
			this.txtKhonhan.TabIndex = 8;
			this.txtKhonhan.TakeCode = false;
			this.txtKhonhan.txtMyCode = null;
			this.txtKhonhan.txtMyCode_Edit = null;
			this.txtKhonhan.txtMyID = null;
			this.txtKhonhan.txtMyID_Edit = null;
			this.txtKhonhan.txtMyName = null;
			this.txtKhonhan.txtMyName_Edit = null;
			this.txtKhonhan.txtNext = null;
			this.txtKhoXuat._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhoXuat._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoXuat._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoXuat.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoXuat.AutoCompleteList");
			this.txtKhoXuat.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoXuat.CaseSensitive = false;
			this.txtKhoXuat.CompareNoID = true;
			this.txtKhoXuat.DefaultCode = "-1";
			this.txtKhoXuat.DefaultID = "-1";
			this.txtKhoXuat.Drug_ID = null;
			this.txtKhoXuat.ExtraWidth = 0;
			this.txtKhoXuat.FillValueAfterSelect = false;
			this.txtKhoXuat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoXuat.Location = new global::System.Drawing.Point(88, 69);
			this.txtKhoXuat.MaxHeight = 289;
			this.txtKhoXuat.MinTypedCharacters = 2;
			this.txtKhoXuat.MyCode = "-1";
			this.txtKhoXuat.MyID = "-1";
			this.txtKhoXuat.MyText = "";
			this.txtKhoXuat.Name = "txtKhoXuat";
			this.txtKhoXuat.RaiseEvent = true;
			this.txtKhoXuat.RaiseEventEnter = true;
			this.txtKhoXuat.RaiseEventEnterWhenEmpty = true;
			this.txtKhoXuat.SelectedIndex = -1;
			this.txtKhoXuat.Size = new global::System.Drawing.Size(228, 21);
			this.txtKhoXuat.splitChar = '@';
			this.txtKhoXuat.splitCharIDAndCode = '#';
			this.txtKhoXuat.TabIndex = 7;
			this.txtKhoXuat.TakeCode = false;
			this.txtKhoXuat.txtMyCode = null;
			this.txtKhoXuat.txtMyCode_Edit = null;
			this.txtKhoXuat.txtMyID = null;
			this.txtKhoXuat.txtMyID_Edit = null;
			this.txtKhoXuat.txtMyName = null;
			this.txtKhoXuat.txtMyName_Edit = null;
			this.txtKhoXuat.txtNext = null;
			this.txtNguoigiao._backcolor = global::System.Drawing.SystemColors.Control;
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
			this.txtNguoigiao.TabIndex = 4;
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
			this.label16.Location = new global::System.Drawing.Point(1, 44);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(83, 20);
			this.label16.TabIndex = 488;
			this.label16.Text = "Người trả:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkIsHetHan.Checked = true;
			this.chkIsHetHan.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkIsHetHan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkIsHetHan.Location = new global::System.Drawing.Point(779, 69);
			this.chkIsHetHan.Name = "chkIsHetHan";
			this.chkIsHetHan.Size = new global::System.Drawing.Size(223, 23);
			this.chkIsHetHan.TabIndex = 9;
			this.chkIsHetHan.TabStop = false;
			this.chkIsHetHan.Text = "Bỏ thuốc hết hạn";
			this.chkIsHetHan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkIsHetHan.CheckedChanged += new global::System.EventHandler(this.chkIsHetHan_CheckedChanged);
			this.cmdAddDetail.Enabled = false;
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(959, 124);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(30, 25);
			this.cmdAddDetail.TabIndex = 12;
			this.cmdAddDetail.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtSoluongdutru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluongdutru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluongdutru.Location = new global::System.Drawing.Point(779, 127);
			this.txtSoluongdutru.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluongdutru.Name = "txtSoluongdutru";
			this.txtSoluongdutru.Size = new global::System.Drawing.Size(174, 21);
			this.txtSoluongdutru.TabIndex = 11;
			this.txtSoluongdutru.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.Black;
			this.label14.Location = new global::System.Drawing.Point(690, 128);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(83, 20);
			this.label14.TabIndex = 485;
			this.label14.Text = "S.L chuyển:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.Black;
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
			this.txtthuoc.MyText = "";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = true;
			this.txtthuoc.RaiseEventEnter = true;
			this.txtthuoc.RaiseEventEnterWhenEmpty = true;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(596, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 10;
			this.txtthuoc.TakeCode = false;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Black;
			this.lblMsg.Location = new global::System.Drawing.Point(3, 152);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(1002, 20);
			this.lblMsg.TabIndex = 480;
			this.lblMsg.Text = "Thông báo";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSoCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoCT.Location = new global::System.Drawing.Point(784, 14);
			this.txtSoCT.Name = "txtSoCT";
			this.txtSoCT.Size = new global::System.Drawing.Size(10, 21);
			this.txtSoCT.TabIndex = 4;
			this.txtSoCT.TabStop = false;
			this.txtSoCT.Visible = false;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(690, 20);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(83, 20);
			this.label13.TabIndex = 478;
			this.label13.Text = "Nhân viên";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Visible = false;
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
			this.txtNguoinhan._backcolor = global::System.Drawing.SystemColors.Control;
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
			this.txtNguoinhan.TabIndex = 5;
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
			this.label8.Size = new global::System.Drawing.Size(83, 20);
			this.label8.TabIndex = 470;
			this.label8.Text = "Người nhận:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoHd.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoHd.Location = new global::System.Drawing.Point(590, 20);
			this.txtSoHd.Name = "txtSoHd";
			this.txtSoHd.Size = new global::System.Drawing.Size(94, 21);
			this.txtSoHd.TabIndex = 3;
			this.txtSoHd.TabStop = false;
			this.txtSoHd.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(534, 24);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(46, 15);
			this.label7.TabIndex = 62;
			this.label7.Text = "Số HĐ:";
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(690, 45);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(83, 20);
			this.label4.TabIndex = 61;
			this.label4.Text = "Lý do trả:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLyDoXuat._backcolor = global::System.Drawing.SystemColors.Control;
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
			this.txtLyDoXuat.LOAI_DANHMUC = "LYDOTRAKHOLEKHOCHAN";
			this.txtLyDoXuat.Location = new global::System.Drawing.Point(779, 45);
			this.txtLyDoXuat.MaxHeight = 300;
			this.txtLyDoXuat.MinTypedCharacters = 2;
			this.txtLyDoXuat.MyCode = "-1";
			this.txtLyDoXuat.MyID = "-1";
			this.txtLyDoXuat.Name = "txtLyDoXuat";
			this.txtLyDoXuat.RaiseEvent = false;
			this.txtLyDoXuat.RaiseEventEnter = false;
			this.txtLyDoXuat.RaiseEventEnterWhenEmpty = false;
			this.txtLyDoXuat.SelectedIndex = -1;
			this.txtLyDoXuat.Size = new global::System.Drawing.Size(223, 21);
			this.txtLyDoXuat.splitChar = '@';
			this.txtLyDoXuat.splitCharIDAndCode = '#';
			this.txtLyDoXuat.TabIndex = 6;
			this.txtLyDoXuat.TakeCode = false;
			this.txtLyDoXuat.txtMyCode = null;
			this.txtLyDoXuat.txtMyCode_Edit = null;
			this.txtLyDoXuat.txtMyID = null;
			this.txtLyDoXuat.txtMyID_Edit = null;
			this.txtLyDoXuat.txtMyName = null;
			this.txtLyDoXuat.txtMyName_Edit = null;
			this.txtLyDoXuat.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Black;
			this.label6.Location = new global::System.Drawing.Point(324, 68);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(83, 20);
			this.label6.TabIndex = 47;
			this.label6.Text = "Kho nhận:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(1, 68);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(83, 20);
			this.label5.TabIndex = 46;
			this.label5.Text = "Kho trả:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIDPhieuNhapKho.Enabled = false;
			this.txtIDPhieuNhapKho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPhieuNhapKho.Location = new global::System.Drawing.Point(88, 20);
			this.txtIDPhieuNhapKho.Name = "txtIDPhieuNhapKho";
			this.txtIDPhieuNhapKho.Size = new global::System.Drawing.Size(57, 21);
			this.txtIDPhieuNhapKho.TabIndex = 0;
			this.txtIDPhieuNhapKho.TabStop = false;
			this.txtIDPhieuNhapKho.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Black;
			this.label3.Location = new global::System.Drawing.Point(324, 19);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(83, 20);
			this.label3.TabIndex = 31;
			this.label3.Text = "Ngày trả:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(1, 20);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(83, 20);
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
			this.txtMaPhieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.groupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.groupBox1.Location = new global::System.Drawing.Point(0, 117);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1020, 2);
			this.groupBox1.TabIndex = 486;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "groupBox1";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 175);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.panel2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Panel2.Controls.Add(this.panel1);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 507);
			this.splitContainer1.SplitterDistance = 576;
			this.splitContainer1.TabIndex = 69;
			this.uiGroupBox1.Controls.Add(this.grdKhoXuat);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(526, 507);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Danh sách thuốc trong kho trả";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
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
			this.grdKhoXuat.Size = new global::System.Drawing.Size(520, 486);
			this.grdKhoXuat.TabIndex = 2;
			this.grdKhoXuat.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoXuat.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKhoXuat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdKhoXuat.UpdatingCell += new global::Janus.Windows.GridEX.UpdatingCellEventHandler(this.grdKhoXuat_UpdatingCell);
			this.panel2.Controls.Add(this.cmdSendAll);
			this.panel2.Controls.Add(this.cmdPrevius);
			this.panel2.Controls.Add(this.cmdNext);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new global::System.Drawing.Point(526, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(50, 507);
			this.panel2.TabIndex = 0;
			this.cmdSendAll.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSendAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSendAll.Image");
			this.cmdSendAll.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdSendAll.Location = new global::System.Drawing.Point(3, 6);
			this.cmdSendAll.Name = "cmdSendAll";
			this.cmdSendAll.Size = new global::System.Drawing.Size(44, 117);
			this.cmdSendAll.TabIndex = 13;
			this.cmdSendAll.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdSendAll, "Chuyển toàn bộ thuốc từ kho xuất sang kho nhận(Phím tắt Ctrl+A)");
			this.cmdSendAll.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPrevius.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrevius.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrevius.Image");
			this.cmdPrevius.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdPrevius.Location = new global::System.Drawing.Point(2, 274);
			this.cmdPrevius.Name = "cmdPrevius";
			this.cmdPrevius.Size = new global::System.Drawing.Size(44, 117);
			this.cmdPrevius.TabIndex = 15;
			this.cmdPrevius.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdPrevius, "Nhấn nút này khi cần hủy chuyển các thuốc được chọn trên lưới bên tay phải( phím tắt Ctrl+Delete)");
			this.cmdPrevius.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPrevius.Click += new global::System.EventHandler(this.cmdPrevius_Click);
			this.cmdNext.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNext.Image");
			this.cmdNext.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdNext.Location = new global::System.Drawing.Point(2, 154);
			this.cmdNext.Name = "cmdNext";
			this.cmdNext.Size = new global::System.Drawing.Size(44, 117);
			this.cmdNext.TabIndex = 14;
			this.cmdNext.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdNext, "Sau khi nhập số lượng thuốc cần chuyển có thể nhấn nút này để chuyển thuốc sang kho nhận(Phím tắt Ctrl+Enter)");
			this.cmdNext.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdNext.Click += new global::System.EventHandler(this.cmdNext_Click);
			this.uiGroupBox4.Controls.Add(this.grdPhieuXuatChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(428, 458);
			this.uiGroupBox4.TabIndex = 69;
			this.uiGroupBox4.Text = "Chi tiết phiếu trả";
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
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
			this.grdPhieuXuatChiTiet.Size = new global::System.Drawing.Size(422, 437);
			this.grdPhieuXuatChiTiet.TabIndex = 0;
			this.grdPhieuXuatChiTiet.TabStop = false;
			this.grdPhieuXuatChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuXuatChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.panel1.Controls.Add(this.cmdInPhieuNhap);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 458);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(428, 49);
			this.panel1.TabIndex = 70;
			this.cmdInPhieuNhap.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuNhap.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhap.Image");
			this.cmdInPhieuNhap.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuNhap.Location = new global::System.Drawing.Point(45, 7);
			this.cmdInPhieuNhap.Name = "cmdInPhieuNhap";
			this.cmdInPhieuNhap.Size = new global::System.Drawing.Size(110, 33);
			this.cmdInPhieuNhap.TabIndex = 21;
			this.cmdInPhieuNhap.Text = "In phiếu";
			this.cmdInPhieuNhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInPhieuNhap.Click += new global::System.EventHandler(this.cmdInPhieuNhap_Click);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(169, 7);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(110, 33);
			this.cmdSave.TabIndex = 20;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(293, 7);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 33);
			this.cmdExit.TabIndex = 22;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.dtNgayNhap.DropDownCalendar.Name = "";
			this.dtNgayNhap.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayNhap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhap.Location = new global::System.Drawing.Point(410, 20);
			this.dtNgayNhap.Name = "dtNgayNhap";
			this.dtNgayNhap.ShowUpDown = true;
			this.dtNgayNhap.Size = new global::System.Drawing.Size(118, 21);
			this.dtNgayNhap.TabIndex = 492;
			this.dtNgayNhap.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtNgayNhap.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 682);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.grpControl);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_PhieutrathuocKholeVeKhoChan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu trả thuốc từ kho Lẻ về kho Chẵn";
			base.Load += new global::System.EventHandler(this.frm_themmoi_PhieutrathuocKholeVeKhoChan_Load);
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
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuXuatChiTiet).EndInit();
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040012FE RID: 4862
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040012FF RID: 4863
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04001301 RID: 4865
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuNhapKho;

		// Token: 0x04001303 RID: 4867
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001304 RID: 4868
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001305 RID: 4869
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaPhieu;

		// Token: 0x04001306 RID: 4870
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001307 RID: 4871
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001308 RID: 4872
		private global::Janus.Windows.GridEX.GridEX grdPhieuXuatChiTiet;

		// Token: 0x04001309 RID: 4873
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400130A RID: 4874
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuNhap;

		// Token: 0x0400130B RID: 4875
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400130C RID: 4876
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400130D RID: 4877
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400130E RID: 4878
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400130F RID: 4879
		private global::Janus.Windows.EditControls.UIButton cmdPrevius;

		// Token: 0x04001310 RID: 4880
		private global::Janus.Windows.EditControls.UIButton cmdNext;

		// Token: 0x04001311 RID: 4881
		private global::Janus.Windows.GridEX.GridEX grdKhoXuat;

		// Token: 0x04001312 RID: 4882
		private global::Janus.Windows.EditControls.UICheckBox chkIsHetHan;

		// Token: 0x04001313 RID: 4883
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001314 RID: 4884
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001315 RID: 4885
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001316 RID: 4886
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoHd;

		// Token: 0x04001317 RID: 4887
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04001318 RID: 4888
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001319 RID: 4889
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLyDoXuat;

		// Token: 0x0400131A RID: 4890
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoCT;

		// Token: 0x0400131B RID: 4891
		private global::System.Windows.Forms.Label label12;

		// Token: 0x0400131C RID: 4892
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCo;

		// Token: 0x0400131D RID: 4893
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400131E RID: 4894
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNo;

		// Token: 0x0400131F RID: 4895
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04001320 RID: 4896
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNguoinhan;

		// Token: 0x04001321 RID: 4897
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04001322 RID: 4898
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04001323 RID: 4899
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001324 RID: 4900
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x04001325 RID: 4901
		private global::MaskedTextBox.MaskedTextBox txtSoluongdutru;

		// Token: 0x04001326 RID: 4902
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04001327 RID: 4903
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04001328 RID: 4904
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x04001329 RID: 4905
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400132A RID: 4906
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNguoigiao;

		// Token: 0x0400132B RID: 4907
		private global::System.Windows.Forms.Label label16;

		// Token: 0x0400132C RID: 4908
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhonhan;

		// Token: 0x0400132D RID: 4909
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoXuat;

		// Token: 0x0400132E RID: 4910
		private global::Janus.Windows.EditControls.UIButton cmdSendAll;

		// Token: 0x0400132F RID: 4911
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04001330 RID: 4912
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydotra;

		// Token: 0x04001331 RID: 4913
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNhanvien;

		// Token: 0x04001332 RID: 4914
		private global::System.Windows.Forms.ProgressBar prg1;

		// Token: 0x04001333 RID: 4915
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayNhap;
	}
}
