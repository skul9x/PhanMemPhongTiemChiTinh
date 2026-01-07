using System;
using System.Reflection;
using System.Security;
using System.Text;
using log4net.Repository;
using log4net.Repository.Hierarchy;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000109 RID: 265
	public sealed class LoggerManager
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x00015CAA File Offset: 0x00014CAA
		private LoggerManager()
		{
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00015CB4 File Offset: 0x00014CB4
		static LoggerManager()
		{
			try
			{
				LoggerManager.RegisterAppDomainEvents();
			}
			catch (SecurityException)
			{
				LogLog.Debug("LoggerManager: Security Exception (ControlAppDomain LinkDemand) while trying to register Shutdown handler with the AppDomain. LoggerManager.Shutdown() will not be called automatically when the AppDomain exits. It must be called programmatically.");
			}
			LogLog.Debug(LoggerManager.GetVersionInfo());
			string appSetting = SystemInfo.GetAppSetting("log4net.RepositorySelector");
			if (appSetting != null && appSetting.Length > 0)
			{
				Type type = null;
				try
				{
					type = SystemInfo.GetTypeFromString(appSetting, false, true);
				}
				catch (Exception exception)
				{
					LogLog.Error("LoggerManager: Exception while resolving RepositorySelector Type [" + appSetting + "]", exception);
				}
				if (type != null)
				{
					object obj = null;
					try
					{
						obj = Activator.CreateInstance(type);
					}
					catch (Exception exception2)
					{
						LogLog.Error("LoggerManager: Exception while creating RepositorySelector [" + type.FullName + "]", exception2);
					}
					if (obj != null && obj is IRepositorySelector)
					{
						LoggerManager.s_repositorySelector = (IRepositorySelector)obj;
					}
					else
					{
						LogLog.Error("LoggerManager: RepositorySelector Type [" + type.FullName + "] is not an IRepositorySelector");
					}
				}
			}
			if (LoggerManager.s_repositorySelector == null)
			{
				LoggerManager.s_repositorySelector = new DefaultRepositorySelector(typeof(Hierarchy));
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00015DC8 File Offset: 0x00014DC8
		private static void RegisterAppDomainEvents()
		{
			AppDomain.CurrentDomain.ProcessExit += LoggerManager.OnProcessExit;
			AppDomain.CurrentDomain.DomainUnload += LoggerManager.OnDomainUnload;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00015DF6 File Offset: 0x00014DF6
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(string repository)
		{
			return LoggerManager.GetRepository(repository);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00015DFE File Offset: 0x00014DFE
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(Assembly repositoryAssembly)
		{
			return LoggerManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00015E06 File Offset: 0x00014E06
		public static ILoggerRepository GetRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00015E21 File Offset: 0x00014E21
		public static ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00015E3C File Offset: 0x00014E3C
		public static ILogger Exists(string repository, string name)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).Exists(name);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00015E6B File Offset: 0x00014E6B
		public static ILogger Exists(Assembly repositoryAssembly, string name)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).Exists(name);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00015E9A File Offset: 0x00014E9A
		public static ILogger[] GetCurrentLoggers(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetCurrentLoggers();
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00015EBA File Offset: 0x00014EBA
		public static ILogger[] GetCurrentLoggers(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetCurrentLoggers();
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00015EDA File Offset: 0x00014EDA
		public static ILogger GetLogger(string repository, string name)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetLogger(name);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00015F09 File Offset: 0x00014F09
		public static ILogger GetLogger(Assembly repositoryAssembly, string name)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetLogger(name);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00015F38 File Offset: 0x00014F38
		public static ILogger GetLogger(string repository, Type type)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetLogger(type.FullName);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00015F6C File Offset: 0x00014F6C
		public static ILogger GetLogger(Assembly repositoryAssembly, Type type)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetLogger(type.FullName);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00015FA0 File Offset: 0x00014FA0
		public static void Shutdown()
		{
			foreach (ILoggerRepository loggerRepository in LoggerManager.GetAllRepositories())
			{
				loggerRepository.Shutdown();
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00015FCB File Offset: 0x00014FCB
		public static void ShutdownRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			LoggerManager.RepositorySelector.GetRepository(repository).Shutdown();
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00015FEB File Offset: 0x00014FEB
		public static void ShutdownRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).Shutdown();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0001600B File Offset: 0x0001500B
		public static void ResetConfiguration(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			LoggerManager.RepositorySelector.GetRepository(repository).ResetConfiguration();
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0001602B File Offset: 0x0001502B
		public static void ResetConfiguration(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).ResetConfiguration();
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001604B File Offset: 0x0001504B
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00016053 File Offset: 0x00015053
		public static ILoggerRepository CreateRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repository, null);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001606F File Offset: 0x0001506F
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00016078 File Offset: 0x00015078
		public static ILoggerRepository CreateRepository(string repository, Type repositoryType)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (repositoryType == null)
			{
				throw new ArgumentNullException("repositoryType");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repository, repositoryType);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000160A2 File Offset: 0x000150A2
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000160AB File Offset: 0x000150AB
		public static ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (repositoryType == null)
			{
				throw new ArgumentNullException("repositoryType");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x000160D5 File Offset: 0x000150D5
		public static ILoggerRepository[] GetAllRepositories()
		{
			return LoggerManager.RepositorySelector.GetAllRepositories();
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x000160E1 File Offset: 0x000150E1
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x000160E8 File Offset: 0x000150E8
		public static IRepositorySelector RepositorySelector
		{
			get
			{
				return LoggerManager.s_repositorySelector;
			}
			set
			{
				LoggerManager.s_repositorySelector = value;
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x000160F0 File Offset: 0x000150F0
		private static string GetVersionInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			stringBuilder.Append("log4net assembly [").Append(executingAssembly.FullName).Append("]. ");
			stringBuilder.Append("Loaded from [").Append(SystemInfo.AssemblyLocationInfo(executingAssembly)).Append("]. ");
			stringBuilder.Append("(.NET Runtime [").Append(Environment.Version.ToString()).Append("]");
			stringBuilder.Append(" on ").Append(Environment.OSVersion.ToString());
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001619D File Offset: 0x0001519D
		private static void OnDomainUnload(object sender, EventArgs e)
		{
			LoggerManager.Shutdown();
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x000161A4 File Offset: 0x000151A4
		private static void OnProcessExit(object sender, EventArgs e)
		{
			LoggerManager.Shutdown();
		}

		// Token: 0x04000295 RID: 661
		private static IRepositorySelector s_repositorySelector;
	}
}
