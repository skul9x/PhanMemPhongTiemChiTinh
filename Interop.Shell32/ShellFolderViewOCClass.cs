using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000004 RID: 4
	[TypeLibType(18)]
	[ComSourceInterfaces("Shell32.DShellFolderViewEvents\0\0")]
	[ClassInterface(0)]
	[Guid("9BA05971-F6A8-11CF-A442-00A0C90A8F39")]
	[ComImport]
	public class ShellFolderViewOCClass : IFolderViewOC, ShellFolderViewOC, DShellFolderViewEvents_Event
	{
		// Token: 0x06000007 RID: 7
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ShellFolderViewOCClass();

		// Token: 0x06000008 RID: 8
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFolderView([MarshalAs(UnmanagedType.IDispatch)] [In] object pdisp);

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000009 RID: 9
		// (remove) Token: 0x0600000A RID: 10
		public virtual extern event DShellFolderViewEvents_SelectionChangedEventHandler SelectionChanged;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600000B RID: 11
		// (remove) Token: 0x0600000C RID: 12
		public virtual extern event DShellFolderViewEvents_EnumDoneEventHandler EnumDone;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600000D RID: 13
		// (remove) Token: 0x0600000E RID: 14
		public virtual extern event DShellFolderViewEvents_VerbInvokedEventHandler VerbInvoked;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600000F RID: 15
		// (remove) Token: 0x06000010 RID: 16
		public virtual extern event DShellFolderViewEvents_DefaultVerbInvokedEventHandler DefaultVerbInvoked;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000011 RID: 17
		// (remove) Token: 0x06000012 RID: 18
		public virtual extern event DShellFolderViewEvents_BeginDragEventHandler BeginDrag;
	}
}
