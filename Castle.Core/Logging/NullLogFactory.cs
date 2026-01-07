using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class NullLogFactory : AbstractLoggerFactory
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00002C19 File Offset: 0x00001C19
		public override ILogger Create(string name)
		{
			return NullLogger.Instance;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002C20 File Offset: 0x00001C20
		public override ILogger Create(string name, LoggerLevel level)
		{
			return NullLogger.Instance;
		}
	}
}
