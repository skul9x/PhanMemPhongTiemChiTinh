using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200004D RID: 77
	public interface IJanusCustomGroupRowCollection : IEnumerable
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600065A RID: 1626
		int Count { get; }

		// Token: 0x170001C3 RID: 451
		IJanusCustomGroupRow this[int index]
		{
			get;
		}

		// Token: 0x0600065C RID: 1628
		int Add(IJanusCustomGroupRow customGroupRow);

		// Token: 0x0600065D RID: 1629
		void Clear();

		// Token: 0x0600065E RID: 1630
		void Remove(IJanusCustomGroupRow customGroupRow);

		// Token: 0x0600065F RID: 1631
		void RemoveAt(int index);

		// Token: 0x06000660 RID: 1632
		void Insert(int index, IJanusCustomGroupRow customGroupRow);
	}
}
