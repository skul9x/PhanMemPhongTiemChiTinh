using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001DF RID: 479
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ApplicationEvents2_SinkHelper : ApplicationEvents2
	{
		// Token: 0x060015C8 RID: 5576 RVA: 0x00002050 File Offset: 0x00001050
		public void WindowBeforeDoubleClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeDoubleClickDelegate != null)
			{
				this.m_WindowBeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x00002084 File Offset: 0x00001084
		public void WindowBeforeRightClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeRightClickDelegate != null)
			{
				this.m_WindowBeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x000020B8 File Offset: 0x000010B8
		public void WindowSelectionChange(Selection A_1)
		{
			if (this.m_WindowSelectionChangeDelegate != null)
			{
				this.m_WindowSelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x000020E8 File Offset: 0x000010E8
		public void WindowDeactivate(Document A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x0000211C File Offset: 0x0000111C
		public void WindowActivate(Document A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x00002150 File Offset: 0x00001150
		public void NewDocument(Document A_1)
		{
			if (this.m_NewDocumentDelegate != null)
			{
				this.m_NewDocumentDelegate(A_1);
				return;
			}
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x00002180 File Offset: 0x00001180
		public void DocumentBeforeSave(Document A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_DocumentBeforeSaveDelegate != null)
			{
				this.m_DocumentBeforeSaveDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x000021B8 File Offset: 0x000011B8
		public void DocumentBeforePrint(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforePrintDelegate != null)
			{
				this.m_DocumentBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x000021EC File Offset: 0x000011EC
		public void DocumentBeforeClose(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforeCloseDelegate != null)
			{
				this.m_DocumentBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x00002220 File Offset: 0x00001220
		public void DocumentOpen(Document A_1)
		{
			if (this.m_DocumentOpenDelegate != null)
			{
				this.m_DocumentOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x00002250 File Offset: 0x00001250
		public void DocumentChange()
		{
			if (this.m_DocumentChangeDelegate != null)
			{
				this.m_DocumentChangeDelegate();
				return;
			}
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x0000227C File Offset: 0x0000127C
		public void Quit()
		{
			if (this.m_QuitDelegate != null)
			{
				this.m_QuitDelegate();
				return;
			}
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x000022A8 File Offset: 0x000012A8
		public void Startup()
		{
			if (this.m_StartupDelegate != null)
			{
				this.m_StartupDelegate();
				return;
			}
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000022D4 File Offset: 0x000012D4
		internal ApplicationEvents2_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_WindowBeforeDoubleClickDelegate = null;
			this.m_WindowBeforeRightClickDelegate = null;
			this.m_WindowSelectionChangeDelegate = null;
			this.m_WindowDeactivateDelegate = null;
			this.m_WindowActivateDelegate = null;
			this.m_NewDocumentDelegate = null;
			this.m_DocumentBeforeSaveDelegate = null;
			this.m_DocumentBeforePrintDelegate = null;
			this.m_DocumentBeforeCloseDelegate = null;
			this.m_DocumentOpenDelegate = null;
			this.m_DocumentChangeDelegate = null;
			this.m_QuitDelegate = null;
			this.m_StartupDelegate = null;
		}

		// Token: 0x04000A5B RID: 2651
		public ApplicationEvents2_WindowBeforeDoubleClickEventHandler m_WindowBeforeDoubleClickDelegate;

		// Token: 0x04000A5C RID: 2652
		public ApplicationEvents2_WindowBeforeRightClickEventHandler m_WindowBeforeRightClickDelegate;

		// Token: 0x04000A5D RID: 2653
		public ApplicationEvents2_WindowSelectionChangeEventHandler m_WindowSelectionChangeDelegate;

		// Token: 0x04000A5E RID: 2654
		public ApplicationEvents2_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000A5F RID: 2655
		public ApplicationEvents2_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000A60 RID: 2656
		public ApplicationEvents2_NewDocumentEventHandler m_NewDocumentDelegate;

		// Token: 0x04000A61 RID: 2657
		public ApplicationEvents2_DocumentBeforeSaveEventHandler m_DocumentBeforeSaveDelegate;

		// Token: 0x04000A62 RID: 2658
		public ApplicationEvents2_DocumentBeforePrintEventHandler m_DocumentBeforePrintDelegate;

		// Token: 0x04000A63 RID: 2659
		public ApplicationEvents2_DocumentBeforeCloseEventHandler m_DocumentBeforeCloseDelegate;

		// Token: 0x04000A64 RID: 2660
		public ApplicationEvents2_DocumentOpenEventHandler m_DocumentOpenDelegate;

		// Token: 0x04000A65 RID: 2661
		public ApplicationEvents2_DocumentChangeEventHandler m_DocumentChangeDelegate;

		// Token: 0x04000A66 RID: 2662
		public ApplicationEvents2_QuitEventHandler m_QuitDelegate;

		// Token: 0x04000A67 RID: 2663
		public ApplicationEvents2_StartupEventHandler m_StartupDelegate;

		// Token: 0x04000A68 RID: 2664
		public int m_dwCookie;
	}
}
