using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E0 RID: 480
	// (Invoke) Token: 0x06001A3C RID: 6716
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_BuildingBlockInsertEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Category, [MarshalAs(UnmanagedType.BStr)] [In] string BlockType, [MarshalAs(UnmanagedType.BStr)] [In] string Template);
}
