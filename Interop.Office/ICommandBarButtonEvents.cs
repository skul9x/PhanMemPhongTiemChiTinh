using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000097 RID: 151
	[Guid("55F88890-7708-11D1-ACEB-006008961DA5")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ICommandBarButtonEvents
	{
		// Token: 0x06000569 RID: 1385
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Click([MarshalAs(UnmanagedType.Interface)] [In] CommandBarButton Ctrl, [In] [Out] ref bool CancelDefault);
	}
}
