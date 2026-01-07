using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001AD RID: 429
	// (Invoke) Token: 0x060017EE RID: 6126
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_DocumentBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);
}
