using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000058 RID: 88
	internal class InstrumentationWmiPublisher : IWmiPublisher
	{
		// Token: 0x06000213 RID: 531 RVA: 0x00006C94 File Offset: 0x00005C94
		public void Publish(ConfigurationSetting instance)
		{
			instance.Publish();
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00006C9C File Offset: 0x00005C9C
		public void Revoke(ConfigurationSetting instance)
		{
			instance.Revoke();
		}
	}
}
