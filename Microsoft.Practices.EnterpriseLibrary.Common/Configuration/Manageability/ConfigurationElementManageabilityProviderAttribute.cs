using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000040 RID: 64
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class ConfigurationElementManageabilityProviderAttribute : Attribute
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00005D18 File Offset: 0x00004D18
		public ConfigurationElementManageabilityProviderAttribute(Type manageabilityProviderType, Type targetType, Type sectionManageabilityProviderType)
		{
			this.manageabilityProviderType = manageabilityProviderType;
			this.targetType = targetType;
			this.sectionManageabilityProviderType = sectionManageabilityProviderType;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00005D35 File Offset: 0x00004D35
		public Type ManageabilityProviderType
		{
			get
			{
				return this.manageabilityProviderType;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00005D3D File Offset: 0x00004D3D
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00005D45 File Offset: 0x00004D45
		public Type SectionManageabilityProviderType
		{
			get
			{
				return this.sectionManageabilityProviderType;
			}
		}

		// Token: 0x04000088 RID: 136
		private Type manageabilityProviderType;

		// Token: 0x04000089 RID: 137
		private Type targetType;

		// Token: 0x0400008A RID: 138
		private Type sectionManageabilityProviderType;
	}
}
