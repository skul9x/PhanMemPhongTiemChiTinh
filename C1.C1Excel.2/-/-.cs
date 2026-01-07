using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000006 RID: 6
	internal class \u009B\u008E\u0004 : Collection<\u009D\u008E\u0004>
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000045A8 File Offset: 0x00000DA8
		internal \u009B\u008E\u0004(XLSheet sheet)
		{
			this.\u0001 = sheet;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000045B8 File Offset: 0x00000DB8
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000045C0 File Offset: 0x00000DC0
		public C1XLBook Book
		{
			get
			{
				if (this.\u0001 == null)
				{
					return null;
				}
				return this.\u0001.Book;
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000045D8 File Offset: 0x00000DD8
		public int IndexOf(int row, int col)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < base.Count; i++)
			{
				\u0095\u008F\u0004 u0095_u008F_u = base[i].SharedArea;
				int key;
				if (u0095_u008F_u.Contains(row, col, out key))
				{
					dictionary.Add(key, i);
				}
			}
			int num = int.MaxValue;
			foreach (int val in dictionary.Keys)
			{
				num = Math.Min(num, val);
			}
			if (num != 2147483647)
			{
				return dictionary[num];
			}
			return -1;
		}

		// Token: 0x04000002 RID: 2
		internal XLSheet \u0001;
	}
}
