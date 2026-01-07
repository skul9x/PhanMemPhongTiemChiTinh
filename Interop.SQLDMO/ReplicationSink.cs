using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A8 RID: 424
	[Guid("10031009-E260-11CF-AE68-00AA004A34D5")]
	[InterfaceType(1)]
	[TypeLibType(256)]
	[ComImport]
	public interface ReplicationSink
	{
		// Token: 0x06002127 RID: 8487
		[MethodImpl(MethodImplOptions.InternalCall)]
		void StatusMessage([MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x06002128 RID: 8488
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PercentComplete([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
	}
}
