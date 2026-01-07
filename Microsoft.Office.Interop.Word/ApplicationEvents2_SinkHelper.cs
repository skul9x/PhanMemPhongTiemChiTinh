using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000356 RID: 854
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class ApplicationEvents2_SinkHelper : ApplicationEvents2
	{
		// Token: 0x06002639 RID: 9785 RVA: 0x00005774 File Offset: 0x00004774
		public void Startup()
		{
			if (this.m_StartupDelegate != null)
			{
				this.m_StartupDelegate();
				return;
			}
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x000057A0 File Offset: 0x000047A0
		public void Quit()
		{
			if (this.m_QuitDelegate != null)
			{
				this.m_QuitDelegate();
				return;
			}
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x000057CC File Offset: 0x000047CC
		public void DocumentChange()
		{
			if (this.m_DocumentChangeDelegate != null)
			{
				this.m_DocumentChangeDelegate();
				return;
			}
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000057F8 File Offset: 0x000047F8
		public void DocumentOpen(Document A_1)
		{
			if (this.m_DocumentOpenDelegate != null)
			{
				this.m_DocumentOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x00005828 File Offset: 0x00004828
		public void DocumentBeforeClose(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforeCloseDelegate != null)
			{
				this.m_DocumentBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x0000585C File Offset: 0x0000485C
		public void DocumentBeforePrint(Document A_1, ref bool A_2)
		{
			if (this.m_DocumentBeforePrintDelegate != null)
			{
				this.m_DocumentBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x00005890 File Offset: 0x00004890
		public void DocumentBeforeSave(Document A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_DocumentBeforeSaveDelegate != null)
			{
				this.m_DocumentBeforeSaveDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x000058C8 File Offset: 0x000048C8
		public void NewDocument(Document A_1)
		{
			if (this.m_NewDocumentDelegate != null)
			{
				this.m_NewDocumentDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x000058F8 File Offset: 0x000048F8
		public void WindowActivate(Document A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x0000592C File Offset: 0x0000492C
		public void WindowDeactivate(Document A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x00005960 File Offset: 0x00004960
		public void WindowSelectionChange(Selection A_1)
		{
			if (this.m_WindowSelectionChangeDelegate != null)
			{
				this.m_WindowSelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x00005990 File Offset: 0x00004990
		public void WindowBeforeRightClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeRightClickDelegate != null)
			{
				this.m_WindowBeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x000059C4 File Offset: 0x000049C4
		public void WindowBeforeDoubleClick(Selection A_1, ref bool A_2)
		{
			if (this.m_WindowBeforeDoubleClickDelegate != null)
			{
				this.m_WindowBeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x000059F8 File Offset: 0x000049F8
		internal ApplicationEvents2_SinkHelper()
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
		}

		// Token: 0x04000FE6 RID: 4070
		public ApplicationEvents2_StartupEventHandler m_StartupDelegate;

		// Token: 0x04000FE7 RID: 4071
		public ApplicationEvents2_QuitEventHandler m_QuitDelegate;

		// Token: 0x04000FE8 RID: 4072
		public ApplicationEvents2_DocumentChangeEventHandler m_DocumentChangeDelegate;

		// Token: 0x04000FE9 RID: 4073
		public ApplicationEvents2_DocumentOpenEventHandler m_DocumentOpenDelegate;

		// Token: 0x04000FEA RID: 4074
		public ApplicationEvents2_DocumentBeforeCloseEventHandler m_DocumentBeforeCloseDelegate;

		// Token: 0x04000FEB RID: 4075
		public ApplicationEvents2_DocumentBeforePrintEventHandler m_DocumentBeforePrintDelegate;

		// Token: 0x04000FEC RID: 4076
		public ApplicationEvents2_DocumentBeforeSaveEventHandler m_DocumentBeforeSaveDelegate;

		// Token: 0x04000FED RID: 4077
		public ApplicationEvents2_NewDocumentEventHandler m_NewDocumentDelegate;

		// Token: 0x04000FEE RID: 4078
		public ApplicationEvents2_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000FEF RID: 4079
		public ApplicationEvents2_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000FF0 RID: 4080
		public ApplicationEvents2_WindowSelectionChangeEventHandler m_WindowSelectionChangeDelegate;

		// Token: 0x04000FF1 RID: 4081
		public ApplicationEvents2_WindowBeforeRightClickEventHandler m_WindowBeforeRightClickDelegate;

		// Token: 0x04000FF2 RID: 4082
		public ApplicationEvents2_WindowBeforeDoubleClickEventHandler m_WindowBeforeDoubleClickDelegate;

		// Token: 0x04000FF3 RID: 4083
		public int m_dwCookie;
	}
}
