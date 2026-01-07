namespace VMS.HIS.BHYT
{
	// Token: 0x02000009 RID: 9
	public partial class frm_capphat_nghiom : global::System.Windows.Forms.Form
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00012920 File Offset: 0x00010B20
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00012958 File Offset: 0x00010B58
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.BHYT.frm_capphat_nghiom));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.cmdGhi = new global::System.Windows.Forms.Button();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtSoQuyen = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.lblSerieCuoi = new global::System.Windows.Forms.Label();
			this.lblSerieDau = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtSerie_HienTai = new global::System.Windows.Forms.TextBox();
			this.cboTrang_Thai = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtSerie_Cuoi = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtMau_HD = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtSerie_Dau = new global::System.Windows.Forms.TextBox();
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
			this.cmdThoat.Location = new global::System.Drawing.Point(267, 254);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(131, 31);
			this.cmdThoat.TabIndex = 9;
			this.cmdThoat.Text = "&Thoát(Esc)";
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.cmdGhi.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdGhi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGhi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGhi.Image");
			this.cmdGhi.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdGhi.Location = new global::System.Drawing.Point(132, 254);
			this.cmdGhi.Name = "cmdGhi";
			this.cmdGhi.Size = new global::System.Drawing.Size(131, 31);
			this.cmdGhi.TabIndex = 8;
			this.cmdGhi.Text = "&Lưu(Ctrl+S)";
			this.cmdGhi.UseVisualStyleBackColor = true;
			this.cmdGhi.Click += new global::System.EventHandler(this.cmdGhi_Click);
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.txtSoQuyen);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.lblSerieCuoi);
			this.uiGroupBox1.Controls.Add(this.lblSerieDau);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtSerie_HienTai);
			this.uiGroupBox1.Controls.Add(this.cboTrang_Thai);
			this.uiGroupBox1.Controls.Add(this.txtSerie_Cuoi);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.txtMau_HD);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtSerie_Dau);
			this.uiGroupBox1.Controls.Add(this.lblintOrder);
			this.uiGroupBox1.Controls.Add(this.txtKi_Hieu);
			this.uiGroupBox1.Controls.Add(this.lblDepartment_Name);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(497, 248);
			this.uiGroupBox1.TabIndex = 0;
			this.label8.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Red;
			this.label8.Location = new global::System.Drawing.Point(395, 165);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(102, 21);
			this.label8.TabIndex = 89;
			this.label8.Text = "(*)";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtSoQuyen.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtSoQuyen.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoQuyen.Location = new global::System.Drawing.Point(148, 83);
			this.txtSoQuyen.MaxLength = 99999;
			this.txtSoQuyen.Name = "txtSoQuyen";
			this.txtSoQuyen.ReadOnly = true;
			this.txtSoQuyen.Size = new global::System.Drawing.Size(241, 22);
			this.txtSoQuyen.TabIndex = 2;
			this.txtSoQuyen.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(47, 84);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(71, 16);
			this.label3.TabIndex = 86;
			this.label3.Text = "Số Quyển";
			this.lblSerieCuoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblSerieCuoi.ForeColor = global::System.Drawing.Color.Red;
			this.lblSerieCuoi.Location = new global::System.Drawing.Point(395, 138);
			this.lblSerieCuoi.Name = "lblSerieCuoi";
			this.lblSerieCuoi.Size = new global::System.Drawing.Size(102, 21);
			this.lblSerieCuoi.TabIndex = 85;
			this.lblSerieCuoi.Text = "(*)";
			this.lblSerieCuoi.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblSerieDau.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblSerieDau.ForeColor = global::System.Drawing.Color.Red;
			this.lblSerieDau.Location = new global::System.Drawing.Point(395, 111);
			this.lblSerieDau.Name = "lblSerieDau";
			this.lblSerieDau.Size = new global::System.Drawing.Size(102, 21);
			this.lblSerieDau.TabIndex = 84;
			this.lblSerieDau.Text = "(*)";
			this.lblSerieDau.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(47, 166);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(91, 16);
			this.label1.TabIndex = 83;
			this.label1.Text = "Serie hiện tại";
			this.txtSerie_HienTai.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSerie_HienTai.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie_HienTai.Location = new global::System.Drawing.Point(148, 164);
			this.txtSerie_HienTai.Name = "txtSerie_HienTai";
			this.txtSerie_HienTai.Size = new global::System.Drawing.Size(241, 21);
			this.txtSerie_HienTai.TabIndex = 6;
			this.txtSerie_HienTai.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Mới";
			uicomboBoxItem.Value = 0;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Kích hoạt sử dụng";
			uicomboBoxItem2.Value = 1;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Hết hạn";
			uicomboBoxItem3.Value = 2;
			this.cboTrang_Thai.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboTrang_Thai.Location = new global::System.Drawing.Point(148, 191);
			this.cboTrang_Thai.Name = "cboTrang_Thai";
			this.cboTrang_Thai.Size = new global::System.Drawing.Size(241, 22);
			this.cboTrang_Thai.TabIndex = 7;
			this.txtSerie_Cuoi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSerie_Cuoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie_Cuoi.Location = new global::System.Drawing.Point(148, 137);
			this.txtSerie_Cuoi.Name = "txtSerie_Cuoi";
			this.txtSerie_Cuoi.Size = new global::System.Drawing.Size(241, 21);
			this.txtSerie_Cuoi.TabIndex = 5;
			this.txtSerie_Cuoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSerie_Cuoi.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txtSerie_Cuoi_KeyPress);
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(47, 193);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(72, 16);
			this.label6.TabIndex = 65;
			this.label6.Text = "Trạng thái";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(47, 32);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(89, 16);
			this.label5.TabIndex = 64;
			this.label5.Text = "Mẫu nghỉ ốm";
			this.txtMau_HD.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtMau_HD.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMau_HD.Enabled = false;
			this.txtMau_HD.Location = new global::System.Drawing.Point(148, 30);
			this.txtMau_HD.Name = "txtMau_HD";
			this.txtMau_HD.ReadOnly = true;
			this.txtMau_HD.Size = new global::System.Drawing.Size(241, 22);
			this.txtMau_HD.TabIndex = 0;
			this.txtMau_HD.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(47, 112);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(69, 16);
			this.label4.TabIndex = 63;
			this.label4.Text = "Serie đầu";
			this.txtSerie_Dau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSerie_Dau.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie_Dau.Location = new global::System.Drawing.Point(148, 110);
			this.txtSerie_Dau.Name = "txtSerie_Dau";
			this.txtSerie_Dau.Size = new global::System.Drawing.Size(241, 21);
			this.txtSerie_Dau.TabIndex = 4;
			this.txtSerie_Dau.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSerie_Dau.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txtSerie_Dau_KeyPress);
			this.lblintOrder.AutoSize = true;
			this.lblintOrder.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblintOrder.Location = new global::System.Drawing.Point(47, 139);
			this.lblintOrder.Name = "lblintOrder";
			this.lblintOrder.Size = new global::System.Drawing.Size(71, 16);
			this.lblintOrder.TabIndex = 54;
			this.lblintOrder.Text = "Serie cuối";
			this.txtKi_Hieu.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtKi_Hieu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKi_Hieu.Enabled = false;
			this.txtKi_Hieu.Location = new global::System.Drawing.Point(148, 56);
			this.txtKi_Hieu.MaxLength = 99999;
			this.txtKi_Hieu.Name = "txtKi_Hieu";
			this.txtKi_Hieu.ReadOnly = true;
			this.txtKi_Hieu.Size = new global::System.Drawing.Size(241, 22);
			this.txtKi_Hieu.TabIndex = 1;
			this.txtKi_Hieu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblDepartment_Name.AutoSize = true;
			this.lblDepartment_Name.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDepartment_Name.Location = new global::System.Drawing.Point(47, 58);
			this.lblDepartment_Name.Name = "lblDepartment_Name";
			this.lblDepartment_Name.Size = new global::System.Drawing.Size(52, 16);
			this.lblDepartment_Name.TabIndex = 48;
			this.lblDepartment_Name.Text = "Kí hiệu";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(497, 299);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdGhi);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_capphat_nghiom";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "CẤP PHÁT SỐ NGHỈ ỐM";
			base.Load += new global::System.EventHandler(this.frm_AddRedInvoice_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_AddRedInvoice_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400007B RID: 123
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400007C RID: 124
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x0400007D RID: 125
		private global::System.Windows.Forms.Button cmdGhi;

		// Token: 0x0400007E RID: 126
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x0400007F RID: 127
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x04000080 RID: 128
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04000081 RID: 129
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000082 RID: 130
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000083 RID: 131
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000084 RID: 132
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000085 RID: 133
		private global::System.Windows.Forms.TextBox txtSerie_Dau;

		// Token: 0x04000086 RID: 134
		private global::System.Windows.Forms.Label lblintOrder;

		// Token: 0x04000087 RID: 135
		private global::System.Windows.Forms.Label lblDepartment_Name;

		// Token: 0x04000088 RID: 136
		private global::System.Windows.Forms.TextBox txtSerie_Cuoi;

		// Token: 0x04000089 RID: 137
		private global::Janus.Windows.EditControls.UIComboBox cboTrang_Thai;

		// Token: 0x0400008A RID: 138
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400008B RID: 139
		private global::System.Windows.Forms.TextBox txtSerie_HienTai;

		// Token: 0x0400008C RID: 140
		private global::System.Windows.Forms.Label lblSerieCuoi;

		// Token: 0x0400008D RID: 141
		private global::System.Windows.Forms.TextBox txtMau_HD;

		// Token: 0x0400008E RID: 142
		private global::System.Windows.Forms.TextBox txtKi_Hieu;

		// Token: 0x0400008F RID: 143
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000090 RID: 144
		private global::System.Windows.Forms.TextBox txtSoQuyen;

		// Token: 0x04000091 RID: 145
		private global::System.Windows.Forms.Label lblSerieDau;

		// Token: 0x04000092 RID: 146
		private global::System.Windows.Forms.Label label8;
	}
}
