using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000DE RID: 222
	// (Invoke) Token: 0x06000CD2 RID: 3282
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void TransferSink_PercentCompleteAtStepEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
}
