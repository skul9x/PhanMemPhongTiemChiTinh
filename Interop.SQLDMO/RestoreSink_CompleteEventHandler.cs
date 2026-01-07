using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000143 RID: 323
	// (Invoke) Token: 0x06001557 RID: 5463
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void RestoreSink_CompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
