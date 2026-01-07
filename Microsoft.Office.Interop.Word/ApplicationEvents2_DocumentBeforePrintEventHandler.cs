using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000187 RID: 391
	// (Invoke) Token: 0x06001730 RID: 5936
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_DocumentBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
