using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000141 RID: 321
	// (Invoke) Token: 0x06001553 RID: 5459
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void RestoreSink_PercentCompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
}
