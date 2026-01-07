using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000021 RID: 33
	public interface IExtendedLoggerFactory : ILoggerFactory
	{
		// Token: 0x06000077 RID: 119
		IExtendedLogger Create(Type type);

		// Token: 0x06000078 RID: 120
		IExtendedLogger Create(string name);

		// Token: 0x06000079 RID: 121
		IExtendedLogger Create(Type type, LoggerLevel level);

		// Token: 0x0600007A RID: 122
		IExtendedLogger Create(string name, LoggerLevel level);
	}
}
