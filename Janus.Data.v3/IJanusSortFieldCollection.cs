using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000052 RID: 82
	public interface IJanusSortFieldCollection : IEnumerable
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000684 RID: 1668
		IJanusTable Table { get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000685 RID: 1669
		int Count { get; }

		// Token: 0x170001DA RID: 474
		IJanusSortField this[int index]
		{
			get;
		}

		// Token: 0x06000687 RID: 1671
		int Add(IJanusSortField sortField);

		// Token: 0x06000688 RID: 1672
		void Clear();

		// Token: 0x06000689 RID: 1673
		void Remove(IJanusSortField sortField);

		// Token: 0x0600068A RID: 1674
		void RemoveAt(int index);
	}
}
