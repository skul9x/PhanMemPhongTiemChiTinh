using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200008C RID: 140
	public static class EnterpriseLibraryFactory
	{
		// Token: 0x06000357 RID: 855 RVA: 0x00009918 File Offset: 0x00008918
		static EnterpriseLibraryFactory()
		{
			EnterpriseLibraryFactory.builder = new Builder();
			StagedStrategyChain<BuilderStage> stagedStrategyChain = new StagedStrategyChain<BuilderStage>();
			stagedStrategyChain.AddNew<ConfigurationNameMappingStrategy>(BuilderStage.PreCreation);
			stagedStrategyChain.AddNew<LocatorLookupStrategy>(BuilderStage.PreCreation);
			stagedStrategyChain.AddNew<ConfiguredObjectStrategy>(BuilderStage.PreCreation);
			stagedStrategyChain.AddNew<InstrumentationStrategy>(BuilderStage.PostInitialization);
			EnterpriseLibraryFactory.strategyChain = stagedStrategyChain.MakeStrategyChain();
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00009966 File Offset: 0x00008966
		public static T BuildUp<T>()
		{
			return EnterpriseLibraryFactory.BuildUp<T>(EnterpriseLibraryFactory.ConfigurationSource);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00009972 File Offset: 0x00008972
		public static T BuildUp<T>(IReadWriteLocator locator, ILifetimeContainer lifetimeContainer)
		{
			return EnterpriseLibraryFactory.BuildUp<T>(locator, lifetimeContainer, EnterpriseLibraryFactory.ConfigurationSource);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00009980 File Offset: 0x00008980
		public static T BuildUp<T>(IConfigurationSource configurationSource)
		{
			return EnterpriseLibraryFactory.BuildUp<T>(null, null, configurationSource);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000998C File Offset: 0x0000898C
		public static T BuildUp<T>(IReadWriteLocator locator, ILifetimeContainer lifetimeContainer, IConfigurationSource configurationSource)
		{
			if (configurationSource == null)
			{
				throw new ArgumentNullException("configurationSource");
			}
			T result;
			try
			{
				result = EnterpriseLibraryFactory.GetObjectBuilder().BuildUp<T>(locator, lifetimeContainer, EnterpriseLibraryFactory.GetPolicies(configurationSource), EnterpriseLibraryFactory.strategyChain, NamedTypeBuildKey.Make<T>(), null);
			}
			catch (BuildFailedException e)
			{
				ConfigurationErrorsException configurationErrorsException = EnterpriseLibraryFactory.GetConfigurationErrorsException(e);
				if (configurationErrorsException != null)
				{
					throw configurationErrorsException;
				}
				throw;
			}
			return result;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000099EC File Offset: 0x000089EC
		public static T BuildUp<T>(string id)
		{
			return EnterpriseLibraryFactory.BuildUp<T>(id, EnterpriseLibraryFactory.ConfigurationSource);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000099F9 File Offset: 0x000089F9
		public static T BuildUp<T>(string id, IConfigurationSource configurationSource)
		{
			return EnterpriseLibraryFactory.BuildUp<T>(null, null, id, configurationSource);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00009A04 File Offset: 0x00008A04
		public static T BuildUp<T>(IReadWriteLocator locator, ILifetimeContainer lifetimeContainer, string id)
		{
			return EnterpriseLibraryFactory.BuildUp<T>(locator, lifetimeContainer, id, EnterpriseLibraryFactory.ConfigurationSource);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00009A14 File Offset: 0x00008A14
		public static T BuildUp<T>(IReadWriteLocator locator, ILifetimeContainer lifetimeContainer, string id, IConfigurationSource configurationSource)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "id");
			}
			if (configurationSource == null)
			{
				throw new ArgumentNullException("configurationSource");
			}
			T result;
			try
			{
				result = EnterpriseLibraryFactory.GetObjectBuilder().BuildUp<T>(locator, lifetimeContainer, EnterpriseLibraryFactory.GetPolicies(configurationSource), EnterpriseLibraryFactory.strategyChain, NamedTypeBuildKey.Make<T>(id), null);
			}
			catch (BuildFailedException e)
			{
				ConfigurationErrorsException configurationErrorsException = EnterpriseLibraryFactory.GetConfigurationErrorsException(e);
				if (configurationErrorsException != null)
				{
					throw configurationErrorsException;
				}
				throw;
			}
			return result;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00009A90 File Offset: 0x00008A90
		private static ConfigurationErrorsException GetConfigurationErrorsException(BuildFailedException e)
		{
			Exception ex = e;
			while ((ex = ex.InnerException) != null)
			{
				if (ex is ConfigurationErrorsException)
				{
					return ex as ConfigurationErrorsException;
				}
			}
			return null;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00009ABC File Offset: 0x00008ABC
		private static PolicyList GetPolicies(IConfigurationSource configurationSource)
		{
			PolicyList policyList = new PolicyList();
			policyList.Set<IConfigurationObjectPolicy>(new ConfigurationObjectPolicy(configurationSource), typeof(IConfigurationSource));
			policyList.Set<IReflectionCachePolicy>(new ReflectionCachePolicy(EnterpriseLibraryFactory.reflectionCache), typeof(IReflectionCachePolicy));
			return policyList;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00009B00 File Offset: 0x00008B00
		private static IBuilder GetObjectBuilder()
		{
			return EnterpriseLibraryFactory.builder;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00009B07 File Offset: 0x00008B07
		private static IConfigurationSource ConfigurationSource
		{
			get
			{
				return ConfigurationSourceFactory.Create();
			}
		}

		// Token: 0x040000F9 RID: 249
		private static readonly IBuilder builder;

		// Token: 0x040000FA RID: 250
		private static readonly IStrategyChain strategyChain;

		// Token: 0x040000FB RID: 251
		private static readonly ConfigurationReflectionCache reflectionCache = new ConfigurationReflectionCache();
	}
}
