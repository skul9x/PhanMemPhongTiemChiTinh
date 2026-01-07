using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000186 RID: 390
	// (Invoke) Token: 0x0600172E RID: 5934
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_DocumentBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
