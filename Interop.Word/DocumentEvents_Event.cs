using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000192 RID: 402
	[ComEventInterface(typeof(DocumentEvents\u0000), typeof(DocumentEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface DocumentEvents_Event
	{
		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06001401 RID: 5121
		// (remove) Token: 0x06001402 RID: 5122
		event DocumentEvents_NewEventHandler New;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06001403 RID: 5123
		// (remove) Token: 0x06001404 RID: 5124
		event DocumentEvents_OpenEventHandler Open;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001405 RID: 5125
		// (remove) Token: 0x06001406 RID: 5126
		event DocumentEvents_CloseEventHandler Close;
	}
}
