using System;
using System.Configuration;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Unity
{
	// Token: 0x02000012 RID: 18
	public class DataAccessBlockExtension : EnterpriseLibraryBlockExtension
	{
		// Token: 0x0600006C RID: 108 RVA: 0x000031AC File Offset: 0x000021AC
		protected override void Initialize()
		{
			DatabaseConfigurationView databaseConfigurationView = new DatabaseConfigurationView(base.ConfigurationSource);
			string defaultName = databaseConfigurationView.DefaultName;
			foreach (ConnectionStringSettings connectionStringSettings in databaseConfigurationView.GetConnectionStringSettingsCollection())
			{
				if (DataAccessBlockExtension.IsValidProviderName(connectionStringSettings.ProviderName))
				{
					DbProviderMapping providerMapping = databaseConfigurationView.GetProviderMapping(connectionStringSettings.Name, connectionStringSettings.ProviderName);
					Type databaseType = providerMapping.DatabaseType;
					base.Context.Policies.Set<IBuildKeyMappingPolicy>(new BuildKeyMappingPolicy(new NamedTypeBuildKey(databaseType, connectionStringSettings.Name)), NamedTypeBuildKey.Make<Database>(connectionStringSettings.Name));
					if (connectionStringSettings.Name == defaultName)
					{
						base.Context.Policies.Set<IBuildKeyMappingPolicy>(new BuildKeyMappingPolicy(new NamedTypeBuildKey(databaseType, connectionStringSettings.Name)), NamedTypeBuildKey.Make<Database>());
					}
					IContainerPolicyCreator containerPolicyCreator = this.GetContainerPolicyCreator(databaseType, null);
					containerPolicyCreator.CreatePolicies(base.Context.Policies, connectionStringSettings.Name, connectionStringSettings, base.ConfigurationSource);
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000032DC File Offset: 0x000022DC
		private static bool IsValidProviderName(string providerName)
		{
			bool result;
			try
			{
				result = (!string.IsNullOrEmpty(providerName) && DbProviderFactories.GetFactory(providerName) != null);
			}
			catch (ArgumentException)
			{
				result = false;
			}
			return result;
		}
	}
}
