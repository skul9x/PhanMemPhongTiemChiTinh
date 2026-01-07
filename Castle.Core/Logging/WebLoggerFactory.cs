using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class WebLoggerFactory : AbstractLoggerFactory
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00002C8B File Offset: 0x00001C8B
		public override ILogger Create(string name)
		{
			return new WebLogger(name);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002C93 File Offset: 0x00001C93
		public override ILogger Create(string name, LoggerLevel level)
		{
			return new WebLogger(name, level);
		}
	}
}
