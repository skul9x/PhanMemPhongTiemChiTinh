using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E4 RID: 228
	[Guid("10021E09-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(256)]
	[InterfaceType(1)]
	[ComImport]
	public interface TransferSink
	{
		// Token: 0x06000D54 RID: 3412
		[MethodImpl(MethodImplOptions.InternalCall)]
		void StatusMessage([MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x06000D55 RID: 3413
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PercentCompleteAtStep([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);

		// Token: 0x06000D56 RID: 3414
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScriptTransferPercentComplete([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);

		// Token: 0x06000D57 RID: 3415
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TransferPercentComplete([MarshalAs(UnmanagedType.BStr)] [In] string Message, [In] int Percent);
	}
}
