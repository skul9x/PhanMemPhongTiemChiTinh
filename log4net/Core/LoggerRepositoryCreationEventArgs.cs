using System;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x020000B6 RID: 182
	public class LoggerRepositoryCreationEventArgs : EventArgs
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x00010523 File Offset: 0x0000F523
		public LoggerRepositoryCreationEventArgs(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00010532 File Offset: 0x0000F532
		public ILoggerRepository LoggerRepository
		{
			get
			{
				return this.m_repository;
			}
		}

		// Token: 0x040001E5 RID: 485
		private ILoggerRepository m_repository;
	}
}
