using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000062 RID: 98
	public class ManageableConfigurationSourceSingletonHelper : IDisposable
	{
		// Token: 0x0600025D RID: 605 RVA: 0x000078A1 File Offset: 0x000068A1
		public ManageableConfigurationSourceSingletonHelper() : this(true)
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x000078AA File Offset: 0x000068AA
		public ManageableConfigurationSourceSingletonHelper(bool refresh)
		{
			this.refresh = refresh;
			this.instances = new Dictionary<ImplementationKey, ManageableConfigurationSourceImplementation>(new ImplementationKeyComparer());
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000078D4 File Offset: 0x000068D4
		public void Dispose()
		{
			foreach (ManageableConfigurationSourceImplementation manageableConfigurationSourceImplementation in this.instances.Values)
			{
				manageableConfigurationSourceImplementation.Dispose();
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00007928 File Offset: 0x00006928
		public ManageableConfigurationSourceImplementation GetInstance(string configurationFilePath, IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders, bool readGroupPolicies, bool generateWmiObjects, string applicationName)
		{
			if (string.IsNullOrEmpty(configurationFilePath))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "configurationFilePath");
			}
			string text = ManageableConfigurationSourceSingletonHelper.RootConfigurationFilePath(configurationFilePath);
			if (!File.Exists(text))
			{
				throw new FileNotFoundException(string.Format(Resources.Culture, Resources.ExceptionConfigurationLoadFileNotFound, new object[]
				{
					text
				}));
			}
			ImplementationKey key = new ImplementationKey(text, applicationName, readGroupPolicies);
			ManageableConfigurationSourceImplementation manageableConfigurationSourceImplementation;
			lock (this.lockObject)
			{
				this.instances.TryGetValue(key, out manageableConfigurationSourceImplementation);
				if (manageableConfigurationSourceImplementation == null)
				{
					manageableConfigurationSourceImplementation = new ManageableConfigurationSourceImplementation(text, this.refresh, manageabilityProviders, readGroupPolicies, generateWmiObjects, applicationName);
					this.instances.Add(key, manageableConfigurationSourceImplementation);
				}
			}
			return manageableConfigurationSourceImplementation;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000079E4 File Offset: 0x000069E4
		private static string RootConfigurationFilePath(string configurationFilePath)
		{
			string text = configurationFilePath;
			if (!Path.IsPathRooted(text))
			{
				text = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text));
			}
			return text;
		}

		// Token: 0x040000C1 RID: 193
		private readonly IDictionary<ImplementationKey, ManageableConfigurationSourceImplementation> instances;

		// Token: 0x040000C2 RID: 194
		private readonly object lockObject = new object();

		// Token: 0x040000C3 RID: 195
		internal bool refresh;
	}
}
