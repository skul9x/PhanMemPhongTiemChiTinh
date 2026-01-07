namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DA RID: 218
	public partial class frm_Add_GiuongNoiTru : global::System.Windows.Forms.Form
	{
		// Token: 0x0600146A RID: 5226 RVA: 0x0028B718 File Offset: 0x00289918
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x0028B750 File Offset: 0x00289950
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Add_GiuongNoiTru));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtMaBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtBuong = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkChungGia = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtGiakhac = new global::MaskedTextBox.MaskedTextBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtGiaBHYT = new global::MaskedTextBox.MaskedTextBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtDongia = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTDT = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTTT = new global::MaskedTextBox.MaskedTextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.chkthemmoilientuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.chktutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkAutoupdate = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblSample = new global::System.Windows.Forms.Label();
			this.lblSuffix = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.txtCode2 = new global::MaskedTextBox.MaskedTextBox();
			this.txtCodefrom = new global::MaskedTextBox.MaskedTextBox();
			this.chkcodefrom = new global::System.Windows.Forms.CheckBox();
			this.txtDonvitinh = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label11 = new global::System.Windows.Forms.Label();
			this.cmdSaoChep = new global::System.Windows.Forms.LinkLabel();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtTen_BHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkApDungGia = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtSuChua = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.grdQuanheGiuong = new global::Janus.Windows.GridEX.GridEX();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cboKhoaNoiTru = new global::Janus.Windows.EditControls.UIComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkTrangThai = new global::Janus.Windows.EditControls.UICheckBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txt_Mo_Ta = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txt_STT_HTHI = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTEN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblmatiento = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThemMoi = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.editBox1 = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label17 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQuanheGiuong).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.label17);
			this.grpControl.Controls.Add(this.editBox1);
			this.grpControl.Controls.Add(this.txtMaBHYT);
			this.grpControl.Controls.Add(this.label16);
			this.grpControl.Controls.Add(this.txtBuong);
			this.grpControl.Controls.Add(this.chkChungGia);
			this.grpControl.Controls.Add(this.txtGiakhac);
			this.grpControl.Controls.Add(this.label15);
			this.grpControl.Controls.Add(this.txtGiaBHYT);
			this.grpControl.Controls.Add(this.label13);
			this.grpControl.Controls.Add(this.txtDongia);
			this.grpControl.Controls.Add(this.txtPTDT);
			this.grpControl.Controls.Add(this.txtPTTT);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.label14);
			this.grpControl.Controls.Add(this.chkthemmoilientuc);
			this.grpControl.Controls.Add(this.chktutuc);
			this.grpControl.Controls.Add(this.chkAutoupdate);
			this.grpControl.Controls.Add(this.lblSample);
			this.grpControl.Controls.Add(this.lblSuffix);
			this.grpControl.Controls.Add(this.label12);
			this.grpControl.Controls.Add(this.txtCode2);
			this.grpControl.Controls.Add(this.txtCodefrom);
			this.grpControl.Controls.Add(this.chkcodefrom);
			this.grpControl.Controls.Add(this.txtDonvitinh);
			this.grpControl.Controls.Add(this.label11);
			this.grpControl.Controls.Add(this.cmdSaoChep);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.txtTen_BHYT);
			this.grpControl.Controls.Add(this.chkApDungGia);
			this.grpControl.Controls.Add(this.lblMsg);
			this.grpControl.Controls.Add(this.label9);
			this.grpControl.Controls.Add(this.txtSuChua);
			this.grpControl.Controls.Add(this.grdQuanheGiuong);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.cboKhoaNoiTru);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.txtID);
			this.grpControl.Controls.Add(this.chkTrangThai);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txt_Mo_Ta);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.txt_STT_HTHI);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.txtTEN);
			this.grpControl.Controls.Add(this.lblmatiento);
			this.grpControl.Controls.Add(this.txtMa);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(780, 494);
			this.grpControl.TabIndex = 0;
			this.grpControl.Text = "Thông tin giường";
			this.txtMaBHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaBHYT.Location = new global::System.Drawing.Point(285, 46);
			this.txtMaBHYT.Name = "txtMaBHYT";
			this.txtMaBHYT.Size = new global::System.Drawing.Size(158, 21);
			this.txtMaBHYT.TabIndex = 1633;
			this.label16.ForeColor = global::System.Drawing.Color.Red;
			this.label16.Location = new global::System.Drawing.Point(212, 48);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(59, 15);
			this.label16.TabIndex = 1632;
			this.label16.Text = "Mã BHYT";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBuong._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBuong._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBuong._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBuong.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBuong.AutoCompleteList");
			this.txtBuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBuong.CaseSensitive = false;
			this.txtBuong.CompareNoID = true;
			this.txtBuong.DefaultCode = "-1";
			this.txtBuong.DefaultID = "-1";
			this.txtBuong.Drug_ID = null;
			this.txtBuong.ExtraWidth = 0;
			this.txtBuong.FillValueAfterSelect = false;
			this.txtBuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBuong.Location = new global::System.Drawing.Point(106, 173);
			this.txtBuong.MaxHeight = 289;
			this.txtBuong.MinTypedCharacters = 2;
			this.txtBuong.MyCode = "-1";
			this.txtBuong.MyID = "-1";
			this.txtBuong.MyText = "";
			this.txtBuong.Name = "txtBuong";
			this.txtBuong.RaiseEvent = true;
			this.txtBuong.RaiseEventEnter = true;
			this.txtBuong.RaiseEventEnterWhenEmpty = true;
			this.txtBuong.SelectedIndex = -1;
			this.txtBuong.Size = new global::System.Drawing.Size(511, 21);
			this.txtBuong.splitChar = '@';
			this.txtBuong.splitCharIDAndCode = '#';
			this.txtBuong.TabIndex = 8;
			this.txtBuong.TakeCode = false;
			this.txtBuong.txtMyCode = null;
			this.txtBuong.txtMyCode_Edit = null;
			this.txtBuong.txtMyID = null;
			this.txtBuong.txtMyID_Edit = null;
			this.txtBuong.txtMyName = null;
			this.txtBuong.txtMyName_Edit = null;
			this.txtBuong.txtNext = null;
			this.chkChungGia.Checked = true;
			this.chkChungGia.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChungGia.Location = new global::System.Drawing.Point(475, 251);
			this.chkChungGia.Name = "chkChungGia";
			this.chkChungGia.Size = new global::System.Drawing.Size(142, 23);
			this.chkChungGia.TabIndex = 1631;
			this.chkChungGia.TabStop = false;
			this.chkChungGia.Text = "Áp dụng chung giá?";
			this.toolTip1.SetToolTip(this.chkChungGia, "Chọn mục này nếu muốn giá BHYT, Giá khác tự động=giá Dịch vụ khi thay đổi hoặc nhập mới giá Dịch vụ");
			this.txtGiakhac.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiakhac.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiakhac.Location = new global::System.Drawing.Point(528, 224);
			this.txtGiakhac.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiakhac.Name = "txtGiakhac";
			this.txtGiakhac.Size = new global::System.Drawing.Size(89, 21);
			this.txtGiakhac.TabIndex = 12;
			this.txtGiakhac.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(408, 227);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(114, 15);
			this.label15.TabIndex = 1630;
			this.label15.Text = "Giá đối tượng khác";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtGiaBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaBHYT.Location = new global::System.Drawing.Point(318, 223);
			this.txtGiaBHYT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaBHYT.Name = "txtGiaBHYT";
			this.txtGiaBHYT.Size = new global::System.Drawing.Size(89, 21);
			this.txtGiaBHYT.TabIndex = 11;
			this.txtGiaBHYT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Red;
			this.label13.Location = new global::System.Drawing.Point(211, 225);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(82, 15);
			this.label13.TabIndex = 1628;
			this.label13.Text = "Giá BHYT:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDongia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDongia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDongia.Location = new global::System.Drawing.Point(106, 222);
			this.txtDongia.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtDongia.Name = "txtDongia";
			this.txtDongia.Size = new global::System.Drawing.Size(98, 21);
			this.txtDongia.TabIndex = 10;
			this.txtDongia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTDT.Location = new global::System.Drawing.Point(106, 249);
			this.txtPTDT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTDT.Name = "txtPTDT";
			this.txtPTDT.Size = new global::System.Drawing.Size(99, 21);
			this.txtPTDT.TabIndex = 13;
			this.txtPTDT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTTT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTTT.Location = new global::System.Drawing.Point(318, 248);
			this.txtPTTT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTTT.Name = "txtPTTT";
			this.txtPTTT.Size = new global::System.Drawing.Size(89, 21);
			this.txtPTTT.TabIndex = 14;
			this.txtPTTT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(225, 250);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(77, 15);
			this.label1.TabIndex = 1627;
			this.label1.Text = "Phụ thu TT:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(6, 251);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(94, 15);
			this.label8.TabIndex = 1626;
			this.label8.Text = "Phụ thu ĐT";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.Red;
			this.label14.Location = new global::System.Drawing.Point(6, 224);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(94, 15);
			this.label14.TabIndex = 1624;
			this.label14.Text = "Giá Dịch vụ";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkthemmoilientuc.Checked = true;
			this.chkthemmoilientuc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkthemmoilientuc.Location = new global::System.Drawing.Point(106, 346);
			this.chkthemmoilientuc.Name = "chkthemmoilientuc";
			this.chkthemmoilientuc.Size = new global::System.Drawing.Size(227, 23);
			this.chkthemmoilientuc.TabIndex = 21;
			this.chkthemmoilientuc.TabStop = false;
			this.chkthemmoilientuc.Text = "Thêm mới liên tục?";
			this.chktutuc.Location = new global::System.Drawing.Point(367, 346);
			this.chktutuc.Name = "chktutuc";
			this.chktutuc.Size = new global::System.Drawing.Size(104, 23);
			this.chktutuc.TabIndex = 19;
			this.chktutuc.TabStop = false;
			this.chktutuc.Text = "Tự túc?";
			this.chkAutoupdate.Checked = true;
			this.chkAutoupdate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkAutoupdate.Location = new global::System.Drawing.Point(367, 323);
			this.chkAutoupdate.Name = "chkAutoupdate";
			this.chkAutoupdate.Size = new global::System.Drawing.Size(257, 23);
			this.chkAutoupdate.TabIndex = 20;
			this.chkAutoupdate.TabStop = false;
			this.chkAutoupdate.Text = "Cập nhật nếu trùng mã giường?";
			this.lblSample.AutoSize = true;
			this.lblSample.Location = new global::System.Drawing.Point(449, 48);
			this.lblSample.Name = "lblSample";
			this.lblSample.Size = new global::System.Drawing.Size(97, 15);
			this.lblSample.TabIndex = 73;
			this.lblSample.Text = "(hậu tố theo mã)";
			this.toolTip1.SetToolTip(this.lblSample, "Mã thực sự= Mã+ giá trị mã từ(nếu check chọn tạo nhiều giường 1 lúc)");
			this.lblSuffix.AutoSize = true;
			this.lblSuffix.Location = new global::System.Drawing.Point(643, 101);
			this.lblSuffix.Name = "lblSuffix";
			this.lblSuffix.Size = new global::System.Drawing.Size(46, 15);
			this.lblSuffix.TabIndex = 72;
			this.lblSuffix.Text = "(+  mã)";
			this.toolTip1.SetToolTip(this.lblSuffix, "Tên giường thực tế = Tên giường + mã");
			this.label12.Location = new global::System.Drawing.Point(212, 73);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(59, 18);
			this.label12.TabIndex = 71;
			this.label12.Text = "đến mã";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCode2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCode2.Enabled = false;
			this.txtCode2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCode2.Location = new global::System.Drawing.Point(285, 73);
			this.txtCode2.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtCode2.Name = "txtCode2";
			this.txtCode2.Size = new global::System.Drawing.Size(158, 21);
			this.txtCode2.TabIndex = 4;
			this.txtCode2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtCodefrom.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCodefrom.Enabled = false;
			this.txtCodefrom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCodefrom.Location = new global::System.Drawing.Point(106, 72);
			this.txtCodefrom.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtCodefrom.Name = "txtCodefrom";
			this.txtCodefrom.Size = new global::System.Drawing.Size(100, 21);
			this.txtCodefrom.TabIndex = 3;
			this.txtCodefrom.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.chkcodefrom.AutoSize = true;
			this.chkcodefrom.Location = new global::System.Drawing.Point(43, 74);
			this.chkcodefrom.Name = "chkcodefrom";
			this.chkcodefrom.Size = new global::System.Drawing.Size(57, 19);
			this.chkcodefrom.TabIndex = 2;
			this.chkcodefrom.TabStop = false;
			this.chkcodefrom.Text = "Mã từ";
			this.chkcodefrom.UseVisualStyleBackColor = true;
			this.txtDonvitinh._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtDonvitinh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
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
			this.txtDonvitinh.Location = new global::System.Drawing.Point(106, 198);
			this.txtDonvitinh.MaxHeight = -1;
			this.txtDonvitinh.MinTypedCharacters = 2;
			this.txtDonvitinh.MyCode = "-1";
			this.txtDonvitinh.MyID = "-1";
			this.txtDonvitinh.Name = "txtDonvitinh";
			this.txtDonvitinh.RaiseEvent = false;
			this.txtDonvitinh.RaiseEventEnter = false;
			this.txtDonvitinh.RaiseEventEnterWhenEmpty = false;
			this.txtDonvitinh.SelectedIndex = -1;
			this.txtDonvitinh.Size = new global::System.Drawing.Size(511, 21);
			this.txtDonvitinh.splitChar = '@';
			this.txtDonvitinh.splitCharIDAndCode = '#';
			this.txtDonvitinh.TabIndex = 9;
			this.txtDonvitinh.TakeCode = false;
			this.txtDonvitinh.txtMyCode = null;
			this.txtDonvitinh.txtMyCode_Edit = null;
			this.txtDonvitinh.txtMyID = null;
			this.txtDonvitinh.txtMyID_Edit = null;
			this.txtDonvitinh.txtMyName = null;
			this.txtDonvitinh.txtMyName_Edit = null;
			this.txtDonvitinh.txtNext = null;
			this.label11.ForeColor = global::System.Drawing.Color.Red;
			this.label11.Location = new global::System.Drawing.Point(6, 200);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(94, 15);
			this.label11.TabIndex = 66;
			this.label11.Text = "Đơn vị tính";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdSaoChep.AutoSize = true;
			this.cmdSaoChep.Location = new global::System.Drawing.Point(643, 126);
			this.cmdSaoChep.Name = "cmdSaoChep";
			this.cmdSaoChep.Size = new global::System.Drawing.Size(59, 15);
			this.cmdSaoChep.TabIndex = 4;
			this.cmdSaoChep.TabStop = true;
			this.cmdSaoChep.Text = "&Sao chép";
			this.label10.Location = new global::System.Drawing.Point(6, 125);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(94, 15);
			this.label10.TabIndex = 22;
			this.label10.Text = "Tên BHYT";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTen_BHYT.Location = new global::System.Drawing.Point(106, 121);
			this.txtTen_BHYT.Name = "txtTen_BHYT";
			this.txtTen_BHYT.Size = new global::System.Drawing.Size(511, 21);
			this.txtTen_BHYT.TabIndex = 6;
			this.txtTen_BHYT.TabStop = false;
			this.chkApDungGia.Location = new global::System.Drawing.Point(6, 374);
			this.chkApDungGia.Name = "chkApDungGia";
			this.chkApDungGia.Size = new global::System.Drawing.Size(94, 23);
			this.chkApDungGia.TabIndex = 14;
			this.chkApDungGia.Text = "Giá quan hệ";
			this.chkApDungGia.Visible = false;
			this.lblMsg.BackColor = global::System.Drawing.SystemColors.Control;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Black;
			this.lblMsg.Location = new global::System.Drawing.Point(3, 461);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(774, 30);
			this.lblMsg.TabIndex = 19;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblMsg.Visible = false;
			this.label9.Location = new global::System.Drawing.Point(6, 277);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(94, 15);
			this.label9.TabIndex = 18;
			this.label9.Text = "Sức chứa";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSuChua.Location = new global::System.Drawing.Point(106, 274);
			this.txtSuChua.Maximum = 100000;
			this.txtSuChua.MaxLength = 3;
			this.txtSuChua.Minimum = 1;
			this.txtSuChua.Name = "txtSuChua";
			this.txtSuChua.Size = new global::System.Drawing.Size(100, 21);
			this.txtSuChua.TabIndex = 15;
			this.txtSuChua.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSuChua.Value = 1;
			this.grdQuanheGiuong.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdQuanheGiuong_DesignTimeLayout.LayoutString");
			this.grdQuanheGiuong.DesignTimeLayout = gridEXLayout;
			this.grdQuanheGiuong.GroupByBoxVisible = false;
			this.grdQuanheGiuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdQuanheGiuong.Location = new global::System.Drawing.Point(106, 374);
			this.grdQuanheGiuong.Name = "grdQuanheGiuong";
			this.grdQuanheGiuong.Size = new global::System.Drawing.Size(662, 84);
			this.grdQuanheGiuong.TabIndex = 15;
			this.grdQuanheGiuong.TabStop = false;
			this.grdQuanheGiuong.Visible = false;
			this.grdQuanheGiuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label7.ForeColor = global::System.Drawing.Color.Red;
			this.label7.Location = new global::System.Drawing.Point(6, 177);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(94, 15);
			this.label7.TabIndex = 13;
			this.label7.Text = "Buồng nội trú";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(6, 150);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(94, 15);
			this.label6.TabIndex = 11;
			this.label6.Text = "Khoa nội trú";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoaNoiTru.Location = new global::System.Drawing.Point(106, 148);
			this.cboKhoaNoiTru.Name = "cboKhoaNoiTru";
			this.cboKhoaNoiTru.Size = new global::System.Drawing.Size(511, 21);
			this.cboKhoaNoiTru.TabIndex = 7;
			this.cboKhoaNoiTru.Text = "Khoa nội trú";
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(6, 24);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(94, 15);
			this.label5.TabIndex = 9;
			this.label5.Text = "ID";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.Enabled = false;
			this.txtID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID.Location = new global::System.Drawing.Point(106, 21);
			this.txtID.Name = "txtID";
			this.txtID.ReadOnly = true;
			this.txtID.Size = new global::System.Drawing.Size(100, 20);
			this.txtID.TabIndex = 0;
			this.txtID.TabStop = false;
			this.txtID.Text = "Tự sinh";
			this.txtID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.chkTrangThai.Checked = true;
			this.chkTrangThai.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTrangThai.Location = new global::System.Drawing.Point(106, 323);
			this.chkTrangThai.Name = "chkTrangThai";
			this.chkTrangThai.Size = new global::System.Drawing.Size(104, 23);
			this.chkTrangThai.TabIndex = 18;
			this.chkTrangThai.TabStop = false;
			this.chkTrangThai.Text = "Hiệu lực?";
			this.label4.Location = new global::System.Drawing.Point(6, 301);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(94, 18);
			this.label4.TabIndex = 7;
			this.label4.Text = "Mô tả";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txt_Mo_Ta.Location = new global::System.Drawing.Point(106, 298);
			this.txt_Mo_Ta.Name = "txt_Mo_Ta";
			this.txt_Mo_Ta.Size = new global::System.Drawing.Size(511, 21);
			this.txt_Mo_Ta.TabIndex = 17;
			this.label3.Location = new global::System.Drawing.Point(212, 276);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(94, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "STT hiển thị";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txt_STT_HTHI.Location = new global::System.Drawing.Point(318, 274);
			this.txt_STT_HTHI.Maximum = 10000;
			this.txt_STT_HTHI.Minimum = 1;
			this.txt_STT_HTHI.Name = "txt_STT_HTHI";
			this.txt_STT_HTHI.Size = new global::System.Drawing.Size(89, 21);
			this.txt_STT_HTHI.TabIndex = 16;
			this.txt_STT_HTHI.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txt_STT_HTHI.Value = 1;
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(6, 101);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(94, 15);
			this.label2.TabIndex = 3;
			this.label2.Text = "Tên giường";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTEN.Location = new global::System.Drawing.Point(106, 97);
			this.txtTEN.Name = "txtTEN";
			this.txtTEN.Size = new global::System.Drawing.Size(511, 21);
			this.txtTEN.TabIndex = 5;
			this.lblmatiento.ForeColor = global::System.Drawing.Color.Red;
			this.lblmatiento.Location = new global::System.Drawing.Point(6, 48);
			this.lblmatiento.Name = "lblmatiento";
			this.lblmatiento.Size = new global::System.Drawing.Size(94, 15);
			this.lblmatiento.TabIndex = 1;
			this.lblmatiento.Text = "Mã giường";
			this.lblmatiento.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMa.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMa.Location = new global::System.Drawing.Point(106, 45);
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(100, 21);
			this.txtMa.TabIndex = 1;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(423, 513);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(111, 33);
			this.cmdExit.TabIndex = 24;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(307, 513);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(107, 33);
			this.cmdSave.TabIndex = 22;
			this.cmdSave.Text = "Lưu lại";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdThemMoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemMoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoi.Image");
			this.cmdThemMoi.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThemMoi.Location = new global::System.Drawing.Point(189, 513);
			this.cmdThemMoi.Name = "cmdThemMoi";
			this.cmdThemMoi.Size = new global::System.Drawing.Size(107, 33);
			this.cmdThemMoi.TabIndex = 23;
			this.cmdThemMoi.Text = "Thêm mới";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.editBox1.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.editBox1.Location = new global::System.Drawing.Point(528, 274);
			this.editBox1.Name = "editBox1";
			this.editBox1.Size = new global::System.Drawing.Size(89, 21);
			this.editBox1.TabIndex = 1634;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(408, 278);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(114, 15);
			this.label17.TabIndex = 1635;
			this.label17.Text = "Mã giá:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(780, 558);
			base.Controls.Add(this.cmdThemMoi);
			base.Controls.Add(this.grpControl);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Add_GiuongNoiTru";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin giường";
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQuanheGiuong).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040022D2 RID: 8914
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040022D3 RID: 8915
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x040022D4 RID: 8916
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040022D5 RID: 8917
		private global::Janus.Windows.GridEX.EditControls.EditBox txt_Mo_Ta;

		// Token: 0x040022D6 RID: 8918
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040022D7 RID: 8919
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txt_STT_HTHI;

		// Token: 0x040022D8 RID: 8920
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040022D9 RID: 8921
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTEN;

		// Token: 0x040022DA RID: 8922
		private global::System.Windows.Forms.Label lblmatiento;

		// Token: 0x040022DB RID: 8923
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMa;

		// Token: 0x040022DC RID: 8924
		private global::Janus.Windows.EditControls.UICheckBox chkTrangThai;

		// Token: 0x040022DD RID: 8925
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040022DE RID: 8926
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtID;

		// Token: 0x040022DF RID: 8927
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040022E0 RID: 8928
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaNoiTru;

		// Token: 0x040022E1 RID: 8929
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040022E2 RID: 8930
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040022E3 RID: 8931
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040022E4 RID: 8932
		private global::Janus.Windows.GridEX.GridEX grdQuanheGiuong;

		// Token: 0x040022E5 RID: 8933
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040022E6 RID: 8934
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txtSuChua;

		// Token: 0x040022E7 RID: 8935
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040022E8 RID: 8936
		private global::Janus.Windows.EditControls.UIButton cmdThemMoi;

		// Token: 0x040022E9 RID: 8937
		private global::Janus.Windows.EditControls.UICheckBox chkApDungGia;

		// Token: 0x040022EA RID: 8938
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040022EB RID: 8939
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTen_BHYT;

		// Token: 0x040022EC RID: 8940
		private global::System.Windows.Forms.LinkLabel cmdSaoChep;

		// Token: 0x040022ED RID: 8941
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040022EE RID: 8942
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDonvitinh;

		// Token: 0x040022EF RID: 8943
		private global::Janus.Windows.EditControls.UICheckBox chkAutoupdate;

		// Token: 0x040022F0 RID: 8944
		private global::System.Windows.Forms.Label lblSample;

		// Token: 0x040022F1 RID: 8945
		private global::System.Windows.Forms.Label lblSuffix;

		// Token: 0x040022F2 RID: 8946
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040022F3 RID: 8947
		private global::MaskedTextBox.MaskedTextBox txtCode2;

		// Token: 0x040022F4 RID: 8948
		private global::MaskedTextBox.MaskedTextBox txtCodefrom;

		// Token: 0x040022F5 RID: 8949
		private global::System.Windows.Forms.CheckBox chkcodefrom;

		// Token: 0x040022F6 RID: 8950
		private global::Janus.Windows.EditControls.UICheckBox chkthemmoilientuc;

		// Token: 0x040022F7 RID: 8951
		private global::Janus.Windows.EditControls.UICheckBox chktutuc;

		// Token: 0x040022F8 RID: 8952
		private global::MaskedTextBox.MaskedTextBox txtGiaBHYT;

		// Token: 0x040022F9 RID: 8953
		internal global::System.Windows.Forms.Label label13;

		// Token: 0x040022FA RID: 8954
		private global::MaskedTextBox.MaskedTextBox txtDongia;

		// Token: 0x040022FB RID: 8955
		private global::MaskedTextBox.MaskedTextBox txtPTDT;

		// Token: 0x040022FC RID: 8956
		private global::MaskedTextBox.MaskedTextBox txtPTTT;

		// Token: 0x040022FD RID: 8957
		internal global::System.Windows.Forms.Label label1;

		// Token: 0x040022FE RID: 8958
		internal global::System.Windows.Forms.Label label8;

		// Token: 0x040022FF RID: 8959
		internal global::System.Windows.Forms.Label label14;

		// Token: 0x04002300 RID: 8960
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002301 RID: 8961
		private global::MaskedTextBox.MaskedTextBox txtGiakhac;

		// Token: 0x04002302 RID: 8962
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x04002303 RID: 8963
		private global::Janus.Windows.EditControls.UICheckBox chkChungGia;

		// Token: 0x04002304 RID: 8964
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBuong;

		// Token: 0x04002305 RID: 8965
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMaBHYT;

		// Token: 0x04002306 RID: 8966
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04002307 RID: 8967
		internal global::System.Windows.Forms.Label label17;

		// Token: 0x04002308 RID: 8968
		internal global::Janus.Windows.GridEX.EditControls.EditBox editBox1;
	}
}
