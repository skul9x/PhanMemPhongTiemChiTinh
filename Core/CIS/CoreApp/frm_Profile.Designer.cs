namespace CIS.CoreApp
{
	// Token: 0x02000016 RID: 22
	public partial class frm_Profile : global::System.Windows.Forms.Form
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x0000EF58 File Offset: 0x0000D158
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000EF90 File Offset: 0x0000D190
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::CIS.CoreApp.frm_Profile));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTEN_NHANVIEN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa_NHANVIEN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtTEN_NHANVIEN);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtMa_NHANVIEN);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(370, 227);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin cá nhân";
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(186, 233);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(96, 26);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(84, 233);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(96, 26);
			this.cmdSave.TabIndex = 9;
			this.cmdSave.Text = "&Lưu lại";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(11, 62);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(76, 13);
			this.label2.TabIndex = 7;
			this.label2.Text = "&Tên nhân viên";
			this.txtTEN_NHANVIEN.Location = new global::System.Drawing.Point(103, 59);
			this.txtTEN_NHANVIEN.Name = "txtTEN_NHANVIEN";
			this.txtTEN_NHANVIEN.Size = new global::System.Drawing.Size(255, 20);
			this.txtTEN_NHANVIEN.TabIndex = 5;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(11, 35);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(72, 13);
			this.label1.TabIndex = 6;
			this.label1.Text = "Mã nhân viên";
			this.txtMa_NHANVIEN.Location = new global::System.Drawing.Point(103, 32);
			this.txtMa_NHANVIEN.MaxLength = 10;
			this.txtMa_NHANVIEN.Name = "txtMa_NHANVIEN";
			this.txtMa_NHANVIEN.Size = new global::System.Drawing.Size(100, 20);
			this.txtMa_NHANVIEN.TabIndex = 4;
			this.txtMa_NHANVIEN.TabStop = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(370, 267);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdSave);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Profile";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin cá nhân";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400009D RID: 157
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400009E RID: 158
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400009F RID: 159
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040000A0 RID: 160
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040000A1 RID: 161
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000A2 RID: 162
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTEN_NHANVIEN;

		// Token: 0x040000A3 RID: 163
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000A4 RID: 164
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMa_NHANVIEN;
	}
}
