using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200018F RID: 399
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(ApplicationEvents3\u0000), typeof(ApplicationEvents3_EventProvider\u0000))]
	public interface ApplicationEvents3_Event
	{
		// Token: 0x14000056 RID: 86
		// (add) Token: 0x0600173F RID: 5951
		// (remove) Token: 0x06001740 RID: 5952
		event ApplicationEvents3_StartupEventHandler Startup;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x06001741 RID: 5953
		// (remove) Token: 0x06001742 RID: 5954
		event ApplicationEvents3_QuitEventHandler Quit;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06001743 RID: 5955
		// (remove) Token: 0x06001744 RID: 5956
		event ApplicationEvents3_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06001745 RID: 5957
		// (remove) Token: 0x06001746 RID: 5958
		event ApplicationEvents3_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06001747 RID: 5959
		// (remove) Token: 0x06001748 RID: 5960
		event ApplicationEvents3_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06001749 RID: 5961
		// (remove) Token: 0x0600174A RID: 5962
		event ApplicationEvents3_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x0600174B RID: 5963
		// (remove) Token: 0x0600174C RID: 5964
		event ApplicationEvents3_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x0600174D RID: 5965
		// (remove) Token: 0x0600174E RID: 5966
		event ApplicationEvents3_NewDocumentEventHandler NewDocument;

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x0600174F RID: 5967
		// (remove) Token: 0x06001750 RID: 5968
		event ApplicationEvents3_WindowActivateEventHandler WindowActivate;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06001751 RID: 5969
		// (remove) Token: 0x06001752 RID: 5970
		event ApplicationEvents3_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06001753 RID: 5971
		// (remove) Token: 0x06001754 RID: 5972
		event ApplicationEvents3_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06001755 RID: 5973
		// (remove) Token: 0x06001756 RID: 5974
		event ApplicationEvents3_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06001757 RID: 5975
		// (remove) Token: 0x06001758 RID: 5976
		event ApplicationEvents3_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06001759 RID: 5977
		// (remove) Token: 0x0600175A RID: 5978
		event ApplicationEvents3_EPostagePropertyDialogEventHandler EPostagePropertyDialog;

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x0600175B RID: 5979
		// (remove) Token: 0x0600175C RID: 5980
		event ApplicationEvents3_EPostageInsertEventHandler EPostageInsert;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x0600175D RID: 5981
		// (remove) Token: 0x0600175E RID: 5982
		event ApplicationEvents3_MailMergeAfterMergeEventHandler MailMergeAfterMerge;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x0600175F RID: 5983
		// (remove) Token: 0x06001760 RID: 5984
		event ApplicationEvents3_MailMergeAfterRecordMergeEventHandler MailMergeAfterRecordMerge;

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06001761 RID: 5985
		// (remove) Token: 0x06001762 RID: 5986
		event ApplicationEvents3_MailMergeBeforeMergeEventHandler MailMergeBeforeMerge;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06001763 RID: 5987
		// (remove) Token: 0x06001764 RID: 5988
		event ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler MailMergeBeforeRecordMerge;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06001765 RID: 5989
		// (remove) Token: 0x06001766 RID: 5990
		event ApplicationEvents3_MailMergeDataSourceLoadEventHandler MailMergeDataSourceLoad;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06001767 RID: 5991
		// (remove) Token: 0x06001768 RID: 5992
		event ApplicationEvents3_MailMergeDataSourceValidateEventHandler MailMergeDataSourceValidate;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06001769 RID: 5993
		// (remove) Token: 0x0600176A RID: 5994
		event ApplicationEvents3_MailMergeWizardSendToCustomEventHandler MailMergeWizardSendToCustom;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x0600176B RID: 5995
		// (remove) Token: 0x0600176C RID: 5996
		event ApplicationEvents3_MailMergeWizardStateChangeEventHandler MailMergeWizardStateChange;

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x0600176D RID: 5997
		// (remove) Token: 0x0600176E RID: 5998
		event ApplicationEvents3_WindowSizeEventHandler WindowSize;
	}
}
