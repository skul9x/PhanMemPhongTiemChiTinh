using System;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x020000FF RID: 255
	public class SecurityContextProvider
	{
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00015A9E File Offset: 0x00014A9E
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x00015AA5 File Offset: 0x00014AA5
		public static SecurityContextProvider DefaultProvider
		{
			get
			{
				return SecurityContextProvider.s_defaultProvider;
			}
			set
			{
				SecurityContextProvider.s_defaultProvider = value;
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00015AAD File Offset: 0x00014AAD
		protected SecurityContextProvider()
		{
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00015AB5 File Offset: 0x00014AB5
		public virtual SecurityContext CreateSecurityContext(object consumer)
		{
			return NullSecurityContext.Instance;
		}

		// Token: 0x0400028C RID: 652
		private static SecurityContextProvider s_defaultProvider = new SecurityContextProvider();
	}
}
