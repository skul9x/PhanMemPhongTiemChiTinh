using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;
using Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000029 RID: 41
	public static class DatabaseFactory
	{
		// Token: 0x06000113 RID: 275 RVA: 0x000055C0 File Offset: 0x000045C0
		public static Database CreateDatabase()
		{
			Database result;
			try
			{
				DatabaseProviderFactory databaseProviderFactory = new DatabaseProviderFactory(ConfigurationSourceFactory.Create());
				result = databaseProviderFactory.CreateDefault();
			}
			catch (ConfigurationErrorsException configurationException)
			{
				DatabaseFactory.TryLogConfigurationError(configurationException, "default");
				throw;
			}
			return result;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005600 File Offset: 0x00004600
		public static Database CreateDatabase(string name)
		{
			Database result;
			try
			{
				DatabaseProviderFactory databaseProviderFactory = new DatabaseProviderFactory(ConfigurationSourceFactory.Create());
				result = databaseProviderFactory.Create(name);
			}
			catch (ConfigurationErrorsException configurationException)
			{
				DatabaseFactory.TryLogConfigurationError(configurationException, name);
				throw;
			}
			return result;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005640 File Offset: 0x00004640
		private static void TryLogConfigurationError(ConfigurationErrorsException configurationException, string instanceName)
		{
			try
			{
				DefaultDataEventLogger defaultDataEventLogger = EnterpriseLibraryFactory.BuildUp<DefaultDataEventLogger>();
				if (defaultDataEventLogger != null)
				{
					defaultDataEventLogger.LogConfigurationError(configurationException, instanceName);
				}
			}
			catch
			{
			}
		}
	}
}
