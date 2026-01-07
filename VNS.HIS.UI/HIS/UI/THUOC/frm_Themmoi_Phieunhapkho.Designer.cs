namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AA RID: 170
	public partial class frm_Themmoi_Phieunhapkho : global::System.Windows.Forms.Form
	{
		// Token: 0x06000E02 RID: 3586 RVA: 0x001B6980 File Offset: 0x001B4B80
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x001B69B8 File Offset: 0x001B4BB8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_Themmoi_Phieunhapkho));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtTongHoaDon = new global::MaskedTextBox.MaskedTextBox();
			this.lblTongtien = new global::System.Windows.Forms.Label();
			this.cmdNewStock = new global::Janus.Windows.EditControls.UIButton();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.dtNgayNhap = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.maskedEditBox1 = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMaDonvitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKhonhap = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkPhieuvay = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtNguoinhan = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label29 = new global::System.Windows.Forms.Label();
			this.txtCo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label24 = new global::System.Windows.Forms.Label();
			this.txtNo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtSoCTkemtheo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtNguoiGiao = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtLyDoNhap = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtNhacungcap = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.txtIDPhieuNhapKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtTongTien = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtVAT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtDonViTinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSoHoaDon = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMaPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkCloseAfterSaving = new global::System.Windows.Forms.CheckBox();
			this.cmdXoaThongTin = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemPhieuNhap = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInPhieuNhap = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtDrug_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPhieuNhapChiTiet = new global::Janus.Windows.GridEX.GridEX();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.dtNgayHetHan = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.lblChietkhau = new global::System.Windows.Forms.Label();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuyThongTin = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.label17 = new global::System.Windows.Forms.Label();
			this.lblThangdu = new global::System.Windows.Forms.Label();
			this.label22 = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdNewDrug = new global::Janus.Windows.EditControls.UIButton();
			this.lblBHYTcu = new global::System.Windows.Forms.Label();
			this.lblPhuthuDt = new global::System.Windows.Forms.Label();
			this.lblPhuthuTT = new global::System.Windows.Forms.Label();
			this.nmrThangDu = new global::System.Windows.Forms.NumericUpDown();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtSoLo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblSTTThau = new global::System.Windows.Forms.Label();
			this.lblQDthau = new global::System.Windows.Forms.Label();
			this.txtThanhTien = new global::MaskedTextBox.MaskedTextBox();
			this.txtGiaBHYT_cu = new global::MaskedTextBox.MaskedTextBox();
			this.txtPhuthuTT = new global::MaskedTextBox.MaskedTextBox();
			this.txtPhuthuDT = new global::MaskedTextBox.MaskedTextBox();
			this.txtGiaBHYT = new global::MaskedTextBox.MaskedTextBox();
			this.txtGiaban = new global::MaskedTextBox.MaskedTextBox();
			this.txtChietkhau = new global::MaskedTextBox.MaskedTextBox();
			this.txtDongia = new global::MaskedTextBox.MaskedTextBox();
			this.txtSoluong = new global::MaskedTextBox.MaskedTextBox();
			this.txtDrugName = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtsoDK = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtsoQDthau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuNhapChiTiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.nmrThangDu).BeginInit();
			base.SuspendLayout();
			this.grpControl.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpControl.Controls.Add(this.txtTongHoaDon);
			this.grpControl.Controls.Add(this.lblTongtien);
			this.grpControl.Controls.Add(this.cmdNewStock);
			this.grpControl.Controls.Add(this.txtNhanvien);
			this.grpControl.Controls.Add(this.dtNgayNhap);
			this.grpControl.Controls.Add(this.maskedEditBox1);
			this.grpControl.Controls.Add(this.txtMaDonvitinh);
			this.grpControl.Controls.Add(this.txtKhonhap);
			this.grpControl.Controls.Add(this.chkPhieuvay);
			this.grpControl.Controls.Add(this.txtNguoinhan);
			this.grpControl.Controls.Add(this.label29);
			this.grpControl.Controls.Add(this.txtCo);
			this.grpControl.Controls.Add(this.label24);
			this.grpControl.Controls.Add(this.txtNo);
			this.grpControl.Controls.Add(this.label25);
			this.grpControl.Controls.Add(this.label23);
			this.grpControl.Controls.Add(this.txtSoCTkemtheo);
			this.grpControl.Controls.Add(this.txtNguoiGiao);
			this.grpControl.Controls.Add(this.txtLyDoNhap);
			this.grpControl.Controls.Add(this.txtNhacungcap);
			this.grpControl.Controls.Add(this.cmdCauHinh);
			this.grpControl.Controls.Add(this.txtIDPhieuNhapKho);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.txtTongTien);
			this.grpControl.Controls.Add(this.label9);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.txtVAT);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.label12);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.label11);
			this.grpControl.Controls.Add(this.txtDonViTinh);
			this.grpControl.Controls.Add(this.txtDrug_ID);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.txtSoHoaDon);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMaPhieu);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(928, 166);
			this.grpControl.TabIndex = 0;
			this.grpControl.Text = "Thông tin phiếu nhập kho";
			this.grpControl.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtTongHoaDon.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTongHoaDon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongHoaDon.Location = new global::System.Drawing.Point(653, 128);
			this.txtTongHoaDon.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtTongHoaDon.Name = "txtTongHoaDon";
			this.txtTongHoaDon.Size = new global::System.Drawing.Size(153, 21);
			this.txtTongHoaDon.TabIndex = 11;
			this.txtTongHoaDon.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.lblTongtien.Location = new global::System.Drawing.Point(573, 128);
			this.lblTongtien.Name = "lblTongtien";
			this.lblTongtien.Size = new global::System.Drawing.Size(82, 20);
			this.lblTongtien.TabIndex = 23;
			this.lblTongtien.Text = "Tổng tiền HĐ:";
			this.lblTongtien.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdNewStock.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNewStock.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNewStock.Image");
			this.cmdNewStock.Location = new global::System.Drawing.Point(809, 102);
			this.cmdNewStock.Name = "cmdNewStock";
			this.cmdNewStock.Size = new global::System.Drawing.Size(25, 21);
			this.cmdNewStock.TabIndex = 11;
			this.cmdNewStock.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdNewStock, "Thêm mới địa chính");
			this.cmdNewStock.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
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
			this.txtNhanvien.Location = new global::System.Drawing.Point(897, 90);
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
			this.txtNhanvien.Size = new global::System.Drawing.Size(10, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 11;
			this.txtNhanvien.TabStop = false;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.txtNhanvien.Visible = false;
			this.dtNgayNhap.DropDownCalendar.Name = "";
			this.dtNgayNhap.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayNhap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhap.Location = new global::System.Drawing.Point(109, 50);
			this.dtNgayNhap.Name = "dtNgayNhap";
			this.dtNgayNhap.ShowUpDown = true;
			this.dtNgayNhap.Size = new global::System.Drawing.Size(106, 21);
			this.dtNgayNhap.TabIndex = 0;
			this.dtNgayNhap.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtNgayNhap.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.maskedEditBox1.Location = new global::System.Drawing.Point(879, 100);
			this.maskedEditBox1.Name = "maskedEditBox1";
			this.maskedEditBox1.Size = new global::System.Drawing.Size(37, 21);
			this.maskedEditBox1.TabIndex = 11;
			this.maskedEditBox1.TabStop = false;
			this.maskedEditBox1.Visible = false;
			this.txtMaDonvitinh.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtMaDonvitinh.Enabled = false;
			this.txtMaDonvitinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaDonvitinh.Location = new global::System.Drawing.Point(879, 126);
			this.txtMaDonvitinh.Name = "txtMaDonvitinh";
			this.txtMaDonvitinh.Size = new global::System.Drawing.Size(10, 21);
			this.txtMaDonvitinh.TabIndex = 509;
			this.txtMaDonvitinh.TabStop = false;
			this.txtMaDonvitinh.Visible = false;
			this.txtKhonhap._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhonhap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhonhap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhonhap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhonhap.AutoCompleteList");
			this.txtKhonhap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhonhap.CaseSensitive = false;
			this.txtKhonhap.CompareNoID = true;
			this.txtKhonhap.DefaultCode = "-1";
			this.txtKhonhap.DefaultID = "-1";
			this.txtKhonhap.Drug_ID = null;
			this.txtKhonhap.ExtraWidth = 0;
			this.txtKhonhap.FillValueAfterSelect = false;
			this.txtKhonhap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhonhap.Location = new global::System.Drawing.Point(493, 102);
			this.txtKhonhap.MaxHeight = 289;
			this.txtKhonhap.MinTypedCharacters = 2;
			this.txtKhonhap.MyCode = "-1";
			this.txtKhonhap.MyID = "-1";
			this.txtKhonhap.MyText = "";
			this.txtKhonhap.Name = "txtKhonhap";
			this.txtKhonhap.RaiseEvent = true;
			this.txtKhonhap.RaiseEventEnter = true;
			this.txtKhonhap.RaiseEventEnterWhenEmpty = true;
			this.txtKhonhap.SelectedIndex = -1;
			this.txtKhonhap.Size = new global::System.Drawing.Size(313, 21);
			this.txtKhonhap.splitChar = '@';
			this.txtKhonhap.splitCharIDAndCode = '#';
			this.txtKhonhap.TabIndex = 9;
			this.txtKhonhap.TakeCode = false;
			this.txtKhonhap.txtMyCode = null;
			this.txtKhonhap.txtMyCode_Edit = null;
			this.txtKhonhap.txtMyID = null;
			this.txtKhonhap.txtMyID_Edit = null;
			this.txtKhonhap.txtMyName = null;
			this.txtKhonhap.txtMyName_Edit = null;
			this.txtKhonhap.txtNext = null;
			this.chkPhieuvay.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPhieuvay.Location = new global::System.Drawing.Point(492, 127);
			this.chkPhieuvay.Name = "chkPhieuvay";
			this.chkPhieuvay.Size = new global::System.Drawing.Size(97, 23);
			this.chkPhieuvay.TabIndex = 12;
			this.chkPhieuvay.Text = "Phiếu vay?";
			this.chkPhieuvay.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtNguoinhan._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNguoinhan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoinhan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoinhan.AddValues = true;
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
			this.txtNguoinhan.Location = new global::System.Drawing.Point(493, 50);
			this.txtNguoinhan.MaxHeight = 300;
			this.txtNguoinhan.MinTypedCharacters = 2;
			this.txtNguoinhan.MyCode = "-1";
			this.txtNguoinhan.MyID = "-1";
			this.txtNguoinhan.Name = "txtNguoinhan";
			this.txtNguoinhan.RaiseEvent = false;
			this.txtNguoinhan.RaiseEventEnter = false;
			this.txtNguoinhan.RaiseEventEnterWhenEmpty = false;
			this.txtNguoinhan.SelectedIndex = -1;
			this.txtNguoinhan.Size = new global::System.Drawing.Size(313, 21);
			this.txtNguoinhan.splitChar = '@';
			this.txtNguoinhan.splitCharIDAndCode = '#';
			this.txtNguoinhan.TabIndex = 7;
			this.txtNguoinhan.TakeCode = false;
			this.txtNguoinhan.txtMyCode = null;
			this.txtNguoinhan.txtMyCode_Edit = null;
			this.txtNguoinhan.txtMyID = null;
			this.txtNguoinhan.txtMyID_Edit = null;
			this.txtNguoinhan.txtMyName = null;
			this.txtNguoinhan.txtMyName_Edit = null;
			this.txtNguoinhan.txtNext = null;
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.ForeColor = global::System.Drawing.Color.Black;
			this.label29.Location = new global::System.Drawing.Point(404, 52);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(86, 20);
			this.label29.TabIndex = 480;
			this.label29.Text = "Người nhận:";
			this.label29.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCo.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCo.Location = new global::System.Drawing.Point(283, 101);
			this.txtCo.Name = "txtCo";
			this.txtCo.Size = new global::System.Drawing.Size(97, 22);
			this.txtCo.TabIndex = 4;
			this.txtCo.TabStop = false;
			this.txtCo.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label24.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label24.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.Location = new global::System.Drawing.Point(221, 101);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(56, 20);
			this.label24.TabIndex = 478;
			this.label24.Text = "TK Có:";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNo.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNo.Location = new global::System.Drawing.Point(109, 101);
			this.txtNo.Name = "txtNo";
			this.txtNo.Size = new global::System.Drawing.Size(106, 22);
			this.txtNo.TabIndex = 3;
			this.txtNo.TabStop = false;
			this.txtNo.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label25.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label25.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label25.Location = new global::System.Drawing.Point(6, 101);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(100, 20);
			this.label25.TabIndex = 477;
			this.label25.Text = "TK Nợ:";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label23.Location = new global::System.Drawing.Point(224, 75);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(53, 20);
			this.label23.TabIndex = 470;
			this.label23.Text = "Số CT:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoCTkemtheo.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtSoCTkemtheo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoCTkemtheo.Location = new global::System.Drawing.Point(283, 76);
			this.txtSoCTkemtheo.Name = "txtSoCTkemtheo";
			this.txtSoCTkemtheo.Size = new global::System.Drawing.Size(97, 21);
			this.txtSoCTkemtheo.TabIndex = 2;
			this.txtSoCTkemtheo.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtNguoiGiao._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNguoiGiao._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoiGiao._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoiGiao.AddValues = true;
			this.txtNguoiGiao.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoiGiao.AutoCompleteList");
			this.txtNguoiGiao.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoiGiao.CaseSensitive = false;
			this.txtNguoiGiao.CompareNoID = true;
			this.txtNguoiGiao.DefaultCode = "\"\"";
			this.txtNguoiGiao.DefaultID = "-1";
			this.txtNguoiGiao.Drug_ID = null;
			this.txtNguoiGiao.ExtraWidth = 0;
			this.txtNguoiGiao.FillValueAfterSelect = false;
			this.txtNguoiGiao.LOAI_DANHMUC = "NGUOIGIAO";
			this.txtNguoiGiao.Location = new global::System.Drawing.Point(493, 25);
			this.txtNguoiGiao.MaxHeight = 300;
			this.txtNguoiGiao.MinTypedCharacters = 2;
			this.txtNguoiGiao.MyCode = "-1";
			this.txtNguoiGiao.MyID = "-1";
			this.txtNguoiGiao.Name = "txtNguoiGiao";
			this.txtNguoiGiao.RaiseEvent = false;
			this.txtNguoiGiao.RaiseEventEnter = false;
			this.txtNguoiGiao.RaiseEventEnterWhenEmpty = false;
			this.txtNguoiGiao.SelectedIndex = -1;
			this.txtNguoiGiao.Size = new global::System.Drawing.Size(313, 21);
			this.txtNguoiGiao.splitChar = '@';
			this.txtNguoiGiao.splitCharIDAndCode = '#';
			this.txtNguoiGiao.TabIndex = 6;
			this.txtNguoiGiao.TakeCode = false;
			this.txtNguoiGiao.txtMyCode = null;
			this.txtNguoiGiao.txtMyCode_Edit = null;
			this.txtNguoiGiao.txtMyID = null;
			this.txtNguoiGiao.txtMyID_Edit = null;
			this.txtNguoiGiao.txtMyName = null;
			this.txtNguoiGiao.txtMyName_Edit = null;
			this.txtNguoiGiao.txtNext = null;
			this.txtLyDoNhap._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLyDoNhap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLyDoNhap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLyDoNhap.AddValues = true;
			this.txtLyDoNhap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLyDoNhap.AutoCompleteList");
			this.txtLyDoNhap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLyDoNhap.CaseSensitive = false;
			this.txtLyDoNhap.CompareNoID = true;
			this.txtLyDoNhap.DefaultCode = "\"\"";
			this.txtLyDoNhap.DefaultID = "-1";
			this.txtLyDoNhap.Drug_ID = null;
			this.txtLyDoNhap.ExtraWidth = 0;
			this.txtLyDoNhap.FillValueAfterSelect = false;
			this.txtLyDoNhap.LOAI_DANHMUC = "LYDONHAPKHO";
			this.txtLyDoNhap.Location = new global::System.Drawing.Point(109, 128);
			this.txtLyDoNhap.MaxHeight = 300;
			this.txtLyDoNhap.MinTypedCharacters = 2;
			this.txtLyDoNhap.MyCode = "-1";
			this.txtLyDoNhap.MyID = "-1";
			this.txtLyDoNhap.Name = "txtLyDoNhap";
			this.txtLyDoNhap.RaiseEvent = false;
			this.txtLyDoNhap.RaiseEventEnter = false;
			this.txtLyDoNhap.RaiseEventEnterWhenEmpty = false;
			this.txtLyDoNhap.SelectedIndex = -1;
			this.txtLyDoNhap.Size = new global::System.Drawing.Size(271, 21);
			this.txtLyDoNhap.splitChar = '@';
			this.txtLyDoNhap.splitCharIDAndCode = '#';
			this.txtLyDoNhap.TabIndex = 5;
			this.txtLyDoNhap.TakeCode = false;
			this.txtLyDoNhap.txtMyCode = null;
			this.txtLyDoNhap.txtMyCode_Edit = null;
			this.txtLyDoNhap.txtMyID = null;
			this.txtLyDoNhap.txtMyID_Edit = null;
			this.txtLyDoNhap.txtMyName = null;
			this.txtLyDoNhap.txtMyName_Edit = null;
			this.txtLyDoNhap.txtNext = null;
			this.txtNhacungcap._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNhacungcap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhacungcap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhacungcap.AddValues = true;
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
			this.txtNhacungcap.Location = new global::System.Drawing.Point(493, 76);
			this.txtNhacungcap.MaxHeight = 300;
			this.txtNhacungcap.MinTypedCharacters = 2;
			this.txtNhacungcap.MyCode = "-1";
			this.txtNhacungcap.MyID = "-1";
			this.txtNhacungcap.Name = "txtNhacungcap";
			this.txtNhacungcap.RaiseEvent = false;
			this.txtNhacungcap.RaiseEventEnter = false;
			this.txtNhacungcap.RaiseEventEnterWhenEmpty = false;
			this.txtNhacungcap.SelectedIndex = -1;
			this.txtNhacungcap.Size = new global::System.Drawing.Size(313, 21);
			this.txtNhacungcap.splitChar = '@';
			this.txtNhacungcap.splitCharIDAndCode = '#';
			this.txtNhacungcap.TabIndex = 8;
			this.txtNhacungcap.TakeCode = false;
			this.txtNhacungcap.txtMyCode = null;
			this.txtNhacungcap.txtMyCode_Edit = null;
			this.txtNhacungcap.txtMyID = null;
			this.txtNhacungcap.txtMyID_Edit = null;
			this.txtNhacungcap.txtMyName = null;
			this.txtNhacungcap.txtMyName_Edit = null;
			this.txtNhacungcap.txtNext = null;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdCauHinh.Location = new global::System.Drawing.Point(879, 10);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(43, 27);
			this.cmdCauHinh.TabIndex = 13;
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtIDPhieuNhapKho.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtIDPhieuNhapKho.Enabled = false;
			this.txtIDPhieuNhapKho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPhieuNhapKho.Location = new global::System.Drawing.Point(109, 23);
			this.txtIDPhieuNhapKho.Name = "txtIDPhieuNhapKho";
			this.txtIDPhieuNhapKho.Size = new global::System.Drawing.Size(106, 23);
			this.txtIDPhieuNhapKho.TabIndex = 0;
			this.txtIDPhieuNhapKho.TabStop = false;
			this.txtIDPhieuNhapKho.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label10.Location = new global::System.Drawing.Point(903, 56);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(19, 20);
			this.label10.TabIndex = 19;
			this.label10.Text = "Tổng tiền";
			this.label10.Visible = false;
			this.txtTongTien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongTien.Location = new global::System.Drawing.Point(903, 45);
			this.txtTongTien.Name = "txtTongTien";
			this.txtTongTien.Size = new global::System.Drawing.Size(19, 23);
			this.txtTongTien.TabIndex = 11;
			this.txtTongTien.TabStop = false;
			this.txtTongTien.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTongTien.Visible = false;
			this.label9.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label9.Location = new global::System.Drawing.Point(390, 102);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(100, 20);
			this.label9.TabIndex = 17;
			this.label9.Text = "Kho nhập:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label7.Location = new global::System.Drawing.Point(390, 78);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(100, 20);
			this.label7.TabIndex = 13;
			this.label7.Text = "Nhà cung cấp:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtVAT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtVAT.Location = new global::System.Drawing.Point(283, 50);
			this.txtVAT.Name = "txtVAT";
			this.txtVAT.Numeric = true;
			this.txtVAT.Size = new global::System.Drawing.Size(97, 21);
			this.txtVAT.TabIndex = 10;
			this.txtVAT.TabStop = false;
			this.txtVAT.Text = "0";
			this.txtVAT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtVAT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label6.Location = new global::System.Drawing.Point(221, 49);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(56, 20);
			this.label6.TabIndex = 10;
			this.label6.Text = "VAT:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(390, 27);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(100, 20);
			this.label5.TabIndex = 9;
			this.label5.Text = "Người giao:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label4.Location = new global::System.Drawing.Point(6, 127);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(100, 20);
			this.label4.TabIndex = 7;
			this.label4.Text = "Lý do nhập:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDonViTinh.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtDonViTinh.Enabled = false;
			this.txtDonViTinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonViTinh.Location = new global::System.Drawing.Point(855, 100);
			this.txtDonViTinh.Name = "txtDonViTinh";
			this.txtDonViTinh.Size = new global::System.Drawing.Size(10, 21);
			this.txtDonViTinh.TabIndex = 11;
			this.txtDonViTinh.TabStop = false;
			this.txtDonViTinh.Visible = false;
			this.label3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label3.Location = new global::System.Drawing.Point(6, 50);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(100, 20);
			this.label3.TabIndex = 5;
			this.label3.Text = "Ngày hóa đơn:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label2.Location = new global::System.Drawing.Point(6, 75);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(100, 20);
			this.label2.TabIndex = 3;
			this.label2.Text = "Số hóa đơn:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoHoaDon.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtSoHoaDon.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoHoaDon.Location = new global::System.Drawing.Point(109, 76);
			this.txtSoHoaDon.Name = "txtSoHoaDon";
			this.txtSoHoaDon.Size = new global::System.Drawing.Size(106, 21);
			this.txtSoHoaDon.TabIndex = 1;
			this.txtSoHoaDon.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label1.Location = new global::System.Drawing.Point(6, 25);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(100, 20);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã phiếu:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaPhieu.Enabled = false;
			this.txtMaPhieu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaPhieu.Location = new global::System.Drawing.Point(221, 23);
			this.txtMaPhieu.Name = "txtMaPhieu";
			this.txtMaPhieu.Size = new global::System.Drawing.Size(159, 23);
			this.txtMaPhieu.TabIndex = 0;
			this.txtMaPhieu.TabStop = false;
			this.txtMaPhieu.Text = "Tự sinh.....";
			this.txtMaPhieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 659);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: Thêm phiếu";
			uistatusBarPanel.Width = 122;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+S: Lưu lại";
			uistatusBarPanel2.Width = 93;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc: Thoát Form";
			uistatusBarPanel3.Width = 105;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel4.FormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			uistatusBarPanel4.Key = "MSG";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Thông báo";
			uistatusBarPanel4.Width = 74;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(928, 23);
			this.uiStatusBar1.TabIndex = 2;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.uiGroupBox2.Controls.Add(this.chkCloseAfterSaving);
			this.uiGroupBox2.Controls.Add(this.cmdXoaThongTin);
			this.uiGroupBox2.Controls.Add(this.cmdThemPhieuNhap);
			this.uiGroupBox2.Controls.Add(this.cmdInPhieuNhap);
			this.uiGroupBox2.Controls.Add(this.cmdSave);
			this.uiGroupBox2.Controls.Add(this.cmdExit);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 610);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(928, 49);
			this.uiGroupBox2.TabIndex = 20;
			this.uiGroupBox2.Text = "Chức năng";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.chkCloseAfterSaving.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCloseAfterSaving.ForeColor = global::System.Drawing.Color.Navy;
			this.chkCloseAfterSaving.Location = new global::System.Drawing.Point(6, 15);
			this.chkCloseAfterSaving.Name = "chkCloseAfterSaving";
			this.chkCloseAfterSaving.Size = new global::System.Drawing.Size(165, 24);
			this.chkCloseAfterSaving.TabIndex = 32;
			this.chkCloseAfterSaving.TabStop = false;
			this.chkCloseAfterSaving.Text = "Thoát form sau khi Ghi?";
			this.chkCloseAfterSaving.UseVisualStyleBackColor = true;
			this.cmdXoaThongTin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXoaThongTin.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaThongTin.Image");
			this.cmdXoaThongTin.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdXoaThongTin.Location = new global::System.Drawing.Point(392, 13);
			this.cmdXoaThongTin.Name = "cmdXoaThongTin";
			this.cmdXoaThongTin.Size = new global::System.Drawing.Size(95, 28);
			this.cmdXoaThongTin.TabIndex = 29;
			this.cmdXoaThongTin.TabStop = false;
			this.cmdXoaThongTin.Text = "Xóa chi tiết";
			this.toolTip1.SetToolTip(this.cmdXoaThongTin, "Nhấn vào đây để xóa các chi tiết đang chọn");
			this.cmdXoaThongTin.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdThemPhieuNhap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemPhieuNhap.Image");
			this.cmdThemPhieuNhap.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdThemPhieuNhap.Location = new global::System.Drawing.Point(497, 13);
			this.cmdThemPhieuNhap.Name = "cmdThemPhieuNhap";
			this.cmdThemPhieuNhap.Size = new global::System.Drawing.Size(95, 28);
			this.cmdThemPhieuNhap.TabIndex = 30;
			this.cmdThemPhieuNhap.TabStop = false;
			this.cmdThemPhieuNhap.Text = "Thêm mới";
			this.toolTip1.SetToolTip(this.cmdThemPhieuNhap, "Nhấn vào đây để thêm mới phiếu nhập kho(Ctrl+N)");
			this.cmdThemPhieuNhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInPhieuNhap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhap.Image");
			this.cmdInPhieuNhap.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInPhieuNhap.Location = new global::System.Drawing.Point(602, 13);
			this.cmdInPhieuNhap.Name = "cmdInPhieuNhap";
			this.cmdInPhieuNhap.Size = new global::System.Drawing.Size(95, 28);
			this.cmdInPhieuNhap.TabIndex = 29;
			this.cmdInPhieuNhap.TabStop = false;
			this.cmdInPhieuNhap.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInPhieuNhap, "Nhấn vào đây để in phiếu nhập kho(Ctrl+P)");
			this.cmdInPhieuNhap.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(707, 13);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(95, 28);
			this.cmdSave.TabIndex = 28;
			this.cmdSave.TabStop = false;
			this.cmdSave.Text = "Ghi";
			this.toolTip1.SetToolTip(this.cmdSave, "Nhấn vào đây để lưu phiếu nhập kho(Ctrl+S)");
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(812, 13);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(95, 28);
			this.cmdExit.TabIndex = 31;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát ";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn vào đây để thoát khỏi chức năng(Esc)");
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(-2, 169);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(924, 18);
			this.uiGroupBox3.TabIndex = 100;
			this.uiGroupBox3.Text = "Thông tin chi tiết ";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtDrug_ID.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtDrug_ID.Enabled = false;
			this.txtDrug_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrug_ID.Location = new global::System.Drawing.Point(818, 66);
			this.txtDrug_ID.Name = "txtDrug_ID";
			this.txtDrug_ID.Size = new global::System.Drawing.Size(107, 21);
			this.txtDrug_ID.TabIndex = 3;
			this.txtDrug_ID.TabStop = false;
			this.txtDrug_ID.Visible = false;
			this.uiGroupBox4.Controls.Add(this.grdPhieuNhapChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 306);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(928, 304);
			this.uiGroupBox4.TabIndex = 60;
			this.uiGroupBox4.Text = "Thông tin phiếu nhập";
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdPhieuNhapChiTiet.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPhieuNhapChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuNhapChiTiet.DesignTimeLayout = gridEXLayout;
			this.grdPhieuNhapChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuNhapChiTiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhieuNhapChiTiet.GroupByBoxVisible = false;
			this.grdPhieuNhapChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuNhapChiTiet.Location = new global::System.Drawing.Point(3, 17);
			this.grdPhieuNhapChiTiet.Name = "grdPhieuNhapChiTiet";
			this.grdPhieuNhapChiTiet.RecordNavigator = true;
			this.grdPhieuNhapChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.Size = new global::System.Drawing.Size(922, 284);
			this.grdPhieuNhapChiTiet.TabIndex = 2;
			this.grdPhieuNhapChiTiet.TabStop = false;
			this.grdPhieuNhapChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuNhapChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuNhapChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(824, 75);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(10, 15);
			this.label11.TabIndex = 10;
			this.label11.Text = "Mã thuốc";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Visible = false;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(858, 76);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(10, 15);
			this.label12.TabIndex = 12;
			this.label12.Text = "Đơn vị tính";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Visible = false;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label13.Location = new global::System.Drawing.Point(11, 197);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(95, 15);
			this.label13.TabIndex = 14;
			this.label13.Text = "Tên biệt dược:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtNgayHetHan.DropDownCalendar.Name = "";
			this.dtNgayHetHan.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayHetHan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayHetHan.Location = new global::System.Drawing.Point(108, 242);
			this.dtNgayHetHan.Name = "dtNgayHetHan";
			this.dtNgayHetHan.ShowUpDown = true;
			this.dtNgayHetHan.Size = new global::System.Drawing.Size(125, 21);
			this.dtNgayHetHan.TabIndex = 15;
			this.dtNgayHetHan.Value = new global::System.DateTime(2014, 9, 12, 0, 0, 0, 0);
			this.dtNgayHetHan.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label14.Location = new global::System.Drawing.Point(11, 245);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(95, 15);
			this.label14.TabIndex = 20;
			this.label14.Text = "Hạn dùng:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label15.Location = new global::System.Drawing.Point(240, 270);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(57, 15);
			this.label15.TabIndex = 22;
			this.label15.Text = "Đơn giá:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label16.Location = new global::System.Drawing.Point(240, 245);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(57, 15);
			this.label16.TabIndex = 23;
			this.label16.Text = "Số lô:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label18.Location = new global::System.Drawing.Point(11, 270);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(95, 15);
			this.label18.TabIndex = 27;
			this.label18.Text = "Số lượng:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblChietkhau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblChietkhau.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblChietkhau.Location = new global::System.Drawing.Point(616, 198);
			this.lblChietkhau.Name = "lblChietkhau";
			this.lblChietkhau.Size = new global::System.Drawing.Size(83, 15);
			this.lblChietkhau.TabIndex = 30;
			this.lblChietkhau.Text = "Chiết khấu:";
			this.lblChietkhau.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdAddDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAddDetail.ImageVerticalAlignment = global::Janus.Windows.EditControls.ImageVerticalAlignment.Far;
			this.cmdAddDetail.Location = new global::System.Drawing.Point(814, 219);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(110, 30);
			this.cmdAddDetail.TabIndex = 27;
			this.cmdAddDetail.Text = "Chấp nhận";
			this.cmdAddDetail.TextHorizontalAlignment = global::Janus.Windows.EditControls.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.cmdAddDetail, "Nhấn vào đây để thêm thuốc vào chi tiết");
			this.cmdAddDetail.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdHuyThongTin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyThongTin.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyThongTin.Image");
			this.cmdHuyThongTin.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuyThongTin.Location = new global::System.Drawing.Point(814, 256);
			this.cmdHuyThongTin.Name = "cmdHuyThongTin";
			this.cmdHuyThongTin.Size = new global::System.Drawing.Size(110, 30);
			this.cmdHuyThongTin.TabIndex = 24;
			this.cmdHuyThongTin.TabStop = false;
			this.cmdHuyThongTin.Text = "    Nhập lại";
			this.toolTip1.SetToolTip(this.cmdHuyThongTin, "Nhấn vào đây để nhập thuốc mới");
			this.cmdHuyThongTin.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label17.Location = new global::System.Drawing.Point(616, 220);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(83, 15);
			this.label17.TabIndex = 26;
			this.label17.Text = "Thành tiền:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblThangdu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblThangdu.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblThangdu.Location = new global::System.Drawing.Point(409, 200);
			this.lblThangdu.Name = "lblThangdu";
			this.lblThangdu.Size = new global::System.Drawing.Size(84, 15);
			this.lblThangdu.TabIndex = 507;
			this.lblThangdu.Text = "Thặng dư:";
			this.lblThangdu.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblThangdu.Visible = false;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label22.Location = new global::System.Drawing.Point(409, 223);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(84, 15);
			this.label22.TabIndex = 508;
			this.label22.Text = "Giá bán DV:";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.IsBalloon = true;
			this.cmdNewDrug.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNewDrug.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNewDrug.Image");
			this.cmdNewDrug.ImageSize = new global::System.Drawing.Size(18, 18);
			this.cmdNewDrug.Location = new global::System.Drawing.Point(398, 192);
			this.cmdNewDrug.Name = "cmdNewDrug";
			this.cmdNewDrug.Size = new global::System.Drawing.Size(25, 24);
			this.cmdNewDrug.TabIndex = 11;
			this.cmdNewDrug.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdNewDrug, "Thêm mới địa chính");
			this.cmdNewDrug.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.lblBHYTcu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBHYTcu.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblBHYTcu.Location = new global::System.Drawing.Point(617, 247);
			this.lblBHYTcu.Name = "lblBHYTcu";
			this.lblBHYTcu.Size = new global::System.Drawing.Size(82, 15);
			this.lblBHYTcu.TabIndex = 513;
			this.lblBHYTcu.Text = "Giá BHYT cũ:";
			this.lblBHYTcu.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblPhuthuDt.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblPhuthuDt.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblPhuthuDt.Location = new global::System.Drawing.Point(409, 270);
			this.lblPhuthuDt.Name = "lblPhuthuDt";
			this.lblPhuthuDt.Size = new global::System.Drawing.Size(84, 15);
			this.lblPhuthuDt.TabIndex = 516;
			this.lblPhuthuDt.Text = "Phụ thu ĐT:";
			this.lblPhuthuDt.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblPhuthuTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblPhuthuTT.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblPhuthuTT.Location = new global::System.Drawing.Point(616, 270);
			this.lblPhuthuTT.Name = "lblPhuthuTT";
			this.lblPhuthuTT.Size = new global::System.Drawing.Size(84, 15);
			this.lblPhuthuTT.TabIndex = 518;
			this.lblPhuthuTT.Text = "Phụ thu TT:";
			this.lblPhuthuTT.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.nmrThangDu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.nmrThangDu.DecimalPlaces = 2;
			this.nmrThangDu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.nmrThangDu.Location = new global::System.Drawing.Point(492, 195);
			this.nmrThangDu.Name = "nmrThangDu";
			this.nmrThangDu.Size = new global::System.Drawing.Size(112, 21);
			this.nmrThangDu.TabIndex = 19;
			this.nmrThangDu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.nmrThangDu.ThousandsSeparator = true;
			this.nmrThangDu.Visible = false;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label19.Location = new global::System.Drawing.Point(406, 247);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(87, 15);
			this.label19.TabIndex = 520;
			this.label19.Text = "Giá bán BHYT:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoLo.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtSoLo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoLo.Location = new global::System.Drawing.Point(300, 242);
			this.txtSoLo.Name = "txtSoLo";
			this.txtSoLo.Size = new global::System.Drawing.Size(96, 21);
			this.txtSoLo.TabIndex = 16;
			this.txtSoLo.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblSTTThau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblSTTThau.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblSTTThau.Location = new global::System.Drawing.Point(232, 223);
			this.lblSTTThau.Name = "lblSTTThau";
			this.lblSTTThau.Size = new global::System.Drawing.Size(65, 15);
			this.lblSTTThau.TabIndex = 526;
			this.lblSTTThau.Text = "Số ĐK:";
			this.lblSTTThau.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblQDthau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblQDthau.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.lblQDthau.Location = new global::System.Drawing.Point(9, 223);
			this.lblQDthau.Name = "lblQDthau";
			this.lblQDthau.Size = new global::System.Drawing.Size(97, 15);
			this.lblQDthau.TabIndex = 528;
			this.lblQDthau.Text = "Số TT thầu:";
			this.lblQDthau.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtThanhTien.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtThanhTien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtThanhTien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThanhTien.Location = new global::System.Drawing.Point(698, 219);
			this.txtThanhTien.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtThanhTien.Name = "txtThanhTien";
			this.txtThanhTien.Size = new global::System.Drawing.Size(108, 21);
			this.txtThanhTien.TabIndex = 519;
			this.txtThanhTien.TabStop = false;
			this.txtThanhTien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtGiaBHYT_cu.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtGiaBHYT_cu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaBHYT_cu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaBHYT_cu.Location = new global::System.Drawing.Point(698, 242);
			this.txtGiaBHYT_cu.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaBHYT_cu.Name = "txtGiaBHYT_cu";
			this.txtGiaBHYT_cu.Size = new global::System.Drawing.Size(108, 21);
			this.txtGiaBHYT_cu.TabIndex = 24;
			this.txtGiaBHYT_cu.TabStop = false;
			this.txtGiaBHYT_cu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPhuthuTT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhuthuTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuthuTT.Location = new global::System.Drawing.Point(698, 266);
			this.txtPhuthuTT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPhuthuTT.Name = "txtPhuthuTT";
			this.txtPhuthuTT.Size = new global::System.Drawing.Size(108, 21);
			this.txtPhuthuTT.TabIndex = 26;
			this.txtPhuthuTT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPhuthuDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhuthuDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuthuDT.Location = new global::System.Drawing.Point(492, 266);
			this.txtPhuthuDT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPhuthuDT.Name = "txtPhuthuDT";
			this.txtPhuthuDT.Size = new global::System.Drawing.Size(112, 21);
			this.txtPhuthuDT.TabIndex = 25;
			this.txtPhuthuDT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtGiaBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaBHYT.Location = new global::System.Drawing.Point(492, 242);
			this.txtGiaBHYT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaBHYT.Name = "txtGiaBHYT";
			this.txtGiaBHYT.Size = new global::System.Drawing.Size(112, 21);
			this.txtGiaBHYT.TabIndex = 23;
			this.txtGiaBHYT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtGiaban.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaban.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaban.Location = new global::System.Drawing.Point(492, 219);
			this.txtGiaban.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaban.Name = "txtGiaban";
			this.txtGiaban.Size = new global::System.Drawing.Size(112, 21);
			this.txtGiaban.TabIndex = 21;
			this.txtGiaban.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtChietkhau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtChietkhau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChietkhau.Location = new global::System.Drawing.Point(698, 195);
			this.txtChietkhau.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtChietkhau.Name = "txtChietkhau";
			this.txtChietkhau.Size = new global::System.Drawing.Size(108, 21);
			this.txtChietkhau.TabIndex = 20;
			this.txtChietkhau.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtDongia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDongia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDongia.Location = new global::System.Drawing.Point(300, 266);
			this.txtDongia.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtDongia.Name = "txtDongia";
			this.txtDongia.Size = new global::System.Drawing.Size(96, 21);
			this.txtDongia.TabIndex = 18;
			this.txtDongia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtSoluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluong.Location = new global::System.Drawing.Point(108, 266);
			this.txtSoluong.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtSoluong.Name = "txtSoluong";
			this.txtSoluong.Size = new global::System.Drawing.Size(125, 21);
			this.txtSoluong.TabIndex = 17;
			this.txtSoluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDrugName._backcolor = global::System.Drawing.Color.Honeydew;
			this.txtDrugName._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrugName.AllowedSelectPrice = false;
			this.txtDrugName.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDrugName.AutoCompleteList");
			this.txtDrugName.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtDrugName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDrugName.CaseSensitive = false;
			this.txtDrugName.CompareNoID = true;
			this.txtDrugName.DefaultCode = "-1";
			this.txtDrugName.DefaultID = "-1";
			this.txtDrugName.Drug_ID = null;
			this.txtDrugName.ExtraWidth = 300;
			this.txtDrugName.ExtraWidth_Pre = 0;
			this.txtDrugName.FillValueAfterSelect = true;
			this.txtDrugName.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrugName.GridView = false;
			this.txtDrugName.Location = new global::System.Drawing.Point(108, 192);
			this.txtDrugName.MaxHeight = -1;
			this.txtDrugName.MinTypedCharacters = 2;
			this.txtDrugName.MyCode = "-1";
			this.txtDrugName.MyID = "-1";
			this.txtDrugName.MyText = "";
			this.txtDrugName.Name = "txtDrugName";
			this.txtDrugName.RaiseEvent = false;
			this.txtDrugName.RaiseEventEnter = true;
			this.txtDrugName.RaiseEventEnterWhenEmpty = false;
			this.txtDrugName.SelectedIndex = -1;
			this.txtDrugName.Size = new global::System.Drawing.Size(288, 24);
			this.txtDrugName.splitChar = '@';
			this.txtDrugName.splitCharIDAndCode = '#';
			this.txtDrugName.TabIndex = 14;
			this.txtDrugName.TakeCode = false;
			this.txtDrugName.txtMyCode = null;
			this.txtDrugName.txtMyCode_Edit = null;
			this.txtDrugName.txtMyID = null;
			this.txtDrugName.txtMyID_Edit = null;
			this.txtDrugName.txtMyName = null;
			this.txtDrugName.txtMyName_Edit = null;
			this.txtDrugName.txtNext = null;
			this.txtsoDK._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtsoDK._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsoDK._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtsoDK.AddValues = false;
			this.txtsoDK.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtsoDK.AutoCompleteList");
			this.txtsoDK.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtsoDK.CaseSensitive = false;
			this.txtsoDK.CompareNoID = true;
			this.txtsoDK.DefaultCode = "\"\"";
			this.txtsoDK.DefaultID = "-1";
			this.txtsoDK.Drug_ID = null;
			this.txtsoDK.ExtraWidth = 0;
			this.txtsoDK.FillValueAfterSelect = false;
			this.txtsoDK.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsoDK.LOAI_DANHMUC = "SODANGKYTHUOC";
			this.txtsoDK.Location = new global::System.Drawing.Point(300, 219);
			this.txtsoDK.MaxHeight = 300;
			this.txtsoDK.MinTypedCharacters = 2;
			this.txtsoDK.MyCode = "-1";
			this.txtsoDK.MyID = "-1";
			this.txtsoDK.Name = "txtsoDK";
			this.txtsoDK.RaiseEvent = false;
			this.txtsoDK.RaiseEventEnter = false;
			this.txtsoDK.RaiseEventEnterWhenEmpty = false;
			this.txtsoDK.SelectedIndex = -1;
			this.txtsoDK.Size = new global::System.Drawing.Size(96, 21);
			this.txtsoDK.splitChar = '@';
			this.txtsoDK.splitCharIDAndCode = '#';
			this.txtsoDK.TabIndex = 15;
			this.txtsoDK.TakeCode = false;
			this.txtsoDK.txtMyCode = null;
			this.txtsoDK.txtMyCode_Edit = null;
			this.txtsoDK.txtMyID = null;
			this.txtsoDK.txtMyID_Edit = null;
			this.txtsoDK.txtMyName = null;
			this.txtsoDK.txtMyName_Edit = null;
			this.txtsoDK.txtNext = null;
			this.txtsoQDthau._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtsoQDthau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsoQDthau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtsoQDthau.AddValues = false;
			this.txtsoQDthau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtsoQDthau.AutoCompleteList");
			this.txtsoQDthau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtsoQDthau.CaseSensitive = false;
			this.txtsoQDthau.CompareNoID = true;
			this.txtsoQDthau.DefaultCode = "\"\"";
			this.txtsoQDthau.DefaultID = "-1";
			this.txtsoQDthau.Drug_ID = null;
			this.txtsoQDthau.ExtraWidth = 0;
			this.txtsoQDthau.FillValueAfterSelect = false;
			this.txtsoQDthau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsoQDthau.LOAI_DANHMUC = "SOQDINHTHAU";
			this.txtsoQDthau.Location = new global::System.Drawing.Point(108, 219);
			this.txtsoQDthau.MaxHeight = 300;
			this.txtsoQDthau.MinTypedCharacters = 2;
			this.txtsoQDthau.MyCode = "-1";
			this.txtsoQDthau.MyID = "-1";
			this.txtsoQDthau.Name = "txtsoQDthau";
			this.txtsoQDthau.RaiseEvent = false;
			this.txtsoQDthau.RaiseEventEnter = false;
			this.txtsoQDthau.RaiseEventEnterWhenEmpty = false;
			this.txtsoQDthau.SelectedIndex = -1;
			this.txtsoQDthau.Size = new global::System.Drawing.Size(125, 21);
			this.txtsoQDthau.splitChar = '@';
			this.txtsoQDthau.splitCharIDAndCode = '#';
			this.txtsoQDthau.TabIndex = 15;
			this.txtsoQDthau.TakeCode = false;
			this.txtsoQDthau.txtMyCode = null;
			this.txtsoQDthau.txtMyCode_Edit = null;
			this.txtsoQDthau.txtMyID = null;
			this.txtsoQDthau.txtMyID_Edit = null;
			this.txtsoQDthau.txtMyName = null;
			this.txtsoQDthau.txtMyName_Edit = null;
			this.txtsoQDthau.txtNext = null;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(928, 682);
			base.Controls.Add(this.cmdNewDrug);
			base.Controls.Add(this.txtsoQDthau);
			base.Controls.Add(this.txtsoDK);
			base.Controls.Add(this.lblQDthau);
			base.Controls.Add(this.lblSTTThau);
			base.Controls.Add(this.txtSoLo);
			base.Controls.Add(this.txtThanhTien);
			base.Controls.Add(this.txtGiaBHYT_cu);
			base.Controls.Add(this.txtPhuthuTT);
			base.Controls.Add(this.txtPhuthuDT);
			base.Controls.Add(this.txtGiaBHYT);
			base.Controls.Add(this.txtGiaban);
			base.Controls.Add(this.txtChietkhau);
			base.Controls.Add(this.txtDongia);
			base.Controls.Add(this.txtSoluong);
			base.Controls.Add(this.nmrThangDu);
			base.Controls.Add(this.lblPhuthuTT);
			base.Controls.Add(this.lblBHYTcu);
			base.Controls.Add(this.txtDrugName);
			base.Controls.Add(this.label15);
			base.Controls.Add(this.cmdHuyThongTin);
			base.Controls.Add(this.cmdAddDetail);
			base.Controls.Add(this.lblChietkhau);
			base.Controls.Add(this.label18);
			base.Controls.Add(this.label17);
			base.Controls.Add(this.label16);
			base.Controls.Add(this.label14);
			base.Controls.Add(this.dtNgayHetHan);
			base.Controls.Add(this.label13);
			base.Controls.Add(this.uiGroupBox4);
			base.Controls.Add(this.uiGroupBox3);
			base.Controls.Add(this.grpControl);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.label19);
			base.Controls.Add(this.lblPhuthuDt);
			base.Controls.Add(this.label22);
			base.Controls.Add(this.lblThangdu);
			this.ForeColor = global::System.Drawing.SystemColors.WindowText;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Themmoi_Phieunhapkho";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin nhập kho thuốc-vật tư";
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuNhapChiTiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.nmrThangDu).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400179D RID: 6045
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400179E RID: 6046
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x0400179F RID: 6047
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040017A0 RID: 6048
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040017A1 RID: 6049
		private global::Janus.Windows.EditControls.UIButton cmdThemPhieuNhap;

		// Token: 0x040017A2 RID: 6050
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuNhap;

		// Token: 0x040017A3 RID: 6051
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040017A4 RID: 6052
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040017A5 RID: 6053
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040017A6 RID: 6054
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaPhieu;

		// Token: 0x040017A7 RID: 6055
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040017A8 RID: 6056
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040017A9 RID: 6057
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x040017AA RID: 6058
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDrug_ID;

		// Token: 0x040017AB RID: 6059
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x040017AC RID: 6060
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040017AD RID: 6061
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040017AE RID: 6062
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDonViTinh;

		// Token: 0x040017AF RID: 6063
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040017B0 RID: 6064
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayHetHan;

		// Token: 0x040017B1 RID: 6065
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040017B2 RID: 6066
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040017B3 RID: 6067
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040017B4 RID: 6068
		private global::System.Windows.Forms.Label label18;

		// Token: 0x040017B5 RID: 6069
		private global::System.Windows.Forms.Label lblChietkhau;

		// Token: 0x040017B6 RID: 6070
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x040017B7 RID: 6071
		private global::Janus.Windows.EditControls.UIButton cmdHuyThongTin;

		// Token: 0x040017B8 RID: 6072
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuNhapKho;

		// Token: 0x040017B9 RID: 6073
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040017BA RID: 6074
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x040017BB RID: 6075
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x040017BC RID: 6076
		private global::Janus.Windows.EditControls.UIButton cmdXoaThongTin;

		// Token: 0x040017BD RID: 6077
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040017BE RID: 6078
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtVAT;

		// Token: 0x040017BF RID: 6079
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040017C0 RID: 6080
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040017C1 RID: 6081
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoHoaDon;

		// Token: 0x040017C2 RID: 6082
		private global::System.Windows.Forms.Label label17;

		// Token: 0x040017C3 RID: 6083
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040017C4 RID: 6084
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongTien;

		// Token: 0x040017C5 RID: 6085
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040017C6 RID: 6086
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040017C7 RID: 6087
		private global::Janus.Windows.GridEX.GridEX grdPhieuNhapChiTiet;

		// Token: 0x040017C8 RID: 6088
		private global::System.Windows.Forms.Label lblTongtien;

		// Token: 0x040017C9 RID: 6089
		private global::System.Windows.Forms.Label lblThangdu;

		// Token: 0x040017CA RID: 6090
		private global::System.Windows.Forms.Label label22;

		// Token: 0x040017CB RID: 6091
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040017CC RID: 6092
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x040017CD RID: 6093
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtDrugName;

		// Token: 0x040017CE RID: 6094
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhacungcap;

		// Token: 0x040017CF RID: 6095
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNguoiGiao;

		// Token: 0x040017D0 RID: 6096
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLyDoNhap;

		// Token: 0x040017D1 RID: 6097
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaDonvitinh;

		// Token: 0x040017D2 RID: 6098
		private global::System.Windows.Forms.Label label23;

		// Token: 0x040017D3 RID: 6099
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoCTkemtheo;

		// Token: 0x040017D4 RID: 6100
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCo;

		// Token: 0x040017D5 RID: 6101
		private global::System.Windows.Forms.Label label24;

		// Token: 0x040017D6 RID: 6102
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNo;

		// Token: 0x040017D7 RID: 6103
		private global::System.Windows.Forms.Label label25;

		// Token: 0x040017D8 RID: 6104
		private global::System.Windows.Forms.Label lblBHYTcu;

		// Token: 0x040017D9 RID: 6105
		private global::System.Windows.Forms.CheckBox chkCloseAfterSaving;

		// Token: 0x040017DA RID: 6106
		private global::System.Windows.Forms.Label lblPhuthuTT;

		// Token: 0x040017DB RID: 6107
		private global::System.Windows.Forms.Label lblPhuthuDt;

		// Token: 0x040017DC RID: 6108
		private global::MaskedTextBox.MaskedTextBox txtSoluong;

		// Token: 0x040017DD RID: 6109
		private global::MaskedTextBox.MaskedTextBox txtPhuthuTT;

		// Token: 0x040017DE RID: 6110
		private global::MaskedTextBox.MaskedTextBox txtPhuthuDT;

		// Token: 0x040017DF RID: 6111
		private global::MaskedTextBox.MaskedTextBox txtGiaBHYT;

		// Token: 0x040017E0 RID: 6112
		private global::MaskedTextBox.MaskedTextBox txtGiaban;

		// Token: 0x040017E1 RID: 6113
		private global::MaskedTextBox.MaskedTextBox txtChietkhau;

		// Token: 0x040017E2 RID: 6114
		private global::MaskedTextBox.MaskedTextBox txtDongia;

		// Token: 0x040017E3 RID: 6115
		private global::System.Windows.Forms.NumericUpDown nmrThangDu;

		// Token: 0x040017E4 RID: 6116
		private global::MaskedTextBox.MaskedTextBox txtGiaBHYT_cu;

		// Token: 0x040017E5 RID: 6117
		private global::MaskedTextBox.MaskedTextBox txtTongHoaDon;

		// Token: 0x040017E6 RID: 6118
		private global::MaskedTextBox.MaskedTextBox txtThanhTien;

		// Token: 0x040017E7 RID: 6119
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNguoinhan;

		// Token: 0x040017E8 RID: 6120
		private global::System.Windows.Forms.Label label29;

		// Token: 0x040017E9 RID: 6121
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040017EA RID: 6122
		private global::Janus.Windows.EditControls.UICheckBox chkPhieuvay;

		// Token: 0x040017EB RID: 6123
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoLo;

		// Token: 0x040017EC RID: 6124
		private global::System.Windows.Forms.Label lblQDthau;

		// Token: 0x040017ED RID: 6125
		private global::System.Windows.Forms.Label lblSTTThau;

		// Token: 0x040017EE RID: 6126
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtsoQDthau;

		// Token: 0x040017EF RID: 6127
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtsoDK;

		// Token: 0x040017F0 RID: 6128
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhonhap;

		// Token: 0x040017F1 RID: 6129
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox maskedEditBox1;

		// Token: 0x040017F2 RID: 6130
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayNhap;

		// Token: 0x040017F3 RID: 6131
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNhanvien;

		// Token: 0x040017F4 RID: 6132
		private global::Janus.Windows.EditControls.UIButton cmdNewDrug;

		// Token: 0x040017F5 RID: 6133
		private global::Janus.Windows.EditControls.UIButton cmdNewStock;
	}
}
