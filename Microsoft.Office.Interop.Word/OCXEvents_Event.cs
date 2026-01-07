using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E8 RID: 488
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(OCXEvents\u0000), typeof(OCXEvents_EventProvider\u0000))]
	public interface OCXEvents_Event
	{
		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x06001B1A RID: 6938
		// (remove) Token: 0x06001B1B RID: 6939
		event OCXEvents_GotFocusEventHandler GotFocus;

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x06001B1C RID: 6940
		// (remove) Token: 0x06001B1D RID: 6941
		event OCXEvents_LostFocusEventHandler LostFocus;
	}
}
