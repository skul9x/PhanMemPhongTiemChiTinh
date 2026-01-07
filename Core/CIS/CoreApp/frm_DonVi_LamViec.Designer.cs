namespace CIS.CoreApp
{
	// Token: 0x02000013 RID: 19
	public partial class frm_DonVi_LamViec : global::System.Windows.Forms.Form
	{
		// Token: 0x060000AF RID: 175 RVA: 0x0000B644 File Offset: 0x00009844
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000B67C File Offset: 0x0000987C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::CIS.CoreApp.frm_DonVi_LamViec));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.txtDonViCapTren = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtDonVi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtDienThoai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.txtDienThoai);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtDiaChi);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtDonVi);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtDonViCapTren);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(449, 196);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin đơn vị làm việc";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(95, 207);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(137, 32);
			this.cmdSave.TabIndex = 5;
			this.cmdSave.Text = "&Lưu thông tin ";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(238, 207);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(108, 32);
			this.cmdExit.TabIndex = 6;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.txtDonViCapTren.Location = new global::System.Drawing.Point(95, 43);
			this.txtDonViCapTren.Name = "txtDonViCapTren";
			this.txtDonViCapTren.Size = new global::System.Drawing.Size(348, 21);
			this.txtDonViCapTren.TabIndex = 34;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(6, 43);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(88, 15);
			this.label2.TabIndex = 35;
			this.label2.Text = "&Đơn vị cấp trên";
			this.txtDonVi.Location = new global::System.Drawing.Point(95, 70);
			this.txtDonVi.Name = "txtDonVi";
			this.txtDonVi.Size = new global::System.Drawing.Size(348, 21);
			this.txtDonVi.TabIndex = 36;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(6, 70);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(44, 15);
			this.label1.TabIndex = 37;
			this.label1.Text = "&Đơn vị ";
			this.txtDiaChi.Location = new global::System.Drawing.Point(95, 97);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.Size = new global::System.Drawing.Size(348, 21);
			this.txtDiaChi.TabIndex = 38;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(6, 97);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 39;
			this.label3.Text = "&Địa chỉ:";
			this.txtDienThoai.Location = new global::System.Drawing.Point(95, 124);
			this.txtDienThoai.Name = "txtDienThoai";
			this.txtDienThoai.Size = new global::System.Drawing.Size(348, 21);
			this.txtDienThoai.TabIndex = 40;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(6, 124);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(63, 15);
			this.label4.TabIndex = 41;
			this.label4.Text = "&Điện thoại";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(449, 246);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_DonVi_LamViec";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cập nhập đơn vị làm việc";
			base.Load += new global::System.EventHandler(this.frm_DonVi_LamViec_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_DonVi_LamViec_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000076 RID: 118
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000077 RID: 119
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000078 RID: 120
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000079 RID: 121
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400007A RID: 122
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDonViCapTren;

		// Token: 0x0400007B RID: 123
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400007C RID: 124
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDienThoai;

		// Token: 0x0400007D RID: 125
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400007E RID: 126
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x0400007F RID: 127
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000080 RID: 128
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDonVi;

		// Token: 0x04000081 RID: 129
		private global::System.Windows.Forms.Label label1;
	}
}
