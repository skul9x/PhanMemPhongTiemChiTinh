using System;
using System.Runtime.InteropServices;

namespace VBIDE
{
	// Token: 0x0200001E RID: 30
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(_dispCommandBarControlEvents\u0000), typeof(_dispCommandBarControlEvents_EventProvider\u0000))]
	public interface _dispCommandBarControlEvents_Event
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000068 RID: 104
		// (remove) Token: 0x06000069 RID: 105
		event _dispCommandBarControlEvents_ClickEventHandler Click;
	}
}
