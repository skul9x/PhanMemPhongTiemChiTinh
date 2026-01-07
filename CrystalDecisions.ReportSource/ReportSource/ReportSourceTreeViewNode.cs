using System;
using System.Windows.Forms;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200001C RID: 28
	public class ReportSourceTreeViewNode : TreeNode
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00007D46 File Offset: 0x00006D46
		public ReportSourceTreeViewNode()
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00007D58 File Offset: 0x00006D58
		public ReportSourceTreeViewNode(string Text) : base(Text)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00007D6C File Offset: 0x00006D6C
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00007D84 File Offset: 0x00006D84
		public bool Selectable
		{
			get
			{
				return this.m_bSelectable;
			}
			set
			{
				this.m_bSelectable = value;
			}
		}

		// Token: 0x0400006D RID: 109
		private bool m_bSelectable = false;
	}
}
