using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200004C RID: 76
	public interface IJanusGroupCollection : IEnumerable
	{
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000652 RID: 1618
		IJanusTable Table { get; }

		// Token: 0x170001C0 RID: 448
		IJanusGroup this[int index]
		{
			get;
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000654 RID: 1620
		int Count { get; }

		// Token: 0x06000655 RID: 1621
		void Clear();

		// Token: 0x06000656 RID: 1622
		int Add(IJanusGroup group);

		// Token: 0x06000657 RID: 1623
		IJanusGroup Add(IJanusField field, SortOrder sortOrder);

		// Token: 0x06000658 RID: 1624
		void Remove(IJanusGroup group);

		// Token: 0x06000659 RID: 1625
		void RemoveAt(int index);
	}
}
