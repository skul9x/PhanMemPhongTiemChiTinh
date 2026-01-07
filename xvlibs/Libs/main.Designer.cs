namespace Libs
{
	// Token: 0x02000037 RID: 55
	public partial class main : global::System.Windows.Forms.Form
	{
		// Token: 0x06000135 RID: 309 RVA: 0x00009DC0 File Offset: 0x00007FC0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009DF8 File Offset: 0x00007FF8
		private void InitializeComponent()
		{
			this.menuStrip1 = new global::System.Windows.Forms.MenuStrip();
			this.fileToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuLogout = new global::System.Windows.Forms.ToolStripMenuItem();
			this.congViecToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.aToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.bToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuLogin = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuEdit = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuPaste = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.menuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.fileToolStripMenuItem,
				this.congViecToolStripMenuItem,
				this.mnuEdit
			});
			this.menuStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new global::System.Drawing.Size(507, 24);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			this.fileToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuLogout,
				this.mnuLogin
			});
			this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
			this.fileToolStripMenuItem.Size = new global::System.Drawing.Size(37, 20);
			this.fileToolStripMenuItem.Text = "File";
			this.mnuLogout.Name = "mnuLogout";
			this.mnuLogout.Size = new global::System.Drawing.Size(152, 22);
			this.mnuLogout.Text = "Logout";
			this.mnuLogout.Click += new global::System.EventHandler(this.loginToolStripMenuItem_Click);
			this.congViecToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.aToolStripMenuItem,
				this.bToolStripMenuItem
			});
			this.congViecToolStripMenuItem.Name = "congViecToolStripMenuItem";
			this.congViecToolStripMenuItem.Size = new global::System.Drawing.Size(73, 20);
			this.congViecToolStripMenuItem.Text = "Cong Viec";
			this.aToolStripMenuItem.Name = "aToolStripMenuItem";
			this.aToolStripMenuItem.Size = new global::System.Drawing.Size(152, 22);
			this.aToolStripMenuItem.Text = "A";
			this.aToolStripMenuItem.Click += new global::System.EventHandler(this.aToolStripMenuItem_Click);
			this.bToolStripMenuItem.Name = "bToolStripMenuItem";
			this.bToolStripMenuItem.Size = new global::System.Drawing.Size(152, 22);
			this.bToolStripMenuItem.Text = "B";
			this.bToolStripMenuItem.Click += new global::System.EventHandler(this.bToolStripMenuItem_Click);
			this.mnuLogin.Enabled = false;
			this.mnuLogin.Name = "mnuLogin";
			this.mnuLogin.Size = new global::System.Drawing.Size(152, 22);
			this.mnuLogin.Text = "Vào lại";
			this.mnuLogin.Click += new global::System.EventHandler(this.mnuLogin_Click);
			this.mnuEdit.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuPaste
			});
			this.mnuEdit.Name = "mnuEdit";
			this.mnuEdit.Size = new global::System.Drawing.Size(39, 20);
			this.mnuEdit.Text = "edit";
			this.mnuPaste.Name = "mnuPaste";
			this.mnuPaste.Size = new global::System.Drawing.Size(152, 22);
			this.mnuPaste.Text = "Paste";
			this.mnuPaste.Click += new global::System.EventHandler(this.mnuPaste_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(507, 447);
			base.Controls.Add(this.menuStrip1);
			base.MainMenuStrip = this.menuStrip1;
			base.Name = "main";
			this.Text = "Form2";
			base.Load += new global::System.EventHandler(this.Form2_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000156 RID: 342
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000157 RID: 343
		private global::System.Windows.Forms.MenuStrip menuStrip1;

		// Token: 0x04000158 RID: 344
		private global::System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;

		// Token: 0x04000159 RID: 345
		private global::System.Windows.Forms.ToolStripMenuItem mnuLogout;

		// Token: 0x0400015A RID: 346
		private global::System.Windows.Forms.ToolStripMenuItem congViecToolStripMenuItem;

		// Token: 0x0400015B RID: 347
		private global::System.Windows.Forms.ToolStripMenuItem aToolStripMenuItem;

		// Token: 0x0400015C RID: 348
		private global::System.Windows.Forms.ToolStripMenuItem bToolStripMenuItem;

		// Token: 0x0400015D RID: 349
		private global::System.Windows.Forms.ToolStripMenuItem mnuLogin;

		// Token: 0x0400015E RID: 350
		private global::System.Windows.Forms.ToolStripMenuItem mnuEdit;

		// Token: 0x0400015F RID: 351
		private global::System.Windows.Forms.ToolStripMenuItem mnuPaste;
	}
}
