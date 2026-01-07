namespace CIS.CoreApp
{
	// Token: 0x02000012 RID: 18
	public partial class frm_ChangePass : global::System.Windows.Forms.Form
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x0000AB6C File Offset: 0x00008D6C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000ABA4 File Offset: 0x00008DA4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::CIS.CoreApp.frm_ChangePass));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtReNewPass = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtNewPass = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtOldPass = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.chkCloseAfterChange = new global::Janus.Windows.EditControls.UICheckBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.chkCloseAfterChange);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtReNewPass);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtNewPass);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtOldPass);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(440, 183);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin thay đổi mật khẩu";
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(3, 104);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(107, 15);
			this.label3.TabIndex = 17;
			this.label3.Text = "Nhập lại mật khẩu";
			this.txtReNewPass.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtReNewPass.Location = new global::System.Drawing.Point(137, 104);
			this.txtReNewPass.Name = "txtReNewPass";
			this.txtReNewPass.PasswordChar = '*';
			this.txtReNewPass.Size = new global::System.Drawing.Size(291, 21);
			this.txtReNewPass.TabIndex = 2;
			this.txtReNewPass.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(3, 78);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(81, 15);
			this.label2.TabIndex = 15;
			this.label2.Text = "Mật khẩu mới";
			this.txtNewPass.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNewPass.Location = new global::System.Drawing.Point(137, 78);
			this.txtNewPass.Name = "txtNewPass";
			this.txtNewPass.PasswordChar = '*';
			this.txtNewPass.Size = new global::System.Drawing.Size(291, 21);
			this.txtNewPass.TabIndex = 1;
			this.txtNewPass.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(3, 51);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(72, 15);
			this.label1.TabIndex = 14;
			this.label1.Text = "Mật khẩu cũ";
			this.txtOldPass.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtOldPass.Location = new global::System.Drawing.Point(137, 51);
			this.txtOldPass.MaxLength = 10;
			this.txtOldPass.Name = "txtOldPass";
			this.txtOldPass.PasswordChar = '*';
			this.txtOldPass.Size = new global::System.Drawing.Size(291, 21);
			this.txtOldPass.TabIndex = 0;
			this.txtOldPass.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdExit.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(243, 200);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(122, 36);
			this.cmdExit.TabIndex = 4;
			this.cmdExit.Text = "Hủy bỏ (Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(114, 200);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(122, 36);
			this.cmdSave.TabIndex = 3;
			this.cmdSave.Text = "Chấp nhận";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.chkCloseAfterChange.BackColor = global::System.Drawing.Color.Transparent;
			this.chkCloseAfterChange.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCloseAfterChange.Location = new global::System.Drawing.Point(137, 154);
			this.chkCloseAfterChange.Name = "chkCloseAfterChange";
			this.chkCloseAfterChange.Size = new global::System.Drawing.Size(286, 23);
			this.chkCloseAfterChange.TabIndex = 18;
			this.chkCloseAfterChange.TabStop = false;
			this.chkCloseAfterChange.Text = "Thoát ngay sau khi thay đổi?";
			this.chkCloseAfterChange.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(440, 248);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdSave);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChangePass";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thay đổi thông tin mật khẩu";
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChangePass_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400006B RID: 107
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400006C RID: 108
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400006D RID: 109
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400006E RID: 110
		private global::Janus.Windows.GridEX.EditControls.EditBox txtReNewPass;

		// Token: 0x0400006F RID: 111
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000070 RID: 112
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNewPass;

		// Token: 0x04000071 RID: 113
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000072 RID: 114
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtOldPass;

		// Token: 0x04000073 RID: 115
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000074 RID: 116
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000075 RID: 117
		private global::Janus.Windows.EditControls.UICheckBox chkCloseAfterChange;
	}
}
