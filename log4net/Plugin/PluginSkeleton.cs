using System;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000C3 RID: 195
	public abstract class PluginSkeleton : IPlugin
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x0001140C File Offset: 0x0001040C
		protected PluginSkeleton(string name)
		{
			this.m_name = name;
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001141B File Offset: 0x0001041B
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00011423 File Offset: 0x00010423
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001142C File Offset: 0x0001042C
		public virtual void Attach(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00011435 File Offset: 0x00010435
		public virtual void Shutdown()
		{
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00011437 File Offset: 0x00010437
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001143F File Offset: 0x0001043F
		protected virtual ILoggerRepository LoggerRepository
		{
			get
			{
				return this.m_repository;
			}
			set
			{
				this.m_repository = value;
			}
		}

		// Token: 0x040001F8 RID: 504
		private string m_name;

		// Token: 0x040001F9 RID: 505
		private ILoggerRepository m_repository;
	}
}
