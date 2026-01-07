using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace CrystalDecisions.VSDesigner.ServerExplorer
{
	// Token: 0x02000017 RID: 23
	public partial class EnterpriseNoConnectivityDialog : Form
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x00005E10 File Offset: 0x00004E10
		public EnterpriseNoConnectivityDialog()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00006108 File Offset: 0x00005108
		private void OpenUrlThreadProc()
		{
			string @string = VSShellSys.GetString("ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_LEARNURL");
			Process.Start(@string);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006128 File Offset: 0x00005128
		private void LearnMoreLinkLabel_LinkClicked(object sender, EventArgs e)
		{
			Thread thread = new Thread(new ThreadStart(this.OpenUrlThreadProc));
			thread.Start();
		}
	}
}
