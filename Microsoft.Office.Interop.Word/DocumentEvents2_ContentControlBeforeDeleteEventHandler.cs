using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001DB RID: 475
	// (Invoke) Token: 0x06001A32 RID: 6706
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_ContentControlBeforeDeleteEventHandler([MarshalAs(UnmanagedType.Interface)] [In] ContentControl OldContentControl, [In] bool InUndoRedo);
}
