using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200019D RID: 413
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(OCXEvents\u0000), typeof(OCXEvents_EventProvider\u0000))]
	public interface OCXEvents_Event
	{
		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060014CF RID: 5327
		// (remove) Token: 0x060014D0 RID: 5328
		event OCXEvents_GotFocusEventHandler GotFocus;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060014D1 RID: 5329
		// (remove) Token: 0x060014D2 RID: 5330
		event OCXEvents_LostFocusEventHandler LostFocus;
	}
}
