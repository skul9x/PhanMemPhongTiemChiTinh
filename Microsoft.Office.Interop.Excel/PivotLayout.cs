using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002CF RID: 719
	[InterfaceType(2)]
	[Guid("0002444A-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface PivotLayout
	{
		// Token: 0x17001E3D RID: 7741
		// (get) Token: 0x06003C95 RID: 15509
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E3E RID: 7742
		// (get) Token: 0x06003C96 RID: 15510
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E3F RID: 7743
		// (get) Token: 0x06003C97 RID: 15511
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E40 RID: 7744
		// (get) Token: 0x06003C98 RID: 15512
		[DispId(713)]
		object ColumnFields { [TypeLibFunc(64)] [DispId(713)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E41 RID: 7745
		// (get) Token: 0x06003C99 RID: 15513
		[DispId(715)]
		object DataFields { [TypeLibFunc(64)] [DispId(715)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E42 RID: 7746
		// (get) Token: 0x06003C9A RID: 15514
		[DispId(714)]
		object PageFields { [DispId(714)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E43 RID: 7747
		// (get) Token: 0x06003C9B RID: 15515
		[DispId(712)]
		object RowFields { [TypeLibFunc(64)] [DispId(712)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E44 RID: 7748
		// (get) Token: 0x06003C9C RID: 15516
		[DispId(711)]
		object HiddenFields { [TypeLibFunc(64)] [DispId(711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E45 RID: 7749
		// (get) Token: 0x06003C9D RID: 15517
		[DispId(710)]
		object VisibleFields { [TypeLibFunc(64)] [DispId(710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E46 RID: 7750
		// (get) Token: 0x06003C9E RID: 15518
		[DispId(718)]
		object PivotFields { [DispId(718)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E47 RID: 7751
		// (get) Token: 0x06003C9F RID: 15519
		[DispId(1839)]
		CubeFields CubeFields { [DispId(1839)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E48 RID: 7752
		// (get) Token: 0x06003CA0 RID: 15520
		[DispId(1496)]
		PivotCache PivotCache { [DispId(1496)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E49 RID: 7753
		// (get) Token: 0x06003CA1 RID: 15521
		[DispId(716)]
		PivotTable PivotTable { [DispId(716)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E4A RID: 7754
		// (get) Token: 0x06003CA2 RID: 15522
		// (set) Token: 0x06003CA3 RID: 15523
		[DispId(698)]
		string InnerDetail { [TypeLibFunc(64)] [DispId(698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(698)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003CA4 RID: 15524
		[DispId(708)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendField);
	}
}
