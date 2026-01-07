using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E0 RID: 480
	[TypeLibType(4288)]
	[Guid("10022516-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface QueryResults2 : QueryResults
	{
		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x060028DE RID: 10462
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x060028DF RID: 10463
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x060028E0 RID: 10464
		// (set) Token: 0x060028E1 RID: 10465
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x060028E2 RID: 10466
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x060028E3 RID: 10467
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x060028E4 RID: 10468
		[DispId(10)]
		int ResultSets { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x060028E5 RID: 10469
		// (set) Token: 0x060028E6 RID: 10470
		[DispId(11)]
		int CurrentResultSet { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x060028E7 RID: 10471
		[DispId(12)]
		int Rows { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x060028E8 RID: 10472
		[DispId(13)]
		int Columns { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x060028E9 RID: 10473
		[DispId(14)]
		string ColumnName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x060028EA RID: 10474
		[DispId(15)]
		SQLDMO_QUERY_DATATYPE ColumnType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x060028EB RID: 10475
		[DispId(16)]
		int ColumnMaxLength { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060028EC RID: 10476
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetColumnLong([In] int Row, [In] int Column);

		// Token: 0x060028ED RID: 10477
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetColumnBool([In] int Row, [In] int Column);

		// Token: 0x060028EE RID: 10478
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float GetColumnFloat([In] int Row, [In] int Column);

		// Token: 0x060028EF RID: 10479
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		double GetColumnDouble([In] int Row, [In] int Column);

		// Token: 0x060028F0 RID: 10480
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetColumnString([In] int Row, [In] int Column);

		// Token: 0x060028F1 RID: 10481
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetRangeString([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowDelim, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColDelim, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColWidths);

		// Token: 0x060028F2 RID: 10482
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x060028F3 RID: 10483
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetColumnDate([In] int Row, [In] int Column);

		// Token: 0x060028F4 RID: 10484
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
		Array GetColumnBinary([In] int Row, [In] int Column);

		// Token: 0x060028F5 RID: 10485
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetColumnBinaryLength([In] int Row, [In] int Column);

		// Token: 0x060028F6 RID: 10486
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
		Array GetColumnGUID([In] int Row, [In] int Column);

		// Token: 0x060028F7 RID: 10487
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
		Array GetColumnSQLVARIANT([In] int Row, [In] int Column);

		// Token: 0x060028F8 RID: 10488
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetColumnSQLVARIANTDataType([In] int Row, [In] int Column, [MarshalAs(UnmanagedType.BStr)] [In] string ObjName);

		// Token: 0x060028F9 RID: 10489
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetColumnSQLVARIANTLength([In] int Row, [In] int Column, [MarshalAs(UnmanagedType.BStr)] [In] string ObjName);

		// Token: 0x060028FA RID: 10490
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetColumnSQLVARIANTToString([In] int Row, [In] int Column, [MarshalAs(UnmanagedType.BStr)] [In] string ObjName);

		// Token: 0x060028FB RID: 10491
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetColumnBigInt([In] int Row, [In] int Column);
	}
}
