using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B8 RID: 440
	[Guid("10020209-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(256)]
	[InterfaceType(1)]
	[ComImport]
	public interface ServerSink
	{
		// Token: 0x060022B5 RID: 8885
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool QueryTimeout([MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x060022B6 RID: 8886
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ServerMessage([In] int Severity, [In] int MessageNumber, [In] int MessageState, [MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x060022B7 RID: 8887
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ConnectionBroken([MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x060022B8 RID: 8888
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoteLoginFailed([In] int Severity, [In] int MessageNumber, [In] int MessageState, [MarshalAs(UnmanagedType.BStr)] [In] string Message);

		// Token: 0x060022B9 RID: 8889
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CommandSent([MarshalAs(UnmanagedType.BStr)] [In] string SQLCommand);
	}
}
