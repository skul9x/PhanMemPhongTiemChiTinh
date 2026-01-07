using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200007F RID: 127
	// (Invoke) Token: 0x06000189 RID: 393
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ServerSink_CommandSentEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string SQLCommand);
}
