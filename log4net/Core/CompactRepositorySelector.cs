using System;
using System.Collections;
using System.Reflection;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x0200001C RID: 28
	public class CompactRepositorySelector : IRepositorySelector
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000A9 RID: 169 RVA: 0x00003202 File Offset: 0x00002202
		// (remove) Token: 0x060000AA RID: 170 RVA: 0x0000321B File Offset: 0x0000221B
		private event LoggerRepositoryCreationEventHandler m_loggerRepositoryCreatedEvent;

		// Token: 0x060000AB RID: 171 RVA: 0x00003234 File Offset: 0x00002234
		public CompactRepositorySelector(Type defaultRepositoryType)
		{
			if (defaultRepositoryType == null)
			{
				throw new ArgumentNullException("defaultRepositoryType");
			}
			if (!typeof(ILoggerRepository).IsAssignableFrom(defaultRepositoryType))
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("defaultRepositoryType", defaultRepositoryType, "Parameter: defaultRepositoryType, Value: [" + defaultRepositoryType + "] out of range. Argument must implement the ILoggerRepository interface");
			}
			this.m_defaultRepositoryType = defaultRepositoryType;
			LogLog.Debug("CompactRepositorySelector: defaultRepositoryType [" + this.m_defaultRepositoryType + "]");
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000032AF File Offset: 0x000022AF
		public ILoggerRepository GetRepository(Assembly assembly)
		{
			return this.CreateRepository(assembly, this.m_defaultRepositoryType);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000032C0 File Offset: 0x000022C0
		public ILoggerRepository GetRepository(string repositoryName)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository == null)
				{
					throw new LogException("Repository [" + repositoryName + "] is NOT defined.");
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000332C File Offset: 0x0000232C
		public ILoggerRepository CreateRepository(Assembly assembly, Type repositoryType)
		{
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap["log4net-default-repository"] as ILoggerRepository;
				if (loggerRepository == null)
				{
					loggerRepository = this.CreateRepository("log4net-default-repository", repositoryType);
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003390 File Offset: 0x00002390
		public ILoggerRepository CreateRepository(string repositoryName, Type repositoryType)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository != null)
				{
					throw new LogException("Repository [" + repositoryName + "] is already defined. Repositories cannot be redefined.");
				}
				LogLog.Debug(string.Concat(new object[]
				{
					"DefaultRepositorySelector: Creating repository [",
					repositoryName,
					"] using type [",
					repositoryType,
					"]"
				}));
				loggerRepository = (ILoggerRepository)Activator.CreateInstance(repositoryType);
				loggerRepository.Name = repositoryName;
				this.m_name2repositoryMap[repositoryName] = loggerRepository;
				this.OnLoggerRepositoryCreatedEvent(loggerRepository);
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003460 File Offset: 0x00002460
		public bool ExistsRepository(string repositoryName)
		{
			bool result;
			lock (this)
			{
				result = this.m_name2repositoryMap.ContainsKey(repositoryName);
			}
			return result;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000349C File Offset: 0x0000249C
		public ILoggerRepository[] GetAllRepositories()
		{
			ILoggerRepository[] result;
			lock (this)
			{
				ICollection values = this.m_name2repositoryMap.Values;
				ILoggerRepository[] array = new ILoggerRepository[values.Count];
				values.CopyTo(array, 0);
				result = array;
			}
			return result;
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000B2 RID: 178 RVA: 0x000034F0 File Offset: 0x000024F0
		// (remove) Token: 0x060000B3 RID: 179 RVA: 0x00003509 File Offset: 0x00002509
		public event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent
		{
			add
			{
				this.m_loggerRepositoryCreatedEvent = (LoggerRepositoryCreationEventHandler)Delegate.Combine(this.m_loggerRepositoryCreatedEvent, value);
			}
			remove
			{
				this.m_loggerRepositoryCreatedEvent = (LoggerRepositoryCreationEventHandler)Delegate.Remove(this.m_loggerRepositoryCreatedEvent, value);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003524 File Offset: 0x00002524
		protected virtual void OnLoggerRepositoryCreatedEvent(ILoggerRepository repository)
		{
			LoggerRepositoryCreationEventHandler loggerRepositoryCreatedEvent = this.m_loggerRepositoryCreatedEvent;
			if (loggerRepositoryCreatedEvent != null)
			{
				loggerRepositoryCreatedEvent(this, new LoggerRepositoryCreationEventArgs(repository));
			}
		}

		// Token: 0x04000021 RID: 33
		private const string DefaultRepositoryName = "log4net-default-repository";

		// Token: 0x04000022 RID: 34
		private readonly Hashtable m_name2repositoryMap = new Hashtable();

		// Token: 0x04000023 RID: 35
		private readonly Type m_defaultRepositoryType;
	}
}
