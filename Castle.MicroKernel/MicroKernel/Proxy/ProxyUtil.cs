using System;
using Castle.Core;

namespace Castle.MicroKernel.Proxy
{
	// Token: 0x0200005C RID: 92
	public abstract class ProxyUtil
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x000073AC File Offset: 0x000063AC
		public static ProxyOptions ObtainProxyOptions(ComponentModel model, bool createOnDemand)
		{
			ProxyOptions proxyOptions = model.ExtendedProperties[ProxyConstants.ProxyOptionsKey] as ProxyOptions;
			if (proxyOptions == null && createOnDemand)
			{
				proxyOptions = new ProxyOptions();
				model.ExtendedProperties[ProxyConstants.ProxyOptionsKey] = proxyOptions;
			}
			return proxyOptions;
		}
	}
}
