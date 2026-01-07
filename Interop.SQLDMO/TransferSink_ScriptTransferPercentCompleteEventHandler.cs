using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000DF RID: 223
	// (Invoke) Token: 0x06000CD4 RID: 3284
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void TransferSink_ScriptTransferPercentCompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
}
