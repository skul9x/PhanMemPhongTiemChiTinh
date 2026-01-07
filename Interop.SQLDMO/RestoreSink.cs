using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000147 RID: 327
	[Guid("10023206-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(256)]
	[InterfaceType(1)]
	[ComImport]
	public interface RestoreSink
	{
		// Token: 0x060015CA RID: 5578
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PercentComplete([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);

		// Token: 0x060015CB RID: 5579
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextMedia([MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x060015CC RID: 5580
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Complete([MarshalAs(UnmanagedType.BStr)] [In] string Message);
	}
}
