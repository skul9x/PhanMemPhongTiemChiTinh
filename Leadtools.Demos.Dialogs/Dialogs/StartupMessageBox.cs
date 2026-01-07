using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Leadtools.Demos.Dialogs
{
	// Token: 0x02000006 RID: 6
	public partial class StartupMessageBox : Form
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000023DC File Offset: 0x000013DC
		public StartupMessageBox(string demoName)
		{
			try
			{
				this.strKey = "SOFTWARE\\LEAD Technologies, Inc.\\19\\" + demoName;
				this.ReadDataFromRegistry();
				this.InitializeComponent();
				ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(StartupMessageBox));
				this.Text = demoName;
				this.messageTextBox.Text = componentResourceManager.GetString(demoName);
			}
			catch
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000244C File Offset: 0x0000144C
		public bool ShowStartUpDialog
		{
			get
			{
				return this._showStartUpDlg;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002454 File Offset: 0x00001454
		private void SaveInRegistry()
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(this.strKey, RegistryKeyPermissionCheck.ReadWriteSubTree);
				if (registryKey == null)
				{
					this._showStartUpDlg = true;
					registryKey = Registry.CurrentUser.CreateSubKey(this.strKey);
				}
				registryKey.SetValue("ShowStartUpMsg", this._showStartUpDlg);
			}
			catch
			{
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000024BC File Offset: 0x000014BC
		private void ReadDataFromRegistry()
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(this.strKey);
				if (registryKey != null)
				{
					this._showStartUpDlg = bool.Parse(registryKey.GetValue("ShowStartUpMsg").ToString());
				}
				else
				{
					this.SaveInRegistry();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002518 File Offset: 0x00001518
		private void _dontShowAgain_CheckedChanged(object sender, EventArgs e)
		{
			this._showStartUpDlg = !(sender as CheckBox).Checked;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000252E File Offset: 0x0000152E
		private void _buttonClose_Click(object sender, EventArgs e)
		{
			this.SaveInRegistry();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x04000011 RID: 17
		private string strKey;

		// Token: 0x04000012 RID: 18
		private bool _showStartUpDlg;
	}
}
