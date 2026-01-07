using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200007B RID: 123
	// (Invoke) Token: 0x06000181 RID: 385
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate bool ServerSink_QueryTimeoutEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
