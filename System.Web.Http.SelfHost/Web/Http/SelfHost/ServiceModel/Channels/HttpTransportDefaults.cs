using System;
using System.ServiceModel;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x0200002E RID: 46
	internal static class HttpTransportDefaults
	{
		// Token: 0x04000090 RID: 144
		internal const HostNameComparisonMode HostNameComparisonMode = HostNameComparisonMode.StrongWildcard;

		// Token: 0x04000091 RID: 145
		internal const TransferMode TransferMode = TransferMode.Buffered;
	}
}
