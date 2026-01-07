using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003D RID: 61
	public partial class frm_BHYT_20A : Form
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0007C365 File Offset: 0x0007A565
		public frm_BHYT_20A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_20A_KeyDown;
			this.bhyT_20A1.Init();
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0007C3A4 File Offset: 0x0007A5A4
		private void frm_BHYT_20A_KeyDown(object sender, KeyEventArgs e)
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
