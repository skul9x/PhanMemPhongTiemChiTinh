using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000005 RID: 5
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(DShellFolderViewEvents\u0000), typeof(DShellFolderViewEvents_EventProvider\u0000))]
	public interface DShellFolderViewEvents_Event
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000013 RID: 19
		// (remove) Token: 0x06000014 RID: 20
		event DShellFolderViewEvents_SelectionChangedEventHandler SelectionChanged;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000015 RID: 21
		// (remove) Token: 0x06000016 RID: 22
		event DShellFolderViewEvents_EnumDoneEventHandler EnumDone;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000017 RID: 23
		// (remove) Token: 0x06000018 RID: 24
		event DShellFolderViewEvents_VerbInvokedEventHandler VerbInvoked;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000019 RID: 25
		// (remove) Token: 0x0600001A RID: 26
		event DShellFolderViewEvents_DefaultVerbInvokedEventHandler DefaultVerbInvoked;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600001B RID: 27
		// (remove) Token: 0x0600001C RID: 28
		event DShellFolderViewEvents_BeginDragEventHandler BeginDrag;
	}
}
