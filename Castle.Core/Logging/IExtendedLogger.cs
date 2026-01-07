using System;

namespace Castle.Core.Logging
{
	// Token: 0x0200002D RID: 45
	public interface IExtendedLogger : ILogger
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000112 RID: 274
		IContextProperties GlobalProperties { get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000113 RID: 275
		IContextProperties ThreadProperties { get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000114 RID: 276
		IContextStacks ThreadStacks { get; }
	}
}
