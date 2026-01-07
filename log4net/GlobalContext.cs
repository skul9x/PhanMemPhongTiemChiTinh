using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x02000045 RID: 69
	public sealed class GlobalContext
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x000051FE File Offset: 0x000041FE
		private GlobalContext()
		{
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00005206 File Offset: 0x00004206
		static GlobalContext()
		{
			GlobalContext.Properties["log4net:HostName"] = SystemInfo.HostName;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00005226 File Offset: 0x00004226
		public static GlobalContextProperties Properties
		{
			get
			{
				return GlobalContext.s_properties;
			}
		}

		// Token: 0x0400007D RID: 125
		private static readonly GlobalContextProperties s_properties = new GlobalContextProperties();
	}
}
