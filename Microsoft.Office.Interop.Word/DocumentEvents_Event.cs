using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001CF RID: 463
	[ComVisible(false)]
	[TypeLibType(16)]
	[ComEventInterface(typeof(DocumentEvents\u0000), typeof(DocumentEvents_EventProvider\u0000))]
	public interface DocumentEvents_Event
	{
		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x060019FD RID: 6653
		// (remove) Token: 0x060019FE RID: 6654
		event DocumentEvents_NewEventHandler New;

		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x060019FF RID: 6655
		// (remove) Token: 0x06001A00 RID: 6656
		event DocumentEvents_OpenEventHandler Open;

		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x06001A01 RID: 6657
		// (remove) Token: 0x06001A02 RID: 6658
		event DocumentEvents_CloseEventHandler Close;
	}
}
