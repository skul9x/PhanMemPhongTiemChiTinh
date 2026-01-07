using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200009A RID: 154
	[TypeLibType(4288)]
	[Guid("10022506-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface QueryResults : _IVSQLDMOStdObject
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000613 RID: 1555
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000614 RID: 1556
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000615 RID: 1557
		// (set) Token: 0x06000616 RID: 1558
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000617 RID: 1559
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000618 RID: 1560
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000619 RID: 1561
		[DispId(10)]
		int ResultSets { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600061A RID: 1562
		// (set) Token: 0x0600061B RID: 1563
		[DispId(11)]
		int CurrentResultSet { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600061C RID: 1564
		[DispId(12)]
		int Rows { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600061D RID: 1565
		[DispId(13)]
		int Columns { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x0600061E RID: 1566
		[DispId(14)]
		string ColumnName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x0600061F RID: 1567
		[DispId(15)]
		SQLDMO_QUERY_DATATYPE ColumnType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000620 RID: 1568
		[DispId(16)]
		int ColumnMaxLength { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000621 RID: 1569
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetColumnLong([In] int Row, [In] int Column);

		// Token: 0x06000622 RID: 1570
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetColumnBool([In] int Row, [In] int Column);

		// Token: 0x06000623 RID: 1571
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float GetColumnFloat([In] int Row, [In] int Column);

		// Token: 0x06000624 RID: 1572
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		double GetColumnDouble([In] int Row, [In] int Column);

		// Token: 0x06000625 RID: 1573
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetColumnString([In] int Row, [In] int Column);

		// Token: 0x06000626 RID: 1574
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetRangeString([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowDelim, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColDelim, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColWidths);

		// Token: 0x06000627 RID: 1575
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06000628 RID: 1576
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetColumnDate([In] int Row, [In] int Column);

		// Token: 0x06000629 RID: 1577
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
		Array GetColumnBinary([In] int Row, [In] int Column);

		// Token: 0x0600062A RID: 1578
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetColumnBinaryLength([In] int Row, [In] int Column);

		// Token: 0x0600062B RID: 1579
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
		Array GetColumnGUID([In] int Row, [In] int Column);
	}
}
