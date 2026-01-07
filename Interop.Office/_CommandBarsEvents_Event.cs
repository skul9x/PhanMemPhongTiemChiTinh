using System;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200008E RID: 142
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(_CommandBarsEvents\u0000), typeof(_CommandBarsEvents_EventProvider\u0000))]
	public interface _CommandBarsEvents_Event
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060004FE RID: 1278
		// (remove) Token: 0x060004FF RID: 1279
		event _CommandBarsEvents_OnUpdateEventHandler OnUpdate;
	}
}
