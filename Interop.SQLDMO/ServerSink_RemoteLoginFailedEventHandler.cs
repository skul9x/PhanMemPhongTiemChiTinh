using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200007E RID: 126
	// (Invoke) Token: 0x06000187 RID: 391
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ServerSink_RemoteLoginFailedEventHandler([In] int Severity, [In] int MessageNumber, [In] int MessageState, [MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
