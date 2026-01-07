using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A1 RID: 161
	// (Invoke) Token: 0x06000728 RID: 1832
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void BulkCopySink_RowsCopiedEventHandler([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Rows);
}
