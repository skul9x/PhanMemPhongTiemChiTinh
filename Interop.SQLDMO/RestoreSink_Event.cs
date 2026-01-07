using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000140 RID: 320
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(RestoreSink\u0000), typeof(RestoreSink_EventProvider\u0000))]
	public interface RestoreSink_Event
	{
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x0600154C RID: 5452
		// (remove) Token: 0x0600154D RID: 5453
		event RestoreSink_PercentCompleteEventHandler PercentComplete;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x0600154E RID: 5454
		// (remove) Token: 0x0600154F RID: 5455
		event RestoreSink_NextMediaEventHandler NextMedia;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06001550 RID: 5456
		// (remove) Token: 0x06001551 RID: 5457
		event RestoreSink_CompleteEventHandler Complete;
	}
}
