using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200001F RID: 31
	public class GroupNodeControl : TreeNode
	{
		// Token: 0x06000198 RID: 408 RVA: 0x00008D46 File Offset: 0x00007D46
		public GroupNodeControl(TotallerTreeNode node)
		{
			this.node = node;
			this.InitGroupNodeControl();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00008D66 File Offset: 0x00007D66
		private void InitGroupNodeControl()
		{
			base.Text = this.node.GroupName;
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00008D7C File Offset: 0x00007D7C
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00008D94 File Offset: 0x00007D94
		public TotallerTreeNode GroupNode
		{
			get
			{
				return this.node;
			}
			set
			{
				this.node = value;
			}
		}

		// Token: 0x0400006D RID: 109
		private TotallerTreeNode node = null;
	}
}
