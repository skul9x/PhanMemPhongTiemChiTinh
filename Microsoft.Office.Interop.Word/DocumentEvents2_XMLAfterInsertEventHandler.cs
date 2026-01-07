using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D8 RID: 472
	// (Invoke) Token: 0x06001A2C RID: 6700
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void DocumentEvents2_XMLAfterInsertEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XMLNode NewXMLNode, [In] bool InUndoRedo);
}
