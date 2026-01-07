using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000DD RID: 221
	// (Invoke) Token: 0x06000CD0 RID: 3280
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void TransferSink_StatusMessageEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
