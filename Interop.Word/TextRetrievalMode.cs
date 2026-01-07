using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000FE RID: 254
	[TypeLibType(4288)]
	[DefaultMember("ViewType")]
	[Guid("00020939-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextRetrievalMode
	{
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060007FB RID: 2043
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060007FC RID: 2044
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060007FD RID: 2045
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060007FE RID: 2046
		// (set) Token: 0x060007FF RID: 2047
		[DispId(0)]
		[IndexerName("ViewType")]
		WdViewType ViewType { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000800 RID: 2048
		[DispId(1)]
		TextRetrievalMode Duplicate { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000801 RID: 2049
		// (set) Token: 0x06000802 RID: 2050
		[DispId(2)]
		bool IncludeHiddenText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000803 RID: 2051
		// (set) Token: 0x06000804 RID: 2052
		[DispId(3)]
		bool IncludeFieldCodes { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
