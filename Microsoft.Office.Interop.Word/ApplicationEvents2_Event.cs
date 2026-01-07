using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000181 RID: 385
	[ComVisible(false)]
	[ComEventInterface(typeof(ApplicationEvents2\u0000), typeof(ApplicationEvents2_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface ApplicationEvents2_Event
	{
		// Token: 0x14000049 RID: 73
		// (add) Token: 0x0600170B RID: 5899
		// (remove) Token: 0x0600170C RID: 5900
		event ApplicationEvents2_StartupEventHandler Startup;

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x0600170D RID: 5901
		// (remove) Token: 0x0600170E RID: 5902
		event ApplicationEvents2_QuitEventHandler Quit;

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x0600170F RID: 5903
		// (remove) Token: 0x06001710 RID: 5904
		event ApplicationEvents2_DocumentChangeEventHandler DocumentChange;

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06001711 RID: 5905
		// (remove) Token: 0x06001712 RID: 5906
		event ApplicationEvents2_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06001713 RID: 5907
		// (remove) Token: 0x06001714 RID: 5908
		event ApplicationEvents2_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06001715 RID: 5909
		// (remove) Token: 0x06001716 RID: 5910
		event ApplicationEvents2_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06001717 RID: 5911
		// (remove) Token: 0x06001718 RID: 5912
		event ApplicationEvents2_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06001719 RID: 5913
		// (remove) Token: 0x0600171A RID: 5914
		event ApplicationEvents2_NewDocumentEventHandler NewDocument;

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x0600171B RID: 5915
		// (remove) Token: 0x0600171C RID: 5916
		event ApplicationEvents2_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x0600171D RID: 5917
		// (remove) Token: 0x0600171E RID: 5918
		event ApplicationEvents2_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x0600171F RID: 5919
		// (remove) Token: 0x06001720 RID: 5920
		event ApplicationEvents2_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06001721 RID: 5921
		// (remove) Token: 0x06001722 RID: 5922
		event ApplicationEvents2_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06001723 RID: 5923
		// (remove) Token: 0x06001724 RID: 5924
		event ApplicationEvents2_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;
	}
}
