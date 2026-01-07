using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001DA RID: 474
	// (Invoke) Token: 0x06001A30 RID: 6704
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_ContentControlAfterAddEventHandler([MarshalAs(UnmanagedType.Interface)] [In] ContentControl NewContentControl, [In] bool InUndoRedo);
}
