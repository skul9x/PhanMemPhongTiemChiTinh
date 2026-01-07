using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000BD RID: 189
	[TypeLibType(4288)]
	[Guid("10020916-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Default2 : _Default
	{
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060009B0 RID: 2480
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060009B1 RID: 2481
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060009B2 RID: 2482
		// (set) Token: 0x060009B3 RID: 2483
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060009B4 RID: 2484
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060009B5 RID: 2485
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060009B6 RID: 2486
		// (set) Token: 0x060009B7 RID: 2487
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060009B8 RID: 2488
		// (set) Token: 0x060009B9 RID: 2489
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060009BA RID: 2490
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060009BB RID: 2491
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060009BC RID: 2492
		// (set) Token: 0x060009BD RID: 2493
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060009BE RID: 2494
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x060009BF RID: 2495
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x060009C0 RID: 2496
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x060009C1 RID: 2497
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x060009C2 RID: 2498
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundColumns();

		// Token: 0x060009C3 RID: 2499
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundDatatypes();

		// Token: 0x060009C4 RID: 2500
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060009C5 RID: 2501
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060009C6 RID: 2502
		[DispId(18)]
		bool IsDeleted { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
