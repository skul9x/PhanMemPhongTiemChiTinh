using System;
using System.ComponentModel;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Configuration
{
	// Token: 0x02000048 RID: 72
	public class ConfigurationElementManageabilityProviderData : NameTypeConfigurationElement
	{
		// Token: 0x060001CA RID: 458 RVA: 0x00006364 File Offset: 0x00005364
		public ConfigurationElementManageabilityProviderData()
		{
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000636C File Offset: 0x0000536C
		public ConfigurationElementManageabilityProviderData(string name, Type providerType, Type targetType) : base(name, providerType)
		{
			this.TargetType = targetType;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000637D File Offset: 0x0000537D
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0000638F File Offset: 0x0000538F
		[ConfigurationProperty("targetType", IsRequired = true)]
		[TypeConverter(typeof(AssemblyQualifiedTypeNameConverter))]
		public Type TargetType
		{
			get
			{
				return (Type)base["targetType"];
			}
			set
			{
				base["targetType"] = value;
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000639D File Offset: 0x0000539D
		internal ConfigurationElementManageabilityProvider CreateManageabilityProvider()
		{
			return (ConfigurationElementManageabilityProvider)Activator.CreateInstance(base.Type);
		}

		// Token: 0x04000092 RID: 146
		private const string targetTypePropertyName = "targetType";
	}
}
