using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using VNS.Libs;

namespace CIS.CoreApp
{
	// Token: 0x02000016 RID: 22
	public partial class frm_Profile : Form
	{
		// Token: 0x060000DE RID: 222 RVA: 0x0000EF2E File Offset: 0x0000D12E
		public frm_Profile()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000EF4E File Offset: 0x0000D14E
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}
	}
}
