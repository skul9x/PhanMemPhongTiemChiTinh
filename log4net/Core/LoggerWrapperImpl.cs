using System;

namespace log4net.Core
{
	// Token: 0x0200001A RID: 26
	public abstract class LoggerWrapperImpl : ILoggerWrapper
	{
		// Token: 0x0600009F RID: 159 RVA: 0x000031EB File Offset: 0x000021EB
		protected LoggerWrapperImpl(ILogger logger)
		{
			this.m_logger = logger;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000031FA File Offset: 0x000021FA
		public virtual ILogger Logger
		{
			get
			{
				return this.m_logger;
			}
		}

		// Token: 0x04000020 RID: 32
		private readonly ILogger m_logger;
	}
}
