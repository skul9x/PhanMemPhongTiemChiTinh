using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000181 RID: 385
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(ApplicationEvents2\u0000), typeof(ApplicationEvents2_EventProvider\u0000))]
	public interface ApplicationEvents2_Event
	{
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060012CF RID: 4815
		// (remove) Token: 0x060012D0 RID: 4816
		event ApplicationEvents2_StartupEventHandler Startup;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060012D1 RID: 4817
		// (remove) Token: 0x060012D2 RID: 4818
		event ApplicationEvents2_QuitEventHandler Quit;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060012D3 RID: 4819
		// (remove) Token: 0x060012D4 RID: 4820
		event ApplicationEvents2_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060012D5 RID: 4821
		// (remove) Token: 0x060012D6 RID: 4822
		event ApplicationEvents2_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060012D7 RID: 4823
		// (remove) Token: 0x060012D8 RID: 4824
		event ApplicationEvents2_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060012D9 RID: 4825
		// (remove) Token: 0x060012DA RID: 4826
		event ApplicationEvents2_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060012DB RID: 4827
		// (remove) Token: 0x060012DC RID: 4828
		event ApplicationEvents2_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060012DD RID: 4829
		// (remove) Token: 0x060012DE RID: 4830
		event ApplicationEvents2_NewDocumentEventHandler NewDocument;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060012DF RID: 4831
		// (remove) Token: 0x060012E0 RID: 4832
		event ApplicationEvents2_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060012E1 RID: 4833
		// (remove) Token: 0x060012E2 RID: 4834
		event ApplicationEvents2_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060012E3 RID: 4835
		// (remove) Token: 0x060012E4 RID: 4836
		event ApplicationEvents2_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060012E5 RID: 4837
		// (remove) Token: 0x060012E6 RID: 4838
		event ApplicationEvents2_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060012E7 RID: 4839
		// (remove) Token: 0x060012E8 RID: 4840
		event ApplicationEvents2_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;
	}
}
