using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200033E RID: 830
	[TypeLibType(4288)]
	[Guid("65DF9F31-B1E3-4651-87E8-51D55F302161")]
	[ComImport]
	public interface CoAuthoring
	{
		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x060025A0 RID: 9632
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x060025A1 RID: 9633
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x060025A2 RID: 9634
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x060025A3 RID: 9635
		[DispId(1)]
		CoAuthors Authors { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x060025A4 RID: 9636
		[DispId(2)]
		CoAuthor Me { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x060025A5 RID: 9637
		[DispId(3)]
		bool PendingUpdates { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x060025A6 RID: 9638
		[DispId(5)]
		CoAuthLocks Locks { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x060025A7 RID: 9639
		[DispId(6)]
		CoAuthUpdates Updates { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x060025A8 RID: 9640
		[DispId(7)]
		Conflicts Conflicts { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x060025A9 RID: 9641
		[DispId(8)]
		bool CanShare { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x060025AA RID: 9642
		[DispId(9)]
		bool CanMerge { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
