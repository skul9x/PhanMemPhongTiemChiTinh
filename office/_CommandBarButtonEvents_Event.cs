using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200009A RID: 154
	[ComVisible(false)]
	[ComEventInterface(typeof(_CommandBarButtonEvents\u0000), typeof(_CommandBarButtonEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface _CommandBarButtonEvents_Event
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000600 RID: 1536
		// (remove) Token: 0x06000601 RID: 1537
		event _CommandBarButtonEvents_ClickEventHandler Click;
	}
}
