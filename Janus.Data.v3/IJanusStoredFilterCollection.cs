using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000068 RID: 104
	public interface IJanusStoredFilterCollection : IEnumerable
	{
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060007B7 RID: 1975
		IJanusTable Table { get; }

		// Token: 0x1700021D RID: 541
		IJanusStoredFilter this[int index]
		{
			get;
		}

		// Token: 0x1700021E RID: 542
		IJanusStoredFilter this[string key]
		{
			get;
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060007BA RID: 1978
		int Count { get; }

		// Token: 0x060007BB RID: 1979
		void Clear();

		// Token: 0x060007BC RID: 1980
		int Add(IJanusStoredFilter storedFilter);

		// Token: 0x060007BD RID: 1981
		void Remove(IJanusStoredFilter storedFilter);

		// Token: 0x060007BE RID: 1982
		void Remove(string key);

		// Token: 0x060007BF RID: 1983
		void RemoveAt(int index);
	}
}
