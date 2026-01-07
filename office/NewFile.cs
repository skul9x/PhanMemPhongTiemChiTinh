using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D9 RID: 217
	[Guid("000C0936-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface NewFile : _IMsoDispObj
	{
		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600071E RID: 1822
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x0600071F RID: 1823
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000720 RID: 1824
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Section, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Action);

		// Token: 0x06000721 RID: 1825
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Remove([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Section, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Action);
	}
}
