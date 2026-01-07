using System;
using System.Collections;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x02000108 RID: 264
	public class WrapperMap
	{
		// Token: 0x06000750 RID: 1872 RVA: 0x00015B5C File Offset: 0x00014B5C
		public WrapperMap(WrapperCreationHandler createWrapperHandler)
		{
			this.m_createWrapperHandler = createWrapperHandler;
			this.m_shutdownHandler = new LoggerRepositoryShutdownEventHandler(this.ILoggerRepository_Shutdown);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00015B88 File Offset: 0x00014B88
		public virtual ILoggerWrapper GetWrapper(ILogger logger)
		{
			if (logger == null)
			{
				return null;
			}
			ILoggerWrapper result;
			lock (this)
			{
				Hashtable hashtable = (Hashtable)this.m_repositories[logger.Repository];
				if (hashtable == null)
				{
					hashtable = new Hashtable();
					this.m_repositories[logger.Repository] = hashtable;
					logger.Repository.ShutdownEvent += this.m_shutdownHandler;
				}
				ILoggerWrapper loggerWrapper = hashtable[logger] as ILoggerWrapper;
				if (loggerWrapper == null)
				{
					loggerWrapper = this.CreateNewWrapperObject(logger);
					hashtable[logger] = loggerWrapper;
				}
				result = loggerWrapper;
			}
			return result;
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00015C24 File Offset: 0x00014C24
		protected Hashtable Repositories
		{
			get
			{
				return this.m_repositories;
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00015C2C File Offset: 0x00014C2C
		protected virtual ILoggerWrapper CreateNewWrapperObject(ILogger logger)
		{
			if (this.m_createWrapperHandler != null)
			{
				return this.m_createWrapperHandler(logger);
			}
			return null;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00015C44 File Offset: 0x00014C44
		protected virtual void RepositoryShutdown(ILoggerRepository repository)
		{
			lock (this)
			{
				this.m_repositories.Remove(repository);
				repository.ShutdownEvent -= this.m_shutdownHandler;
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00015C8C File Offset: 0x00014C8C
		private void ILoggerRepository_Shutdown(object sender, EventArgs e)
		{
			ILoggerRepository loggerRepository = sender as ILoggerRepository;
			if (loggerRepository != null)
			{
				this.RepositoryShutdown(loggerRepository);
			}
		}

		// Token: 0x04000292 RID: 658
		private readonly Hashtable m_repositories = new Hashtable();

		// Token: 0x04000293 RID: 659
		private readonly WrapperCreationHandler m_createWrapperHandler;

		// Token: 0x04000294 RID: 660
		private readonly LoggerRepositoryShutdownEventHandler m_shutdownHandler;
	}
}
