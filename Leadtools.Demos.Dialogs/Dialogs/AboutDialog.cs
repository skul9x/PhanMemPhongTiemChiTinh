using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;

namespace Leadtools.Demos.Dialogs
{
	// Token: 0x02000005 RID: 5
	public partial class AboutDialog : Form
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000020F4 File Offset: 0x000010F4
		public AboutDialog(string demoName, ProgrammingInterface programminginterface)
		{
			this.InitializeComponent();
			this._demoName = demoName;
			this._programminginterface = programminginterface;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002332 File Offset: 0x00001332
		private static bool Is64Process()
		{
			return IntPtr.Size == 8;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000233C File Offset: 0x0000133C
		private void AboutDialog_Load(object sender, EventArgs e)
		{
			string text;
			if (!AboutDialog.Is64Process())
			{
				text = "32";
			}
			else
			{
				text = "64";
			}
			string text2;
			if (this._programminginterface == ProgrammingInterface.CS)
			{
				text2 = "C#";
			}
			else
			{
				text2 = "VB.NET";
			}
			this._tb1.Text = string.Format("LEADTOOLS For .NET{1}{1}{3} {0} {2} bit Demo{1}{1}Copyright © 1991-2015 LEAD Technologies, Inc.{1}ALL RIGHTS RESERVED.{1}", new object[]
			{
				this._demoName,
				Environment.NewLine,
				text,
				text2
			});
			base.CenterToParent();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023B8 File Offset: 0x000013B8
		private void ll_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			LinkLabel linkLabel = sender as LinkLabel;
			if (linkLabel != null)
			{
				Process.Start(linkLabel.Text);
			}
		}

		// Token: 0x0400000F RID: 15
		private string _demoName;

		// Token: 0x04000010 RID: 16
		private ProgrammingInterface _programminginterface;
	}
}
