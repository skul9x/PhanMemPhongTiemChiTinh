using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D2 RID: 210
	[Guid("000C1532-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ODSOColumns : _IMsoDispObj
	{
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000706 RID: 1798
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000707 RID: 1799
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000708 RID: 1800
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000709 RID: 1801
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600070A RID: 1802
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object varIndex);
	}
}
