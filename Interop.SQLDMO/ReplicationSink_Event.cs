using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000149 RID: 329
	[TypeLibType(16)]
	[ComEventInterface(typeof(ReplicationSink\u0000), typeof(ReplicationSink_EventProvider\u0000))]
	[ComVisible(false)]
	public interface ReplicationSink_Event
	{
		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060015F1 RID: 5617
		// (remove) Token: 0x060015F2 RID: 5618
		event ReplicationSink_StatusMessageEventHandler StatusMessage;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060015F3 RID: 5619
		// (remove) Token: 0x060015F4 RID: 5620
		event ReplicationSink_PercentCompleteEventHandler PercentComplete;
	}
}
