using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x02000039 RID: 57
	public partial class frm_BHYT_19A : Form
	{
		// Token: 0x060003C9 RID: 969 RVA: 0x0007B505 File Offset: 0x00079705
		public frm_BHYT_19A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_19A_KeyDown;
			this.bhyT_19A.Init();
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0007B544 File Offset: 0x00079744
		private void frm_BHYT_19A_KeyDown(object sender, KeyEventArgs e)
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
