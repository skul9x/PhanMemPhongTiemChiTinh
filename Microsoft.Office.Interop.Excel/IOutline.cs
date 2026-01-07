using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200015F RID: 351
	[TypeLibType(4112)]
	[Guid("000208AB-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IOutline
	{
		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600160F RID: 5647
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06001610 RID: 5648
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06001611 RID: 5649
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06001612 RID: 5650
		// (set) Token: 0x06001613 RID: 5651
		[DispId(959)]
		bool AutomaticStyles { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001614 RID: 5652
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowLevels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowLevels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnLevels);

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001615 RID: 5653
		// (set) Token: 0x06001616 RID: 5654
		[DispId(961)]
		XlSummaryColumn SummaryColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001617 RID: 5655
		// (set) Token: 0x06001618 RID: 5656
		[DispId(902)]
		XlSummaryRow SummaryRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
