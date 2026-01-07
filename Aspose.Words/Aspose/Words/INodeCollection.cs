using System;
using System.Collections;

namespace Aspose.Words
{
	// Token: 0x02000062 RID: 98
	public interface INodeCollection
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060005C8 RID: 1480
		int Count { get; }

		// Token: 0x1700023E RID: 574
		Node this[int index]
		{
			get;
		}

		// Token: 0x060005CA RID: 1482
		IEnumerator GetEnumerator();
	}
}
