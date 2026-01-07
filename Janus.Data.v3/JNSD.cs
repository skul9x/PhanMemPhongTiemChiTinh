using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000039 RID: 57
	internal class JNSD : IComparer, IEqualityComparer
	{
		// Token: 0x060005DE RID: 1502 RVA: 0x00012C34 File Offset: 0x00011C34
		internal JNSD(DataSourceManager manager, IJanusGroup group)
		{
			this.a = manager;
			this.a = group;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00012C4C File Offset: 0x00011C4C
		int IComparer.Compare(object x, object y)
		{
			IList list = x as IList;
			IList list2 = y as IList;
			if (list == null)
			{
				if (list2 == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (list2 == null)
				{
					return 1;
				}
				if (this.a.Fields == null || list.Count != list2.Count || list.Count != this.a.Fields.Length)
				{
					throw new InvalidOperationException();
				}
				IJanusField[] fields = this.a.Fields;
				for (int i = 0; i < fields.Length; i++)
				{
					IComparer groupComparer = fields[i].GroupComparer;
					int num = JNSA.a(this.a.CurrentCulture, list[i], list2[i], groupComparer, true, false);
					if (num != 0)
					{
						return num;
					}
				}
				return 0;
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00012CFC File Offset: 0x00011CFC
		bool IEqualityComparer.Equals(object x, object y)
		{
			return ((IComparer)this).Compare(x, y) == 0;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00012D0C File Offset: 0x00011D0C
		int IEqualityComparer.GetHashCode(object obj)
		{
			IList list = obj as IList;
			if (list == null)
			{
				return 0;
			}
			int num = 0;
			foreach (object obj2 in list)
			{
				if (obj2 != null)
				{
					num ^= obj2.GetHashCode();
				}
			}
			return num;
		}

		// Token: 0x04000151 RID: 337
		private IJanusGroup a;

		// Token: 0x04000152 RID: 338
		private DataSourceManager a;
	}
}
