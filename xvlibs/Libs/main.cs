using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Libs
{
	// Token: 0x02000037 RID: 55
	public partial class main : Form
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00009CA4 File Offset: 0x00007EA4
		public main()
		{
			this.InitializeComponent();
			this.mnuLogout.Click += this.loginToolStripMenuItem_Click;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00009CD5 File Offset: 0x00007ED5
		private void mnuLogout_Click(object sender, EventArgs e)
		{
			MessageBox.Show("ABCD");
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00009CE4 File Offset: 0x00007EE4
		private void Form2_Load(object sender, EventArgs e)
		{
			frmLogin frmLogin = new frmLogin();
			frmLogin.ShowDialog();
			if (frmLogin.Cancel)
			{
				Application.Exit();
			}
			MessageBox.Show("Chào mừng bạn: " + Class1.username);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00009D27 File Offset: 0x00007F27
		private void aToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Cong việc a");
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00009D35 File Offset: 0x00007F35
		private void bToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Cong việc B");
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00009D43 File Offset: 0x00007F43
		private void Logout()
		{
			this.congViecToolStripMenuItem.Visible = false;
			this.mnuLogin.Enabled = true;
			this.mnuLogout.Enabled = false;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00009D6D File Offset: 0x00007F6D
		private void loginToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.Logout();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00009D78 File Offset: 0x00007F78
		private void mnuLogin_Click(object sender, EventArgs e)
		{
			frmLogin_1 frmLogin_ = new frmLogin_1();
			frmLogin_.ShowDialog();
			this.congViecToolStripMenuItem.Visible = true;
			this.mnuLogin.Enabled = false;
			this.mnuLogout.Enabled = true;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00009DBA File Offset: 0x00007FBA
		private void mnuPaste_Click(object sender, EventArgs e)
		{
		}
	}
}
