using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Libs
{
	// Token: 0x02000034 RID: 52
	public partial class frmLogin : Form
	{
		// Token: 0x06000117 RID: 279 RVA: 0x00008DE8 File Offset: 0x00006FE8
		public frmLogin()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00008E08 File Offset: 0x00007008
		public void nhayday(string chophepnhay)
		{
			Class1.bc = 1;
			this.name = "abcd";
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00008E27 File Offset: 0x00007027
		private void DiChoi()
		{
			this.name = "abcd";
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00008E38 File Offset: 0x00007038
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

		// Token: 0x0600011B RID: 283 RVA: 0x00008EC4 File Offset: 0x000070C4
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

		// Token: 0x0600011C RID: 284 RVA: 0x00008F14 File Offset: 0x00007114
		private bool isvalidUser(string username, string pwd)
		{
			return true;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00008F27 File Offset: 0x00007127
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			this.Cancel = true;
			base.Close();
		}

		// Token: 0x040000E2 RID: 226
		public bool Cancel = false;

		// Token: 0x040000E3 RID: 227
		private Color mausac;

		// Token: 0x040000E4 RID: 228
		private string name;
	}
}
