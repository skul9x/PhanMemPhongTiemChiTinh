using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000057 RID: 87
	public interface IWmiPublisher
	{
		// Token: 0x06000211 RID: 529
		void Publish(ConfigurationSetting instance);

		// Token: 0x06000212 RID: 530
		void Revoke(ConfigurationSetting instance);
	}
}
