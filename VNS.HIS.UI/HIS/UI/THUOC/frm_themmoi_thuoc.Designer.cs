namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A1 RID: 161
	public partial class frm_themmoi_thuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06000CAB RID: 3243 RVA: 0x00191010 File Offset: 0x0018F210
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00191048 File Offset: 0x0018F248
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_themmoi_thuoc));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.chkThemlientuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.Label3 = new global::System.Windows.Forms.Label();
			this.label29 = new global::System.Windows.Forms.Label();
			this.chkTutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.lblDongiachia = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.chkSingle = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdNew = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.label31 = new global::System.Windows.Forms.Label();
			this.pnlGia = new global::System.Windows.Forms.Panel();
			this.label32 = new global::System.Windows.Forms.Label();
			this.txttylett = new global::MaskedTextBox.MaskedTextBox();
			this.txtGiaDV = new global::MaskedTextBox.MaskedTextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtPTTT = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTDT = new global::MaskedTextBox.MaskedTextBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtGiaBHYT = new global::MaskedTextBox.MaskedTextBox();
			this.txtDongia = new global::MaskedTextBox.MaskedTextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.txtCode = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.cboDrugNature = new global::System.Windows.Forms.ComboBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtContent = new global::System.Windows.Forms.TextBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.lab10 = new global::System.Windows.Forms.Label();
			this.txtNumber_Register = new global::System.Windows.Forms.TextBox();
			this.chkHieuLuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.label27 = new global::System.Windows.Forms.Label();
			this.label28 = new global::System.Windows.Forms.Label();
			this.txtTEN_BHYT = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtQD31 = new global::System.Windows.Forms.TextBox();
			this.optAll = new global::System.Windows.Forms.RadioButton();
			this.optNgoai = new global::System.Windows.Forms.RadioButton();
			this.optNoitru = new global::System.Windows.Forms.RadioButton();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtSoluong = new global::MaskedTextBox.MaskedTextBox();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.txtBut = new global::MaskedTextBox.MaskedTextBox();
			this.txtSoluongchia = new global::MaskedTextBox.MaskedTextBox();
			this.chkChiathuoc = new global::System.Windows.Forms.CheckBox();
			this.txtDongiachia = new global::MaskedTextBox.MaskedTextBox();
			this.txtDonvichia = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label20 = new global::System.Windows.Forms.Label();
			this.grdDmucthuoc = new global::Janus.Windows.GridEX.GridEX();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.txtThuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtCachsudung = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtDonvitinh = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtDangBaoChe = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtHangSX = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtNuocSX = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtName = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtKieuthuocVT = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label22 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.txtSlVuottran = new global::MaskedTextBox.MaskedTextBox();
			this.txtMaQDTinh = new global::System.Windows.Forms.TextBox();
			this.txtMaQD40 = new global::System.Windows.Forms.TextBox();
			this.txtnhathau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtloaithau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtnhomthau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtActice = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtcanhbao = new global::System.Windows.Forms.TextBox();
			this.label33 = new global::System.Windows.Forms.Label();
			this.pnlGia.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDmucthuoc).BeginInit();
			this.GroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.chkThemlientuc.Checked = true;
			this.chkThemlientuc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkThemlientuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkThemlientuc.Location = new global::System.Drawing.Point(12, 500);
			this.chkThemlientuc.Name = "chkThemlientuc";
			this.chkThemlientuc.Size = new global::System.Drawing.Size(201, 23);
			this.chkThemlientuc.TabIndex = 27;
			this.chkThemlientuc.TabStop = false;
			this.chkThemlientuc.Text = "Thêm mới liên tục?";
			this.chkThemlientuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.Label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.Location = new global::System.Drawing.Point(12, 366);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(96, 23);
			this.Label3.TabIndex = 4;
			this.Label3.Text = "Mô tả thêm";
			this.Label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.Label3, "Với thuốc có tính chất độc hại có thể ghi vào đây dòng cảnh báo khi kê đơn");
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.ForeColor = global::System.Drawing.Color.Red;
			this.label29.Location = new global::System.Drawing.Point(11, 100);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(96, 23);
			this.label29.TabIndex = 50;
			this.label29.Text = "Tên BHYT";
			this.label29.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label29, "Ctrl+C để copy tên thuốc");
			this.chkTutuc.Checked = true;
			this.chkTutuc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTutuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTutuc.Location = new global::System.Drawing.Point(497, 438);
			this.chkTutuc.Name = "chkTutuc";
			this.chkTutuc.Size = new global::System.Drawing.Size(97, 20);
			this.chkTutuc.TabIndex = 28;
			this.chkTutuc.TabStop = false;
			this.chkTutuc.Text = "Thuốc tự túc?";
			this.toolTip1.SetToolTip(this.chkTutuc, "Chọn mục này nếu muốn thuốc này luôn tự túc đối với đối tượng BHYT cho dù có thiết lập giá quan hệ hay không?");
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new global::System.Drawing.Point(11, 318);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(96, 20);
			this.label14.TabIndex = 1720;
			this.label14.Text = "Giới hạn kê đơn:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label14, "Giới hạn thuốc khi bác sĩ kê đơn. Để giá trị<=0 nếu không muốn giới hạn");
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(541, 317);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(62, 20);
			this.label15.TabIndex = 1722;
			this.label15.Text = "Chia bút";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label15, "Giới hạn thuốc khi bác sĩ kê đơn. Để giá trị<=0 nếu không muốn giới hạn");
			this.lblDongiachia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDongiachia.Location = new global::System.Drawing.Point(304, 342);
			this.lblDongiachia.Name = "lblDongiachia";
			this.lblDongiachia.Size = new global::System.Drawing.Size(90, 20);
			this.lblDongiachia.TabIndex = 1726;
			this.lblDongiachia.Text = "Đơn giá chia";
			this.lblDongiachia.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.lblDongiachia, "Giới hạn thuốc khi bác sĩ kê đơn. Để giá trị<=0 nếu không muốn giới hạn");
			this.label24.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.Location = new global::System.Drawing.Point(312, 317);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(83, 20);
			this.label24.TabIndex = 1742;
			this.label24.Text = "S.L vượt trần";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label24, "Giới hạn thuốc khi bác sĩ kê đơn. Để giá trị<=0 nếu không muốn giới hạn");
			this.chkSingle.Checked = true;
			this.chkSingle.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkSingle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSingle.Location = new global::System.Drawing.Point(594, 438);
			this.chkSingle.Name = "chkSingle";
			this.chkSingle.Size = new global::System.Drawing.Size(119, 20);
			this.chkSingle.TabIndex = 1743;
			this.chkSingle.TabStop = false;
			this.chkSingle.Text = "Thuốc kê đơn lẻ?";
			this.toolTip1.SetToolTip(this.chkSingle, "Chọn mục này nếu muốn thuốc này luôn tự túc đối với đối tượng BHYT cho dù có thiết lập giá quan hệ hay không?");
			this.cmdNew.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdNew.Location = new global::System.Drawing.Point(353, 486);
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(138, 38);
			this.cmdNew.TabIndex = 31;
			this.cmdNew.Text = "Thêm mới";
			this.cmdNew.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
			this.cmdNew.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(497, 486);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(138, 38);
			this.cmdSave.TabIndex = 1750;
			this.cmdSave.Text = "Cập nhật";
			this.cmdSave.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.label31.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label31.Location = new global::System.Drawing.Point(529, 294);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(74, 17);
			this.label31.TabIndex = 1749;
			this.label31.Text = "Nhóm thầu";
			this.label31.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pnlGia.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.pnlGia.Controls.Add(this.label32);
			this.pnlGia.Controls.Add(this.txttylett);
			this.pnlGia.Controls.Add(this.txtGiaDV);
			this.pnlGia.Controls.Add(this.label7);
			this.pnlGia.Controls.Add(this.label25);
			this.pnlGia.Controls.Add(this.label10);
			this.pnlGia.Controls.Add(this.label11);
			this.pnlGia.Controls.Add(this.txtPTTT);
			this.pnlGia.Controls.Add(this.txtPTDT);
			this.pnlGia.Controls.Add(this.label13);
			this.pnlGia.Controls.Add(this.txtGiaBHYT);
			this.pnlGia.Controls.Add(this.txtDongia);
			this.pnlGia.Location = new global::System.Drawing.Point(12, 210);
			this.pnlGia.Name = "pnlGia";
			this.pnlGia.Size = new global::System.Drawing.Size(710, 54);
			this.pnlGia.TabIndex = 13;
			this.pnlGia.TabStop = true;
			this.label32.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.label32.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label32.Location = new global::System.Drawing.Point(522, 32);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(71, 15);
			this.label32.TabIndex = 1746;
			this.label32.Text = "Tỷ lệ TT";
			this.label32.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txttylett.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.txttylett.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txttylett.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txttylett.Location = new global::System.Drawing.Point(596, 29);
			this.txttylett.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txttylett.Name = "txttylett";
			this.txttylett.Size = new global::System.Drawing.Size(98, 21);
			this.txttylett.TabIndex = 18;
			this.txttylett.Text = "100";
			this.txttylett.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtGiaDV.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.txtGiaDV.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaDV.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaDV.Location = new global::System.Drawing.Point(387, 4);
			this.txtGiaDV.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaDV.Name = "txtGiaDV";
			this.txtGiaDV.Size = new global::System.Drawing.Size(127, 21);
			this.txtGiaDV.TabIndex = 14;
			this.txtGiaDV.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(10, 7);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(86, 15);
			this.label7.TabIndex = 12;
			this.label7.Text = "Giá nhập:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label25.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.label25.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label25.Location = new global::System.Drawing.Point(298, 7);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(86, 15);
			this.label25.TabIndex = 1744;
			this.label25.Text = "Giá Dịch vụ";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(10, 32);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(86, 15);
			this.label10.TabIndex = 435;
			this.label10.Text = "Phụ thu ĐT";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(303, 32);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(81, 15);
			this.label11.TabIndex = 437;
			this.label11.Text = "Phụ thu TT";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPTTT.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.txtPTTT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTTT.Location = new global::System.Drawing.Point(387, 29);
			this.txtPTTT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTTT.Name = "txtPTTT";
			this.txtPTTT.Size = new global::System.Drawing.Size(127, 21);
			this.txtPTTT.TabIndex = 17;
			this.txtPTTT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTDT.Location = new global::System.Drawing.Point(100, 29);
			this.txtPTDT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTDT.Name = "txtPTDT";
			this.txtPTDT.Size = new global::System.Drawing.Size(191, 21);
			this.txtPTDT.TabIndex = 16;
			this.txtPTDT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label13.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(522, 7);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(71, 15);
			this.label13.TabIndex = 1620;
			this.label13.Text = "Giá BHYT";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtGiaBHYT.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.txtGiaBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaBHYT.Location = new global::System.Drawing.Point(596, 4);
			this.txtGiaBHYT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaBHYT.Name = "txtGiaBHYT";
			this.txtGiaBHYT.Size = new global::System.Drawing.Size(98, 21);
			this.txtGiaBHYT.TabIndex = 15;
			this.txtGiaBHYT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtDongia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDongia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDongia.Location = new global::System.Drawing.Point(100, 4);
			this.txtDongia.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtDongia.Name = "txtDongia";
			this.txtDongia.Size = new global::System.Drawing.Size(191, 21);
			this.txtDongia.TabIndex = 14;
			this.txtDongia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = global::System.Drawing.Color.Red;
			this.Label1.Location = new global::System.Drawing.Point(11, 25);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(96, 23);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "ID";
			this.Label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.BackColor = global::System.Drawing.Color.White;
			this.txtID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID.Location = new global::System.Drawing.Point(113, 26);
			this.txtID.MaxLength = 3;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(43, 21);
			this.txtID.TabIndex = 0;
			this.Label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label5.ForeColor = global::System.Drawing.Color.Red;
			this.Label5.Location = new global::System.Drawing.Point(529, 29);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(76, 15);
			this.Label5.TabIndex = 7;
			this.Label5.Text = "Mã cơ sở";
			this.Label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCode.BackColor = global::System.Drawing.Color.White;
			this.txtCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCode.Enabled = false;
			this.txtCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCode.Location = new global::System.Drawing.Point(608, 26);
			this.txtCode.MaxLength = 20;
			this.txtCode.Name = "txtCode";
			this.txtCode.Size = new global::System.Drawing.Size(98, 21);
			this.txtCode.TabIndex = 1;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(11, 74);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(96, 23);
			this.label6.TabIndex = 10;
			this.label6.Text = "Tên thuốc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(11, 181);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(96, 23);
			this.label16.TabIndex = 22;
			this.label16.Text = "Tính chất";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDrugNature.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDrugNature.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDrugNature.FormattingEnabled = true;
			this.cboDrugNature.ItemHeight = 15;
			this.cboDrugNature.Items.AddRange(new object[]
			{
				"Không độc hại",
				"Độc hại cần cảnh báo"
			});
			this.cboDrugNature.Location = new global::System.Drawing.Point(112, 181);
			this.cboDrugNature.Name = "cboDrugNature";
			this.cboDrugNature.Size = new global::System.Drawing.Size(192, 23);
			this.cboDrugNature.TabIndex = 11;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(11, 154);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(96, 23);
			this.label17.TabIndex = 24;
			this.label17.Text = "Hoạt chất";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(11, 126);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(96, 23);
			this.label12.TabIndex = 25;
			this.label12.Text = "Hàm lượng";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtContent.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtContent.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtContent.Location = new global::System.Drawing.Point(112, 127);
			this.txtContent.MaxLength = 100;
			this.txtContent.Name = "txtContent";
			this.txtContent.Size = new global::System.Drawing.Size(191, 21);
			this.txtContent.TabIndex = 6;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(304, 269);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(90, 15);
			this.label18.TabIndex = 27;
			this.label18.Text = "Hãng sản xuất";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new global::System.Drawing.Point(11, 265);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(96, 23);
			this.label19.TabIndex = 30;
			this.label19.Text = "Nước sản xuất";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lab10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lab10.Location = new global::System.Drawing.Point(304, 158);
			this.lab10.Name = "lab10";
			this.lab10.Size = new global::System.Drawing.Size(90, 15);
			this.lab10.TabIndex = 31;
			this.lab10.Text = "Số ĐK";
			this.lab10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNumber_Register.BackColor = global::System.Drawing.Color.White;
			this.txtNumber_Register.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNumber_Register.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNumber_Register.Location = new global::System.Drawing.Point(399, 155);
			this.txtNumber_Register.MaxLength = 15;
			this.txtNumber_Register.Name = "txtNumber_Register";
			this.txtNumber_Register.Size = new global::System.Drawing.Size(127, 21);
			this.txtNumber_Register.TabIndex = 9;
			this.txtNumber_Register.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.chkHieuLuc.Checked = true;
			this.chkHieuLuc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkHieuLuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHieuLuc.Location = new global::System.Drawing.Point(416, 438);
			this.chkHieuLuc.Name = "chkHieuLuc";
			this.chkHieuLuc.Size = new global::System.Drawing.Size(81, 20);
			this.chkHieuLuc.TabIndex = 27;
			this.chkHieuLuc.TabStop = false;
			this.chkHieuLuc.Text = "Hiệu lực?";
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label27.Location = new global::System.Drawing.Point(304, 127);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(90, 20);
			this.label27.TabIndex = 44;
			this.label27.Text = "Dạng bào chế";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.ForeColor = global::System.Drawing.Color.Red;
			this.label28.Location = new global::System.Drawing.Point(11, 50);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(96, 23);
			this.label28.TabIndex = 48;
			this.label28.Text = "Kiểu thuốc VT";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTEN_BHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTEN_BHYT.BackColor = global::System.Drawing.Color.White;
			this.txtTEN_BHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTEN_BHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTEN_BHYT.Location = new global::System.Drawing.Point(112, 101);
			this.txtTEN_BHYT.MaxLength = 100;
			this.txtTEN_BHYT.Name = "txtTEN_BHYT";
			this.txtTEN_BHYT.Size = new global::System.Drawing.Size(594, 21);
			this.txtTEN_BHYT.TabIndex = 5;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(300, 50);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(93, 23);
			this.label2.TabIndex = 109;
			this.label2.Text = "Loại thuốc";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoaithuoc._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLoaithuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaithuoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtLoaithuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaithuoc.AutoCompleteList");
			this.txtLoaithuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaithuoc.CaseSensitive = false;
			this.txtLoaithuoc.CompareNoID = true;
			this.txtLoaithuoc.DefaultCode = "-1";
			this.txtLoaithuoc.DefaultID = "-1";
			this.txtLoaithuoc.Drug_ID = null;
			this.txtLoaithuoc.ExtraWidth = 100;
			this.txtLoaithuoc.FillValueAfterSelect = false;
			this.txtLoaithuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(398, 51);
			this.txtLoaithuoc.MaxHeight = 300;
			this.txtLoaithuoc.MinTypedCharacters = 2;
			this.txtLoaithuoc.MyCode = null;
			this.txtLoaithuoc.MyID = null;
			this.txtLoaithuoc.MyText = "";
			this.txtLoaithuoc.Name = "txtLoaithuoc";
			this.txtLoaithuoc.RaiseEvent = false;
			this.txtLoaithuoc.RaiseEventEnter = false;
			this.txtLoaithuoc.RaiseEventEnterWhenEmpty = true;
			this.txtLoaithuoc.SelectedIndex = -1;
			this.txtLoaithuoc.Size = new global::System.Drawing.Size(308, 21);
			this.txtLoaithuoc.splitChar = '@';
			this.txtLoaithuoc.splitCharIDAndCode = '#';
			this.txtLoaithuoc.TabIndex = 3;
			this.txtLoaithuoc.TakeCode = false;
			this.txtLoaithuoc.txtMyCode = null;
			this.txtLoaithuoc.txtMyCode_Edit = null;
			this.txtLoaithuoc.txtMyID = null;
			this.txtLoaithuoc.txtMyID_Edit = null;
			this.txtLoaithuoc.txtMyName = null;
			this.txtLoaithuoc.txtMyName_Edit = null;
			this.txtLoaithuoc.txtNext = null;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.label4.Location = new global::System.Drawing.Point(304, 181);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(90, 23);
			this.label4.TabIndex = 111;
			this.label4.Text = "Đơn vị  tính";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(3, 459);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(1002, 18);
			this.lblMsg.TabIndex = 112;
			this.lblMsg.Text = "Thông báo";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(534, 158);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(69, 15);
			this.label8.TabIndex = 430;
			this.label8.Text = "Số TT-QĐ";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtQD31.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtQD31.BackColor = global::System.Drawing.Color.White;
			this.txtQD31.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtQD31.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtQD31.Location = new global::System.Drawing.Point(608, 155);
			this.txtQD31.MaxLength = 15;
			this.txtQD31.Name = "txtQD31";
			this.txtQD31.Size = new global::System.Drawing.Size(98, 21);
			this.txtQD31.TabIndex = 10;
			this.txtQD31.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.optAll.AutoSize = true;
			this.optAll.Checked = true;
			this.optAll.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optAll.Location = new global::System.Drawing.Point(112, 437);
			this.optAll.Name = "optAll";
			this.optAll.Size = new global::System.Drawing.Size(114, 19);
			this.optAll.TabIndex = 26;
			this.optAll.TabStop = true;
			this.optAll.Text = "Nội trú/Ngoại trú";
			this.optAll.UseVisualStyleBackColor = true;
			this.optNgoai.AutoSize = true;
			this.optNgoai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optNgoai.Location = new global::System.Drawing.Point(306, 437);
			this.optNgoai.Name = "optNgoai";
			this.optNgoai.Size = new global::System.Drawing.Size(75, 19);
			this.optNgoai.TabIndex = 26;
			this.optNgoai.Text = "Ngoại trú";
			this.optNgoai.UseVisualStyleBackColor = true;
			this.optNoitru.AutoSize = true;
			this.optNoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optNoitru.Location = new global::System.Drawing.Point(232, 437);
			this.optNoitru.Name = "optNoitru";
			this.optNoitru.Size = new global::System.Drawing.Size(68, 19);
			this.optNoitru.TabIndex = 26;
			this.optNoitru.Text = "Nội trú?";
			this.optNoitru.UseVisualStyleBackColor = true;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(11, 435);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(96, 23);
			this.label9.TabIndex = 434;
			this.label9.Text = "Dùng cho:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluong.Location = new global::System.Drawing.Point(112, 315);
			this.txtSoluong.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluong.Name = "txtSoluong";
			this.txtSoluong.Size = new global::System.Drawing.Size(191, 21);
			this.txtSoluong.TabIndex = 20;
			this.txtSoluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDesc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDesc.BackColor = global::System.Drawing.Color.White;
			this.txtDesc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDesc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDesc.Location = new global::System.Drawing.Point(112, 366);
			this.txtDesc.MaxLength = 255;
			this.txtDesc.Multiline = true;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txtDesc.Size = new global::System.Drawing.Size(610, 33);
			this.txtDesc.TabIndex = 25;
			this.txtBut.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBut.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBut.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBut.Location = new global::System.Drawing.Point(608, 315);
			this.txtBut.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtBut.Name = "txtBut";
			this.txtBut.Size = new global::System.Drawing.Size(98, 21);
			this.txtBut.TabIndex = 21;
			this.txtBut.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSoluongchia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluongchia.Enabled = false;
			this.txtSoluongchia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluongchia.Location = new global::System.Drawing.Point(112, 342);
			this.txtSoluongchia.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluongchia.Name = "txtSoluongchia";
			this.txtSoluongchia.Size = new global::System.Drawing.Size(191, 21);
			this.txtSoluongchia.TabIndex = 22;
			this.txtSoluongchia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.chkChiathuoc.AutoSize = true;
			this.chkChiathuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkChiathuoc.Location = new global::System.Drawing.Point(22, 343);
			this.chkChiathuoc.Name = "chkChiathuoc";
			this.chkChiathuoc.Size = new global::System.Drawing.Size(85, 19);
			this.chkChiathuoc.TabIndex = 21;
			this.chkChiathuoc.Text = "Chia thuốc";
			this.chkChiathuoc.UseVisualStyleBackColor = true;
			this.txtDongiachia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDongiachia.Enabled = false;
			this.txtDongiachia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDongiachia.Location = new global::System.Drawing.Point(399, 342);
			this.txtDongiachia.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtDongiachia.Name = "txtDongiachia";
			this.txtDongiachia.Size = new global::System.Drawing.Size(127, 21);
			this.txtDongiachia.TabIndex = 23;
			this.txtDongiachia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtDonvichia._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtDonvichia._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvichia._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDonvichia.AddValues = true;
			this.txtDonvichia.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDonvichia.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDonvichia.AutoCompleteList");
			this.txtDonvichia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDonvichia.CaseSensitive = false;
			this.txtDonvichia.CompareNoID = true;
			this.txtDonvichia.DefaultCode = "-1";
			this.txtDonvichia.DefaultID = "-1";
			this.txtDonvichia.Drug_ID = null;
			this.txtDonvichia.Enabled = false;
			this.txtDonvichia.ExtraWidth = 0;
			this.txtDonvichia.FillValueAfterSelect = false;
			this.txtDonvichia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvichia.LOAI_DANHMUC = "DONVITINH";
			this.txtDonvichia.Location = new global::System.Drawing.Point(608, 342);
			this.txtDonvichia.MaxHeight = -1;
			this.txtDonvichia.MinTypedCharacters = 2;
			this.txtDonvichia.MyCode = "-1";
			this.txtDonvichia.MyID = "-1";
			this.txtDonvichia.Name = "txtDonvichia";
			this.txtDonvichia.RaiseEvent = false;
			this.txtDonvichia.RaiseEventEnter = false;
			this.txtDonvichia.RaiseEventEnterWhenEmpty = false;
			this.txtDonvichia.SelectedIndex = -1;
			this.txtDonvichia.Size = new global::System.Drawing.Size(98, 21);
			this.txtDonvichia.splitChar = '@';
			this.txtDonvichia.splitCharIDAndCode = '#';
			this.txtDonvichia.TabIndex = 24;
			this.txtDonvichia.TakeCode = false;
			this.txtDonvichia.txtMyCode = null;
			this.txtDonvichia.txtMyCode_Edit = null;
			this.txtDonvichia.txtMyID = null;
			this.txtDonvichia.txtMyID_Edit = null;
			this.txtDonvichia.txtMyName = null;
			this.txtDonvichia.txtMyName_Edit = null;
			this.txtDonvichia.txtNext = null;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.ForeColor = global::System.Drawing.Color.Black;
			this.label20.Location = new global::System.Drawing.Point(540, 341);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(63, 23);
			this.label20.TabIndex = 1730;
			this.label20.Text = "Đv chia";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdDmucthuoc_DesignTimeLayout.LayoutString");
			this.grdDmucthuoc.DesignTimeLayout = gridEXLayout;
			this.grdDmucthuoc.DynamicFiltering = true;
			this.grdDmucthuoc.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDmucthuoc.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdDmucthuoc.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDmucthuoc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdDmucthuoc.GroupByBoxVisible = false;
			this.grdDmucthuoc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDmucthuoc.Location = new global::System.Drawing.Point(725, 81);
			this.grdDmucthuoc.Name = "grdDmucthuoc";
			this.grdDmucthuoc.Size = new global::System.Drawing.Size(280, 354);
			this.grdDmucthuoc.TabIndex = 1732;
			this.grdDmucthuoc.TabStop = false;
			this.grdDmucthuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.vbLine2.Location = new global::System.Drawing.Point(725, 27);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(271, 22);
			this.vbLine2.TabIndex = 1733;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Cấm kê chung đơn với các thuốc sau:";
			this.txtThuoc._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtThuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThuoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtThuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtThuoc.AutoCompleteList");
			this.txtThuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtThuoc.CaseSensitive = false;
			this.txtThuoc.CompareNoID = true;
			this.txtThuoc.DefaultCode = "-1";
			this.txtThuoc.DefaultID = "-1";
			this.txtThuoc.Drug_ID = null;
			this.txtThuoc.ExtraWidth = 0;
			this.txtThuoc.FillValueAfterSelect = false;
			this.txtThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThuoc.Location = new global::System.Drawing.Point(725, 52);
			this.txtThuoc.MaxHeight = 289;
			this.txtThuoc.MinTypedCharacters = 2;
			this.txtThuoc.MyCode = "-1";
			this.txtThuoc.MyID = "-1";
			this.txtThuoc.MyText = "";
			this.txtThuoc.Name = "txtThuoc";
			this.txtThuoc.RaiseEvent = true;
			this.txtThuoc.RaiseEventEnter = true;
			this.txtThuoc.RaiseEventEnterWhenEmpty = true;
			this.txtThuoc.SelectedIndex = -1;
			this.txtThuoc.Size = new global::System.Drawing.Size(270, 21);
			this.txtThuoc.splitChar = '@';
			this.txtThuoc.splitCharIDAndCode = '#';
			this.txtThuoc.TabIndex = 1731;
			this.txtThuoc.TabStop = false;
			this.txtThuoc.TakeCode = false;
			this.txtThuoc.txtMyCode = null;
			this.txtThuoc.txtMyCode_Edit = null;
			this.txtThuoc.txtMyID = null;
			this.txtThuoc.txtMyID_Edit = null;
			this.txtThuoc.txtMyName = null;
			this.txtThuoc.txtMyName_Edit = null;
			this.txtThuoc.txtNext = null;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Black;
			this.label21.Location = new global::System.Drawing.Point(526, 181);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(77, 23);
			this.label21.TabIndex = 1736;
			this.label21.Text = "Đường dùng";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCachsudung._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtCachsudung._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCachsudung._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtCachsudung.AddValues = true;
			this.txtCachsudung.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCachsudung.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtCachsudung.AutoCompleteList");
			this.txtCachsudung.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCachsudung.CaseSensitive = false;
			this.txtCachsudung.CompareNoID = true;
			this.txtCachsudung.DefaultCode = "-1";
			this.txtCachsudung.DefaultID = "-1";
			this.txtCachsudung.Drug_ID = null;
			this.txtCachsudung.ExtraWidth = 100;
			this.txtCachsudung.FillValueAfterSelect = false;
			this.txtCachsudung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCachsudung.LOAI_DANHMUC = "CACHSUDUNGTHUOC";
			this.txtCachsudung.Location = new global::System.Drawing.Point(608, 182);
			this.txtCachsudung.MaxHeight = -1;
			this.txtCachsudung.MinTypedCharacters = 2;
			this.txtCachsudung.MyCode = "-1";
			this.txtCachsudung.MyID = "-1";
			this.txtCachsudung.Name = "txtCachsudung";
			this.txtCachsudung.RaiseEvent = false;
			this.txtCachsudung.RaiseEventEnter = false;
			this.txtCachsudung.RaiseEventEnterWhenEmpty = false;
			this.txtCachsudung.SelectedIndex = -1;
			this.txtCachsudung.Size = new global::System.Drawing.Size(98, 21);
			this.txtCachsudung.splitChar = '@';
			this.txtCachsudung.splitCharIDAndCode = '#';
			this.txtCachsudung.TabIndex = 13;
			this.txtCachsudung.TakeCode = false;
			this.txtCachsudung.txtMyCode = null;
			this.txtCachsudung.txtMyCode_Edit = null;
			this.txtCachsudung.txtMyID = null;
			this.txtCachsudung.txtMyID_Edit = null;
			this.txtCachsudung.txtMyName = null;
			this.txtCachsudung.txtMyName_Edit = null;
			this.txtCachsudung.txtNext = null;
			this.txtDonvitinh._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtDonvitinh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDonvitinh.AddValues = true;
			this.txtDonvitinh.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDonvitinh.AutoCompleteList");
			this.txtDonvitinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDonvitinh.CaseSensitive = false;
			this.txtDonvitinh.CompareNoID = true;
			this.txtDonvitinh.DefaultCode = "-1";
			this.txtDonvitinh.DefaultID = "-1";
			this.txtDonvitinh.Drug_ID = null;
			this.txtDonvitinh.ExtraWidth = 0;
			this.txtDonvitinh.FillValueAfterSelect = false;
			this.txtDonvitinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh.LOAI_DANHMUC = "DONVITINH";
			this.txtDonvitinh.Location = new global::System.Drawing.Point(399, 182);
			this.txtDonvitinh.MaxHeight = -1;
			this.txtDonvitinh.MinTypedCharacters = 2;
			this.txtDonvitinh.MyCode = "-1";
			this.txtDonvitinh.MyID = "-1";
			this.txtDonvitinh.Name = "txtDonvitinh";
			this.txtDonvitinh.RaiseEvent = false;
			this.txtDonvitinh.RaiseEventEnter = false;
			this.txtDonvitinh.RaiseEventEnterWhenEmpty = false;
			this.txtDonvitinh.SelectedIndex = -1;
			this.txtDonvitinh.Size = new global::System.Drawing.Size(127, 21);
			this.txtDonvitinh.splitChar = '@';
			this.txtDonvitinh.splitCharIDAndCode = '#';
			this.txtDonvitinh.TabIndex = 12;
			this.txtDonvitinh.TakeCode = false;
			this.txtDonvitinh.txtMyCode = null;
			this.txtDonvitinh.txtMyCode_Edit = null;
			this.txtDonvitinh.txtMyID = null;
			this.txtDonvitinh.txtMyID_Edit = null;
			this.txtDonvitinh.txtMyName = null;
			this.txtDonvitinh.txtMyName_Edit = null;
			this.txtDonvitinh.txtNext = null;
			this.txtDangBaoChe._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtDangBaoChe._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDangBaoChe._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDangBaoChe.AddValues = true;
			this.txtDangBaoChe.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDangBaoChe.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDangBaoChe.AutoCompleteList");
			this.txtDangBaoChe.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDangBaoChe.CaseSensitive = false;
			this.txtDangBaoChe.CompareNoID = true;
			this.txtDangBaoChe.DefaultCode = "-1";
			this.txtDangBaoChe.DefaultID = "-1";
			this.txtDangBaoChe.Drug_ID = null;
			this.txtDangBaoChe.ExtraWidth = 0;
			this.txtDangBaoChe.FillValueAfterSelect = false;
			this.txtDangBaoChe.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDangBaoChe.LOAI_DANHMUC = "DANGBAOCHE";
			this.txtDangBaoChe.Location = new global::System.Drawing.Point(399, 127);
			this.txtDangBaoChe.MaxHeight = -1;
			this.txtDangBaoChe.MinTypedCharacters = 2;
			this.txtDangBaoChe.MyCode = "-1";
			this.txtDangBaoChe.MyID = "-1";
			this.txtDangBaoChe.Name = "txtDangBaoChe";
			this.txtDangBaoChe.RaiseEvent = false;
			this.txtDangBaoChe.RaiseEventEnter = false;
			this.txtDangBaoChe.RaiseEventEnterWhenEmpty = false;
			this.txtDangBaoChe.SelectedIndex = -1;
			this.txtDangBaoChe.Size = new global::System.Drawing.Size(307, 21);
			this.txtDangBaoChe.splitChar = '@';
			this.txtDangBaoChe.splitCharIDAndCode = '#';
			this.txtDangBaoChe.TabIndex = 7;
			this.txtDangBaoChe.TakeCode = false;
			this.txtDangBaoChe.txtMyCode = null;
			this.txtDangBaoChe.txtMyCode_Edit = null;
			this.txtDangBaoChe.txtMyID = null;
			this.txtDangBaoChe.txtMyID_Edit = null;
			this.txtDangBaoChe.txtMyName = null;
			this.txtDangBaoChe.txtMyName_Edit = null;
			this.txtDangBaoChe.txtNext = null;
			this.txtHangSX._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtHangSX._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHangSX._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtHangSX.AddValues = true;
			this.txtHangSX.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtHangSX.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtHangSX.AutoCompleteList");
			this.txtHangSX.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHangSX.CaseSensitive = false;
			this.txtHangSX.CompareNoID = true;
			this.txtHangSX.DefaultCode = "-1";
			this.txtHangSX.DefaultID = "-1";
			this.txtHangSX.Drug_ID = null;
			this.txtHangSX.ExtraWidth = 0;
			this.txtHangSX.FillValueAfterSelect = false;
			this.txtHangSX.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtHangSX.ForeColor = global::System.Drawing.Color.Black;
			this.txtHangSX.LOAI_DANHMUC = "HANGSX";
			this.txtHangSX.Location = new global::System.Drawing.Point(399, 266);
			this.txtHangSX.MaxHeight = -1;
			this.txtHangSX.MinTypedCharacters = 2;
			this.txtHangSX.MyCode = "-1";
			this.txtHangSX.MyID = "-1";
			this.txtHangSX.Name = "txtHangSX";
			this.txtHangSX.RaiseEvent = false;
			this.txtHangSX.RaiseEventEnter = false;
			this.txtHangSX.RaiseEventEnterWhenEmpty = false;
			this.txtHangSX.SelectedIndex = -1;
			this.txtHangSX.Size = new global::System.Drawing.Size(307, 21);
			this.txtHangSX.splitChar = '@';
			this.txtHangSX.splitCharIDAndCode = '#';
			this.txtHangSX.TabIndex = 19;
			this.txtHangSX.TakeCode = false;
			this.txtHangSX.txtMyCode = null;
			this.txtHangSX.txtMyCode_Edit = null;
			this.txtHangSX.txtMyID = null;
			this.txtHangSX.txtMyID_Edit = null;
			this.txtHangSX.txtMyName = null;
			this.txtHangSX.txtMyName_Edit = null;
			this.txtHangSX.txtNext = null;
			this.txtNuocSX._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNuocSX._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNuocSX._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNuocSX.AddValues = true;
			this.txtNuocSX.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNuocSX.AutoCompleteList");
			this.txtNuocSX.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNuocSX.CaseSensitive = false;
			this.txtNuocSX.CompareNoID = true;
			this.txtNuocSX.DefaultCode = "-1";
			this.txtNuocSX.DefaultID = "-1";
			this.txtNuocSX.Drug_ID = null;
			this.txtNuocSX.ExtraWidth = 100;
			this.txtNuocSX.FillValueAfterSelect = false;
			this.txtNuocSX.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNuocSX.LOAI_DANHMUC = "NUOCSX";
			this.txtNuocSX.Location = new global::System.Drawing.Point(112, 266);
			this.txtNuocSX.MaxHeight = -1;
			this.txtNuocSX.MinTypedCharacters = 2;
			this.txtNuocSX.MyCode = "-1";
			this.txtNuocSX.MyID = "-1";
			this.txtNuocSX.Name = "txtNuocSX";
			this.txtNuocSX.RaiseEvent = false;
			this.txtNuocSX.RaiseEventEnter = false;
			this.txtNuocSX.RaiseEventEnterWhenEmpty = false;
			this.txtNuocSX.SelectedIndex = -1;
			this.txtNuocSX.Size = new global::System.Drawing.Size(191, 21);
			this.txtNuocSX.splitChar = '@';
			this.txtNuocSX.splitCharIDAndCode = '#';
			this.txtNuocSX.TabIndex = 18;
			this.txtNuocSX.TakeCode = false;
			this.txtNuocSX.txtMyCode = null;
			this.txtNuocSX.txtMyCode_Edit = null;
			this.txtNuocSX.txtMyID = null;
			this.txtNuocSX.txtMyID_Edit = null;
			this.txtNuocSX.txtMyName = null;
			this.txtNuocSX.txtMyName_Edit = null;
			this.txtNuocSX.txtNext = null;
			this.txtName._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtName._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtName._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtName.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtName.AutoCompleteList");
			this.txtName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtName.CaseSensitive = false;
			this.txtName.CompareNoID = true;
			this.txtName.DefaultCode = "-1";
			this.txtName.DefaultID = "-1";
			this.txtName.Drug_ID = null;
			this.txtName.ExtraWidth = 0;
			this.txtName.FillValueAfterSelect = false;
			this.txtName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtName.Location = new global::System.Drawing.Point(112, 75);
			this.txtName.MaxHeight = 289;
			this.txtName.MinTypedCharacters = 2;
			this.txtName.MyCode = "-1";
			this.txtName.MyID = "-1";
			this.txtName.MyText = "";
			this.txtName.Name = "txtName";
			this.txtName.RaiseEvent = true;
			this.txtName.RaiseEventEnter = false;
			this.txtName.RaiseEventEnterWhenEmpty = false;
			this.txtName.SelectedIndex = -1;
			this.txtName.Size = new global::System.Drawing.Size(594, 21);
			this.txtName.splitChar = '@';
			this.txtName.splitCharIDAndCode = '#';
			this.txtName.TabIndex = 4;
			this.txtName.TakeCode = false;
			this.txtName.txtMyCode = null;
			this.txtName.txtMyCode_Edit = null;
			this.txtName.txtMyID = null;
			this.txtName.txtMyID_Edit = null;
			this.txtName.txtMyName = null;
			this.txtName.txtMyName_Edit = null;
			this.txtName.txtNext = null;
			this.txtKieuthuocVT._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKieuthuocVT._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuthuocVT._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKieuthuocVT.AddValues = true;
			this.txtKieuthuocVT.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKieuthuocVT.AutoCompleteList");
			this.txtKieuthuocVT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKieuthuocVT.CaseSensitive = false;
			this.txtKieuthuocVT.CompareNoID = true;
			this.txtKieuthuocVT.DefaultCode = "-1";
			this.txtKieuthuocVT.DefaultID = "-1";
			this.txtKieuthuocVT.Drug_ID = null;
			this.txtKieuthuocVT.ExtraWidth = 0;
			this.txtKieuthuocVT.FillValueAfterSelect = false;
			this.txtKieuthuocVT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuthuocVT.LOAI_DANHMUC = "KIEUTHUOCVT";
			this.txtKieuthuocVT.Location = new global::System.Drawing.Point(113, 51);
			this.txtKieuthuocVT.MaxHeight = -1;
			this.txtKieuthuocVT.MinTypedCharacters = 2;
			this.txtKieuthuocVT.MyCode = "-1";
			this.txtKieuthuocVT.MyID = "-1";
			this.txtKieuthuocVT.Name = "txtKieuthuocVT";
			this.txtKieuthuocVT.RaiseEvent = false;
			this.txtKieuthuocVT.RaiseEventEnter = false;
			this.txtKieuthuocVT.RaiseEventEnterWhenEmpty = false;
			this.txtKieuthuocVT.SelectedIndex = -1;
			this.txtKieuthuocVT.Size = new global::System.Drawing.Size(190, 21);
			this.txtKieuthuocVT.splitChar = '@';
			this.txtKieuthuocVT.splitCharIDAndCode = '#';
			this.txtKieuthuocVT.TabIndex = 2;
			this.txtKieuthuocVT.TakeCode = false;
			this.txtKieuthuocVT.txtMyCode = null;
			this.txtKieuthuocVT.txtMyCode_Edit = null;
			this.txtKieuthuocVT.txtMyID = null;
			this.txtKieuthuocVT.txtMyID_Edit = null;
			this.txtKieuthuocVT.txtMyName = null;
			this.txtKieuthuocVT.txtMyName_Edit = null;
			this.txtKieuthuocVT.txtNext = null;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.ForeColor = global::System.Drawing.Color.Red;
			this.label22.Location = new global::System.Drawing.Point(157, 29);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(57, 15);
			this.label22.TabIndex = 1738;
			this.label22.Text = "Mã BHYT";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = global::System.Drawing.Color.Red;
			this.label23.Location = new global::System.Drawing.Point(309, 29);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(89, 15);
			this.label23.TabIndex = 1740;
			this.label23.Text = "Mã QĐ Tỉnh";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSlVuottran.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSlVuottran.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSlVuottran.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSlVuottran.Location = new global::System.Drawing.Point(398, 316);
			this.txtSlVuottran.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSlVuottran.Name = "txtSlVuottran";
			this.txtSlVuottran.Size = new global::System.Drawing.Size(128, 21);
			this.txtSlVuottran.TabIndex = 21;
			this.txtSlVuottran.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaQDTinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtMaQDTinh.BackColor = global::System.Drawing.Color.White;
			this.txtMaQDTinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaQDTinh.Enabled = false;
			this.txtMaQDTinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaQDTinh.Location = new global::System.Drawing.Point(398, 26);
			this.txtMaQDTinh.MaxLength = 20;
			this.txtMaQDTinh.Name = "txtMaQDTinh";
			this.txtMaQDTinh.Size = new global::System.Drawing.Size(128, 21);
			this.txtMaQDTinh.TabIndex = 1;
			this.txtMaQD40.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtMaQD40.BackColor = global::System.Drawing.Color.White;
			this.txtMaQD40.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaQD40.Enabled = false;
			this.txtMaQD40.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaQD40.Location = new global::System.Drawing.Point(212, 27);
			this.txtMaQD40.MaxLength = 20;
			this.txtMaQD40.Name = "txtMaQD40";
			this.txtMaQD40.Size = new global::System.Drawing.Size(91, 21);
			this.txtMaQD40.TabIndex = 1;
			this.txtnhathau._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtnhathau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtnhathau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtnhathau.AddValues = true;
			this.txtnhathau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtnhathau.AutoCompleteList");
			this.txtnhathau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtnhathau.CaseSensitive = false;
			this.txtnhathau.CompareNoID = true;
			this.txtnhathau.DefaultCode = "-1";
			this.txtnhathau.DefaultID = "-1";
			this.txtnhathau.Drug_ID = null;
			this.txtnhathau.ExtraWidth = 100;
			this.txtnhathau.FillValueAfterSelect = false;
			this.txtnhathau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtnhathau.LOAI_DANHMUC = "NHATHAU";
			this.txtnhathau.Location = new global::System.Drawing.Point(112, 290);
			this.txtnhathau.MaxHeight = -1;
			this.txtnhathau.MinTypedCharacters = 2;
			this.txtnhathau.MyCode = "-1";
			this.txtnhathau.MyID = "-1";
			this.txtnhathau.Name = "txtnhathau";
			this.txtnhathau.RaiseEvent = false;
			this.txtnhathau.RaiseEventEnter = false;
			this.txtnhathau.RaiseEventEnterWhenEmpty = false;
			this.txtnhathau.SelectedIndex = -1;
			this.txtnhathau.Size = new global::System.Drawing.Size(191, 21);
			this.txtnhathau.splitChar = '@';
			this.txtnhathau.splitCharIDAndCode = '#';
			this.txtnhathau.TabIndex = 1744;
			this.txtnhathau.TakeCode = false;
			this.txtnhathau.txtMyCode = null;
			this.txtnhathau.txtMyCode_Edit = null;
			this.txtnhathau.txtMyID = null;
			this.txtnhathau.txtMyID_Edit = null;
			this.txtnhathau.txtMyName = null;
			this.txtnhathau.txtMyName_Edit = null;
			this.txtnhathau.txtNext = null;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.Location = new global::System.Drawing.Point(10, 288);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(96, 23);
			this.label26.TabIndex = 1745;
			this.label26.Text = "Nhà thầu";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.Location = new global::System.Drawing.Point(305, 296);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(90, 15);
			this.label30.TabIndex = 1746;
			this.label30.Text = "Gói thầu";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtloaithau._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtloaithau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtloaithau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtloaithau.AddValues = true;
			this.txtloaithau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtloaithau.AutoCompleteList");
			this.txtloaithau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtloaithau.CaseSensitive = false;
			this.txtloaithau.CompareNoID = true;
			this.txtloaithau.DefaultCode = "-1";
			this.txtloaithau.DefaultID = "-1";
			this.txtloaithau.Drug_ID = null;
			this.txtloaithau.ExtraWidth = 100;
			this.txtloaithau.FillValueAfterSelect = false;
			this.txtloaithau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtloaithau.LOAI_DANHMUC = "LOAITHAU";
			this.txtloaithau.Location = new global::System.Drawing.Point(398, 290);
			this.txtloaithau.MaxHeight = -1;
			this.txtloaithau.MinTypedCharacters = 2;
			this.txtloaithau.MyCode = "-1";
			this.txtloaithau.MyID = "-1";
			this.txtloaithau.Name = "txtloaithau";
			this.txtloaithau.RaiseEvent = false;
			this.txtloaithau.RaiseEventEnter = false;
			this.txtloaithau.RaiseEventEnterWhenEmpty = false;
			this.txtloaithau.SelectedIndex = -1;
			this.txtloaithau.Size = new global::System.Drawing.Size(128, 21);
			this.txtloaithau.splitChar = '@';
			this.txtloaithau.splitCharIDAndCode = '#';
			this.txtloaithau.TabIndex = 1747;
			this.txtloaithau.TakeCode = false;
			this.txtloaithau.txtMyCode = null;
			this.txtloaithau.txtMyCode_Edit = null;
			this.txtloaithau.txtMyID = null;
			this.txtloaithau.txtMyID_Edit = null;
			this.txtloaithau.txtMyName = null;
			this.txtloaithau.txtMyName_Edit = null;
			this.txtloaithau.txtNext = null;
			this.txtnhomthau._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtnhomthau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtnhomthau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtnhomthau.AddValues = true;
			this.txtnhomthau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtnhomthau.AutoCompleteList");
			this.txtnhomthau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtnhomthau.CaseSensitive = false;
			this.txtnhomthau.CompareNoID = true;
			this.txtnhomthau.DefaultCode = "-1";
			this.txtnhomthau.DefaultID = "-1";
			this.txtnhomthau.Drug_ID = null;
			this.txtnhomthau.ExtraWidth = 100;
			this.txtnhomthau.FillValueAfterSelect = false;
			this.txtnhomthau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtnhomthau.LOAI_DANHMUC = "NHOMTHAU";
			this.txtnhomthau.Location = new global::System.Drawing.Point(608, 290);
			this.txtnhomthau.MaxHeight = -1;
			this.txtnhomthau.MinTypedCharacters = 2;
			this.txtnhomthau.MyCode = "-1";
			this.txtnhomthau.MyID = "-1";
			this.txtnhomthau.Name = "txtnhomthau";
			this.txtnhomthau.RaiseEvent = false;
			this.txtnhomthau.RaiseEventEnter = false;
			this.txtnhomthau.RaiseEventEnterWhenEmpty = false;
			this.txtnhomthau.SelectedIndex = -1;
			this.txtnhomthau.Size = new global::System.Drawing.Size(98, 21);
			this.txtnhomthau.splitChar = '@';
			this.txtnhomthau.splitCharIDAndCode = '#';
			this.txtnhomthau.TabIndex = 1748;
			this.txtnhomthau.TakeCode = false;
			this.txtnhomthau.txtMyCode = null;
			this.txtnhomthau.txtMyCode_Edit = null;
			this.txtnhomthau.txtMyID = null;
			this.txtnhomthau.txtMyID_Edit = null;
			this.txtnhomthau.txtMyName = null;
			this.txtnhomthau.txtMyName_Edit = null;
			this.txtnhomthau.txtNext = null;
			this.GroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.GroupBox1.Controls.Add(this.label33);
			this.GroupBox1.Controls.Add(this.txtcanhbao);
			this.GroupBox1.Controls.Add(this.txtActice);
			this.GroupBox1.Controls.Add(this.txtnhomthau);
			this.GroupBox1.Controls.Add(this.txtloaithau);
			this.GroupBox1.Controls.Add(this.label30);
			this.GroupBox1.Controls.Add(this.label26);
			this.GroupBox1.Controls.Add(this.txtnhathau);
			this.GroupBox1.Controls.Add(this.chkSingle);
			this.GroupBox1.Controls.Add(this.txtMaQD40);
			this.GroupBox1.Controls.Add(this.txtMaQDTinh);
			this.GroupBox1.Controls.Add(this.label24);
			this.GroupBox1.Controls.Add(this.txtSlVuottran);
			this.GroupBox1.Controls.Add(this.label23);
			this.GroupBox1.Controls.Add(this.label22);
			this.GroupBox1.Controls.Add(this.txtKieuthuocVT);
			this.GroupBox1.Controls.Add(this.txtName);
			this.GroupBox1.Controls.Add(this.txtNuocSX);
			this.GroupBox1.Controls.Add(this.txtHangSX);
			this.GroupBox1.Controls.Add(this.txtDangBaoChe);
			this.GroupBox1.Controls.Add(this.txtDonvitinh);
			this.GroupBox1.Controls.Add(this.txtCachsudung);
			this.GroupBox1.Controls.Add(this.label21);
			this.GroupBox1.Controls.Add(this.txtThuoc);
			this.GroupBox1.Controls.Add(this.vbLine2);
			this.GroupBox1.Controls.Add(this.grdDmucthuoc);
			this.GroupBox1.Controls.Add(this.label20);
			this.GroupBox1.Controls.Add(this.txtDonvichia);
			this.GroupBox1.Controls.Add(this.txtDongiachia);
			this.GroupBox1.Controls.Add(this.chkChiathuoc);
			this.GroupBox1.Controls.Add(this.lblDongiachia);
			this.GroupBox1.Controls.Add(this.txtSoluongchia);
			this.GroupBox1.Controls.Add(this.label15);
			this.GroupBox1.Controls.Add(this.txtBut);
			this.GroupBox1.Controls.Add(this.txtDesc);
			this.GroupBox1.Controls.Add(this.label14);
			this.GroupBox1.Controls.Add(this.txtSoluong);
			this.GroupBox1.Controls.Add(this.chkTutuc);
			this.GroupBox1.Controls.Add(this.label9);
			this.GroupBox1.Controls.Add(this.optNoitru);
			this.GroupBox1.Controls.Add(this.optNgoai);
			this.GroupBox1.Controls.Add(this.optAll);
			this.GroupBox1.Controls.Add(this.txtQD31);
			this.GroupBox1.Controls.Add(this.label8);
			this.GroupBox1.Controls.Add(this.lblMsg);
			this.GroupBox1.Controls.Add(this.label4);
			this.GroupBox1.Controls.Add(this.txtLoaithuoc);
			this.GroupBox1.Controls.Add(this.label2);
			this.GroupBox1.Controls.Add(this.txtTEN_BHYT);
			this.GroupBox1.Controls.Add(this.label29);
			this.GroupBox1.Controls.Add(this.label28);
			this.GroupBox1.Controls.Add(this.label27);
			this.GroupBox1.Controls.Add(this.chkHieuLuc);
			this.GroupBox1.Controls.Add(this.txtNumber_Register);
			this.GroupBox1.Controls.Add(this.lab10);
			this.GroupBox1.Controls.Add(this.label19);
			this.GroupBox1.Controls.Add(this.label18);
			this.GroupBox1.Controls.Add(this.txtContent);
			this.GroupBox1.Controls.Add(this.label12);
			this.GroupBox1.Controls.Add(this.label17);
			this.GroupBox1.Controls.Add(this.cboDrugNature);
			this.GroupBox1.Controls.Add(this.label16);
			this.GroupBox1.Controls.Add(this.label6);
			this.GroupBox1.Controls.Add(this.txtCode);
			this.GroupBox1.Controls.Add(this.Label5);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.txtID);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Controls.Add(this.pnlGia);
			this.GroupBox1.Controls.Add(this.label31);
			this.GroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.GroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Size = new global::System.Drawing.Size(1008, 480);
			this.GroupBox1.TabIndex = 0;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin chi tiết thuốc";
			this.txtActice._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtActice._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtActice._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtActice.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtActice.AutoCompleteList");
			this.txtActice.CaseSensitive = false;
			this.txtActice.CompareNoID = true;
			this.txtActice.DefaultCode = "-1";
			this.txtActice.DefaultID = "-1";
			this.txtActice.Drug_ID = null;
			this.txtActice.ExtraWidth = 0;
			this.txtActice.FillValueAfterSelect = false;
			this.txtActice.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtActice.Location = new global::System.Drawing.Point(112, 154);
			this.txtActice.MaxHeight = -1;
			this.txtActice.MinTypedCharacters = 2;
			this.txtActice.MyCode = "-1";
			this.txtActice.MyID = "-1";
			this.txtActice.MyText = "";
			this.txtActice.Name = "txtActice";
			this.txtActice.RaiseEvent = false;
			this.txtActice.RaiseEventEnter = false;
			this.txtActice.RaiseEventEnterWhenEmpty = false;
			this.txtActice.SelectedIndex = -1;
			this.txtActice.Size = new global::System.Drawing.Size(192, 21);
			this.txtActice.splitChar = '@';
			this.txtActice.splitCharIDAndCode = '#';
			this.txtActice.TabIndex = 8;
			this.txtActice.TakeCode = false;
			this.txtActice.txtMyCode = null;
			this.txtActice.txtMyCode_Edit = null;
			this.txtActice.txtMyID = null;
			this.txtActice.txtMyID_Edit = null;
			this.txtActice.txtMyName = null;
			this.txtActice.txtMyName_Edit = null;
			this.txtActice.txtNext = null;
			this.txtcanhbao.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtcanhbao.BackColor = global::System.Drawing.Color.White;
			this.txtcanhbao.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtcanhbao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtcanhbao.Location = new global::System.Drawing.Point(112, 402);
			this.txtcanhbao.MaxLength = 255;
			this.txtcanhbao.Multiline = true;
			this.txtcanhbao.Name = "txtcanhbao";
			this.txtcanhbao.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txtcanhbao.Size = new global::System.Drawing.Size(610, 33);
			this.txtcanhbao.TabIndex = 1750;
			this.label33.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label33.Location = new global::System.Drawing.Point(12, 402);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(96, 23);
			this.label33.TabIndex = 1751;
			this.label33.Text = "Cảnh báo";
			this.label33.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.label33, "Với thuốc có tính chất độc hại có thể ghi vào đây dòng cảnh báo khi kê đơn");
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.WhiteSmoke;
			base.ClientSize = new global::System.Drawing.Size(1008, 536);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdNew);
			base.Controls.Add(this.GroupBox1);
			base.Controls.Add(this.chkThemlientuc);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_thuoc";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cập nhật thông tin Thuốc-VT";
			base.Load += new global::System.EventHandler(this.frmDrug_Load);
			this.pnlGia.ResumeLayout(false);
			this.pnlGia.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDmucthuoc).EndInit();
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040015BB RID: 5563
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040015BC RID: 5564
		private global::Janus.Windows.EditControls.UICheckBox chkThemlientuc;

		// Token: 0x040015BD RID: 5565
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040015BE RID: 5566
		private global::Janus.Windows.EditControls.UIButton cmdNew;

		// Token: 0x040015BF RID: 5567
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040015C0 RID: 5568
		internal global::System.Windows.Forms.Label label31;

		// Token: 0x040015C1 RID: 5569
		private global::System.Windows.Forms.Panel pnlGia;

		// Token: 0x040015C2 RID: 5570
		internal global::System.Windows.Forms.Label label32;

		// Token: 0x040015C3 RID: 5571
		private global::MaskedTextBox.MaskedTextBox txttylett;

		// Token: 0x040015C4 RID: 5572
		private global::MaskedTextBox.MaskedTextBox txtGiaDV;

		// Token: 0x040015C5 RID: 5573
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x040015C6 RID: 5574
		internal global::System.Windows.Forms.Label label25;

		// Token: 0x040015C7 RID: 5575
		internal global::System.Windows.Forms.Label label10;

		// Token: 0x040015C8 RID: 5576
		internal global::System.Windows.Forms.Label label11;

		// Token: 0x040015C9 RID: 5577
		private global::MaskedTextBox.MaskedTextBox txtPTTT;

		// Token: 0x040015CA RID: 5578
		private global::MaskedTextBox.MaskedTextBox txtPTDT;

		// Token: 0x040015CB RID: 5579
		internal global::System.Windows.Forms.Label label13;

		// Token: 0x040015CC RID: 5580
		private global::MaskedTextBox.MaskedTextBox txtGiaBHYT;

		// Token: 0x040015CD RID: 5581
		private global::MaskedTextBox.MaskedTextBox txtDongia;

		// Token: 0x040015CE RID: 5582
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x040015CF RID: 5583
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x040015D0 RID: 5584
		internal global::System.Windows.Forms.Label Label3;

		// Token: 0x040015D1 RID: 5585
		internal global::System.Windows.Forms.Label Label5;

		// Token: 0x040015D2 RID: 5586
		internal global::System.Windows.Forms.TextBox txtCode;

		// Token: 0x040015D3 RID: 5587
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x040015D4 RID: 5588
		internal global::System.Windows.Forms.Label label16;

		// Token: 0x040015D5 RID: 5589
		private global::System.Windows.Forms.ComboBox cboDrugNature;

		// Token: 0x040015D6 RID: 5590
		internal global::System.Windows.Forms.Label label17;

		// Token: 0x040015D7 RID: 5591
		internal global::System.Windows.Forms.Label label12;

		// Token: 0x040015D8 RID: 5592
		internal global::System.Windows.Forms.TextBox txtContent;

		// Token: 0x040015D9 RID: 5593
		internal global::System.Windows.Forms.Label label18;

		// Token: 0x040015DA RID: 5594
		internal global::System.Windows.Forms.Label label19;

		// Token: 0x040015DB RID: 5595
		internal global::System.Windows.Forms.Label lab10;

		// Token: 0x040015DC RID: 5596
		internal global::System.Windows.Forms.TextBox txtNumber_Register;

		// Token: 0x040015DD RID: 5597
		private global::Janus.Windows.EditControls.UICheckBox chkHieuLuc;

		// Token: 0x040015DE RID: 5598
		internal global::System.Windows.Forms.Label label27;

		// Token: 0x040015DF RID: 5599
		internal global::System.Windows.Forms.Label label28;

		// Token: 0x040015E0 RID: 5600
		internal global::System.Windows.Forms.Label label29;

		// Token: 0x040015E1 RID: 5601
		internal global::System.Windows.Forms.TextBox txtTEN_BHYT;

		// Token: 0x040015E2 RID: 5602
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040015E3 RID: 5603
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x040015E4 RID: 5604
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040015E5 RID: 5605
		internal global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040015E6 RID: 5606
		internal global::System.Windows.Forms.Label label8;

		// Token: 0x040015E7 RID: 5607
		internal global::System.Windows.Forms.TextBox txtQD31;

		// Token: 0x040015E8 RID: 5608
		private global::System.Windows.Forms.RadioButton optAll;

		// Token: 0x040015E9 RID: 5609
		private global::System.Windows.Forms.RadioButton optNgoai;

		// Token: 0x040015EA RID: 5610
		private global::System.Windows.Forms.RadioButton optNoitru;

		// Token: 0x040015EB RID: 5611
		internal global::System.Windows.Forms.Label label9;

		// Token: 0x040015EC RID: 5612
		private global::Janus.Windows.EditControls.UICheckBox chkTutuc;

		// Token: 0x040015ED RID: 5613
		private global::MaskedTextBox.MaskedTextBox txtSoluong;

		// Token: 0x040015EE RID: 5614
		internal global::System.Windows.Forms.Label label14;

		// Token: 0x040015EF RID: 5615
		internal global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x040015F0 RID: 5616
		private global::MaskedTextBox.MaskedTextBox txtBut;

		// Token: 0x040015F1 RID: 5617
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x040015F2 RID: 5618
		private global::MaskedTextBox.MaskedTextBox txtSoluongchia;

		// Token: 0x040015F3 RID: 5619
		internal global::System.Windows.Forms.Label lblDongiachia;

		// Token: 0x040015F4 RID: 5620
		private global::System.Windows.Forms.CheckBox chkChiathuoc;

		// Token: 0x040015F5 RID: 5621
		private global::MaskedTextBox.MaskedTextBox txtDongiachia;

		// Token: 0x040015F6 RID: 5622
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDonvichia;

		// Token: 0x040015F7 RID: 5623
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040015F8 RID: 5624
		private global::Janus.Windows.GridEX.GridEX grdDmucthuoc;

		// Token: 0x040015F9 RID: 5625
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x040015FA RID: 5626
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtThuoc;

		// Token: 0x040015FB RID: 5627
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040015FC RID: 5628
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtCachsudung;

		// Token: 0x040015FD RID: 5629
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDonvitinh;

		// Token: 0x040015FE RID: 5630
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDangBaoChe;

		// Token: 0x040015FF RID: 5631
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtHangSX;

		// Token: 0x04001600 RID: 5632
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNuocSX;

		// Token: 0x04001601 RID: 5633
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtName;

		// Token: 0x04001602 RID: 5634
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKieuthuocVT;

		// Token: 0x04001603 RID: 5635
		internal global::System.Windows.Forms.Label label22;

		// Token: 0x04001604 RID: 5636
		internal global::System.Windows.Forms.Label label23;

		// Token: 0x04001605 RID: 5637
		private global::MaskedTextBox.MaskedTextBox txtSlVuottran;

		// Token: 0x04001606 RID: 5638
		internal global::System.Windows.Forms.Label label24;

		// Token: 0x04001607 RID: 5639
		internal global::System.Windows.Forms.TextBox txtMaQDTinh;

		// Token: 0x04001608 RID: 5640
		internal global::System.Windows.Forms.TextBox txtMaQD40;

		// Token: 0x04001609 RID: 5641
		private global::Janus.Windows.EditControls.UICheckBox chkSingle;

		// Token: 0x0400160A RID: 5642
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtnhathau;

		// Token: 0x0400160B RID: 5643
		internal global::System.Windows.Forms.Label label26;

		// Token: 0x0400160C RID: 5644
		internal global::System.Windows.Forms.Label label30;

		// Token: 0x0400160D RID: 5645
		public global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtloaithau;

		// Token: 0x0400160E RID: 5646
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtnhomthau;

		// Token: 0x0400160F RID: 5647
		internal global::System.Windows.Forms.GroupBox GroupBox1;

		// Token: 0x04001610 RID: 5648
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtActice;

		// Token: 0x04001611 RID: 5649
		internal global::System.Windows.Forms.Label label33;

		// Token: 0x04001612 RID: 5650
		internal global::System.Windows.Forms.TextBox txtcanhbao;
	}
}
