using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.Tab;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT
{
	// Token: 0x0200003A RID: 58
	public partial class frm_BHYT : Form
	{
		// Token: 0x060003CD RID: 973 RVA: 0x0007B6B8 File Offset: 0x000798B8
		public frm_BHYT()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_BHYT_KeyDown;
			this.TabBHYT.SelectedTabChanged += this.TabBHYT_SelectedTabChanged;
			this.bhyT_79A1.Init();
			this.bhyT_14A1.Init();
			this.bhyT_05A1.Init();
			this.bhyT_25A1.Init();
			this.bhyT_21A1.Init();
			this.bhyT_20A1.Init();
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0007B756 File Offset: 0x00079956
		private void TabBHYT_SelectedTabChanged(object sender, TabEventArgs e)
		{
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0007B75C File Offset: 0x0007995C
		private void frm_BHYT_KeyDown(object sender, KeyEventArgs e)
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
