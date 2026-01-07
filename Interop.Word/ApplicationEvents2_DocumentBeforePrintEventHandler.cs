using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000187 RID: 391
	// (Invoke) Token: 0x060012F4 RID: 4852
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_DocumentBeforePrintEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
