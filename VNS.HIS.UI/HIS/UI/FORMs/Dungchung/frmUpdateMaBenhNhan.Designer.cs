namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000072 RID: 114
	public partial class frmUpdateMaBenhNhan : global::System.Windows.Forms.Form
	{
		// Token: 0x060007C1 RID: 1985 RVA: 0x00109D10 File Offset: 0x00107F10
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00109D48 File Offset: 0x00107F48
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Dungchung.frmUpdateMaBenhNhan));
			this.cmdUpdate = new global::System.Windows.Forms.Button();
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.txtmabenhnhancu = new global::System.Windows.Forms.TextBox();
			this.txtmabenhnhanmoi = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txttenbenhnhancu = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtnamsinhcu = new global::System.Windows.Forms.TextBox();
			this.txtnamsinhmoi = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txttenbenhnhanmoi = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdUpdate.Location = new global::System.Drawing.Point(73, 205);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(109, 39);
			this.cmdUpdate.TabIndex = 0;
			this.cmdUpdate.Text = "Chấp nhận";
			this.cmdUpdate.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdUpdate.TextImageRelation = global::System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.cmdUpdate.UseVisualStyleBackColor = true;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.Location = new global::System.Drawing.Point(214, 205);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(111, 39);
			this.cmdThoat.TabIndex = 1;
			this.cmdThoat.Text = "Thoát";
			this.cmdThoat.TextImageRelation = global::System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.txtmabenhnhancu.Location = new global::System.Drawing.Point(130, 23);
			this.txtmabenhnhancu.Multiline = true;
			this.txtmabenhnhancu.Name = "txtmabenhnhancu";
			this.txtmabenhnhancu.ReadOnly = true;
			this.txtmabenhnhancu.Size = new global::System.Drawing.Size(195, 30);
			this.txtmabenhnhancu.TabIndex = 2;
			this.txtmabenhnhancu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtmabenhnhanmoi.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtmabenhnhanmoi.Location = new global::System.Drawing.Point(130, 95);
			this.txtmabenhnhanmoi.Name = "txtmabenhnhanmoi";
			this.txtmabenhnhanmoi.Size = new global::System.Drawing.Size(195, 26);
			this.txtmabenhnhanmoi.TabIndex = 3;
			this.txtmabenhnhanmoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtmabenhnhanmoi.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtmalankhammoi_KeyDown);
			this.label1.Location = new global::System.Drawing.Point(3, 30);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(118, 16);
			this.label1.TabIndex = 4;
			this.label1.Text = "Mã bệnh nhân cũ";
			this.label2.Location = new global::System.Drawing.Point(3, 102);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(126, 16);
			this.label2.TabIndex = 5;
			this.label2.Text = "Mã bệnh nhân mới";
			this.label3.Location = new global::System.Drawing.Point(3, 164);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(425, 38);
			this.label3.TabIndex = 6;
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txttenbenhnhancu.Location = new global::System.Drawing.Point(130, 59);
			this.txttenbenhnhancu.Multiline = true;
			this.txttenbenhnhancu.Name = "txttenbenhnhancu";
			this.txttenbenhnhancu.ReadOnly = true;
			this.txttenbenhnhancu.Size = new global::System.Drawing.Size(195, 30);
			this.txttenbenhnhancu.TabIndex = 7;
			this.txttenbenhnhancu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.Location = new global::System.Drawing.Point(3, 67);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(118, 16);
			this.label4.TabIndex = 8;
			this.label4.Text = "Tên bệnh nhân";
			this.txtnamsinhcu.Location = new global::System.Drawing.Point(331, 59);
			this.txtnamsinhcu.Multiline = true;
			this.txtnamsinhcu.Name = "txtnamsinhcu";
			this.txtnamsinhcu.ReadOnly = true;
			this.txtnamsinhcu.Size = new global::System.Drawing.Size(66, 30);
			this.txtnamsinhcu.TabIndex = 9;
			this.txtnamsinhcu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtnamsinhmoi.Location = new global::System.Drawing.Point(331, 131);
			this.txtnamsinhmoi.Multiline = true;
			this.txtnamsinhmoi.Name = "txtnamsinhmoi";
			this.txtnamsinhmoi.ReadOnly = true;
			this.txtnamsinhmoi.Size = new global::System.Drawing.Size(66, 30);
			this.txtnamsinhmoi.TabIndex = 12;
			this.txtnamsinhmoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label5.Location = new global::System.Drawing.Point(3, 139);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(118, 16);
			this.label5.TabIndex = 11;
			this.label5.Text = "Tên bệnh nhân";
			this.txttenbenhnhanmoi.Location = new global::System.Drawing.Point(130, 131);
			this.txttenbenhnhanmoi.Multiline = true;
			this.txttenbenhnhanmoi.Name = "txttenbenhnhanmoi";
			this.txttenbenhnhanmoi.ReadOnly = true;
			this.txttenbenhnhanmoi.Size = new global::System.Drawing.Size(195, 30);
			this.txttenbenhnhanmoi.TabIndex = 10;
			this.txttenbenhnhanmoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(431, 253);
			base.Controls.Add(this.txtnamsinhmoi);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.txttenbenhnhanmoi);
			base.Controls.Add(this.txtnamsinhcu);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.txttenbenhnhancu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txtmabenhnhanmoi);
			base.Controls.Add(this.txtmabenhnhancu);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdUpdate);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmUpdateMaBenhNhan";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Update Mã bệnh nhân";
			base.Load += new global::System.EventHandler(this.frmUpdateMaBenhNhan_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000E9F RID: 3743
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000EA0 RID: 3744
		private global::System.Windows.Forms.Button cmdUpdate;

		// Token: 0x04000EA1 RID: 3745
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x04000EA2 RID: 3746
		private global::System.Windows.Forms.TextBox txtmabenhnhanmoi;

		// Token: 0x04000EA3 RID: 3747
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000EA4 RID: 3748
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000EA5 RID: 3749
		public global::System.Windows.Forms.TextBox txtmabenhnhancu;

		// Token: 0x04000EA6 RID: 3750
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000EA7 RID: 3751
		public global::System.Windows.Forms.TextBox txttenbenhnhancu;

		// Token: 0x04000EA8 RID: 3752
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000EA9 RID: 3753
		public global::System.Windows.Forms.TextBox txtnamsinhcu;

		// Token: 0x04000EAA RID: 3754
		public global::System.Windows.Forms.TextBox txtnamsinhmoi;

		// Token: 0x04000EAB RID: 3755
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000EAC RID: 3756
		public global::System.Windows.Forms.TextBox txttenbenhnhanmoi;
	}
}
