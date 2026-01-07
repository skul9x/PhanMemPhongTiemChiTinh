using System;
using log4net.Core;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x02000053 RID: 83
	internal class DefaultLoggerFactory : ILoggerFactory
	{
		// Token: 0x06000208 RID: 520 RVA: 0x00006090 File Offset: 0x00005090
		internal DefaultLoggerFactory()
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00006098 File Offset: 0x00005098
		public Logger CreateLogger(string name)
		{
			if (name == null)
			{
				return new RootLogger(Level.Debug);
			}
			return new DefaultLoggerFactory.LoggerImpl(name);
		}

		// Token: 0x02000056 RID: 86
		internal sealed class LoggerImpl : Logger
		{
			// Token: 0x0600022A RID: 554 RVA: 0x000066C9 File Offset: 0x000056C9
			internal LoggerImpl(string name) : base(name)
			{
			}
		}
	}
}
