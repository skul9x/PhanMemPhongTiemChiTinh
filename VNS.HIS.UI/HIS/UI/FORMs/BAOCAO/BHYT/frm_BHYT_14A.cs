using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003C RID: 60
	public partial class frm_BHYT_14A : Form
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0007C195 File Offset: 0x0007A395
		public frm_BHYT_14A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_14A_KeyDown;
			this.bhyT_14A1.Init();
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0007C1D4 File Offset: 0x0007A3D4
		private void frm_BHYT_14A_KeyDown(object sender, KeyEventArgs e)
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
