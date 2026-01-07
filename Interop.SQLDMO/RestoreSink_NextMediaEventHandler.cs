using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000142 RID: 322
	// (Invoke) Token: 0x06001555 RID: 5461
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void RestoreSink_NextMediaEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
