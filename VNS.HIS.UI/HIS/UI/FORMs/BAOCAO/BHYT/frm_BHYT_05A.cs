using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003B RID: 59
	public partial class frm_BHYT_05A : Form
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x0007BFC3 File Offset: 0x0007A1C3
		public frm_BHYT_05A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_05A_KeyDown;
			this.bhyT_05A1.Init();
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0007C004 File Offset: 0x0007A204
		private void frm_BHYT_05A_KeyDown(object sender, KeyEventArgs e)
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
