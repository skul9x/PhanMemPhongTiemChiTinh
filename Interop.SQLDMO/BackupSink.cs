using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E7 RID: 487
	[Guid("10021F09-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(256)]
	[InterfaceType(1)]
	[ComImport]
	public interface BackupSink
	{
		// Token: 0x06002A35 RID: 10805
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PercentComplete([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);

		// Token: 0x06002A36 RID: 10806
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextMedia([MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x06002A37 RID: 10807
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Complete([MarshalAs(UnmanagedType.BStr)] [In] string Message);
	}
}
