using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200003B RID: 59
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000000b-0000-0000-C000-000000000046")]
	[ComImport]
	internal interface \u0087\u008F\u0004
	{
		// Token: 0x060002A2 RID: 674
		int \u0086\u009A\u0004([MarshalAs(UnmanagedType.LPWStr)] string wcsName, int grfMode, int reserved1, int reserved2, out IStream stream);

		// Token: 0x060002A3 RID: 675
		int \u0087\u009A\u0004([MarshalAs(UnmanagedType.LPWStr)] string wcsName, IntPtr reserved1, int grfMode, int reserved2, out IStream stream);

		// Token: 0x060002A4 RID: 676
		int \u0097\u009A\u0004([MarshalAs(UnmanagedType.LPWStr)] string wcsName, int grfMode, int reserved1, int reserved2, out \u0087\u008F\u0004 stg);

		// Token: 0x060002A5 RID: 677
		int \u0098\u009A\u0004([MarshalAs(UnmanagedType.LPWStr)] string wcsName, IntPtr prty, int grfMode, IntPtr snbExclude, int reserved, out \u0087\u008F\u0004 stg);

		// Token: 0x060002A6 RID: 678
		int \u0089\u007F\u0004(int ciidExclude, IntPtr rgiidExclude, IntPtr snbExclude, out \u0087\u008F\u0004 stg);

		// Token: 0x060002A7 RID: 679
		int \u0099\u009A\u0004([MarshalAs(UnmanagedType.LPWStr)] string wcsName, IntPtr pstgDest, [MarshalAs(UnmanagedType.LPWStr)] string pwcsNewName, int grfFlags);

		// Token: 0x060002A8 RID: 680
		int \u009A\u009A\u0004(int grfCommitFlags);
	}
}
