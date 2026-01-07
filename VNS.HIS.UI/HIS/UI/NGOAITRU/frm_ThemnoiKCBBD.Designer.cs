namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000FA RID: 250
	public partial class frm_ThemnoiKCBBD : global::System.Windows.Forms.Form
	{
		// Token: 0x06001A6E RID: 6766 RVA: 0x00342054 File Offset: 0x00340254
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x0034208C File Offset: 0x0034028C
		private void InitializeComponent()
		{
			this.txtID_ThanhPho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenThanhPho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaThanhPho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cmdAccept = new global::System.Windows.Forms.Button();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.txtID_ThanhPho.BackColor = global::System.Drawing.Color.White;
			this.txtID_ThanhPho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID_ThanhPho.Location = new global::System.Drawing.Point(209, 41);
			this.txtID_ThanhPho.Name = "txtID_ThanhPho";
			this.txtID_ThanhPho.Size = new global::System.Drawing.Size(46, 23);
			this.txtID_ThanhPho.TabIndex = 453;
			this.txtID_ThanhPho.TabStop = false;
			this.txtID_ThanhPho.Visible = false;
			this.txtID_ThanhPho.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTenThanhPho.BackColor = global::System.Drawing.Color.White;
			this.txtTenThanhPho.Enabled = false;
			this.txtTenThanhPho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenThanhPho.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.txtTenThanhPho.Location = new global::System.Drawing.Point(209, 41);
			this.txtTenThanhPho.Name = "txtTenThanhPho";
			this.txtTenThanhPho.ReadOnly = true;
			this.txtTenThanhPho.Size = new global::System.Drawing.Size(349, 23);
			this.txtTenThanhPho.TabIndex = 454;
			this.txtTenThanhPho.TabStop = false;
			this.txtTenThanhPho.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaThanhPho.BackColor = global::System.Drawing.Color.White;
			this.txtMaThanhPho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaThanhPho.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.txtMaThanhPho.Location = new global::System.Drawing.Point(112, 41);
			this.txtMaThanhPho.Name = "txtMaThanhPho";
			this.txtMaThanhPho.Size = new global::System.Drawing.Size(96, 23);
			this.txtMaThanhPho.TabIndex = 2;
			this.txtMaThanhPho.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label19.AutoSize = true;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label19.Location = new global::System.Drawing.Point(7, 45);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(51, 15);
			this.label19.TabIndex = 452;
			this.label19.Text = "Nơi cấp";
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label1.Location = new global::System.Drawing.Point(7, 17);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(89, 15);
			this.label1.TabIndex = 455;
			this.label1.Text = "Mã nơi KCBBD";
			this.txtMa.BackColor = global::System.Drawing.Color.White;
			this.txtMa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMa.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.txtMa.Location = new global::System.Drawing.Point(112, 11);
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(96, 23);
			this.txtMa.TabIndex = 1;
			this.txtMa.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTen.BackColor = global::System.Drawing.Color.White;
			this.txtTen.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTen.Location = new global::System.Drawing.Point(112, 70);
			this.txtTen.Name = "txtTen";
			this.txtTen.Size = new global::System.Drawing.Size(446, 23);
			this.txtTen.TabIndex = 0;
			this.txtTen.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(7, 76);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(93, 15);
			this.label2.TabIndex = 459;
			this.label2.Text = "Tên nơi KCBBD";
			this.cmdAccept.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.Location = new global::System.Drawing.Point(159, 99);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(96, 30);
			this.cmdAccept.TabIndex = 3;
			this.cmdAccept.Text = "Chấp nhận";
			this.cmdAccept.UseVisualStyleBackColor = true;
			this.cmdAccept.Click += new global::System.EventHandler(this.cmdAccept_Click);
			this.cmdCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCancel.Location = new global::System.Drawing.Point(279, 99);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(96, 30);
			this.cmdCancel.TabIndex = 4;
			this.cmdCancel.Text = "Hủy bỏ";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(575, 139);
			base.Controls.Add(this.cmdCancel);
			base.Controls.Add(this.cmdAccept);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.txtTen);
			base.Controls.Add(this.txtMa);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txtTenThanhPho);
			base.Controls.Add(this.txtMaThanhPho);
			base.Controls.Add(this.label19);
			base.Controls.Add(this.txtID_ThanhPho);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ThemnoiKCBBD";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thêm nơi KCBBD";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002B2A RID: 11050
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002B2B RID: 11051
		private global::Janus.Windows.GridEX.EditControls.EditBox txtID_ThanhPho;

		// Token: 0x04002B2C RID: 11052
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenThanhPho;

		// Token: 0x04002B2D RID: 11053
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04002B2E RID: 11054
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002B2F RID: 11055
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002B30 RID: 11056
		private global::System.Windows.Forms.Button cmdAccept;

		// Token: 0x04002B31 RID: 11057
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x04002B32 RID: 11058
		public global::Janus.Windows.GridEX.EditControls.EditBox txtMaThanhPho;

		// Token: 0x04002B33 RID: 11059
		public global::Janus.Windows.GridEX.EditControls.EditBox txtMa;

		// Token: 0x04002B34 RID: 11060
		public global::Janus.Windows.GridEX.EditControls.EditBox txtTen;
	}
}
