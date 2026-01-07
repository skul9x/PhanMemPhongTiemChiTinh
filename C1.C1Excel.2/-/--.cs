using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000007 RID: 7
	internal class \u0090\u0001\u0010 : Collection<\u009D\u008E\u0004>
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00004684 File Offset: 0x00000E84
		internal \u0090\u0001\u0010(XLSheet sheet)
		{
			this.\u0001 = sheet;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00004694 File Offset: 0x00000E94
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000469C File Offset: 0x00000E9C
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

		// Token: 0x06000015 RID: 21 RVA: 0x000046B4 File Offset: 0x00000EB4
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

		// Token: 0x04000003 RID: 3
		internal XLSheet \u0001;
	}
}
