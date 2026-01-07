using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001EA RID: 490
	// (Invoke) Token: 0x06002AB6 RID: 10934
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void BackupSink_PercentCompleteEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
}
