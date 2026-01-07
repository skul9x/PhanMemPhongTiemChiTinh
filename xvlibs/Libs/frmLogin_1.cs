using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Libs
{
	// Token: 0x02000035 RID: 53
	public partial class frmLogin_1 : Form
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00009402 File Offset: 0x00007602
		public frmLogin_1()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00009424 File Offset: 0x00007624
		private void nhayday(string chophepnhay)
		{
			Class1.bc = 1;
			this.name = "abcd";
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00009443 File Offset: 0x00007643
		private void DiChoi()
		{
			this.name = "abcd";
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00009454 File Offset: 0x00007654
		private void cmdLogin_Click(object sender, EventArgs e)
		{
			if (this.isValidData())
			{
				if (this.isvalidUser(this.txtUserName.Text.Trim(), this.txtpwd.Text.Trim()))
				{
					Class1.username = this.txtUserName.Text.Trim();
					Class1.pwd = this.txtpwd.Text.Trim();
					base.Close();
				}
				else
				{
					MessageBox.Show("Sai user name hoặc password");
				}
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000094E0 File Offset: 0x000076E0
		private bool isValidData()
		{
			bool result;
			if (this.txtUserName.Text.Trim() == "")
			{
				MessageBox.Show("Bạn phải nhập user name");
				this.txtUserName.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00009530 File Offset: 0x00007730
		private bool isvalidUser(string username, string pwd)
		{
			return username == Class1.username && pwd == Class1.pwd;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000956A File Offset: 0x0000776A
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			this.Cancel = true;
			base.Close();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000957B File Offset: 0x0000777B
		private void frmLogin_1_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x040000EE RID: 238
		public bool Cancel = false;

		// Token: 0x040000EF RID: 239
		private Color mausac;

		// Token: 0x040000F0 RID: 240
		private string name;
	}
}
