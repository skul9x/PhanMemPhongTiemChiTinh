using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000057 RID: 87
	public interface IJanusCustomGroupCollection : IEnumerable
	{
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006CC RID: 1740
		IJanusTable Table { get; }

		// Token: 0x170001EB RID: 491
		IJanusCustomGroup this[int index]
		{
			get;
		}

		// Token: 0x170001EC RID: 492
		IJanusCustomGroup this[string key]
		{
			get;
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006CF RID: 1743
		int Count { get; }

		// Token: 0x060006D0 RID: 1744
		void Clear();

		// Token: 0x060006D1 RID: 1745
		int Add(IJanusCustomGroup customGroup);

		// Token: 0x060006D2 RID: 1746
		void RemoveAt(int index);

		// Token: 0x060006D3 RID: 1747
		void Remove(IJanusCustomGroup customGroup);

		// Token: 0x060006D4 RID: 1748
		void Remove(string key);

		// Token: 0x060006D5 RID: 1749
		void Insert(int index, IJanusCustomGroup customGroup);
	}
}
