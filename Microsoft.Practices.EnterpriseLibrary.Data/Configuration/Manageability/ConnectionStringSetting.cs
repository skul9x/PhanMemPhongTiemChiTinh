using System;
using System.Collections.Generic;
using System.Configuration;
using System.Management.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability
{
	// Token: 0x02000007 RID: 7
	[ManagementEntity]
	public class ConnectionStringSetting : NamedConfigurationSetting
	{
		// Token: 0x06000019 RID: 25 RVA: 0x0000231D File Offset: 0x0000131D
		public ConnectionStringSetting(ConnectionStringSettings sourceElement, string name, string connectionString, string providerName) : base(sourceElement, name)
		{
			this.connectionString = connectionString;
			this.providerName = providerName;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002336 File Offset: 0x00001336
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000233E File Offset: 0x0000133E
		[ManagementConfiguration]
		public string ConnectionString
		{
			get
			{
				return this.connectionString;
			}
			set
			{
				this.connectionString = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002347 File Offset: 0x00001347
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000234F File Offset: 0x0000134F
		[ManagementConfiguration]
		public string ProviderName
		{
			get
			{
				return this.providerName;
			}
			set
			{
				this.providerName = value;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002358 File Offset: 0x00001358
		[ManagementEnumerator]
		public static IEnumerable<ConnectionStringSetting> GetInstances()
		{
			return NamedConfigurationSetting.GetInstances<ConnectionStringSetting>();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000235F File Offset: 0x0000135F
		[ManagementBind]
		public static ConnectionStringSetting BindInstance(string ApplicationName, string SectionName, string Name)
		{
			return NamedConfigurationSetting.BindInstance<ConnectionStringSetting>(ApplicationName, SectionName, Name);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002369 File Offset: 0x00001369
		protected override bool SaveChanges(ConfigurationElement sourceElement)
		{
			return ConnectionStringsWmiMapper.SaveChanges(this, sourceElement);
		}

		// Token: 0x0400000B RID: 11
		private string connectionString;

		// Token: 0x0400000C RID: 12
		private string providerName;
	}
}
