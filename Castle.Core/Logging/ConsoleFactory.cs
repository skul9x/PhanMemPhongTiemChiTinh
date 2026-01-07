using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public class ConsoleFactory : MarshalByRefObject, ILoggerFactory
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00002BA1 File Offset: 0x00001BA1
		public ILogger Create(Type type)
		{
			return new ConsoleLogger(type.FullName);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002BAE File Offset: 0x00001BAE
		public ILogger Create(string name)
		{
			return new ConsoleLogger(name);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002BB6 File Offset: 0x00001BB6
		public ILogger Create(Type type, LoggerLevel level)
		{
			return new ConsoleLogger(type.Name, level);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002BC4 File Offset: 0x00001BC4
		public ILogger Create(string name, LoggerLevel level)
		{
			return new ConsoleLogger(name, level);
		}
	}
}
