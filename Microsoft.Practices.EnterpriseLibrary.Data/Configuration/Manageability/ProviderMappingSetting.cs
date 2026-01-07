using System;
using System.Collections.Generic;
using System.Configuration;
using System.Management.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x02000011 RID: 17
	[ManagementEntity]
	public class ProviderMappingSetting : NamedConfigurationSetting
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00003170 File Offset: 0x00002170
		public ProviderMappingSetting(DbProviderMapping sourceElement, string name, string databaseTypeName) : base(sourceElement, name)
		{
			this.databaseTypeName = databaseTypeName;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003181 File Offset: 0x00002181
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003189 File Offset: 0x00002189
		[ManagementConfiguration]
		public string DatabaseType
		{
			get
			{
				return this.databaseTypeName;
			}
			set
			{
				this.databaseTypeName = value;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003192 File Offset: 0x00002192
		[ManagementEnumerator]
		public static IEnumerable<ProviderMappingSetting> GetInstances()
		{
			return NamedConfigurationSetting.GetInstances<ProviderMappingSetting>();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003199 File Offset: 0x00002199
		[ManagementBind]
		public static ProviderMappingSetting BindInstance(string ApplicationName, string SectionName, string Name)
		{
			return NamedConfigurationSetting.BindInstance<ProviderMappingSetting>(ApplicationName, SectionName, Name);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000031A3 File Offset: 0x000021A3
		protected override bool SaveChanges(ConfigurationElement sourceElement)
		{
			return DatabaseSettingsWmiMapper.SaveChanges(this, sourceElement);
		}

		// Token: 0x04000018 RID: 24
		private string databaseTypeName;
	}
}
