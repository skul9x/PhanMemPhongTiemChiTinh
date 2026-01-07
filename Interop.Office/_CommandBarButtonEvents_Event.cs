using System;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200009A RID: 154
	[ComEventInterface(typeof(_CommandBarButtonEvents\u0000), typeof(_CommandBarButtonEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface _CommandBarButtonEvents_Event
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060005C8 RID: 1480
		// (remove) Token: 0x060005C9 RID: 1481
		event _CommandBarButtonEvents_ClickEventHandler Click;
	}
}
