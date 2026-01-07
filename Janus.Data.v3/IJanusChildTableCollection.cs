using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000021 RID: 33
	public interface IJanusChildTableCollection : IEnumerable
	{
		// Token: 0x06000365 RID: 869
		int Add(IJanusTable table);

		// Token: 0x170000E3 RID: 227
		IJanusTable this[int index]
		{
			get;
		}

		// Token: 0x170000E4 RID: 228
		IJanusTable this[string key]
		{
			get;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000368 RID: 872
		int Count { get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000369 RID: 873
		IJanusTable ParentTable { get; }

		// Token: 0x0600036A RID: 874
		void Clear();

		// Token: 0x0600036B RID: 875
		void Remove(IJanusTable table);

		// Token: 0x0600036C RID: 876
		void Remove(string key);

		// Token: 0x0600036D RID: 877
		void RemoveAt(int index);
	}
}
