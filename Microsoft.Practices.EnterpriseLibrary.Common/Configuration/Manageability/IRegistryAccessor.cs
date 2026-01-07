using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000059 RID: 89
	public interface IRegistryAccessor
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000216 RID: 534
		IRegistryKey CurrentUser { get; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000217 RID: 535
		IRegistryKey LocalMachine { get; }
	}
}
