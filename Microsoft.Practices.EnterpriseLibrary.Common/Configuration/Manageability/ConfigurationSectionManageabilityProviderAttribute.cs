using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000045 RID: 69
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class ConfigurationSectionManageabilityProviderAttribute : Attribute
	{
		// Token: 0x060001BA RID: 442 RVA: 0x000061E0 File Offset: 0x000051E0
		public ConfigurationSectionManageabilityProviderAttribute(string sectionName, Type manageabilityProviderType)
		{
			this.sectionName = sectionName;
			this.manageabilityProviderType = manageabilityProviderType;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001BB RID: 443 RVA: 0x000061F6 File Offset: 0x000051F6
		public string SectionName
		{
			get
			{
				return this.sectionName;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001BC RID: 444 RVA: 0x000061FE File Offset: 0x000051FE
		public Type ManageabilityProviderType
		{
			get
			{
				return this.manageabilityProviderType;
			}
		}

		// Token: 0x0400008F RID: 143
		private string sectionName;

		// Token: 0x04000090 RID: 144
		private Type manageabilityProviderType;
	}
}
