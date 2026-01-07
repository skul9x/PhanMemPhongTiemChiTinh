using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200014A RID: 330
	// (Invoke) Token: 0x060015F6 RID: 5622
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ReplicationSink_StatusMessageEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
