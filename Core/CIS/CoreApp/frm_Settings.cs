using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CIS2008;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using VNS.Libs;
using VNS.Properties;

namespace CIS.CoreApp
{
	// Token: 0x02000017 RID: 23
	public partial class frm_Settings : Form
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x0000F496 File Offset: 0x0000D696
		public frm_Settings()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cmdLoadSysparams.Click += this.cmdLoadSysparams_Click;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000F4CE File Offset: 0x0000D6CE
		private void frm_Settings_Load(object sender, EventArgs e)
		{
			this.grdProperties.SelectedObject = PropertyLib._AppProperties;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		private void cmdLoadSysparams_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Sysparams frm_Sysparams = new frm_Sysparams();
				frm_Sysparams.ShowDialog();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000F528 File Offset: 0x0000D728
		private void cmdOK_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
			base.DialogResult = DialogResult.OK;
			base.Close();
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
			toolStripMenuItem.Click += this.a_Click;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000F569 File Offset: 0x0000D769
		private void a_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000F56C File Offset: 0x0000D76C
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000F580 File Offset: 0x0000D780
		private void cmdPrintSettings_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._MayInProperties);
			frm_Properties.ShowDialog();
		}
	}
}
