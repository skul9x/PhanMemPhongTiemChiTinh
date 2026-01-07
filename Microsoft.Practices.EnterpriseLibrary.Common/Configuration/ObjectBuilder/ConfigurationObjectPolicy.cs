using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000092 RID: 146
	public class ConfigurationObjectPolicy : IConfigurationObjectPolicy, IBuilderPolicy
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00009C8C File Offset: 0x00008C8C
		public ConfigurationObjectPolicy(IConfigurationSource configurationSource)
		{
			this.configurationSource = configurationSource;
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00009C9B File Offset: 0x00008C9B
		public IConfigurationSource ConfigurationSource
		{
			get
			{
				return this.configurationSource;
			}
		}

		// Token: 0x040000FE RID: 254
		private IConfigurationSource configurationSource;
	}
}
