using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001DE RID: 478
	// (Invoke) Token: 0x06001A38 RID: 6712
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void DocumentEvents2_ContentControlBeforeStoreUpdateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] ContentControl ContentControl, [MarshalAs(UnmanagedType.BStr)] [In] [Out] ref string Content);
}
