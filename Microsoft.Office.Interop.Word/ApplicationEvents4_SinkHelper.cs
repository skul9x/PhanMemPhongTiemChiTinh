using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000358 RID: 856
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ApplicationEvents4_SinkHelper : ApplicationEvents4
	{
		// Token: 0x06002665 RID: 9829 RVA: 0x000071E0 File Offset: 0x000061E0
		public void Startup()
		{
			if (this.m_StartupDelegate != null)
			{
				this.m_StartupDelegate();
				return;
			}
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x0000720C File Offset: 0x0000620C
		public void Quit()
		{
			if (this.m_QuitDelegate != null)
			{
				this.m_QuitDelegate();
				return;
			}
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x00007238 File Offset: 0x00006238
		public void DocumentChange()
		{
			if (this.m_DocumentChangeDelegate != null)
			{
				this.m_DocumentChangeDelegate();
				return;
			}
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x00007264 File Offset: 0x00006264
		public void DocumentOpen(Document A_1)
		{
			if (this.m_DocumentOpenDelegate != null)
			{
				this.m_DocumentOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x00007294 File Offset: 0x00006294
		public void DocumentBeforeClose(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforeCloseDelegate != null)
			{
				this.m_DocumentBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x000072C8 File Offset: 0x000062C8
		public void DocumentBeforePrint(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforePrintDelegate != null)
			{
				this.m_DocumentBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x000072FC File Offset: 0x000062FC
		public void DocumentBeforeSave(Document A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_DocumentBeforeSaveDelegate != null)
			{
				this.m_DocumentBeforeSaveDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x00007334 File Offset: 0x00006334
		public void NewDocument(Document A_1)
		{
			if (this.m_NewDocumentDelegate != null)
			{
				this.m_NewDocumentDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x00007364 File Offset: 0x00006364
		public void WindowActivate(Document A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x00007398 File Offset: 0x00006398
		public void WindowDeactivate(Document A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x000073CC File Offset: 0x000063CC
		public void WindowSelectionChange(Selection A_1)
		{
			if (this.m_WindowSelectionChangeDelegate != null)
			{
				this.m_WindowSelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x000073FC File Offset: 0x000063FC
		public void WindowBeforeRightClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeRightClickDelegate != null)
			{
				this.m_WindowBeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x00007430 File Offset: 0x00006430
		public void WindowBeforeDoubleClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeDoubleClickDelegate != null)
			{
				this.m_WindowBeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x00007464 File Offset: 0x00006464
		public void EPostagePropertyDialog(Document A_1)
		{
			if (this.m_EPostagePropertyDialogDelegate != null)
			{
				this.m_EPostagePropertyDialogDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x00007494 File Offset: 0x00006494
		public void EPostageInsert(Document A_1)
		{
			if (this.m_EPostageInsertDelegate != null)
			{
				this.m_EPostageInsertDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x000074C4 File Offset: 0x000064C4
		public void MailMergeAfterMerge(Document A_1, Document A_2)
		{
			if (this.m_MailMergeAfterMergeDelegate != null)
			{
				this.m_MailMergeAfterMergeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000074F8 File Offset: 0x000064F8
		public void MailMergeAfterRecordMerge(Document A_1)
		{
			if (this.m_MailMergeAfterRecordMergeDelegate != null)
			{
				this.m_MailMergeAfterRecordMergeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x00007528 File Offset: 0x00006528
		public void MailMergeBeforeMerge(Document A_1, int A_2, int A_3, ref bool A_4)
		{
			if (this.m_MailMergeBeforeMergeDelegate != null)
			{
				this.m_MailMergeBeforeMergeDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x00007564 File Offset: 0x00006564
		public void MailMergeBeforeRecordMerge(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeBeforeRecordMergeDelegate != null)
			{
				this.m_MailMergeBeforeRecordMergeDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x00007598 File Offset: 0x00006598
		public void MailMergeDataSourceLoad(Document A_1)
		{
			if (this.m_MailMergeDataSourceLoadDelegate != null)
			{
				this.m_MailMergeDataSourceLoadDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x000075C8 File Offset: 0x000065C8
		public void MailMergeDataSourceValidate(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeDataSourceValidateDelegate != null)
			{
				this.m_MailMergeDataSourceValidateDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000075FC File Offset: 0x000065FC
		public void MailMergeWizardSendToCustom(Document A_1)
		{
			if (this.m_MailMergeWizardSendToCustomDelegate != null)
			{
				this.m_MailMergeWizardSendToCustomDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x0000762C File Offset: 0x0000662C
		public void MailMergeWizardStateChange(Document A_1, ref int A_2, ref int A_3, ref bool A_4)
		{
			if (this.m_MailMergeWizardStateChangeDelegate != null)
			{
				this.m_MailMergeWizardStateChangeDelegate(A_1, ref A_2, ref A_3, ref A_4);
				return;
			}
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x00007668 File Offset: 0x00006668
		public void WindowSize(Document A_1, Window A_2)
		{
			if (this.m_WindowSizeDelegate != null)
			{
				this.m_WindowSizeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x0000769C File Offset: 0x0000669C
		public void XMLSelectionChange(Selection A_1, XMLNode A_2, XMLNode A_3, ref int A_4)
		{
			if (this.m_XMLSelectionChangeDelegate != null)
			{
				this.m_XMLSelectionChangeDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x000076D8 File Offset: 0x000066D8
		public void XMLValidationError(XMLNode A_1)
		{
			if (this.m_XMLValidationErrorDelegate != null)
			{
				this.m_XMLValidationErrorDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x00007708 File Offset: 0x00006708
		public void DocumentSync(Document A_1, MsoSyncEventType A_2)
		{
			if (this.m_DocumentSyncDelegate != null)
			{
				this.m_DocumentSyncDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x0000773C File Offset: 0x0000673C
		public void EPostageInsertEx(Document A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, string A_8, string A_9, bool A_10, ref bool A_11)
		{
			if (this.m_EPostageInsertExDelegate != null)
			{
				this.m_EPostageInsertExDelegate(A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9, A_10, ref A_11);
				return;
			}
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x00007794 File Offset: 0x00006794
		public void MailMergeDataSourceValidate2(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeDataSourceValidate2Delegate != null)
			{
				this.m_MailMergeDataSourceValidate2Delegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x000077C8 File Offset: 0x000067C8
		public void ProtectedViewWindowOpen(ProtectedViewWindow A_1)
		{
			if (this.m_ProtectedViewWindowOpenDelegate != null)
			{
				this.m_ProtectedViewWindowOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000077F8 File Offset: 0x000067F8
		public void ProtectedViewWindowBeforeEdit(ProtectedViewWindow A_1, ref bool A_2)
		{
			if (this.m_ProtectedViewWindowBeforeEditDelegate != null)
			{
				this.m_ProtectedViewWindowBeforeEditDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x0000782C File Offset: 0x0000682C
		public void ProtectedViewWindowBeforeClose(ProtectedViewWindow A_1, int A_2, ref bool A_3)
		{
			if (this.m_ProtectedViewWindowBeforeCloseDelegate != null)
			{
				this.m_ProtectedViewWindowBeforeCloseDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x00007864 File Offset: 0x00006864
		public void ProtectedViewWindowSize(ProtectedViewWindow A_1)
		{
			if (this.m_ProtectedViewWindowSizeDelegate != null)
			{
				this.m_ProtectedViewWindowSizeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x00007894 File Offset: 0x00006894
		public void ProtectedViewWindowActivate(ProtectedViewWindow A_1)
		{
			if (this.m_ProtectedViewWindowActivateDelegate != null)
			{
				this.m_ProtectedViewWindowActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x000078C4 File Offset: 0x000068C4
		public void ProtectedViewWindowDeactivate(ProtectedViewWindow A_1)
		{
			if (this.m_ProtectedViewWindowDeactivateDelegate != null)
			{
				this.m_ProtectedViewWindowDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x000078F4 File Offset: 0x000068F4
		internal ApplicationEvents4_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_StartupDelegate = null;
			this.m_QuitDelegate = null;
			this.m_DocumentChangeDelegate = null;
			this.m_DocumentOpenDelegate = null;
			this.m_DocumentBeforeCloseDelegate = null;
			this.m_DocumentBeforePrintDelegate = null;
			this.m_DocumentBeforeSaveDelegate = null;
			this.m_NewDocumentDelegate = null;
			this.m_WindowActivateDelegate = null;
			this.m_WindowDeactivateDelegate = null;
			this.m_WindowSelectionChangeDelegate = null;
			this.m_WindowBeforeRightClickDelegate = null;
			this.m_WindowBeforeDoubleClickDelegate = null;
			this.m_EPostagePropertyDialogDelegate = null;
			this.m_EPostageInsertDelegate = null;
			this.m_MailMergeAfterMergeDelegate = null;
			this.m_MailMergeAfterRecordMergeDelegate = null;
			this.m_MailMergeBeforeMergeDelegate = null;
			this.m_MailMergeBeforeRecordMergeDelegate = null;
			this.m_MailMergeDataSourceLoadDelegate = null;
			this.m_MailMergeDataSourceValidateDelegate = null;
			this.m_MailMergeWizardSendToCustomDelegate = null;
			this.m_MailMergeWizardStateChangeDelegate = null;
			this.m_WindowSizeDelegate = null;
			this.m_XMLSelectionChangeDelegate = null;
			this.m_XMLValidationErrorDelegate = null;
			this.m_DocumentSyncDelegate = null;
			this.m_EPostageInsertExDelegate = null;
			this.m_MailMergeDataSourceValidate2Delegate = null;
			this.m_ProtectedViewWindowOpenDelegate = null;
			this.m_ProtectedViewWindowBeforeEditDelegate = null;
			this.m_ProtectedViewWindowBeforeCloseDelegate = null;
			this.m_ProtectedViewWindowSizeDelegate = null;
			this.m_ProtectedViewWindowActivateDelegate = null;
			this.m_ProtectedViewWindowDeactivateDelegate = null;
		}

		// Token: 0x04000FF7 RID: 4087
		public ApplicationEvents4_StartupEventHandler m_StartupDelegate;

		// Token: 0x04000FF8 RID: 4088
		public ApplicationEvents4_QuitEventHandler m_QuitDelegate;

		// Token: 0x04000FF9 RID: 4089
		public ApplicationEvents4_DocumentChangeEventHandler m_DocumentChangeDelegate;

		// Token: 0x04000FFA RID: 4090
		public ApplicationEvents4_DocumentOpenEventHandler m_DocumentOpenDelegate;

		// Token: 0x04000FFB RID: 4091
		public ApplicationEvents4_DocumentBeforeCloseEventHandler m_DocumentBeforeCloseDelegate;

		// Token: 0x04000FFC RID: 4092
		public ApplicationEvents4_DocumentBeforePrintEventHandler m_DocumentBeforePrintDelegate;

		// Token: 0x04000FFD RID: 4093
		public ApplicationEvents4_DocumentBeforeSaveEventHandler m_DocumentBeforeSaveDelegate;

		// Token: 0x04000FFE RID: 4094
		public ApplicationEvents4_NewDocumentEventHandler m_NewDocumentDelegate;

		// Token: 0x04000FFF RID: 4095
		public ApplicationEvents4_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04001000 RID: 4096
		public ApplicationEvents4_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04001001 RID: 4097
		public ApplicationEvents4_WindowSelectionChangeEventHandler m_WindowSelectionChangeDelegate;

		// Token: 0x04001002 RID: 4098
		public ApplicationEvents4_WindowBeforeRightClickEventHandler m_WindowBeforeRightClickDelegate;

		// Token: 0x04001003 RID: 4099
		public ApplicationEvents4_WindowBeforeDoubleClickEventHandler m_WindowBeforeDoubleClickDelegate;

		// Token: 0x04001004 RID: 4100
		public ApplicationEvents4_EPostagePropertyDialogEventHandler m_EPostagePropertyDialogDelegate;

		// Token: 0x04001005 RID: 4101
		public ApplicationEvents4_EPostageInsertEventHandler m_EPostageInsertDelegate;

		// Token: 0x04001006 RID: 4102
		public ApplicationEvents4_MailMergeAfterMergeEventHandler m_MailMergeAfterMergeDelegate;

		// Token: 0x04001007 RID: 4103
		public ApplicationEvents4_MailMergeAfterRecordMergeEventHandler m_MailMergeAfterRecordMergeDelegate;

		// Token: 0x04001008 RID: 4104
		public ApplicationEvents4_MailMergeBeforeMergeEventHandler m_MailMergeBeforeMergeDelegate;

		// Token: 0x04001009 RID: 4105
		public ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler m_MailMergeBeforeRecordMergeDelegate;

		// Token: 0x0400100A RID: 4106
		public ApplicationEvents4_MailMergeDataSourceLoadEventHandler m_MailMergeDataSourceLoadDelegate;

		// Token: 0x0400100B RID: 4107
		public ApplicationEvents4_MailMergeDataSourceValidateEventHandler m_MailMergeDataSourceValidateDelegate;

		// Token: 0x0400100C RID: 4108
		public ApplicationEvents4_MailMergeWizardSendToCustomEventHandler m_MailMergeWizardSendToCustomDelegate;

		// Token: 0x0400100D RID: 4109
		public ApplicationEvents4_MailMergeWizardStateChangeEventHandler m_MailMergeWizardStateChangeDelegate;

		// Token: 0x0400100E RID: 4110
		public ApplicationEvents4_WindowSizeEventHandler m_WindowSizeDelegate;

		// Token: 0x0400100F RID: 4111
		public ApplicationEvents4_XMLSelectionChangeEventHandler m_XMLSelectionChangeDelegate;

		// Token: 0x04001010 RID: 4112
		public ApplicationEvents4_XMLValidationErrorEventHandler m_XMLValidationErrorDelegate;

		// Token: 0x04001011 RID: 4113
		public ApplicationEvents4_DocumentSyncEventHandler m_DocumentSyncDelegate;

		// Token: 0x04001012 RID: 4114
		public ApplicationEvents4_EPostageInsertExEventHandler m_EPostageInsertExDelegate;

		// Token: 0x04001013 RID: 4115
		public ApplicationEvents4_MailMergeDataSourceValidate2EventHandler m_MailMergeDataSourceValidate2Delegate;

		// Token: 0x04001014 RID: 4116
		public ApplicationEvents4_ProtectedViewWindowOpenEventHandler m_ProtectedViewWindowOpenDelegate;

		// Token: 0x04001015 RID: 4117
		public ApplicationEvents4_ProtectedViewWindowBeforeEditEventHandler m_ProtectedViewWindowBeforeEditDelegate;

		// Token: 0x04001016 RID: 4118
		public ApplicationEvents4_ProtectedViewWindowBeforeCloseEventHandler m_ProtectedViewWindowBeforeCloseDelegate;

		// Token: 0x04001017 RID: 4119
		public ApplicationEvents4_ProtectedViewWindowSizeEventHandler m_ProtectedViewWindowSizeDelegate;

		// Token: 0x04001018 RID: 4120
		public ApplicationEvents4_ProtectedViewWindowActivateEventHandler m_ProtectedViewWindowActivateDelegate;

		// Token: 0x04001019 RID: 4121
		public ApplicationEvents4_ProtectedViewWindowDeactivateEventHandler m_ProtectedViewWindowDeactivateDelegate;

		// Token: 0x0400101A RID: 4122
		public int m_dwCookie;
	}
}
