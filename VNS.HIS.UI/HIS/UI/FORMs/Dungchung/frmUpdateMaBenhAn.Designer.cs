namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000073 RID: 115
	public partial class frmUpdateMaBenhAn : global::System.Windows.Forms.Form
	{
		// Token: 0x060007C7 RID: 1991 RVA: 0x0010A7A4 File Offset: 0x001089A4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0010A7DC File Offset: 0x001089DC
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Dungchung.frmUpdateMaBenhAn));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem7 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem8 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.cmdUpdate = new global::System.Windows.Forms.Button();
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.txtmalankham = new global::System.Windows.Forms.TextBox();
			this.txtmabenhanmoi = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboloaibenhan = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtnamsinhcu = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txttenbenhnhancu = new global::System.Windows.Forms.TextBox();
			this.txtidbenhnhancu = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdUpdate.Location = new global::System.Drawing.Point(89, 183);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(109, 39);
			this.cmdUpdate.TabIndex = 0;
			this.cmdUpdate.Text = "Chấp nhận";
			this.cmdUpdate.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdUpdate.TextImageRelation = global::System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.cmdUpdate.UseVisualStyleBackColor = true;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.Location = new global::System.Drawing.Point(220, 183);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(111, 39);
			this.cmdThoat.TabIndex = 1;
			this.cmdThoat.Text = "Thoát";
			this.cmdThoat.TextImageRelation = global::System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.txtmalankham.Location = new global::System.Drawing.Point(112, 23);
			this.txtmalankham.Multiline = true;
			this.txtmalankham.Name = "txtmalankham";
			this.txtmalankham.ReadOnly = true;
			this.txtmalankham.Size = new global::System.Drawing.Size(195, 30);
			this.txtmalankham.TabIndex = 2;
			this.txtmalankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtmabenhanmoi.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtmabenhanmoi.Location = new global::System.Drawing.Point(112, 135);
			this.txtmabenhanmoi.Multiline = true;
			this.txtmabenhanmoi.Name = "txtmabenhanmoi";
			this.txtmabenhanmoi.Size = new global::System.Drawing.Size(195, 30);
			this.txtmabenhanmoi.TabIndex = 3;
			this.txtmabenhanmoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(3, 30);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(88, 16);
			this.label1.TabIndex = 4;
			this.label1.Text = "Mã lần khám";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(3, 142);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(110, 16);
			this.label2.TabIndex = 5;
			this.label2.Text = "Mã bệnh án mới";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(3, 103);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(91, 16);
			this.label3.TabIndex = 7;
			this.label3.Text = "Loại bệnh án";
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Chọn bệnh án";
			uicomboBoxItem.Value = "-1";
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Bệnh án Đái tháo đường";
			uicomboBoxItem2.Value = "DTD";
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Bệnh án Tăng huyết áp";
			uicomboBoxItem3.Value = "THA";
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Bệnh án Basedow";
			uicomboBoxItem4.Value = "BAS";
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Bệnh án COP";
			uicomboBoxItem5.Value = "COP";
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Bệnh án Viêm gan B";
			uicomboBoxItem6.Value = "VGB";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Bệnh án Tai mũi họng";
			uicomboBoxItem7.Value = "TMH";
			uicomboBoxItem8.FormatStyle.Alpha = 0;
			uicomboBoxItem8.IsSeparator = false;
			uicomboBoxItem8.Text = "Bệnh án Răng hàm mặt";
			uicomboBoxItem8.Value = "RHM";
			this.cboloaibenhan.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6,
				uicomboBoxItem7,
				uicomboBoxItem8
			});
			this.cboloaibenhan.Location = new global::System.Drawing.Point(112, 96);
			this.cboloaibenhan.Name = "cboloaibenhan";
			this.cboloaibenhan.SelectedIndex = 0;
			this.cboloaibenhan.Size = new global::System.Drawing.Size(195, 23);
			this.cboloaibenhan.TabIndex = 8;
			this.cboloaibenhan.Text = "Chọn bệnh án";
			this.txtnamsinhcu.Location = new global::System.Drawing.Point(313, 60);
			this.txtnamsinhcu.Multiline = true;
			this.txtnamsinhcu.Name = "txtnamsinhcu";
			this.txtnamsinhcu.ReadOnly = true;
			this.txtnamsinhcu.Size = new global::System.Drawing.Size(66, 30);
			this.txtnamsinhcu.TabIndex = 15;
			this.txtnamsinhcu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.Location = new global::System.Drawing.Point(1, 67);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(105, 16);
			this.label4.TabIndex = 14;
			this.label4.Text = "Tên bệnh nhân";
			this.txttenbenhnhancu.Location = new global::System.Drawing.Point(112, 60);
			this.txttenbenhnhancu.Multiline = true;
			this.txttenbenhnhancu.Name = "txttenbenhnhancu";
			this.txttenbenhnhancu.ReadOnly = true;
			this.txttenbenhnhancu.Size = new global::System.Drawing.Size(195, 30);
			this.txttenbenhnhancu.TabIndex = 13;
			this.txttenbenhnhancu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtidbenhnhancu.Location = new global::System.Drawing.Point(313, 23);
			this.txtidbenhnhancu.Multiline = true;
			this.txtidbenhnhancu.Name = "txtidbenhnhancu";
			this.txtidbenhnhancu.ReadOnly = true;
			this.txtidbenhnhancu.Size = new global::System.Drawing.Size(66, 30);
			this.txtidbenhnhancu.TabIndex = 17;
			this.txtidbenhnhancu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(389, 245);
			base.Controls.Add(this.txtidbenhnhancu);
			base.Controls.Add(this.txtnamsinhcu);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.txttenbenhnhancu);
			base.Controls.Add(this.cboloaibenhan);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txtmabenhanmoi);
			base.Controls.Add(this.txtmalankham);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdUpdate);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmUpdateMaBenhAn";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Update Mã Bệnh Án";
			base.Load += new global::System.EventHandler(this.frmUpdateMaBenhAn_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000EAD RID: 3757
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000EAE RID: 3758
		private global::System.Windows.Forms.Button cmdUpdate;

		// Token: 0x04000EAF RID: 3759
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x04000EB0 RID: 3760
		private global::System.Windows.Forms.TextBox txtmabenhanmoi;

		// Token: 0x04000EB1 RID: 3761
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000EB2 RID: 3762
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000EB3 RID: 3763
		public global::System.Windows.Forms.TextBox txtmalankham;

		// Token: 0x04000EB4 RID: 3764
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000EB5 RID: 3765
		private global::Janus.Windows.EditControls.UIComboBox cboloaibenhan;

		// Token: 0x04000EB6 RID: 3766
		public global::System.Windows.Forms.TextBox txtnamsinhcu;

		// Token: 0x04000EB7 RID: 3767
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000EB8 RID: 3768
		public global::System.Windows.Forms.TextBox txttenbenhnhancu;

		// Token: 0x04000EB9 RID: 3769
		public global::System.Windows.Forms.TextBox txtidbenhnhancu;
	}
}
