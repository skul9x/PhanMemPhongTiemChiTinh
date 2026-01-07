using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200017B RID: 379
	[Guid("00024432-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAutoFilter
	{
		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06001941 RID: 6465
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06001942 RID: 6466
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06001943 RID: 6467
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06001944 RID: 6468
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06001945 RID: 6469
		[DispId(1617)]
		Filters Filters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06001946 RID: 6470
		[DispId(800)]
		bool FilterMode { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06001947 RID: 6471
		[DispId(880)]
		Sort Sort { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001948 RID: 6472
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyFilter();

		// Token: 0x06001949 RID: 6473
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowAllData();
	}
}
