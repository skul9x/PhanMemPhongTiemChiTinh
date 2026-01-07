using System;
using System.Collections;
using Aspose.Words.NS026;

namespace Aspose.Words.Lists
{
	// Token: 0x0200006C RID: 108
	public class ListLevelCollection : IEnumerable
	{
		// Token: 0x06000637 RID: 1591 RVA: 0x0000EE90 File Offset: 0x0000D090
		internal ListLevelCollection()
		{
			this.f0001e8 = new ArrayList();
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0000EEA4 File Offset: 0x0000D0A4
		internal ListLevelCollection(DocumentBase document, enum0001cf listType)
		{
			int num = ListLevelCollection.m000c2d(listType);
			this.f0001e8 = new ArrayList(num);
			for (int i = 0; i < num; i++)
			{
				this.f0001e8.Add(new ListLevel(document, i));
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0000EEEC File Offset: 0x0000D0EC
		internal void m000063(ListLevel p0)
		{
			this.f0001e8.Add(p0);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0000EEFC File Offset: 0x0000D0FC
		private static int m000c2d(enum0001cf p0)
		{
			switch (p0)
			{
			case enum0001cf.f00098d:
				return 1;
			case enum0001cf.f00098e:
			case enum0001cf.f00098f:
				return 9;
			default:
				throw new InvalidOperationException(string.Intern("Unknown list type."));
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0000EF38 File Offset: 0x0000D138
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.GetEnumerator();
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0000EF48 File Offset: 0x0000D148
		internal ListLevel m000c1e(int p0)
		{
			return this[this.m000c2e(p0)];
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0000EF58 File Offset: 0x0000D158
		internal int m000c2e(int p0)
		{
			return Math.Min(p0, this.Count - 1);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0000EF68 File Offset: 0x0000D168
		internal ListLevelCollection m0000f3(DocumentBase p0)
		{
			ListLevelCollection listLevelCollection = (ListLevelCollection)base.MemberwiseClone();
			listLevelCollection.f0001e8 = new ArrayList(this.f0001e8.Count);
			foreach (object obj in this.f0001e8)
			{
				ListLevel listLevel = (ListLevel)obj;
				listLevelCollection.f0001e8.Add(listLevel.m0000f3(p0));
			}
			return listLevelCollection;
		}

		// Token: 0x17000267 RID: 615
		public ListLevel this[int index]
		{
			get
			{
				return (ListLevel)this.f0001e8[index];
			}
			set
			{
				this.f0001e8[index] = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000F014 File Offset: 0x0000D214
		public int Count
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x0400039F RID: 927
		private ArrayList f0001e8;
	}
}
