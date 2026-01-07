using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000185 RID: 389
	// (Invoke) Token: 0x060012F0 RID: 4848
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_DocumentOpenEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);
}
