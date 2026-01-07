using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000354 RID: 852
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class ApplicationEvents3_SinkHelper : ApplicationEvents3
	{
		// Token: 0x060025EC RID: 9708 RVA: 0x00002884 File Offset: 0x00001884
		public void Startup()
		{
			if (this.m_StartupDelegate != null)
			{
				this.m_StartupDelegate();
				return;
			}
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x000028B0 File Offset: 0x000018B0
		public void Quit()
		{
			if (this.m_QuitDelegate != null)
			{
				this.m_QuitDelegate();
				return;
			}
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x000028DC File Offset: 0x000018DC
		public void DocumentChange()
		{
			if (this.m_DocumentChangeDelegate != null)
			{
				this.m_DocumentChangeDelegate();
				return;
			}
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x00002908 File Offset: 0x00001908
		public void DocumentOpen(Document A_1)
		{
			if (this.m_DocumentOpenDelegate != null)
			{
				this.m_DocumentOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x00002938 File Offset: 0x00001938
		public void DocumentBeforeClose(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforeCloseDelegate != null)
			{
				this.m_DocumentBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0000296C File Offset: 0x0000196C
		public void DocumentBeforePrint(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforePrintDelegate != null)
			{
				this.m_DocumentBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x000029A0 File Offset: 0x000019A0
		public void DocumentBeforeSave(Document A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_DocumentBeforeSaveDelegate != null)
			{
				this.m_DocumentBeforeSaveDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x000029D8 File Offset: 0x000019D8
		public void NewDocument(Document A_1)
		{
			if (this.m_NewDocumentDelegate != null)
			{
				this.m_NewDocumentDelegate(A_1);
				return;
			}
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x00002A08 File Offset: 0x00001A08
		public void WindowActivate(Document A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x00002A3C File Offset: 0x00001A3C
		public void WindowDeactivate(Document A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x00002A70 File Offset: 0x00001A70
		public void WindowSelectionChange(Selection A_1)
		{
			if (this.m_WindowSelectionChangeDelegate != null)
			{
				this.m_WindowSelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x00002AA0 File Offset: 0x00001AA0
		public void WindowBeforeRightClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeRightClickDelegate != null)
			{
				this.m_WindowBeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x00002AD4 File Offset: 0x00001AD4
		public void WindowBeforeDoubleClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeDoubleClickDelegate != null)
			{
				this.m_WindowBeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x00002B08 File Offset: 0x00001B08
		public void EPostagePropertyDialog(Document A_1)
		{
			if (this.m_EPostagePropertyDialogDelegate != null)
			{
				this.m_EPostagePropertyDialogDelegate(A_1);
				return;
			}
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x00002B38 File Offset: 0x00001B38
		public void EPostageInsert(Document A_1)
		{
			if (this.m_EPostageInsertDelegate != null)
			{
				this.m_EPostageInsertDelegate(A_1);
				return;
			}
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x00002B68 File Offset: 0x00001B68
		public void MailMergeAfterMerge(Document A_1, Document A_2)
		{
			if (this.m_MailMergeAfterMergeDelegate != null)
			{
				this.m_MailMergeAfterMergeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x00002B9C File Offset: 0x00001B9C
		public void MailMergeAfterRecordMerge(Document A_1)
		{
			if (this.m_MailMergeAfterRecordMergeDelegate != null)
			{
				this.m_MailMergeAfterRecordMergeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x00002BCC File Offset: 0x00001BCC
		public void MailMergeBeforeMerge(Document A_1, int A_2, int A_3, ref bool A_4)
		{
			if (this.m_MailMergeBeforeMergeDelegate != null)
			{
				this.m_MailMergeBeforeMergeDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x00002C08 File Offset: 0x00001C08
		public void MailMergeBeforeRecordMerge(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeBeforeRecordMergeDelegate != null)
			{
				this.m_MailMergeBeforeRecordMergeDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x00002C3C File Offset: 0x00001C3C
		public void MailMergeDataSourceLoad(Document A_1)
		{
			if (this.m_MailMergeDataSourceLoadDelegate != null)
			{
				this.m_MailMergeDataSourceLoadDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x00002C6C File Offset: 0x00001C6C
		public void MailMergeDataSourceValidate(Document A_1, ref bool A_2)
		{
			if (this.m_MailMergeDataSourceValidateDelegate != null)
			{
				this.m_MailMergeDataSourceValidateDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x00002CA0 File Offset: 0x00001CA0
		public void MailMergeWizardSendToCustom(Document A_1)
		{
			if (this.m_MailMergeWizardSendToCustomDelegate != null)
			{
				this.m_MailMergeWizardSendToCustomDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x00002CD0 File Offset: 0x00001CD0
		public void MailMergeWizardStateChange(Document A_1, ref int A_2, ref int A_3, ref bool A_4)
		{
			if (this.m_MailMergeWizardStateChangeDelegate != null)
			{
				this.m_MailMergeWizardStateChangeDelegate(A_1, ref A_2, ref A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x00002D0C File Offset: 0x00001D0C
		public void WindowSize(Document A_1, Window A_2)
		{
			if (this.m_WindowSizeDelegate != null)
			{
				this.m_WindowSizeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x00002D40 File Offset: 0x00001D40
		internal ApplicationEvents3_SinkHelper()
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
		}

		// Token: 0x04000FCA RID: 4042
		public ApplicationEvents3_StartupEventHandler m_StartupDelegate;

		// Token: 0x04000FCB RID: 4043
		public ApplicationEvents3_QuitEventHandler m_QuitDelegate;

		// Token: 0x04000FCC RID: 4044
		public ApplicationEvents3_DocumentChangeEventHandler m_DocumentChangeDelegate;

		// Token: 0x04000FCD RID: 4045
		public ApplicationEvents3_DocumentOpenEventHandler m_DocumentOpenDelegate;

		// Token: 0x04000FCE RID: 4046
		public ApplicationEvents3_DocumentBeforeCloseEventHandler m_DocumentBeforeCloseDelegate;

		// Token: 0x04000FCF RID: 4047
		public ApplicationEvents3_DocumentBeforePrintEventHandler m_DocumentBeforePrintDelegate;

		// Token: 0x04000FD0 RID: 4048
		public ApplicationEvents3_DocumentBeforeSaveEventHandler m_DocumentBeforeSaveDelegate;

		// Token: 0x04000FD1 RID: 4049
		public ApplicationEvents3_NewDocumentEventHandler m_NewDocumentDelegate;

		// Token: 0x04000FD2 RID: 4050
		public ApplicationEvents3_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000FD3 RID: 4051
		public ApplicationEvents3_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000FD4 RID: 4052
		public ApplicationEvents3_WindowSelectionChangeEventHandler m_WindowSelectionChangeDelegate;

		// Token: 0x04000FD5 RID: 4053
		public ApplicationEvents3_WindowBeforeRightClickEventHandler m_WindowBeforeRightClickDelegate;

		// Token: 0x04000FD6 RID: 4054
		public ApplicationEvents3_WindowBeforeDoubleClickEventHandler m_WindowBeforeDoubleClickDelegate;

		// Token: 0x04000FD7 RID: 4055
		public ApplicationEvents3_EPostagePropertyDialogEventHandler m_EPostagePropertyDialogDelegate;

		// Token: 0x04000FD8 RID: 4056
		public ApplicationEvents3_EPostageInsertEventHandler m_EPostageInsertDelegate;

		// Token: 0x04000FD9 RID: 4057
		public ApplicationEvents3_MailMergeAfterMergeEventHandler m_MailMergeAfterMergeDelegate;

		// Token: 0x04000FDA RID: 4058
		public ApplicationEvents3_MailMergeAfterRecordMergeEventHandler m_MailMergeAfterRecordMergeDelegate;

		// Token: 0x04000FDB RID: 4059
		public ApplicationEvents3_MailMergeBeforeMergeEventHandler m_MailMergeBeforeMergeDelegate;

		// Token: 0x04000FDC RID: 4060
		public ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler m_MailMergeBeforeRecordMergeDelegate;

		// Token: 0x04000FDD RID: 4061
		public ApplicationEvents3_MailMergeDataSourceLoadEventHandler m_MailMergeDataSourceLoadDelegate;

		// Token: 0x04000FDE RID: 4062
		public ApplicationEvents3_MailMergeDataSourceValidateEventHandler m_MailMergeDataSourceValidateDelegate;

		// Token: 0x04000FDF RID: 4063
		public ApplicationEvents3_MailMergeWizardSendToCustomEventHandler m_MailMergeWizardSendToCustomDelegate;

		// Token: 0x04000FE0 RID: 4064
		public ApplicationEvents3_MailMergeWizardStateChangeEventHandler m_MailMergeWizardStateChangeDelegate;

		// Token: 0x04000FE1 RID: 4065
		public ApplicationEvents3_WindowSizeEventHandler m_WindowSizeDelegate;

		// Token: 0x04000FE2 RID: 4066
		public int m_dwCookie;
	}
}
