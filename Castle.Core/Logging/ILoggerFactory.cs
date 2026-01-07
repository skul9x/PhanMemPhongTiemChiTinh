using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000020 RID: 32
	public interface ILoggerFactory
	{
		// Token: 0x06000073 RID: 115
		ILogger Create(Type type);

		// Token: 0x06000074 RID: 116
		ILogger Create(string name);

		// Token: 0x06000075 RID: 117
		ILogger Create(Type type, LoggerLevel level);

		// Token: 0x06000076 RID: 118
		ILogger Create(string name, LoggerLevel level);
	}
}
