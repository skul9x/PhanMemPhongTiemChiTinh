using System;
using System.Collections.Generic;
using System.Configuration;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000072 RID: 114
	[ManagementEntity]
	public abstract class NamedConfigurationSetting : ConfigurationSetting
	{
		// Token: 0x060002ED RID: 749 RVA: 0x000088AA File Offset: 0x000078AA
		protected NamedConfigurationSetting(string name)
		{
			this.Name = name;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000088B9 File Offset: 0x000078B9
		protected NamedConfigurationSetting(ConfigurationElement sourceElement, string name) : base(sourceElement)
		{
			this.Name = name;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000088CC File Offset: 0x000078CC
		public override void Publish()
		{
			NamedConfigurationSetting.PublishedInstanceKey key = new NamedConfigurationSetting.PublishedInstanceKey(this.ApplicationName, this.SectionName, this.Name);
			NamedConfigurationSetting.publishedInstancesManager.Publish(this, key);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00008900 File Offset: 0x00007900
		public override void Revoke()
		{
			NamedConfigurationSetting.PublishedInstanceKey key = new NamedConfigurationSetting.PublishedInstanceKey(this.ApplicationName, this.SectionName, this.Name);
			NamedConfigurationSetting.publishedInstancesManager.Revoke(this, key);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00008932 File Offset: 0x00007932
		public static void ClearPublishedInstances()
		{
			NamedConfigurationSetting.publishedInstancesManager.ClearPublishedInstances();
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000893E File Offset: 0x0000793E
		protected static IEnumerable<T> GetInstances<T>() where T : NamedConfigurationSetting
		{
			return NamedConfigurationSetting.publishedInstancesManager.GetInstances<T>();
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000894C File Offset: 0x0000794C
		public static T BindInstance<T>(string applicationName, string sectionName, string name) where T : NamedConfigurationSetting
		{
			NamedConfigurationSetting.PublishedInstanceKey key = new NamedConfigurationSetting.PublishedInstanceKey(applicationName, sectionName, name);
			return NamedConfigurationSetting.publishedInstancesManager.BindInstance<T>(key);
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000896E File Offset: 0x0000796E
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x00008976 File Offset: 0x00007976
		[ManagementKey]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000897F File Offset: 0x0000797F
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x00008987 File Offset: 0x00007987
		[ManagementQualifier("Override", Value = "ApplicationName")]
		[ManagementKey]
		public override string ApplicationName
		{
			get
			{
				return base.ApplicationName;
			}
			set
			{
				base.ApplicationName = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00008990 File Offset: 0x00007990
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00008998 File Offset: 0x00007998
		[ManagementQualifier("Override", Value = "SectionName")]
		[ManagementKey]
		public override string SectionName
		{
			get
			{
				return base.SectionName;
			}
			set
			{
				base.SectionName = value;
			}
		}

		// Token: 0x040000D4 RID: 212
		private static readonly PublishedInstancesManager<NamedConfigurationSetting, NamedConfigurationSetting.PublishedInstanceKey> publishedInstancesManager = new PublishedInstancesManager<NamedConfigurationSetting, NamedConfigurationSetting.PublishedInstanceKey>();

		// Token: 0x040000D5 RID: 213
		private string name;

		// Token: 0x02000073 RID: 115
		private struct PublishedInstanceKey
		{
			// Token: 0x060002FB RID: 763 RVA: 0x000089AD File Offset: 0x000079AD
			public PublishedInstanceKey(string applicationName, string sectionName, string name)
			{
				this.applicationName = applicationName;
				this.sectionName = sectionName;
				this.name = name;
			}

			// Token: 0x060002FC RID: 764 RVA: 0x000089C4 File Offset: 0x000079C4
			public override int GetHashCode()
			{
				if (this.name == null)
				{
					return 0;
				}
				return this.name.GetHashCode();
			}

			// Token: 0x060002FD RID: 765 RVA: 0x000089DC File Offset: 0x000079DC
			public override bool Equals(object obj)
			{
				if (obj is NamedConfigurationSetting.PublishedInstanceKey)
				{
					NamedConfigurationSetting.PublishedInstanceKey publishedInstanceKey = (NamedConfigurationSetting.PublishedInstanceKey)obj;
					return this.name == publishedInstanceKey.name && this.applicationName == publishedInstanceKey.applicationName && this.sectionName == publishedInstanceKey.sectionName;
				}
				return false;
			}

			// Token: 0x040000D6 RID: 214
			private readonly string applicationName;

			// Token: 0x040000D7 RID: 215
			private readonly string sectionName;

			// Token: 0x040000D8 RID: 216
			private readonly string name;
		}
	}
}
