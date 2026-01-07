using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200001E RID: 30
	internal class GroupTreeEvent : EventArgs
	{
		// Token: 0x06000194 RID: 404 RVA: 0x00008CF2 File Offset: 0x00007CF2
		public GroupTreeEvent(TotallerTreeNode node)
		{
			this.node = node;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00008D0C File Offset: 0x00007D0C
		public TotallerTreeNode GroupNode
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00008D24 File Offset: 0x00007D24
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00008D3C File Offset: 0x00007D3C
		public bool Handled
		{
			get
			{
				return this.m_bHandled;
			}
			set
			{
				this.m_bHandled = value;
			}
		}

		// Token: 0x0400006B RID: 107
		private TotallerTreeNode node;

		// Token: 0x0400006C RID: 108
		private bool m_bHandled = false;
	}
}
