using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Leadtools.Demos.Database;

namespace SView.Users
{
	// Token: 0x02000002 RID: 2
	public partial class UserPropertiesDlg : Form
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		public bool Edit
		{
			get
			{
				return this._Edit;
			}
			set
			{
				if (value)
				{
					this.Text = "Modify Customer";
				}
				else
				{
					this.Text = "Add Customer";
				}
				this._Edit = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020A4 File Offset: 0x000002A4
		// (set) Token: 0x06000004 RID: 4 RVA: 0x000020BC File Offset: 0x000002BC
		public UserInfo User
		{
			get
			{
				return this._User;
			}
			set
			{
				this._User = value;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020C6 File Offset: 0x000002C6
		public UserPropertiesDlg()
		{
			this.InitializeComponent();
			base.KeyDown += this.UserPropertiesDlg_KeyDown;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002100 File Offset: 0x00000300
		private void UserPropertiesDlg_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.buttonCancel_Click(this.buttonCancel, new EventArgs());
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000029DC File Offset: 0x00000BDC
		private void UserPropertiesDlg_Closed(object sender, EventArgs e)
		{
			try
			{
				if (!this.Edit)
				{
					this._User = new UserInfo();
				}
				this._User.CusName = this.txtCusName.Text;
				this._User.HardwareID = this.txtHardID.Text;
				this._User.CusKey = this.txtKey.Text.Trim();
				this._User.Exp = this.dtpExpiredDate.Value.ToString("dd/MM/yyyy");
				this._User.AppName = this.cboAppType.Text.Trim();
			}
			catch
			{
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002AA4 File Offset: 0x00000CA4
		private void UserPropertiesDlg_Load(object sender, EventArgs e)
		{
			try
			{
				this.cboAppType.SelectedIndex = 0;
				if (this.Edit)
				{
					this.txtCusName.Text = this._User.CusName;
					this.txtHardID.Text = this._User.HardwareID;
					this.txtKey.Text = this._User.CusKey;
					this.dtpExpiredDate.Text = this._User.Exp;
					this.cboAppType.Text = this._User.AppName;
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002B60 File Offset: 0x00000D60
		private void buttonOK_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002B63 File Offset: 0x00000D63
		private void buttonCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x04000008 RID: 8
		private bool _Edit = false;

		// Token: 0x0400000A RID: 10
		private UserInfo _User;

		// Token: 0x04000010 RID: 16
		private int CombineFastCommandFlags = 0;
	}
}
