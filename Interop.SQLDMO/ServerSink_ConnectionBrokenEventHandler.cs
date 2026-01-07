using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200007D RID: 125
	// (Invoke) Token: 0x06000185 RID: 389
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate bool ServerSink_ConnectionBrokenEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
