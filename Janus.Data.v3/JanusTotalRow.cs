using System;

namespace Janus.Data
{
	// Token: 0x02000049 RID: 73
	public class JanusTotalRow : JanusRow
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x00013580 File Offset: 0x00012580
		internal JanusTotalRow(JanusRow parentRow)
		{
			this.a = parentRow;
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001358F File Offset: 0x0001258F
		public override JanusTableBase Table
		{
			get
			{
				return this.a.Table;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001359C File Offset: 0x0001259C
		public override JanusRow ParentRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x000135A4 File Offset: 0x000125A4
		public override JanusGroupBase Group
		{
			get
			{
				if (this.a is JanusGroupRow)
				{
					return this.a.Group;
				}
				return null;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000135C0 File Offset: 0x000125C0
		public override bool IsRowVisible()
		{
			JanusGroupRow janusGroupRow = this.a as JanusGroupRow;
			if (janusGroupRow != null && this.Table != null && this.Table.a() == GroupTotals.Always)
			{
				return janusGroupRow.IsRowVisible();
			}
			return base.IsRowVisible();
		}

		// Token: 0x04000182 RID: 386
		private new JanusRow a;
	}
}
