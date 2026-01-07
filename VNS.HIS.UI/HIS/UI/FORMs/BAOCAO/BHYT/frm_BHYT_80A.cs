using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x02000040 RID: 64
	public partial class frm_BHYT_80A : Form
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0007C89D File Offset: 0x0007AA9D
		public frm_BHYT_80A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_80A_KeyDown;
			this.bhyT_80A1.Init();
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0007C8DC File Offset: 0x0007AADC
		private void frm_BHYT_80A_KeyDown(object sender, KeyEventArgs e)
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
