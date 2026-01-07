using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001AE RID: 430
	// (Invoke) Token: 0x060017F0 RID: 6128
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents4_DocumentBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] [Out] ref bool Cancel);
}
