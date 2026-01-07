using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000061 RID: 97
	public interface IJanusGroupTotalCollection : IEnumerable
	{
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000787 RID: 1927
		IJanusTable Table { get; }

		// Token: 0x17000215 RID: 533
		IJanusGroupTotal this[int index]
		{
			get;
		}

		// Token: 0x17000216 RID: 534
		IJanusGroupTotal this[string key]
		{
			get;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600078A RID: 1930
		int Count { get; }

		// Token: 0x0600078B RID: 1931
		int Add(IJanusGroupTotal groupTotal);

		// Token: 0x0600078C RID: 1932
		void Remove(IJanusGroupTotal groupTotal);

		// Token: 0x0600078D RID: 1933
		void Remove(string key);

		// Token: 0x0600078E RID: 1934
		void RemoveAt(int index);

		// Token: 0x0600078F RID: 1935
		void Clear();
	}
}
