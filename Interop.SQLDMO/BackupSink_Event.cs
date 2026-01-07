using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E9 RID: 489
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(BackupSink\u0000), typeof(BackupSink_EventProvider\u0000))]
	public interface BackupSink_Event
	{
		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06002AAF RID: 10927
		// (remove) Token: 0x06002AB0 RID: 10928
		event BackupSink_PercentCompleteEventHandler PercentComplete;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06002AB1 RID: 10929
		// (remove) Token: 0x06002AB2 RID: 10930
		event BackupSink_NextMediaEventHandler NextMedia;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06002AB3 RID: 10931
		// (remove) Token: 0x06002AB4 RID: 10932
		event BackupSink_CompleteEventHandler Complete;
	}
}
