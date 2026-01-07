namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008B RID: 139
	public partial class frm_AddUpdateSoTon : global::System.Windows.Forms.Form
	{
		// Token: 0x060009CF RID: 2511 RVA: 0x0013D0C8 File Offset: 0x0013B2C8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0013D100 File Offset: 0x0013B300
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_AddUpdateSoTon));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtgiabhyt = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtphuthutt = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtphuthudt = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtttthau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtsodangky = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtsolo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtid_thuockho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.dtNgayHetHan = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtVAT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtSoLuong = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtGiaBan = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtGiaNhap = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTenThuoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtID_Thuoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.txtnhacungcap = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtKhonhap = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.txtKhonhap);
			this.uiGroupBox1.Controls.Add(this.txtnhacungcap);
			this.uiGroupBox1.Controls.Add(this.label16);
			this.uiGroupBox1.Controls.Add(this.txtgiabhyt);
			this.uiGroupBox1.Controls.Add(this.label14);
			this.uiGroupBox1.Controls.Add(this.label15);
			this.uiGroupBox1.Controls.Add(this.txtphuthutt);
			this.uiGroupBox1.Controls.Add(this.txtphuthudt);
			this.uiGroupBox1.Controls.Add(this.label13);
			this.uiGroupBox1.Controls.Add(this.txtttthau);
			this.uiGroupBox1.Controls.Add(this.label12);
			this.uiGroupBox1.Controls.Add(this.label11);
			this.uiGroupBox1.Controls.Add(this.txtsodangky);
			this.uiGroupBox1.Controls.Add(this.txtsolo);
			this.uiGroupBox1.Controls.Add(this.label10);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Controls.Add(this.txtid_thuockho);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.dtNgayHetHan);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.txtVAT);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.txtSoLuong);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtGiaBan);
			this.uiGroupBox1.Controls.Add(this.txtGiaNhap);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtTenThuoc);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtID_Thuoc);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(442, 320);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin số lượng tồn";
			this.label16.AutoSize = true;
			this.label16.Location = new global::System.Drawing.Point(206, 204);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(60, 15);
			this.label16.TabIndex = 31;
			this.label16.Text = "Giá BHYT";
			this.txtgiabhyt.Location = new global::System.Drawing.Point(278, 201);
			this.txtgiabhyt.Name = "txtgiabhyt";
			this.txtgiabhyt.Numeric = true;
			this.txtgiabhyt.Size = new global::System.Drawing.Size(134, 21);
			this.txtgiabhyt.TabIndex = 30;
			this.txtgiabhyt.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.label14.AutoSize = true;
			this.label14.Location = new global::System.Drawing.Point(6, 226);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(68, 15);
			this.label14.TabIndex = 29;
			this.label14.Text = "Phụ thu DT";
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(206, 229);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(66, 15);
			this.label15.TabIndex = 28;
			this.label15.Text = "Phụ thu TT";
			this.txtphuthutt.Location = new global::System.Drawing.Point(278, 226);
			this.txtphuthutt.Name = "txtphuthutt";
			this.txtphuthutt.Numeric = true;
			this.txtphuthutt.Size = new global::System.Drawing.Size(134, 21);
			this.txtphuthutt.TabIndex = 27;
			this.txtphuthutt.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtphuthudt.Location = new global::System.Drawing.Point(87, 226);
			this.txtphuthudt.Name = "txtphuthudt";
			this.txtphuthudt.Numeric = true;
			this.txtphuthudt.Size = new global::System.Drawing.Size(100, 21);
			this.txtphuthudt.TabIndex = 26;
			this.txtphuthudt.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.label13.AutoSize = true;
			this.label13.Location = new global::System.Drawing.Point(207, 284);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(48, 15);
			this.label13.TabIndex = 25;
			this.label13.Text = "TT thầu";
			this.txtttthau.Enabled = false;
			this.txtttthau.Location = new global::System.Drawing.Point(278, 281);
			this.txtttthau.Name = "txtttthau";
			this.txtttthau.Size = new global::System.Drawing.Size(134, 21);
			this.txtttthau.TabIndex = 24;
			this.label12.AutoSize = true;
			this.label12.Location = new global::System.Drawing.Point(207, 257);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(67, 15);
			this.label12.TabIndex = 23;
			this.label12.Text = "Số đăng ký";
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(206, 122);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(35, 15);
			this.label11.TabIndex = 22;
			this.label11.Text = "Số lô";
			this.txtsodangky.Enabled = false;
			this.txtsodangky.Location = new global::System.Drawing.Point(278, 254);
			this.txtsodangky.Name = "txtsodangky";
			this.txtsodangky.Size = new global::System.Drawing.Size(134, 21);
			this.txtsodangky.TabIndex = 21;
			this.txtsolo.Enabled = false;
			this.txtsolo.Location = new global::System.Drawing.Point(278, 119);
			this.txtsolo.Name = "txtsolo";
			this.txtsolo.Size = new global::System.Drawing.Size(134, 21);
			this.txtsolo.TabIndex = 20;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label10.Location = new global::System.Drawing.Point(3, 91);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(83, 19);
			this.label10.TabIndex = 19;
			this.label10.Text = "Nhà cung cấp";
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(193, 36);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(73, 15);
			this.label9.TabIndex = 17;
			this.label9.Text = "Id thuốc kho";
			this.txtid_thuockho.Enabled = false;
			this.txtid_thuockho.Location = new global::System.Drawing.Point(278, 33);
			this.txtid_thuockho.Name = "txtid_thuockho";
			this.txtid_thuockho.Size = new global::System.Drawing.Size(134, 21);
			this.txtid_thuockho.TabIndex = 16;
			this.txtid_thuockho.Visible = false;
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(6, 119);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(79, 15);
			this.label8.TabIndex = 15;
			this.label8.Text = "&Ngày hết hạn";
			this.dtNgayHetHan.CustomFormat = "dd/MM/yyyy";
			this.dtNgayHetHan.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayHetHan.DropDownCalendar.Name = "";
			this.dtNgayHetHan.Location = new global::System.Drawing.Point(87, 119);
			this.dtNgayHetHan.Name = "dtNgayHetHan";
			this.dtNgayHetHan.ShowUpDown = true;
			this.dtNgayHetHan.Size = new global::System.Drawing.Size(106, 21);
			this.dtNgayHetHan.TabIndex = 14;
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(9, 253);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(28, 15);
			this.label7.TabIndex = 13;
			this.label7.Text = "&VAT";
			this.txtVAT.Location = new global::System.Drawing.Point(87, 253);
			this.txtVAT.Name = "txtVAT";
			this.txtVAT.Numeric = true;
			this.txtVAT.Size = new global::System.Drawing.Size(100, 21);
			this.txtVAT.TabIndex = 12;
			this.txtVAT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(7, 179);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(56, 15);
			this.label6.TabIndex = 11;
			this.label6.Text = "&Số lượng";
			this.txtSoLuong.Location = new global::System.Drawing.Point(87, 177);
			this.txtSoLuong.Maximum = 90000000;
			this.txtSoLuong.Name = "txtSoLuong";
			this.txtSoLuong.Size = new global::System.Drawing.Size(100, 21);
			this.txtSoLuong.TabIndex = 10;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(6, 201);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(57, 15);
			this.label5.TabIndex = 9;
			this.label5.Text = "&Giá nhập";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(206, 180);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(50, 15);
			this.label4.TabIndex = 8;
			this.label4.Text = "&Giá bán";
			this.txtGiaBan.Location = new global::System.Drawing.Point(278, 177);
			this.txtGiaBan.Name = "txtGiaBan";
			this.txtGiaBan.Numeric = true;
			this.txtGiaBan.Size = new global::System.Drawing.Size(134, 21);
			this.txtGiaBan.TabIndex = 7;
			this.txtGiaBan.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtGiaNhap.Location = new global::System.Drawing.Point(87, 201);
			this.txtGiaNhap.Name = "txtGiaNhap";
			this.txtGiaNhap.Numeric = true;
			this.txtGiaNhap.Size = new global::System.Drawing.Size(100, 21);
			this.txtGiaNhap.TabIndex = 6;
			this.txtGiaNhap.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(4, 152);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(62, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "&Kho thuốc";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(4, 63);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(61, 15);
			this.label2.TabIndex = 3;
			this.label2.Text = "&Tên thuốc";
			this.txtTenThuoc.Location = new global::System.Drawing.Point(87, 61);
			this.txtTenThuoc.Name = "txtTenThuoc";
			this.txtTenThuoc.Size = new global::System.Drawing.Size(325, 21);
			this.txtTenThuoc.TabIndex = 2;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(4, 36);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(52, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "&ID thuốc";
			this.txtID_Thuoc.Enabled = false;
			this.txtID_Thuoc.Location = new global::System.Drawing.Point(87, 34);
			this.txtID_Thuoc.Name = "txtID_Thuoc";
			this.txtID_Thuoc.Size = new global::System.Drawing.Size(100, 21);
			this.txtID_Thuoc.TabIndex = 0;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Location = new global::System.Drawing.Point(210, 326);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(109, 32);
			this.cmdExit.TabIndex = 1;
			this.cmdExit.Text = "&Thoát Form";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Location = new global::System.Drawing.Point(94, 326);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(110, 32);
			this.cmdSave.TabIndex = 2;
			this.cmdSave.Text = "&Lưu lại";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.txtnhacungcap._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtnhacungcap._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtnhacungcap._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtnhacungcap.AddValues = true;
			this.txtnhacungcap.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtnhacungcap.AutoCompleteList");
			this.txtnhacungcap.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtnhacungcap.CaseSensitive = false;
			this.txtnhacungcap.CompareNoID = true;
			this.txtnhacungcap.DefaultCode = "-1";
			this.txtnhacungcap.DefaultID = "-1";
			this.txtnhacungcap.Drug_ID = null;
			this.txtnhacungcap.ExtraWidth = 0;
			this.txtnhacungcap.FillValueAfterSelect = false;
			this.txtnhacungcap.LOAI_DANHMUC = "NHACUNGCAP";
			this.txtnhacungcap.Location = new global::System.Drawing.Point(87, 88);
			this.txtnhacungcap.MaxHeight = 300;
			this.txtnhacungcap.MinTypedCharacters = 2;
			this.txtnhacungcap.MyCode = "-1";
			this.txtnhacungcap.MyID = "-1";
			this.txtnhacungcap.Name = "txtnhacungcap";
			this.txtnhacungcap.RaiseEvent = false;
			this.txtnhacungcap.RaiseEventEnter = false;
			this.txtnhacungcap.RaiseEventEnterWhenEmpty = false;
			this.txtnhacungcap.SelectedIndex = -1;
			this.txtnhacungcap.Size = new global::System.Drawing.Size(325, 21);
			this.txtnhacungcap.splitChar = '@';
			this.txtnhacungcap.splitCharIDAndCode = '#';
			this.txtnhacungcap.TabIndex = 32;
			this.txtnhacungcap.TakeCode = false;
			this.txtnhacungcap.txtMyCode = null;
			this.txtnhacungcap.txtMyCode_Edit = null;
			this.txtnhacungcap.txtMyID = null;
			this.txtnhacungcap.txtMyID_Edit = null;
			this.txtnhacungcap.txtMyName = null;
			this.txtnhacungcap.txtMyName_Edit = null;
			this.txtnhacungcap.txtNext = null;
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
			this.txtKhonhap.Location = new global::System.Drawing.Point(87, 149);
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
			this.txtKhonhap.Size = new global::System.Drawing.Size(324, 21);
			this.txtKhonhap.splitChar = '@';
			this.txtKhonhap.splitCharIDAndCode = '#';
			this.txtKhonhap.TabIndex = 33;
			this.txtKhonhap.TakeCode = false;
			this.txtKhonhap.txtMyCode = null;
			this.txtKhonhap.txtMyCode_Edit = null;
			this.txtKhonhap.txtMyID = null;
			this.txtKhonhap.txtMyID_Edit = null;
			this.txtKhonhap.txtMyName = null;
			this.txtKhonhap.txtMyName_Edit = null;
			this.txtKhonhap.txtNext = null;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(442, 370);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_AddUpdateSoTon";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cập nhập số lượng tồn";
			base.Load += new global::System.EventHandler(this.frm_AddUpdateSoTon_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040011B9 RID: 4537
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040011BA RID: 4538
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040011BB RID: 4539
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040011BC RID: 4540
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040011BD RID: 4541
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040011BE RID: 4542
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtID_Thuoc;

		// Token: 0x040011BF RID: 4543
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040011C0 RID: 4544
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtTenThuoc;

		// Token: 0x040011C1 RID: 4545
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040011C2 RID: 4546
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040011C3 RID: 4547
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040011C4 RID: 4548
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtGiaBan;

		// Token: 0x040011C5 RID: 4549
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtGiaNhap;

		// Token: 0x040011C6 RID: 4550
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040011C7 RID: 4551
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040011C8 RID: 4552
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtVAT;

		// Token: 0x040011C9 RID: 4553
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040011CA RID: 4554
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayHetHan;

		// Token: 0x040011CB RID: 4555
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040011CC RID: 4556
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtid_thuockho;

		// Token: 0x040011CD RID: 4557
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040011CE RID: 4558
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040011CF RID: 4559
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtsodangky;

		// Token: 0x040011D0 RID: 4560
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtsolo;

		// Token: 0x040011D1 RID: 4561
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040011D2 RID: 4562
		private global::System.Windows.Forms.Label label13;

		// Token: 0x040011D3 RID: 4563
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtttthau;

		// Token: 0x040011D4 RID: 4564
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040011D5 RID: 4565
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtgiabhyt;

		// Token: 0x040011D6 RID: 4566
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040011D7 RID: 4567
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040011D8 RID: 4568
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtphuthutt;

		// Token: 0x040011D9 RID: 4569
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtphuthudt;

		// Token: 0x040011DA RID: 4570
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txtSoLuong;

		// Token: 0x040011DB RID: 4571
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtnhacungcap;

		// Token: 0x040011DC RID: 4572
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhonhap;
	}
}
