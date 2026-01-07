using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D0 RID: 208
	[Guid("000C1530-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OfficeDataSourceObject
	{
		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060006F3 RID: 1779
		// (set) Token: 0x060006F4 RID: 1780
		[DispId(1)]
		string ConnectString { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060006F5 RID: 1781
		// (set) Token: 0x060006F6 RID: 1782
		[DispId(2)]
		string Table { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060006F7 RID: 1783
		// (set) Token: 0x060006F8 RID: 1784
		[DispId(3)]
		string DataSource { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x060006F9 RID: 1785
		[DispId(4)]
		object Columns { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060006FA RID: 1786
		[DispId(5)]
		int RowCount { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060006FB RID: 1787
		[DispId(6)]
		object Filters { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006FC RID: 1788
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Move([In] MsoMoveRow MsoMoveRow, [In] int RowNbr = 1);

		// Token: 0x060006FD RID: 1789
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([MarshalAs(UnmanagedType.BStr)] [In] string bstrSrc = "", [MarshalAs(UnmanagedType.BStr)] [In] string bstrConnect = "", [MarshalAs(UnmanagedType.BStr)] [In] string bstrTable = "", [In] int fOpenExclusive = 0, [In] int fNeverPrompt = 1);

		// Token: 0x060006FE RID: 1790
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSortOrder([MarshalAs(UnmanagedType.BStr)] [In] string SortField1, [In] bool SortAscending1 = true, [MarshalAs(UnmanagedType.BStr)] [In] string SortField2 = "", [In] bool SortAscending2 = true, [MarshalAs(UnmanagedType.BStr)] [In] string SortField3 = "", [In] bool SortAscending3 = true);

		// Token: 0x060006FF RID: 1791
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyFilter();
	}
}
