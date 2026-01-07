using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000039 RID: 57
	[Guid("0000000a-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface \u0084\u008F\u0004
	{
		// Token: 0x06000293 RID: 659
		void \u008B\u009A\u0004([MarshalAs(UnmanagedType.U8)] [In] long ulOffset, [Out] IntPtr pv, [MarshalAs(UnmanagedType.U4)] [In] int cb, out int pcbRead);

		// Token: 0x06000294 RID: 660
		void \u008C\u009A\u0004([MarshalAs(UnmanagedType.U8)] [In] long ulOffset, IntPtr pv, [MarshalAs(UnmanagedType.U4)] [In] int cb, out int pcbWritten);

		// Token: 0x06000295 RID: 661
		void Flush();

		// Token: 0x06000296 RID: 662
		void \u0096\u0094\u0002([MarshalAs(UnmanagedType.U8)] [In] long cb);

		// Token: 0x06000297 RID: 663
		void \u008D\u009A\u0004([MarshalAs(UnmanagedType.U8)] [In] long libOffset, [MarshalAs(UnmanagedType.U8)] [In] long cb, [MarshalAs(UnmanagedType.U4)] [In] int dwLockType);

		// Token: 0x06000298 RID: 664
		void \u008E\u009A\u0004([MarshalAs(UnmanagedType.U8)] [In] long libOffset, [MarshalAs(UnmanagedType.U8)] [In] long cb, [MarshalAs(UnmanagedType.U4)] [In] int dwLockType);

		// Token: 0x06000299 RID: 665
		void \u008F\u009A\u0004(out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg, [MarshalAs(UnmanagedType.U4)] [In] int grfStatFlag);
	}
}
