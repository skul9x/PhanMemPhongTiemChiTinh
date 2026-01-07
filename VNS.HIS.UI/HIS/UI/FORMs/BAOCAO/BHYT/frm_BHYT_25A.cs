using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003F RID: 63
	public partial class frm_BHYT_25A : Form
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0007C6CB File Offset: 0x0007A8CB
		public frm_BHYT_25A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_25A_KeyDown;
			this.bhyT_25A1.Init();
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0007C70C File Offset: 0x0007A90C
		private void frm_BHYT_25A_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}
	}
}
