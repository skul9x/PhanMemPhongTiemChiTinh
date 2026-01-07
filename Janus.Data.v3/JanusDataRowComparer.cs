using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200005E RID: 94
	public class JanusDataRowComparer : IComparer
	{
		// Token: 0x06000753 RID: 1875 RVA: 0x000152C4 File Offset: 0x000142C4
		public JanusDataRowComparer(IJanusTable table)
		{
			this.a = table;
			this.a = new JanusSortFieldBase[table.SortFields.Count];
			for (int i = 0; i < table.SortFields.Count; i++)
			{
				this.a[i] = (JanusSortFieldBase)table.SortFields[i];
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00015324 File Offset: 0x00014324
		internal bool a(ArrayList A_1)
		{
			for (int i = A_1.Count - 1; i > 0; i--)
			{
				JanusDataRow drx = A_1[i] as JanusDataRow;
				JanusDataRow dry = A_1[i - 1] as JanusDataRow;
				if (this.Compare(drx, dry) < 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00015370 File Offset: 0x00014370
		public int Compare(JanusDataRow drx, JanusDataRow dry)
		{
			this.a += 1L;
			for (int i = 0; i < this.a.Length; i++)
			{
				int num = this.a[i].a(drx.a[i], dry.a[i]);
				if (num != 0)
				{
					return num;
				}
			}
			return drx.Table.a(drx, dry);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x000153D1 File Offset: 0x000143D1
		int IComparer.Compare(object x, object y)
		{
			return this.Compare((JanusDataRow)x, (JanusDataRow)y);
		}

		// Token: 0x040001B2 RID: 434
		internal long a;

		// Token: 0x040001B3 RID: 435
		private IJanusTable a;

		// Token: 0x040001B4 RID: 436
		private JanusSortFieldBase[] a;
	}
}
