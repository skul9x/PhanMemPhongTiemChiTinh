using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200014B RID: 331
	// (Invoke) Token: 0x060015F8 RID: 5624
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void ReplicationSink_PercentCompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
}
