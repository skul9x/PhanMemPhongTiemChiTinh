using System;
using System.Collections.Generic;
using System.Configuration;
using System.Management.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x0200000A RID: 10
	[ManagementEntity]
	public class DatabaseBlockSetting : ConfigurationSectionSetting
	{
		// Token: 0x0600002D RID: 45 RVA: 0x0000269B File Offset: 0x0000169B
		public DatabaseBlockSetting(DatabaseSettings sourceElement, string defaultDatabase) : base(sourceElement)
		{
			this.defaultDatabase = defaultDatabase;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000026AB File Offset: 0x000016AB
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000026B3 File Offset: 0x000016B3
		[ManagementConfiguration]
		public string DefaultDatabase
		{
			get
			{
				return this.defaultDatabase;
			}
			set
			{
				this.defaultDatabase = value;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000026BC File Offset: 0x000016BC
		[ManagementEnumerator]
		public static IEnumerable<DatabaseBlockSetting> GetInstances()
		{
			return ConfigurationSectionSetting.GetInstances<DatabaseBlockSetting>();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000026C3 File Offset: 0x000016C3
		[ManagementBind]
		public static DatabaseBlockSetting BindInstance(string applicationName, string sectionName)
		{
			return ConfigurationSectionSetting.BindInstance<DatabaseBlockSetting>(applicationName, sectionName);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000026CC File Offset: 0x000016CC
		protected override bool SaveChanges(ConfigurationElement sourceElement)
		{
			return DatabaseSettingsWmiMapper.SaveChanges(this, sourceElement);
		}

		// Token: 0x0400000F RID: 15
		private string defaultDatabase;
	}
}
