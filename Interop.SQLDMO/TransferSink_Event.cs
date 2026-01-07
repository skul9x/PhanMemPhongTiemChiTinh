using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000DC RID: 220
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(TransferSink\u0000), typeof(TransferSink_EventProvider\u0000))]
	public interface TransferSink_Event
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000CC7 RID: 3271
		// (remove) Token: 0x06000CC8 RID: 3272
		event TransferSink_StatusMessageEventHandler StatusMessage;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000CC9 RID: 3273
		// (remove) Token: 0x06000CCA RID: 3274
		event TransferSink_PercentCompleteAtStepEventHandler PercentCompleteAtStep;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000CCB RID: 3275
		// (remove) Token: 0x06000CCC RID: 3276
		event TransferSink_ScriptTransferPercentCompleteEventHandler ScriptTransferPercentComplete;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000CCD RID: 3277
		// (remove) Token: 0x06000CCE RID: 3278
		event TransferSink_TransferPercentCompleteEventHandler TransferPercentComplete;
	}
}
