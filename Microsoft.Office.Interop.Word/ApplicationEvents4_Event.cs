using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001A8 RID: 424
	[ComVisible(false)]
	[TypeLibType(16)]
	[ComEventInterface(typeof(ApplicationEvents4\u0000), typeof(ApplicationEvents4_EventProvider\u0000))]
	public interface ApplicationEvents4_Event
	{
		// Token: 0x1400006E RID: 110
		// (add) Token: 0x0600179F RID: 6047
		// (remove) Token: 0x060017A0 RID: 6048
		event ApplicationEvents4_StartupEventHandler Startup;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x060017A1 RID: 6049
		// (remove) Token: 0x060017A2 RID: 6050
		event ApplicationEvents4_QuitEventHandler Quit;

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x060017A3 RID: 6051
		// (remove) Token: 0x060017A4 RID: 6052
		event ApplicationEvents4_DocumentChangeEventHandler DocumentChange;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x060017A5 RID: 6053
		// (remove) Token: 0x060017A6 RID: 6054
		event ApplicationEvents4_DocumentOpenEventHandler DocumentOpen;

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x060017A7 RID: 6055
		// (remove) Token: 0x060017A8 RID: 6056
		event ApplicationEvents4_DocumentBeforeCloseEventHandler DocumentBeforeClose;

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x060017A9 RID: 6057
		// (remove) Token: 0x060017AA RID: 6058
		event ApplicationEvents4_DocumentBeforePrintEventHandler DocumentBeforePrint;

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x060017AB RID: 6059
		// (remove) Token: 0x060017AC RID: 6060
		event ApplicationEvents4_DocumentBeforeSaveEventHandler DocumentBeforeSave;

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x060017AD RID: 6061
		// (remove) Token: 0x060017AE RID: 6062
		event ApplicationEvents4_NewDocumentEventHandler NewDocument;

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x060017AF RID: 6063
		// (remove) Token: 0x060017B0 RID: 6064
		event ApplicationEvents4_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x060017B1 RID: 6065
		// (remove) Token: 0x060017B2 RID: 6066
		event ApplicationEvents4_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x060017B3 RID: 6067
		// (remove) Token: 0x060017B4 RID: 6068
		event ApplicationEvents4_WindowSelectionChangeEventHandler WindowSelectionChange;

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x060017B5 RID: 6069
		// (remove) Token: 0x060017B6 RID: 6070
		event ApplicationEvents4_WindowBeforeRightClickEventHandler WindowBeforeRightClick;

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x060017B7 RID: 6071
		// (remove) Token: 0x060017B8 RID: 6072
		event ApplicationEvents4_WindowBeforeDoubleClickEventHandler WindowBeforeDoubleClick;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x060017B9 RID: 6073
		// (remove) Token: 0x060017BA RID: 6074
		event ApplicationEvents4_EPostagePropertyDialogEventHandler EPostagePropertyDialog;

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x060017BB RID: 6075
		// (remove) Token: 0x060017BC RID: 6076
		event ApplicationEvents4_EPostageInsertEventHandler EPostageInsert;

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x060017BD RID: 6077
		// (remove) Token: 0x060017BE RID: 6078
		event ApplicationEvents4_MailMergeAfterMergeEventHandler MailMergeAfterMerge;

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x060017BF RID: 6079
		// (remove) Token: 0x060017C0 RID: 6080
		event ApplicationEvents4_MailMergeAfterRecordMergeEventHandler MailMergeAfterRecordMerge;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x060017C1 RID: 6081
		// (remove) Token: 0x060017C2 RID: 6082
		event ApplicationEvents4_MailMergeBeforeMergeEventHandler MailMergeBeforeMerge;

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x060017C3 RID: 6083
		// (remove) Token: 0x060017C4 RID: 6084
		event ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler MailMergeBeforeRecordMerge;

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x060017C5 RID: 6085
		// (remove) Token: 0x060017C6 RID: 6086
		event ApplicationEvents4_MailMergeDataSourceLoadEventHandler MailMergeDataSourceLoad;

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x060017C7 RID: 6087
		// (remove) Token: 0x060017C8 RID: 6088
		event ApplicationEvents4_MailMergeDataSourceValidateEventHandler MailMergeDataSourceValidate;

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x060017C9 RID: 6089
		// (remove) Token: 0x060017CA RID: 6090
		event ApplicationEvents4_MailMergeWizardSendToCustomEventHandler MailMergeWizardSendToCustom;

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x060017CB RID: 6091
		// (remove) Token: 0x060017CC RID: 6092
		event ApplicationEvents4_MailMergeWizardStateChangeEventHandler MailMergeWizardStateChange;

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x060017CD RID: 6093
		// (remove) Token: 0x060017CE RID: 6094
		event ApplicationEvents4_WindowSizeEventHandler WindowSize;

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x060017CF RID: 6095
		// (remove) Token: 0x060017D0 RID: 6096
		event ApplicationEvents4_XMLSelectionChangeEventHandler XMLSelectionChange;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x060017D1 RID: 6097
		// (remove) Token: 0x060017D2 RID: 6098
		event ApplicationEvents4_XMLValidationErrorEventHandler XMLValidationError;

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x060017D3 RID: 6099
		// (remove) Token: 0x060017D4 RID: 6100
		event ApplicationEvents4_DocumentSyncEventHandler DocumentSync;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x060017D5 RID: 6101
		// (remove) Token: 0x060017D6 RID: 6102
		event ApplicationEvents4_EPostageInsertExEventHandler EPostageInsertEx;

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x060017D7 RID: 6103
		// (remove) Token: 0x060017D8 RID: 6104
		event ApplicationEvents4_MailMergeDataSourceValidate2EventHandler MailMergeDataSourceValidate2;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x060017D9 RID: 6105
		// (remove) Token: 0x060017DA RID: 6106
		event ApplicationEvents4_ProtectedViewWindowOpenEventHandler ProtectedViewWindowOpen;

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x060017DB RID: 6107
		// (remove) Token: 0x060017DC RID: 6108
		event ApplicationEvents4_ProtectedViewWindowBeforeEditEventHandler ProtectedViewWindowBeforeEdit;

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x060017DD RID: 6109
		// (remove) Token: 0x060017DE RID: 6110
		event ApplicationEvents4_ProtectedViewWindowBeforeCloseEventHandler ProtectedViewWindowBeforeClose;

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x060017DF RID: 6111
		// (remove) Token: 0x060017E0 RID: 6112
		event ApplicationEvents4_ProtectedViewWindowSizeEventHandler ProtectedViewWindowSize;

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x060017E1 RID: 6113
		// (remove) Token: 0x060017E2 RID: 6114
		event ApplicationEvents4_ProtectedViewWindowActivateEventHandler ProtectedViewWindowActivate;

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x060017E3 RID: 6115
		// (remove) Token: 0x060017E4 RID: 6116
		event ApplicationEvents4_ProtectedViewWindowDeactivateEventHandler ProtectedViewWindowDeactivate;
	}
}
