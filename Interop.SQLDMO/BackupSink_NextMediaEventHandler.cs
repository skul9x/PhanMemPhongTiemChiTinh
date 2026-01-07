using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001EB RID: 491
	// (Invoke) Token: 0x06002AB8 RID: 10936
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void BackupSink_NextMediaEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
