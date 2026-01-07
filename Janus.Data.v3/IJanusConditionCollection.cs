using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200006D RID: 109
	public interface IJanusConditionCollection : IEnumerable
	{
		// Token: 0x1700023D RID: 573
		IJanusCondition this[int index]
		{
			get;
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600082F RID: 2095
		int Count { get; }
	}
}
