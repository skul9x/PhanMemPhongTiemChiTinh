using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C3 RID: 451
	[TypeLibType(4112)]
	[Guid("00024458-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotCell
	{
		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06001F92 RID: 8082
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06001F93 RID: 8083
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06001F94 RID: 8084
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06001F95 RID: 8085
		[DispId(2189)]
		XlPivotCellType PivotCellType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06001F96 RID: 8086
		[DispId(716)]
		PivotTable PivotTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06001F97 RID: 8087
		[DispId(2091)]
		PivotField DataField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06001F98 RID: 8088
		[DispId(731)]
		PivotField PivotField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06001F99 RID: 8089
		[DispId(740)]
		PivotItem PivotItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06001F9A RID: 8090
		[DispId(2190)]
		PivotItemList RowItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06001F9B RID: 8091
		[DispId(2191)]
		PivotItemList ColumnItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06001F9C RID: 8092
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06001F9D RID: 8093
		[DispId(2295)]
		string Dummy18 { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06001F9E RID: 8094
		[DispId(2193)]
		XlConsolidationFunction CustomSubtotalFunction { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06001F9F RID: 8095
		[DispId(2673)]
		PivotLine PivotRowLine { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06001FA0 RID: 8096
		[DispId(2674)]
		PivotLine PivotColumnLine { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
