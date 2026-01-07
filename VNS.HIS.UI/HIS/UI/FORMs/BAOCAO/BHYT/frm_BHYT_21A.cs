using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003E RID: 62
	public partial class frm_BHYT_21A : Form
	{
		// Token: 0x060003DE RID: 990 RVA: 0x0007C517 File Offset: 0x0007A717
		public frm_BHYT_21A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_21A_KeyDown;
			this.bhyT_21A1.Init();
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0007C558 File Offset: 0x0007A758
		private void frm_BHYT_21A_KeyDown(object sender, KeyEventArgs e)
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
