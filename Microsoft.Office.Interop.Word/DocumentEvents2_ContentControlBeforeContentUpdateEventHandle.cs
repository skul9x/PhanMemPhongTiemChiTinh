using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001DF RID: 479
	// (Invoke) Token: 0x06001A3A RID: 6714
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_ContentControlBeforeContentUpdateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] ContentControl ContentControl, [MarshalAs(UnmanagedType.BStr)] [In] [Out] ref string Content);
}
