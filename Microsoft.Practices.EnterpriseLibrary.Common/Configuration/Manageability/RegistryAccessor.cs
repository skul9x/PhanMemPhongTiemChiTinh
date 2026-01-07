using System;
using Microsoft.Win32;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000067 RID: 103
	internal class RegistryAccessor : IRegistryAccessor
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00007F25 File Offset: 0x00006F25
		public IRegistryKey CurrentUser
		{
			get
			{
				return new RegistryKeyWrapper(Registry.CurrentUser);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00007F31 File Offset: 0x00006F31
		public IRegistryKey LocalMachine
		{
			get
			{
				return new RegistryKeyWrapper(Registry.LocalMachine);
			}
		}
	}
}
