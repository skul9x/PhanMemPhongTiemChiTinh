using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000033 RID: 51
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class DShellFolderViewEvents_SinkHelper : DShellFolderViewEvents
	{
		// Token: 0x0600020D RID: 525 RVA: 0x00002050 File Offset: 0x00001050
		public void SelectionChanged()
		{
			if (this.m_SelectionChangedDelegate != null)
			{
				this.m_SelectionChangedDelegate();
				return;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000207C File Offset: 0x0000107C
		public void EnumDone()
		{
			if (this.m_EnumDoneDelegate != null)
			{
				this.m_EnumDoneDelegate();
				return;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000020A8 File Offset: 0x000010A8
		public bool VerbInvoked()
		{
			return this.m_VerbInvokedDelegate != null && this.m_VerbInvokedDelegate();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000020D4 File Offset: 0x000010D4
		public bool DefaultVerbInvoked()
		{
			return this.m_DefaultVerbInvokedDelegate != null && this.m_DefaultVerbInvokedDelegate();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002100 File Offset: 0x00001100
		public bool BeginDrag()
		{
			return this.m_BeginDragDelegate != null && this.m_BeginDragDelegate();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000212C File Offset: 0x0000112C
		internal DShellFolderViewEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_SelectionChangedDelegate = null;
			this.m_EnumDoneDelegate = null;
			this.m_VerbInvokedDelegate = null;
			this.m_DefaultVerbInvokedDelegate = null;
			this.m_BeginDragDelegate = null;
		}

		// Token: 0x04000036 RID: 54
		public DShellFolderViewEvents_SelectionChangedEventHandler m_SelectionChangedDelegate;

		// Token: 0x04000037 RID: 55
		public DShellFolderViewEvents_EnumDoneEventHandler m_EnumDoneDelegate;

		// Token: 0x04000038 RID: 56
		public DShellFolderViewEvents_VerbInvokedEventHandler m_VerbInvokedDelegate;

		// Token: 0x04000039 RID: 57
		public DShellFolderViewEvents_DefaultVerbInvokedEventHandler m_DefaultVerbInvokedDelegate;

		// Token: 0x0400003A RID: 58
		public DShellFolderViewEvents_BeginDragEventHandler m_BeginDragDelegate;

		// Token: 0x0400003B RID: 59
		public int m_dwCookie;
	}
}
