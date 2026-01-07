using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008E RID: 142
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(_CommandBarsEvents\u0000), typeof(_CommandBarsEvents_EventProvider\u0000))]
	public interface _CommandBarsEvents_Event
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000532 RID: 1330
		// (remove) Token: 0x06000533 RID: 1331
		event _CommandBarsEvents_OnUpdateEventHandler OnUpdate;
	}
}
