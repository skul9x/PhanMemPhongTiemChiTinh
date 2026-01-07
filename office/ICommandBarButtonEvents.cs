using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000097 RID: 151
	[TypeLibType(4304)]
	[Guid("55F88890-7708-11D1-ACEB-006008961DA5")]
	[ComImport]
	public interface ICommandBarButtonEvents
	{
		// Token: 0x0600059D RID: 1437
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Click([MarshalAs(UnmanagedType.Interface)] [In] CommandBarButton Ctrl, [In] [Out] ref bool CancelDefault);
	}
}
