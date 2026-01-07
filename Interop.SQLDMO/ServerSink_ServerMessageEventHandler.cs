using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200007C RID: 124
	// (Invoke) Token: 0x06000183 RID: 387
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ServerSink_ServerMessageEventHandler([In] int Severity, [In] int MessageNumber, [In] int MessageState, [MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
