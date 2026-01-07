using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x02000041 RID: 65
	public partial class frm_BHYT_79A : Form
	{
		// Token: 0x060003EA RID: 1002 RVA: 0x0007CA4F File Offset: 0x0007AC4F
		public frm_BHYT_79A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_79A_KeyDown;
			this.bhyT_79A1.Init();
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0007CA90 File Offset: 0x0007AC90
		private void frm_BHYT_79A_KeyDown(object sender, KeyEventArgs e)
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
