using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A2 RID: 162
	// (Invoke) Token: 0x0600072A RID: 1834
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void BulkCopySink_BatchImportedEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message);
}
