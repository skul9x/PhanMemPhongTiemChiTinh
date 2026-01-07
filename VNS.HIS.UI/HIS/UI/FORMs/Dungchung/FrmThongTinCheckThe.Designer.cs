namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000071 RID: 113
	public partial class FrmThongTinCheckThe : global::System.Windows.Forms.Form
	{
		// Token: 0x060007B8 RID: 1976 RVA: 0x001081EC File Offset: 0x001063EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00108224 File Offset: 0x00106424
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Dungchung.FrmThongTinCheckThe));
			this.cmdChapNhan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdThoat = new global::Janus.Windows.EditControls.UIButton();
			this.txtmathe = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txthovaten = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtnoikcbbd = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtnamsinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtgioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtcoquanbh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.dtptungay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpdenngay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpdenngaymoi = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtptungaymoi = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtmathemoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpngaydu5nam = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtmakhuvuc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtdiachi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtsobhxh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.lblMessega = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.cmdChapNhan.Location = new global::System.Drawing.Point(143, 394);
			this.cmdChapNhan.Name = "cmdChapNhan";
			this.cmdChapNhan.Size = new global::System.Drawing.Size(107, 31);
			this.cmdChapNhan.TabIndex = 0;
			this.cmdChapNhan.Text = "Chấp nhận";
			this.cmdChapNhan.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdChapNhan.Click += new global::System.EventHandler(this.cmdChapNhan_Click);
			this.cmdThoat.Location = new global::System.Drawing.Point(258, 394);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(107, 31);
			this.cmdThoat.TabIndex = 1;
			this.cmdThoat.Text = "Thoát";
			this.cmdThoat.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.txtmathe.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtmathe.Location = new global::System.Drawing.Point(96, 178);
			this.txtmathe.Name = "txtmathe";
			this.txtmathe.ReadOnly = true;
			this.txtmathe.Size = new global::System.Drawing.Size(210, 26);
			this.txtmathe.TabIndex = 2;
			this.txtmathe.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label1.Location = new global::System.Drawing.Point(31, 181);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(62, 21);
			this.label1.TabIndex = 3;
			this.label1.Text = "Mã thẻ:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txthovaten.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txthovaten.Location = new global::System.Drawing.Point(96, 66);
			this.txthovaten.Name = "txthovaten";
			this.txthovaten.ReadOnly = true;
			this.txthovaten.Size = new global::System.Drawing.Size(210, 26);
			this.txthovaten.TabIndex = 4;
			this.txthovaten.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label2.Location = new global::System.Drawing.Point(15, 69);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(78, 21);
			this.label2.TabIndex = 5;
			this.label2.Text = "Họ và tên:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtnoikcbbd.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtnoikcbbd.Location = new global::System.Drawing.Point(399, 178);
			this.txtnoikcbbd.Name = "txtnoikcbbd";
			this.txtnoikcbbd.ReadOnly = true;
			this.txtnoikcbbd.Size = new global::System.Drawing.Size(73, 26);
			this.txtnoikcbbd.TabIndex = 6;
			this.txtnoikcbbd.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtnamsinh.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtnamsinh.Location = new global::System.Drawing.Point(316, 66);
			this.txtnamsinh.Name = "txtnamsinh";
			this.txtnamsinh.ReadOnly = true;
			this.txtnamsinh.Size = new global::System.Drawing.Size(73, 26);
			this.txtnamsinh.TabIndex = 7;
			this.txtnamsinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtgioitinh.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtgioitinh.Location = new global::System.Drawing.Point(399, 66);
			this.txtgioitinh.Name = "txtgioitinh";
			this.txtgioitinh.ReadOnly = true;
			this.txtgioitinh.Size = new global::System.Drawing.Size(73, 26);
			this.txtgioitinh.TabIndex = 8;
			this.txtgioitinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label3.Location = new global::System.Drawing.Point(315, 181);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(78, 21);
			this.label3.TabIndex = 9;
			this.label3.Text = "Mã ĐKKCB";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtcoquanbh.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtcoquanbh.Location = new global::System.Drawing.Point(96, 209);
			this.txtcoquanbh.Name = "txtcoquanbh";
			this.txtcoquanbh.ReadOnly = true;
			this.txtcoquanbh.Size = new global::System.Drawing.Size(376, 26);
			this.txtcoquanbh.TabIndex = 10;
			this.txtcoquanbh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label4.Location = new global::System.Drawing.Point(3, 213);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(90, 21);
			this.label4.TabIndex = 11;
			this.label4.Text = "Cơ quan BH:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label5.Location = new global::System.Drawing.Point(-3, 159);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(498, 17);
			this.label5.TabIndex = 12;
			this.label5.Text = "Thông tin thẻ cũ-------------------------------------------------------------------------";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label6.ForeColor = global::System.Drawing.Color.Blue;
			this.label6.Location = new global::System.Drawing.Point(-3, 303);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(498, 17);
			this.label6.TabIndex = 13;
			this.label6.Text = "Thông tin thẻ mới (nếu có) ------------------------------------------------------------";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.dtptungay.CustomFormat = "dd/MM/yyyy";
			this.dtptungay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtptungay.DropDownCalendar.FirstMonth = new global::System.DateTime(2015, 10, 1, 0, 0, 0, 0);
			this.dtptungay.DropDownCalendar.Name = "";
			this.dtptungay.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtptungay.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.dtptungay.Location = new global::System.Drawing.Point(96, 241);
			this.dtptungay.Name = "dtptungay";
			this.dtptungay.ReadOnly = true;
			this.dtptungay.ShowUpDown = true;
			this.dtptungay.Size = new global::System.Drawing.Size(127, 26);
			this.dtptungay.TabIndex = 14;
			this.dtptungay.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtpdenngay.CustomFormat = "dd/MM/yyyy";
			this.dtpdenngay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpdenngay.DropDownCalendar.FirstMonth = new global::System.DateTime(2015, 10, 1, 0, 0, 0, 0);
			this.dtpdenngay.DropDownCalendar.Name = "";
			this.dtpdenngay.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtpdenngay.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.dtpdenngay.Location = new global::System.Drawing.Point(345, 241);
			this.dtpdenngay.Name = "dtpdenngay";
			this.dtpdenngay.ReadOnly = true;
			this.dtpdenngay.ShowUpDown = true;
			this.dtpdenngay.Size = new global::System.Drawing.Size(127, 26);
			this.dtpdenngay.TabIndex = 15;
			this.dtpdenngay.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtpdenngaymoi.CustomFormat = "dd/MM/yyyy";
			this.dtpdenngaymoi.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpdenngaymoi.DropDownCalendar.FirstMonth = new global::System.DateTime(2015, 10, 1, 0, 0, 0, 0);
			this.dtpdenngaymoi.DropDownCalendar.Name = "";
			this.dtpdenngaymoi.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtpdenngaymoi.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.dtpdenngaymoi.ForeColor = global::System.Drawing.Color.Blue;
			this.dtpdenngaymoi.Location = new global::System.Drawing.Point(345, 354);
			this.dtpdenngaymoi.Name = "dtpdenngaymoi";
			this.dtpdenngaymoi.ReadOnly = true;
			this.dtpdenngaymoi.ShowUpDown = true;
			this.dtpdenngaymoi.Size = new global::System.Drawing.Size(127, 26);
			this.dtpdenngaymoi.TabIndex = 23;
			this.dtpdenngaymoi.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtptungaymoi.CustomFormat = "dd/MM/yyyy";
			this.dtptungaymoi.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtptungaymoi.DropDownCalendar.FirstMonth = new global::System.DateTime(2015, 10, 1, 0, 0, 0, 0);
			this.dtptungaymoi.DropDownCalendar.Name = "";
			this.dtptungaymoi.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtptungaymoi.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.dtptungaymoi.ForeColor = global::System.Drawing.Color.Blue;
			this.dtptungaymoi.Location = new global::System.Drawing.Point(96, 354);
			this.dtptungaymoi.Name = "dtptungaymoi";
			this.dtptungaymoi.ReadOnly = true;
			this.dtptungaymoi.ShowUpDown = true;
			this.dtptungaymoi.Size = new global::System.Drawing.Size(127, 26);
			this.dtptungaymoi.TabIndex = 22;
			this.dtptungaymoi.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.label8.ForeColor = global::System.Drawing.Color.Blue;
			this.label8.Location = new global::System.Drawing.Point(31, 326);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(62, 21);
			this.label8.TabIndex = 17;
			this.label8.Text = "Mã thẻ:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtmathemoi.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtmathemoi.ForeColor = global::System.Drawing.Color.Blue;
			this.txtmathemoi.Location = new global::System.Drawing.Point(96, 323);
			this.txtmathemoi.Name = "txtmathemoi";
			this.txtmathemoi.ReadOnly = true;
			this.txtmathemoi.Size = new global::System.Drawing.Size(376, 26);
			this.txtmathemoi.TabIndex = 16;
			this.txtmathemoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.dtpngaydu5nam.CustomFormat = "dd/MM/yyyy";
			this.dtpngaydu5nam.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpngaydu5nam.DropDownCalendar.FirstMonth = new global::System.DateTime(2015, 10, 1, 0, 0, 0, 0);
			this.dtpngaydu5nam.DropDownCalendar.Name = "";
			this.dtpngaydu5nam.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.dtpngaydu5nam.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.dtpngaydu5nam.Location = new global::System.Drawing.Point(345, 274);
			this.dtpngaydu5nam.Name = "dtpngaydu5nam";
			this.dtpngaydu5nam.ReadOnly = true;
			this.dtpngaydu5nam.ShowUpDown = true;
			this.dtpngaydu5nam.Size = new global::System.Drawing.Size(127, 26);
			this.dtpngaydu5nam.TabIndex = 24;
			this.dtpngaydu5nam.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.VS2005;
			this.txtmakhuvuc.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtmakhuvuc.Location = new global::System.Drawing.Point(96, 274);
			this.txtmakhuvuc.Name = "txtmakhuvuc";
			this.txtmakhuvuc.ReadOnly = true;
			this.txtmakhuvuc.Size = new global::System.Drawing.Size(127, 26);
			this.txtmakhuvuc.TabIndex = 25;
			this.txtmakhuvuc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtdiachi.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtdiachi.Location = new global::System.Drawing.Point(96, 98);
			this.txtdiachi.Name = "txtdiachi";
			this.txtdiachi.ReadOnly = true;
			this.txtdiachi.Size = new global::System.Drawing.Size(376, 26);
			this.txtdiachi.TabIndex = 26;
			this.txtdiachi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtsobhxh.Font = new global::System.Drawing.Font("Arial", 12f);
			this.txtsobhxh.Location = new global::System.Drawing.Point(96, 130);
			this.txtsobhxh.Name = "txtsobhxh";
			this.txtsobhxh.ReadOnly = true;
			this.txtsobhxh.Size = new global::System.Drawing.Size(210, 26);
			this.txtsobhxh.TabIndex = 27;
			this.txtsobhxh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label10.Location = new global::System.Drawing.Point(15, 103);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(78, 21);
			this.label10.TabIndex = 28;
			this.label10.Text = "Địa chỉ:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label11.Location = new global::System.Drawing.Point(15, 131);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(78, 21);
			this.label11.TabIndex = 29;
			this.label11.Text = "Số BHXH:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label12.Location = new global::System.Drawing.Point(24, 244);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(69, 21);
			this.label12.TabIndex = 30;
			this.label12.Text = "Giá trị từ:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label13.Location = new global::System.Drawing.Point(8, 277);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(85, 21);
			this.label13.TabIndex = 31;
			this.label13.Text = "Mã khu vực:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label14.Location = new global::System.Drawing.Point(263, 244);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(82, 21);
			this.label14.TabIndex = 32;
			this.label14.Text = "Giá trị đến:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label15.Location = new global::System.Drawing.Point(234, 277);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(109, 21);
			this.label15.TabIndex = 33;
			this.label15.Text = "Ngày đủ 5 năm:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label16.ForeColor = global::System.Drawing.Color.Blue;
			this.label16.Location = new global::System.Drawing.Point(24, 357);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(69, 21);
			this.label16.TabIndex = 34;
			this.label16.Text = "Giá trị từ:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label17.ForeColor = global::System.Drawing.Color.Blue;
			this.label17.Location = new global::System.Drawing.Point(259, 357);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(82, 21);
			this.label17.TabIndex = 35;
			this.label17.Text = "Giá trị đến:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblMessega.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic);
			this.lblMessega.ForeColor = global::System.Drawing.Color.Red;
			this.lblMessega.Location = new global::System.Drawing.Point(3, 5);
			this.lblMessega.Name = "lblMessega";
			this.lblMessega.Size = new global::System.Drawing.Size(512, 38);
			this.lblMessega.TabIndex = 36;
			this.lblMessega.Text = "lblMessega";
			this.lblMessega.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label9.Location = new global::System.Drawing.Point(-3, 42);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(511, 17);
			this.label9.TabIndex = 37;
			this.label9.Text = "Thông tin hành chính------------------------------------------------------------------";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(515, 448);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.label16);
			base.Controls.Add(this.label17);
			base.Controls.Add(this.label12);
			base.Controls.Add(this.label11);
			base.Controls.Add(this.label10);
			base.Controls.Add(this.txtsobhxh);
			base.Controls.Add(this.txtdiachi);
			base.Controls.Add(this.txtmakhuvuc);
			base.Controls.Add(this.dtpngaydu5nam);
			base.Controls.Add(this.dtpdenngaymoi);
			base.Controls.Add(this.dtptungaymoi);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.txtmathemoi);
			base.Controls.Add(this.dtpdenngay);
			base.Controls.Add(this.dtptungay);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.txtcoquanbh);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.txtgioitinh);
			base.Controls.Add(this.txtnamsinh);
			base.Controls.Add(this.txtnoikcbbd);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.txthovaten);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txtmathe);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdChapNhan);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label13);
			base.Controls.Add(this.label15);
			base.Controls.Add(this.label14);
			base.Controls.Add(this.lblMessega);
			this.Font = new global::System.Drawing.Font("Arial", 10f);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "FrmThongTinCheckThe";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thông tin thẻ BHYT";
			base.Load += new global::System.EventHandler(this.FrmThongTinCheckThe_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000E7C RID: 3708
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000E7D RID: 3709
		private global::Janus.Windows.EditControls.UIButton cmdChapNhan;

		// Token: 0x04000E7E RID: 3710
		private global::Janus.Windows.EditControls.UIButton cmdThoat;

		// Token: 0x04000E7F RID: 3711
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmathe;

		// Token: 0x04000E80 RID: 3712
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000E81 RID: 3713
		private global::Janus.Windows.GridEX.EditControls.EditBox txthovaten;

		// Token: 0x04000E82 RID: 3714
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000E83 RID: 3715
		private global::Janus.Windows.GridEX.EditControls.EditBox txtnoikcbbd;

		// Token: 0x04000E84 RID: 3716
		private global::Janus.Windows.GridEX.EditControls.EditBox txtnamsinh;

		// Token: 0x04000E85 RID: 3717
		private global::Janus.Windows.GridEX.EditControls.EditBox txtgioitinh;

		// Token: 0x04000E86 RID: 3718
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000E87 RID: 3719
		private global::Janus.Windows.GridEX.EditControls.EditBox txtcoquanbh;

		// Token: 0x04000E88 RID: 3720
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000E89 RID: 3721
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000E8A RID: 3722
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000E8B RID: 3723
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtptungay;

		// Token: 0x04000E8C RID: 3724
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpdenngay;

		// Token: 0x04000E8D RID: 3725
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpdenngaymoi;

		// Token: 0x04000E8E RID: 3726
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtptungaymoi;

		// Token: 0x04000E8F RID: 3727
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000E90 RID: 3728
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmathemoi;

		// Token: 0x04000E91 RID: 3729
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpngaydu5nam;

		// Token: 0x04000E92 RID: 3730
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmakhuvuc;

		// Token: 0x04000E93 RID: 3731
		private global::Janus.Windows.GridEX.EditControls.EditBox txtdiachi;

		// Token: 0x04000E94 RID: 3732
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsobhxh;

		// Token: 0x04000E95 RID: 3733
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000E96 RID: 3734
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000E97 RID: 3735
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04000E98 RID: 3736
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000E99 RID: 3737
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04000E9A RID: 3738
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04000E9B RID: 3739
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04000E9C RID: 3740
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04000E9D RID: 3741
		private global::System.Windows.Forms.Label lblMessega;

		// Token: 0x04000E9E RID: 3742
		private global::System.Windows.Forms.Label label9;
	}
}
