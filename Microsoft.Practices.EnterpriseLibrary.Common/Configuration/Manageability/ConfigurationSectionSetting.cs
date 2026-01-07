using System;
using System.Collections.Generic;
using System.Configuration;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200006C RID: 108
	[ManagementEntity]
	public abstract class ConfigurationSectionSetting : ConfigurationSetting
	{
		// Token: 0x060002C8 RID: 712 RVA: 0x000083BC File Offset: 0x000073BC
		protected ConfigurationSectionSetting()
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000083C4 File Offset: 0x000073C4
		protected ConfigurationSectionSetting(ConfigurationElement sourceElement) : base(sourceElement)
		{
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000083D0 File Offset: 0x000073D0
		public override void Publish()
		{
			ConfigurationSectionSetting.PublishedInstanceKey key = new ConfigurationSectionSetting.PublishedInstanceKey(this.ApplicationName, this.SectionName);
			ConfigurationSectionSetting.publishedInstancesManager.Publish(this, key);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x000083FC File Offset: 0x000073FC
		public override void Revoke()
		{
			ConfigurationSectionSetting.PublishedInstanceKey key = new ConfigurationSectionSetting.PublishedInstanceKey(this.ApplicationName, this.SectionName);
			ConfigurationSectionSetting.publishedInstancesManager.Revoke(this, key);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00008428 File Offset: 0x00007428
		public static void ClearPublishedInstances()
		{
			ConfigurationSectionSetting.publishedInstancesManager.ClearPublishedInstances();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00008434 File Offset: 0x00007434
		protected static IEnumerable<T> GetInstances<T>() where T : ConfigurationSectionSetting
		{
			return ConfigurationSectionSetting.publishedInstancesManager.GetInstances<T>();
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00008440 File Offset: 0x00007440
		protected static T BindInstance<T>(string applicationName, string sectionName) where T : ConfigurationSectionSetting
		{
			ConfigurationSectionSetting.PublishedInstanceKey key = new ConfigurationSectionSetting.PublishedInstanceKey(applicationName, sectionName);
			return ConfigurationSectionSetting.publishedInstancesManager.BindInstance<T>(key);
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00008461 File Offset: 0x00007461
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00008469 File Offset: 0x00007469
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00008472 File Offset: 0x00007472
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000847A File Offset: 0x0000747A
		[ManagementKey]
		[ManagementQualifier("Override", Value = "SectionName")]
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

		// Token: 0x040000CC RID: 204
		private static readonly PublishedInstancesManager<ConfigurationSectionSetting, ConfigurationSectionSetting.PublishedInstanceKey> publishedInstancesManager = new PublishedInstancesManager<ConfigurationSectionSetting, ConfigurationSectionSetting.PublishedInstanceKey>();

		// Token: 0x0200006D RID: 109
		private struct PublishedInstanceKey
		{
			// Token: 0x060002D4 RID: 724 RVA: 0x0000848F File Offset: 0x0000748F
			public PublishedInstanceKey(string applicationName, string sectionName)
			{
				this.applicationName = applicationName;
				this.sectionName = sectionName;
			}

			// Token: 0x060002D5 RID: 725 RVA: 0x0000849F File Offset: 0x0000749F
			public override int GetHashCode()
			{
				if (this.sectionName == null)
				{
					return 0;
				}
				return this.sectionName.GetHashCode();
			}

			// Token: 0x060002D6 RID: 726 RVA: 0x000084B8 File Offset: 0x000074B8
			public override bool Equals(object obj)
			{
				if (obj is ConfigurationSectionSetting.PublishedInstanceKey)
				{
					ConfigurationSectionSetting.PublishedInstanceKey publishedInstanceKey = (ConfigurationSectionSetting.PublishedInstanceKey)obj;
					return this.applicationName == publishedInstanceKey.applicationName && this.sectionName == publishedInstanceKey.sectionName;
				}
				return false;
			}

			// Token: 0x040000CD RID: 205
			private readonly string applicationName;

			// Token: 0x040000CE RID: 206
			private readonly string sectionName;
		}
	}
}
