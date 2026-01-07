using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000C2 RID: 194
	[Guid("10020A16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Rule2 : _Rule
	{
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000A17 RID: 2583
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000A18 RID: 2584
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000A19 RID: 2585
		// (set) Token: 0x06000A1A RID: 2586
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000A1B RID: 2587
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000A1C RID: 2588
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000A1D RID: 2589
		// (set) Token: 0x06000A1E RID: 2590
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000A1F RID: 2591
		// (set) Token: 0x06000A20 RID: 2592
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000A21 RID: 2593
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000A22 RID: 2594
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000A23 RID: 2595
		// (set) Token: 0x06000A24 RID: 2596
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000A25 RID: 2597
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06000A26 RID: 2598
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06000A27 RID: 2599
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06000A28 RID: 2600
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06000A29 RID: 2601
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundColumns();

		// Token: 0x06000A2A RID: 2602
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundDatatypes();

		// Token: 0x06000A2B RID: 2603
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000A2C RID: 2604
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000A2D RID: 2605
		[DispId(18)]
		bool IsDeleted { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
