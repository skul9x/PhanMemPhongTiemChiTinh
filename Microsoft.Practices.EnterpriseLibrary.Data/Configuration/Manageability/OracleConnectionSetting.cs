using System;
using System.Collections.Generic;
using System.Configuration;
using System.Management.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;
using Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x0200000D RID: 13
	[ManagementEntity]
	public class OracleConnectionSetting : NamedConfigurationSetting
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00002B40 File Offset: 0x00001B40
		public OracleConnectionSetting(OracleConnectionData sourceElement, string name, string[] packages) : base(sourceElement, name)
		{
			this.packages = packages;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002B51 File Offset: 0x00001B51
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002B59 File Offset: 0x00001B59
		[ManagementConfiguration]
		public string[] Packages
		{
			get
			{
				return this.packages;
			}
			set
			{
				this.packages = value;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002B62 File Offset: 0x00001B62
		[ManagementBind]
		public static OracleConnectionSetting BindInstance(string ApplicationName, string SectionName, string Name)
		{
			return NamedConfigurationSetting.BindInstance<OracleConnectionSetting>(ApplicationName, SectionName, Name);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002B6C File Offset: 0x00001B6C
		[ManagementEnumerator]
		public static IEnumerable<OracleConnectionSetting> GetInstances()
		{
			return NamedConfigurationSetting.GetInstances<OracleConnectionSetting>();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002B73 File Offset: 0x00001B73
		protected override bool SaveChanges(ConfigurationElement sourceElement)
		{
			return OracleConnectionSettingsWmiMapper.SaveChanges(this, sourceElement);
		}

		// Token: 0x04000014 RID: 20
		private string[] packages;
	}
}
