using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E0 RID: 224
	// (Invoke) Token: 0x06000CD6 RID: 3286
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void TransferSink_TransferPercentCompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
}
