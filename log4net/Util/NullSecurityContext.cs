using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000040 RID: 64
	public sealed class NullSecurityContext : SecurityContext
	{
		// Token: 0x0600019B RID: 411 RVA: 0x00005089 File Offset: 0x00004089
		private NullSecurityContext()
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00005091 File Offset: 0x00004091
		public override IDisposable Impersonate(object state)
		{
			return null;
		}

		// Token: 0x04000079 RID: 121
		public static readonly NullSecurityContext Instance = new NullSecurityContext();
	}
}
