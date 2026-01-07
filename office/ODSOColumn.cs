using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D1 RID: 209
	[Guid("000C1531-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ODSOColumn : _IMsoDispObj
	{
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000700 RID: 1792
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000701 RID: 1793
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000702 RID: 1794
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000703 RID: 1795
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000704 RID: 1796
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000705 RID: 1797
		[DispId(4)]
		string Value { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
