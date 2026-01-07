using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A6 RID: 166
	[Guid("10021C09-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(256)]
	[InterfaceType(1)]
	[ComImport]
	public interface BulkCopySink
	{
		// Token: 0x06000797 RID: 1943
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RowsCopied([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Rows);

		// Token: 0x06000798 RID: 1944
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BatchImported([MarshalAs(UnmanagedType.BStr)] [In] string Message);
	}
}
