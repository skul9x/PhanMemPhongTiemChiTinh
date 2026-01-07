using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200027B RID: 635
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("000208AB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Outline
	{
		// Token: 0x17001998 RID: 6552
		// (get) Token: 0x06003432 RID: 13362
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001999 RID: 6553
		// (get) Token: 0x06003433 RID: 13363
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700199A RID: 6554
		// (get) Token: 0x06003434 RID: 13364
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700199B RID: 6555
		// (get) Token: 0x06003435 RID: 13365
		// (set) Token: 0x06003436 RID: 13366
		[DispId(959)]
		bool AutomaticStyles { [DispId(959)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(959)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003437 RID: 13367
		[DispId(960)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowLevels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowLevels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnLevels);

		// Token: 0x1700199C RID: 6556
		// (get) Token: 0x06003438 RID: 13368
		// (set) Token: 0x06003439 RID: 13369
		[DispId(961)]
		XlSummaryColumn SummaryColumn { [DispId(961)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(961)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700199D RID: 6557
		// (get) Token: 0x0600343A RID: 13370
		// (set) Token: 0x0600343B RID: 13371
		[DispId(902)]
		XlSummaryRow SummaryRow { [DispId(902)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(902)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
