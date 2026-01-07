namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000074 RID: 116
	public partial class frmUpdateMaLanKham : global::System.Windows.Forms.Form
	{
		// Token: 0x060007D0 RID: 2000 RVA: 0x0010B550 File Offset: 0x00109750
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0010B588 File Offset: 0x00109788
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Dungchung.frmUpdateMaLanKham));
			this.cmdUpdate = new global::System.Windows.Forms.Button();
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.txtmabenhnhancu = new global::System.Windows.Forms.TextBox();
			this.txtmabenhnhanmoi = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtnamsinhcu = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txttenbenhnhancu = new global::System.Windows.Forms.TextBox();
			this.txtnamsinhmoi = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txttenbenhnhanmoi = new global::System.Windows.Forms.TextBox();
			this.txtidbenhnhancu = new global::System.Windows.Forms.TextBox();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.cmdUpdate.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdate.Image");
			this.cmdUpdate.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdUpdate.Location = new global::System.Drawing.Point(87, 138);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(109, 39);
			this.cmdUpdate.TabIndex = 0;
			this.cmdUpdate.Text = "Chấp nhận";
			this.cmdUpdate.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdUpdate.TextImageRelation = global::System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.cmdUpdate.UseVisualStyleBackColor = true;
			this.cmdUpdate.Click += new global::System.EventHandler(this.cmdUpdate_Click);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.Location = new global::System.Drawing.Point(219, 138);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(111, 39);
			this.cmdThoat.TabIndex = 1;
			this.cmdThoat.Text = "Thoát";
			this.cmdThoat.TextImageRelation = global::System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.txtmabenhnhancu.Location = new global::System.Drawing.Point(120, 23);
			this.txtmabenhnhancu.Multiline = true;
			this.txtmabenhnhancu.Name = "txtmabenhnhancu";
			this.txtmabenhnhancu.ReadOnly = true;
			this.txtmabenhnhancu.Size = new global::System.Drawing.Size(195, 30);
			this.txtmabenhnhancu.TabIndex = 2;
			this.txtmabenhnhancu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtmabenhnhanmoi.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtmabenhnhanmoi.Location = new global::System.Drawing.Point(120, 94);
			this.txtmabenhnhanmoi.Name = "txtmabenhnhanmoi";
			this.txtmabenhnhanmoi.Size = new global::System.Drawing.Size(195, 26);
			this.txtmabenhnhanmoi.TabIndex = 3;
			this.txtmabenhnhanmoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtmabenhnhanmoi.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtmalankhammoi_KeyDown);
			this.txtmabenhnhanmoi.Leave += new global::System.EventHandler(this.txtmabenhnhanmoi_Leave);
			this.label1.Location = new global::System.Drawing.Point(4, 30);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(107, 16);
			this.label1.TabIndex = 4;
			this.label1.Text = "Mã lần khám cũ";
			this.label2.Location = new global::System.Drawing.Point(4, 101);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(115, 16);
			this.label2.TabIndex = 5;
			this.label2.Text = "Mã lần khám mới";
			this.txtnamsinhcu.Location = new global::System.Drawing.Point(321, 59);
			this.txtnamsinhcu.Multiline = true;
			this.txtnamsinhcu.Name = "txtnamsinhcu";
			this.txtnamsinhcu.ReadOnly = true;
			this.txtnamsinhcu.Size = new global::System.Drawing.Size(66, 30);
			this.txtnamsinhcu.TabIndex = 12;
			this.txtnamsinhcu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.Location = new global::System.Drawing.Point(4, 66);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(113, 16);
			this.label4.TabIndex = 11;
			this.label4.Text = "Tên bệnh nhân";
			this.txttenbenhnhancu.Location = new global::System.Drawing.Point(120, 59);
			this.txttenbenhnhancu.Multiline = true;
			this.txttenbenhnhancu.Name = "txttenbenhnhancu";
			this.txttenbenhnhancu.ReadOnly = true;
			this.txttenbenhnhancu.Size = new global::System.Drawing.Size(195, 30);
			this.txttenbenhnhancu.TabIndex = 10;
			this.txttenbenhnhancu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtnamsinhmoi.Location = new global::System.Drawing.Point(321, 130);
			this.txtnamsinhmoi.Multiline = true;
			this.txtnamsinhmoi.Name = "txtnamsinhmoi";
			this.txtnamsinhmoi.ReadOnly = true;
			this.txtnamsinhmoi.Size = new global::System.Drawing.Size(66, 30);
			this.txtnamsinhmoi.TabIndex = 15;
			this.txtnamsinhmoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtnamsinhmoi.Visible = false;
			this.label5.Location = new global::System.Drawing.Point(4, 138);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(118, 16);
			this.label5.TabIndex = 14;
			this.label5.Text = "Tên bệnh nhân";
			this.label5.Visible = false;
			this.txttenbenhnhanmoi.Location = new global::System.Drawing.Point(120, 130);
			this.txttenbenhnhanmoi.Multiline = true;
			this.txttenbenhnhanmoi.Name = "txttenbenhnhanmoi";
			this.txttenbenhnhanmoi.ReadOnly = true;
			this.txttenbenhnhanmoi.Size = new global::System.Drawing.Size(195, 30);
			this.txttenbenhnhanmoi.TabIndex = 13;
			this.txttenbenhnhanmoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txttenbenhnhanmoi.Visible = false;
			this.txtidbenhnhancu.Location = new global::System.Drawing.Point(321, 23);
			this.txtidbenhnhancu.Multiline = true;
			this.txtidbenhnhancu.Name = "txtidbenhnhancu";
			this.txtidbenhnhancu.ReadOnly = true;
			this.txtidbenhnhancu.Size = new global::System.Drawing.Size(66, 30);
			this.txtidbenhnhancu.TabIndex = 16;
			this.txtidbenhnhancu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox1.Location = new global::System.Drawing.Point(321, 94);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.ReadOnly = true;
			this.textBox1.Size = new global::System.Drawing.Size(66, 30);
			this.textBox1.TabIndex = 17;
			this.textBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(393, 190);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdUpdate);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.txtidbenhnhancu);
			base.Controls.Add(this.txtnamsinhmoi);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.txttenbenhnhanmoi);
			base.Controls.Add(this.txtnamsinhcu);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.txttenbenhnhancu);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txtmabenhnhanmoi);
			base.Controls.Add(this.txtmabenhnhancu);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmUpdateMaLanKham";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Update Mã Lần Khám";
			base.Load += new global::System.EventHandler(this.frmUpdateMaLanKham_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000EBA RID: 3770
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000EBB RID: 3771
		private global::System.Windows.Forms.Button cmdUpdate;

		// Token: 0x04000EBC RID: 3772
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x04000EBD RID: 3773
		private global::System.Windows.Forms.TextBox txtmabenhnhanmoi;

		// Token: 0x04000EBE RID: 3774
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000EBF RID: 3775
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000EC0 RID: 3776
		public global::System.Windows.Forms.TextBox txtmabenhnhancu;

		// Token: 0x04000EC1 RID: 3777
		public global::System.Windows.Forms.TextBox txtnamsinhcu;

		// Token: 0x04000EC2 RID: 3778
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000EC3 RID: 3779
		public global::System.Windows.Forms.TextBox txttenbenhnhancu;

		// Token: 0x04000EC4 RID: 3780
		public global::System.Windows.Forms.TextBox txtnamsinhmoi;

		// Token: 0x04000EC5 RID: 3781
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000EC6 RID: 3782
		public global::System.Windows.Forms.TextBox txttenbenhnhanmoi;

		// Token: 0x04000EC7 RID: 3783
		public global::System.Windows.Forms.TextBox txtidbenhnhancu;

		// Token: 0x04000EC8 RID: 3784
		public global::System.Windows.Forms.TextBox textBox1;
	}
}
