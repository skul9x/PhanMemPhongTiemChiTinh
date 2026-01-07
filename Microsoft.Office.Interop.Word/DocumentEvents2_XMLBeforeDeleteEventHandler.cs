using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D9 RID: 473
	// (Invoke) Token: 0x06001A2E RID: 6702
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_XMLBeforeDeleteEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range DeletedRange, [MarshalAs(UnmanagedType.Interface)] [In] XMLNode OldXMLNode, [In] bool InUndoRedo);
}
