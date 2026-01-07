using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001EC RID: 492
	// (Invoke) Token: 0x06002ABA RID: 10938
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void BackupSink_CompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
