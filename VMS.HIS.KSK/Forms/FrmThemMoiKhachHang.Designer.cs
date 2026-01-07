namespace VMS.HIS.KSK.Forms
{
	// Token: 0x02000009 RID: 9
	public partial class FrmThemMoiKhachHang : global::System.Windows.Forms.Form
	{
		// Token: 0x06000062 RID: 98 RVA: 0x0000C52C File Offset: 0x0000A72C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000C564 File Offset: 0x0000A764
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KSK.Forms.FrmThemMoiKhachHang));
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.dtpNgayHopDong = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdNew = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.chkTrangThai = new global::System.Windows.Forms.CheckBox();
			this.txtStthienThi = new global::System.Windows.Forms.NumericUpDown();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtSohopDong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaSoThue = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtNguoiDaiDien = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtSoDienThoai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtTenKhachHang = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaKhachHang = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtIdKhachHang = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.chkThemMoiLienTuc = new global::System.Windows.Forms.CheckBox();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txtStthienThi).BeginInit();
			base.SuspendLayout();
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 325);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Padding = new global::System.Windows.Forms.Padding(1, 0, 16, 0);
			this.statusStrip1.Size = new global::System.Drawing.Size(589, 22);
			this.statusStrip1.TabIndex = 0;
			this.statusStrip1.Text = "statusStrip1";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			this.splitContainer1.Panel2.Controls.Add(this.lblMessage);
			this.splitContainer1.Panel2.Controls.Add(this.chkThemMoiLienTuc);
			this.splitContainer1.Panel2.Controls.Add(this.dtpNgayHopDong);
			this.splitContainer1.Panel2.Controls.Add(this.cmdNew);
			this.splitContainer1.Panel2.Controls.Add(this.cmdSave);
			this.splitContainer1.Panel2.Controls.Add(this.cmdExit);
			this.splitContainer1.Panel2.Controls.Add(this.chkTrangThai);
			this.splitContainer1.Panel2.Controls.Add(this.txtStthienThi);
			this.splitContainer1.Panel2.Controls.Add(this.label10);
			this.splitContainer1.Panel2.Controls.Add(this.txtSohopDong);
			this.splitContainer1.Panel2.Controls.Add(this.txtMaSoThue);
			this.splitContainer1.Panel2.Controls.Add(this.txtNguoiDaiDien);
			this.splitContainer1.Panel2.Controls.Add(this.label7);
			this.splitContainer1.Panel2.Controls.Add(this.txtSoDienThoai);
			this.splitContainer1.Panel2.Controls.Add(this.label6);
			this.splitContainer1.Panel2.Controls.Add(this.txtDiaChi);
			this.splitContainer1.Panel2.Controls.Add(this.label5);
			this.splitContainer1.Panel2.Controls.Add(this.txtTenKhachHang);
			this.splitContainer1.Panel2.Controls.Add(this.txtMaKhachHang);
			this.splitContainer1.Panel2.Controls.Add(this.label4);
			this.splitContainer1.Panel2.Controls.Add(this.label3);
			this.splitContainer1.Panel2.Controls.Add(this.label2);
			this.splitContainer1.Panel2.Controls.Add(this.txtIdKhachHang);
			this.splitContainer1.Panel2.Controls.Add(this.label8);
			this.splitContainer1.Panel2.Controls.Add(this.label9);
			this.splitContainer1.Panel2.Controls.Add(this.label11);
			this.splitContainer1.Size = new global::System.Drawing.Size(589, 325);
			this.splitContainer1.SplitterDistance = 35;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 0;
			this.dtpNgayHopDong.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayHopDong.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayHopDong.DropDownCalendar.Name = "";
			this.dtpNgayHopDong.Location = new global::System.Drawing.Point(105, 154);
			this.dtpNgayHopDong.Name = "dtpNgayHopDong";
			this.dtpNgayHopDong.ShowUpDown = true;
			this.dtpNgayHopDong.Size = new global::System.Drawing.Size(163, 22);
			this.dtpNgayHopDong.TabIndex = 58;
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)resources.GetObject("cmdNew.Image");
			this.cmdNew.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdNew.Location = new global::System.Drawing.Point(71, 236);
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(138, 35);
			this.cmdNew.TabIndex = 57;
			this.cmdNew.Text = "Thêm mới";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)resources.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(216, 236);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(138, 35);
			this.cmdSave.TabIndex = 10;
			this.cmdSave.Text = "Ghi (Ctrl+S)";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)resources.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(361, 236);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(138, 35);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.chkTrangThai.AutoSize = true;
			this.chkTrangThai.Checked = true;
			this.chkTrangThai.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTrangThai.Location = new global::System.Drawing.Point(105, 184);
			this.chkTrangThai.Name = "chkTrangThai";
			this.chkTrangThai.Size = new global::System.Drawing.Size(68, 18);
			this.chkTrangThai.TabIndex = 8;
			this.chkTrangThai.TabStop = false;
			this.chkTrangThai.Text = "Hiển thị";
			this.chkTrangThai.UseVisualStyleBackColor = true;
			this.txtStthienThi.Location = new global::System.Drawing.Point(362, 155);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.txtStthienThi;
			int[] array = new int[4];
			array[0] = 10000;
			numericUpDown.Maximum = new decimal(array);
			this.txtStthienThi.Name = "txtStthienThi";
			this.txtStthienThi.Size = new global::System.Drawing.Size(67, 22);
			this.txtStthienThi.TabIndex = 9;
			this.txtStthienThi.TabStop = false;
			this.txtStthienThi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(322, 158);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(34, 14);
			this.label10.TabIndex = 53;
			this.label10.Text = "STT:";
			this.txtSohopDong.Location = new global::System.Drawing.Point(362, 128);
			this.txtSohopDong.Name = "txtSohopDong";
			this.txtSohopDong.Size = new global::System.Drawing.Size(194, 22);
			this.txtSohopDong.TabIndex = 7;
			this.txtMaSoThue.Location = new global::System.Drawing.Point(105, 128);
			this.txtMaSoThue.Name = "txtMaSoThue";
			this.txtMaSoThue.Size = new global::System.Drawing.Size(163, 22);
			this.txtMaSoThue.TabIndex = 6;
			this.txtNguoiDaiDien.Location = new global::System.Drawing.Point(362, 100);
			this.txtNguoiDaiDien.Name = "txtNguoiDaiDien";
			this.txtNguoiDaiDien.Size = new global::System.Drawing.Size(194, 22);
			this.txtNguoiDaiDien.TabIndex = 5;
			this.label7.Location = new global::System.Drawing.Point(274, 104);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(101, 19);
			this.label7.TabIndex = 10;
			this.label7.Text = "Người đại diện:";
			this.txtSoDienThoai.Location = new global::System.Drawing.Point(105, 100);
			this.txtSoDienThoai.Name = "txtSoDienThoai";
			this.txtSoDienThoai.Size = new global::System.Drawing.Size(163, 22);
			this.txtSoDienThoai.TabIndex = 4;
			this.label6.Location = new global::System.Drawing.Point(23, 104);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(87, 19);
			this.label6.TabIndex = 8;
			this.label6.Text = "Số điện thoại:";
			this.txtDiaChi.Location = new global::System.Drawing.Point(105, 72);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.Size = new global::System.Drawing.Size(451, 22);
			this.txtDiaChi.TabIndex = 3;
			this.label5.Location = new global::System.Drawing.Point(61, 74);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(48, 19);
			this.label5.TabIndex = 6;
			this.label5.Text = "Địa chỉ:";
			this.txtTenKhachHang.Location = new global::System.Drawing.Point(105, 44);
			this.txtTenKhachHang.Name = "txtTenKhachHang";
			this.txtTenKhachHang.Size = new global::System.Drawing.Size(451, 22);
			this.txtTenKhachHang.TabIndex = 2;
			this.txtMaKhachHang.Location = new global::System.Drawing.Point(362, 16);
			this.txtMaKhachHang.Name = "txtMaKhachHang";
			this.txtMaKhachHang.Size = new global::System.Drawing.Size(194, 22);
			this.txtMaKhachHang.TabIndex = 0;
			this.label4.Location = new global::System.Drawing.Point(6, 46);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(103, 19);
			this.label4.TabIndex = 3;
			this.label4.Text = "Tên khách hàng:";
			this.label3.Location = new global::System.Drawing.Point(269, 19);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(101, 19);
			this.label3.TabIndex = 2;
			this.label3.Text = "Mã khách hàng:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(24, 20);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(22, 14);
			this.label2.TabIndex = 1;
			this.label2.Text = "Id ";
			this.txtIdKhachHang.Enabled = false;
			this.txtIdKhachHang.Location = new global::System.Drawing.Point(105, 16);
			this.txtIdKhachHang.Name = "txtIdKhachHang";
			this.txtIdKhachHang.ReadOnly = true;
			this.txtIdKhachHang.Size = new global::System.Drawing.Size(163, 22);
			this.txtIdKhachHang.TabIndex = 0;
			this.label8.Location = new global::System.Drawing.Point(34, 132);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(79, 19);
			this.label8.TabIndex = 14;
			this.label8.Text = "Mã số thuế:";
			this.label9.Location = new global::System.Drawing.Point(282, 132);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(101, 19);
			this.label9.TabIndex = 15;
			this.label9.Text = "Số hợp đồng:";
			this.label11.Location = new global::System.Drawing.Point(11, 157);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(103, 19);
			this.label11.TabIndex = 59;
			this.label11.Text = "Ngày hợp đồng:";
			this.chkThemMoiLienTuc.AutoSize = true;
			this.chkThemMoiLienTuc.Checked = true;
			this.chkThemMoiLienTuc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkThemMoiLienTuc.Location = new global::System.Drawing.Point(361, 184);
			this.chkThemMoiLienTuc.Name = "chkThemMoiLienTuc";
			this.chkThemMoiLienTuc.Size = new global::System.Drawing.Size(125, 18);
			this.chkThemMoiLienTuc.TabIndex = 60;
			this.chkThemMoiLienTuc.TabStop = false;
			this.chkThemMoiLienTuc.Text = "Thêm mới liên tục";
			this.chkThemMoiLienTuc.UseVisualStyleBackColor = true;
			this.lblMessage.Font = new global::System.Drawing.Font("Tahoma", 11f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.ForeColor = global::System.Drawing.Color.MediumBlue;
			this.lblMessage.Location = new global::System.Drawing.Point(3, 208);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(574, 19);
			this.lblMessage.TabIndex = 61;
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new global::System.Drawing.Font("Tahoma", 18f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(589, 35);
			this.label1.TabIndex = 1;
			this.label1.Text = "THÔNG TIN KHÁCH HÀNG";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 14f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(589, 347);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.statusStrip1);
			this.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmThemMoiKhachHang";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thông tin khách hàng";
			base.Load += new global::System.EventHandler(this.FrmThemMoiKhachHang_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.FrmThemMoiKhachHang_KeyDown);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.Panel2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.txtStthienThi).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000080 RID: 128
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000081 RID: 129
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04000082 RID: 130
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000083 RID: 131
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNguoiDaiDien;

		// Token: 0x04000084 RID: 132
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000085 RID: 133
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoDienThoai;

		// Token: 0x04000086 RID: 134
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000087 RID: 135
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04000088 RID: 136
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000089 RID: 137
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenKhachHang;

		// Token: 0x0400008A RID: 138
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaKhachHang;

		// Token: 0x0400008B RID: 139
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400008C RID: 140
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400008D RID: 141
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400008E RID: 142
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSohopDong;

		// Token: 0x0400008F RID: 143
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaSoThue;

		// Token: 0x04000090 RID: 144
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000091 RID: 145
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04000092 RID: 146
		private global::System.Windows.Forms.NumericUpDown txtStthienThi;

		// Token: 0x04000093 RID: 147
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000094 RID: 148
		private global::System.Windows.Forms.CheckBox chkTrangThai;

		// Token: 0x04000095 RID: 149
		private global::Janus.Windows.EditControls.UIButton cmdNew;

		// Token: 0x04000096 RID: 150
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000097 RID: 151
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000098 RID: 152
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayHopDong;

		// Token: 0x04000099 RID: 153
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400009A RID: 154
		public global::Janus.Windows.GridEX.EditControls.EditBox txtIdKhachHang;

		// Token: 0x0400009B RID: 155
		private global::System.Windows.Forms.CheckBox chkThemMoiLienTuc;

		// Token: 0x0400009C RID: 156
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x0400009D RID: 157
		private global::System.Windows.Forms.Label label1;
	}
}
