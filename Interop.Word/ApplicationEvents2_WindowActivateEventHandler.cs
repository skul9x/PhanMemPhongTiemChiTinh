using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200018A RID: 394
	// (Invoke) Token: 0x060012FA RID: 4858
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ApplicationEvents2_WindowActivateEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);
}
