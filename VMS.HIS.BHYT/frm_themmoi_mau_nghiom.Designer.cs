namespace VMS.HIS.BHYT
{
	// Token: 0x0200000B RID: 11
	public partial class frm_themmoi_mau_nghiom : global::System.Windows.Forms.Form
	{
		// Token: 0x06000072 RID: 114 RVA: 0x000158DC File Offset: 0x00013ADC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00015914 File Offset: 0x00013B14
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.BHYT.frm_themmoi_mau_nghiom));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.cmdGhi = new global::System.Windows.Forms.Button();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSoQuyen = new global::System.Windows.Forms.TextBox();
			this.txtNguoi_Sua = new global::System.Windows.Forms.TextBox();
			this.txtNguoi_Tao = new global::System.Windows.Forms.TextBox();
			this.txtNgay_Sua = new global::System.Windows.Forms.TextBox();
			this.txtNgay_Tao = new global::System.Windows.Forms.TextBox();
			this.cboTrang_Thai = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtpHetHieuLuc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpHieuLuc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtSerie_Cuoi = new global::System.Windows.Forms.TextBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtmau = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtSerie_Dau = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.lblintOrder = new global::System.Windows.Forms.Label();
			this.txtKi_Hieu = new global::System.Windows.Forms.TextBox();
			this.lblDepartment_Name = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.cmdThoat.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdThoat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdThoat.Location = new global::System.Drawing.Point(286, 214);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(116, 31);
			this.cmdThoat.TabIndex = 2;
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.cmdGhi.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdGhi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGhi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGhi.Image");
			this.cmdGhi.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdGhi.Location = new global::System.Drawing.Point(127, 213);
			this.cmdGhi.Name = "cmdGhi";
			this.cmdGhi.Size = new global::System.Drawing.Size(150, 31);
			this.cmdGhi.TabIndex = 1;
			this.cmdGhi.Text = "Lưu(Ctrl+S)";
			this.cmdGhi.UseVisualStyleBackColor = true;
			this.cmdGhi.Click += new global::System.EventHandler(this.cmdGhi_Click);
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtSoQuyen);
			this.uiGroupBox1.Controls.Add(this.txtNguoi_Sua);
			this.uiGroupBox1.Controls.Add(this.txtNguoi_Tao);
			this.uiGroupBox1.Controls.Add(this.txtNgay_Sua);
			this.uiGroupBox1.Controls.Add(this.txtNgay_Tao);
			this.uiGroupBox1.Controls.Add(this.cboTrang_Thai);
			this.uiGroupBox1.Controls.Add(this.dtpHetHieuLuc);
			this.uiGroupBox1.Controls.Add(this.dtpHieuLuc);
			this.uiGroupBox1.Controls.Add(this.txtSerie_Cuoi);
			this.uiGroupBox1.Controls.Add(this.label11);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Controls.Add(this.label10);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.txtmau);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtSerie_Dau);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.lblintOrder);
			this.uiGroupBox1.Controls.Add(this.txtKi_Hieu);
			this.uiGroupBox1.Controls.Add(this.lblDepartment_Name);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(526, 203);
			this.uiGroupBox1.TabIndex = 0;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(16, 91);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(68, 16);
			this.label2.TabIndex = 81;
			this.label2.Text = "Số quyển";
			this.txtSoQuyen.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.txtSoQuyen.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoQuyen.Location = new global::System.Drawing.Point(117, 88);
			this.txtSoQuyen.MaxLength = 99999;
			this.txtSoQuyen.Name = "txtSoQuyen";
			this.txtSoQuyen.Size = new global::System.Drawing.Size(139, 20);
			this.txtSoQuyen.TabIndex = 80;
			this.txtSoQuyen.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtNguoi_Sua.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoi_Sua.Location = new global::System.Drawing.Point(368, 162);
			this.txtNguoi_Sua.Name = "txtNguoi_Sua";
			this.txtNguoi_Sua.ReadOnly = true;
			this.txtNguoi_Sua.Size = new global::System.Drawing.Size(139, 21);
			this.txtNguoi_Sua.TabIndex = 79;
			this.txtNguoi_Sua.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtNguoi_Tao.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoi_Tao.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoi_Tao.Location = new global::System.Drawing.Point(117, 163);
			this.txtNguoi_Tao.Name = "txtNguoi_Tao";
			this.txtNguoi_Tao.ReadOnly = true;
			this.txtNguoi_Tao.Size = new global::System.Drawing.Size(139, 21);
			this.txtNguoi_Tao.TabIndex = 78;
			this.txtNguoi_Tao.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtNgay_Sua.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgay_Sua.Location = new global::System.Drawing.Point(368, 137);
			this.txtNgay_Sua.Name = "txtNgay_Sua";
			this.txtNgay_Sua.ReadOnly = true;
			this.txtNgay_Sua.Size = new global::System.Drawing.Size(139, 21);
			this.txtNgay_Sua.TabIndex = 77;
			this.txtNgay_Sua.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtNgay_Tao.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNgay_Tao.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgay_Tao.Location = new global::System.Drawing.Point(117, 138);
			this.txtNgay_Tao.Name = "txtNgay_Tao";
			this.txtNgay_Tao.ReadOnly = true;
			this.txtNgay_Tao.Size = new global::System.Drawing.Size(139, 21);
			this.txtNgay_Tao.TabIndex = 76;
			this.txtNgay_Tao.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Chưa sử dụng";
			uicomboBoxItem.Value = 0;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Đang sử dụng";
			uicomboBoxItem2.Value = 1;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Dừng sử dụng";
			uicomboBoxItem3.Value = 2;
			this.cboTrang_Thai.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboTrang_Thai.Location = new global::System.Drawing.Point(368, 42);
			this.cboTrang_Thai.Name = "cboTrang_Thai";
			this.cboTrang_Thai.Size = new global::System.Drawing.Size(139, 20);
			this.cboTrang_Thai.TabIndex = 10;
			this.dtpHetHieuLuc.DropDownCalendar.Name = "";
			this.dtpHetHieuLuc.Location = new global::System.Drawing.Point(368, 90);
			this.dtpHetHieuLuc.Name = "dtpHetHieuLuc";
			this.dtpHetHieuLuc.Size = new global::System.Drawing.Size(139, 20);
			this.dtpHetHieuLuc.TabIndex = 5;
			this.dtpHetHieuLuc.Value = new global::System.DateTime(2013, 8, 20, 13, 14, 18, 0);
			this.dtpHetHieuLuc.ValueChanged += new global::System.EventHandler(this.dtpHetHieuLuc_ValueChanged);
			this.dtpHieuLuc.DropDownCalendar.Name = "";
			this.dtpHieuLuc.Location = new global::System.Drawing.Point(368, 66);
			this.dtpHieuLuc.Name = "dtpHieuLuc";
			this.dtpHieuLuc.Size = new global::System.Drawing.Size(139, 20);
			this.dtpHieuLuc.TabIndex = 4;
			this.dtpHieuLuc.Value = new global::System.DateTime(2013, 8, 20, 13, 14, 18, 0);
			this.dtpHieuLuc.ValueChanged += new global::System.EventHandler(this.dtpHieuLuc_ValueChanged);
			this.txtSerie_Cuoi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSerie_Cuoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie_Cuoi.Location = new global::System.Drawing.Point(368, 113);
			this.txtSerie_Cuoi.Name = "txtSerie_Cuoi";
			this.txtSerie_Cuoi.Size = new global::System.Drawing.Size(139, 21);
			this.txtSerie_Cuoi.TabIndex = 3;
			this.txtSerie_Cuoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSerie_Cuoi.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txtSerie_Cuoi_KeyPress);
			this.label11.AutoSize = true;
			this.label11.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(281, 165);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(74, 16);
			this.label11.TabIndex = 73;
			this.label11.Text = "Người sửa";
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(281, 140);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(68, 16);
			this.label8.TabIndex = 72;
			this.label8.Text = "Ngày sửa";
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(16, 166);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(70, 16);
			this.label9.TabIndex = 71;
			this.label9.Text = "Người tạo";
			this.label10.AutoSize = true;
			this.label10.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(16, 141);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(64, 16);
			this.label10.TabIndex = 70;
			this.label10.Text = "Ngày tạo";
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(281, 45);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(72, 16);
			this.label6.TabIndex = 65;
			this.label6.Text = "Trạng thái";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(16, 45);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(78, 16);
			this.label5.TabIndex = 64;
			this.label5.Text = "Mẫu quyển";
			this.txtmau.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.txtmau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmau.Location = new global::System.Drawing.Point(117, 42);
			this.txtmau.Name = "txtmau";
			this.txtmau.Size = new global::System.Drawing.Size(139, 20);
			this.txtmau.TabIndex = 0;
			this.txtmau.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(16, 114);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(69, 16);
			this.label4.TabIndex = 63;
			this.label4.Text = "Serie đầu";
			this.txtSerie_Dau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSerie_Dau.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie_Dau.Location = new global::System.Drawing.Point(117, 111);
			this.txtSerie_Dau.Name = "txtSerie_Dau";
			this.txtSerie_Dau.Size = new global::System.Drawing.Size(139, 21);
			this.txtSerie_Dau.TabIndex = 2;
			this.txtSerie_Dau.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSerie_Dau.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txtSerie_Dau_KeyPress);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(281, 93);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(83, 16);
			this.label3.TabIndex = 62;
			this.label3.Text = "Hết hiệu lực";
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(281, 69);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(59, 16);
			this.label1.TabIndex = 61;
			this.label1.Text = "Hiệu lực";
			this.lblintOrder.AutoSize = true;
			this.lblintOrder.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblintOrder.Location = new global::System.Drawing.Point(281, 116);
			this.lblintOrder.Name = "lblintOrder";
			this.lblintOrder.Size = new global::System.Drawing.Size(71, 16);
			this.lblintOrder.TabIndex = 54;
			this.lblintOrder.Text = "Serie cuối";
			this.txtKi_Hieu.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.txtKi_Hieu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKi_Hieu.Location = new global::System.Drawing.Point(117, 65);
			this.txtKi_Hieu.MaxLength = 99999;
			this.txtKi_Hieu.Name = "txtKi_Hieu";
			this.txtKi_Hieu.Size = new global::System.Drawing.Size(139, 20);
			this.txtKi_Hieu.TabIndex = 1;
			this.txtKi_Hieu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblDepartment_Name.AutoSize = true;
			this.lblDepartment_Name.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDepartment_Name.Location = new global::System.Drawing.Point(16, 68);
			this.lblDepartment_Name.Name = "lblDepartment_Name";
			this.lblDepartment_Name.Size = new global::System.Drawing.Size(52, 16);
			this.lblDepartment_Name.TabIndex = 48;
			this.lblDepartment_Name.Text = "Kí hiệu";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(526, 253);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdGhi);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_mau_nghiom";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "THÔNG TIN MẪU NGHỈ ỐM";
			base.Load += new global::System.EventHandler(this.frm_themmoi_mau_nghiom_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_mau_nghiom_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040000B3 RID: 179
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000B4 RID: 180
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x040000B5 RID: 181
		private global::System.Windows.Forms.Button cmdGhi;

		// Token: 0x040000B6 RID: 182
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040000B7 RID: 183
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x040000B8 RID: 184
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x040000B9 RID: 185
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040000BA RID: 186
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040000BB RID: 187
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040000BC RID: 188
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040000BD RID: 189
		private global::System.Windows.Forms.TextBox txtSerie_Dau;

		// Token: 0x040000BE RID: 190
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000BF RID: 191
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000C0 RID: 192
		private global::System.Windows.Forms.Label lblintOrder;

		// Token: 0x040000C1 RID: 193
		private global::System.Windows.Forms.Label lblDepartment_Name;

		// Token: 0x040000C2 RID: 194
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpHetHieuLuc;

		// Token: 0x040000C3 RID: 195
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpHieuLuc;

		// Token: 0x040000C4 RID: 196
		private global::System.Windows.Forms.TextBox txtSerie_Cuoi;

		// Token: 0x040000C5 RID: 197
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040000C6 RID: 198
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040000C7 RID: 199
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040000C8 RID: 200
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040000C9 RID: 201
		private global::Janus.Windows.EditControls.UIComboBox cboTrang_Thai;

		// Token: 0x040000CA RID: 202
		public global::System.Windows.Forms.TextBox txtmau;

		// Token: 0x040000CB RID: 203
		public global::System.Windows.Forms.TextBox txtKi_Hieu;

		// Token: 0x040000CC RID: 204
		private global::System.Windows.Forms.TextBox txtNgay_Sua;

		// Token: 0x040000CD RID: 205
		private global::System.Windows.Forms.TextBox txtNgay_Tao;

		// Token: 0x040000CE RID: 206
		private global::System.Windows.Forms.TextBox txtNguoi_Sua;

		// Token: 0x040000CF RID: 207
		private global::System.Windows.Forms.TextBox txtNguoi_Tao;

		// Token: 0x040000D0 RID: 208
		public global::System.Windows.Forms.TextBox txtSoQuyen;

		// Token: 0x040000D1 RID: 209
		private global::System.Windows.Forms.Label label2;
	}
}
