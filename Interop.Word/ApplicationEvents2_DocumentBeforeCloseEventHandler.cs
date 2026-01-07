using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000186 RID: 390
	// (Invoke) Token: 0x060012F2 RID: 4850
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_DocumentBeforeCloseEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);
}
