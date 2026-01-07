using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B6 RID: 438
	[TypeLibType(4112)]
	[Guid("0002444A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotLayout
	{
		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06001EC5 RID: 7877
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06001EC6 RID: 7878
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06001EC7 RID: 7879
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06001EC8 RID: 7880
		[DispId(713)]
		object ColumnFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06001EC9 RID: 7881
		[DispId(715)]
		object DataFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06001ECA RID: 7882
		[DispId(714)]
		object PageFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06001ECB RID: 7883
		[DispId(712)]
		object RowFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06001ECC RID: 7884
		[DispId(711)]
		object HiddenFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06001ECD RID: 7885
		[DispId(710)]
		object VisibleFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06001ECE RID: 7886
		[DispId(718)]
		object PivotFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06001ECF RID: 7887
		[DispId(1839)]
		CubeFields CubeFields { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06001ED0 RID: 7888
		[DispId(1496)]
		PivotCache PivotCache { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06001ED1 RID: 7889
		[DispId(716)]
		PivotTable PivotTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06001ED2 RID: 7890
		// (set) Token: 0x06001ED3 RID: 7891
		[DispId(698)]
		string InnerDetail { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001ED4 RID: 7892
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddFields([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFields, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendField);
	}
}
