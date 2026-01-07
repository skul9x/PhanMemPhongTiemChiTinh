using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200039B RID: 923
	[ComVisible(false)]
	[ComEventInterface(typeof(OLEObjectEvents\u0000), typeof(OLEObjectEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface OLEObjectEvents_Event
	{
		// Token: 0x140000AB RID: 171
		// (add) Token: 0x06004801 RID: 18433
		// (remove) Token: 0x06004802 RID: 18434
		event OLEObjectEvents_GotFocusEventHandler GotFocus;

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x06004803 RID: 18435
		// (remove) Token: 0x06004804 RID: 18436
		event OLEObjectEvents_LostFocusEventHandler LostFocus;
	}
}
