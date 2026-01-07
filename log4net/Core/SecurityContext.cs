using System;

namespace log4net.Core
{
	// Token: 0x0200003A RID: 58
	public abstract class SecurityContext
	{
		// Token: 0x06000182 RID: 386
		public abstract IDisposable Impersonate(object state);
	}
}
