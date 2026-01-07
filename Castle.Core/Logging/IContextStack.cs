using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000031 RID: 49
	public interface IContextStack
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600014D RID: 333
		int Count { get; }

		// Token: 0x0600014E RID: 334
		void Clear();

		// Token: 0x0600014F RID: 335
		string Pop();

		// Token: 0x06000150 RID: 336
		IDisposable Push(string message);
	}
}
