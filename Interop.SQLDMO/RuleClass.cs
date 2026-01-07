using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000BF RID: 191
	[TypeLibType(2)]
	[Guid("10020A00-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class RuleClass : _Rule, Rule, _Rule2
	{
		// Token: 0x060009D3 RID: 2515
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RuleClass();

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060009D4 RID: 2516
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060009D5 RID: 2517
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060009D6 RID: 2518
		// (set) Token: 0x060009D7 RID: 2519
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060009D8 RID: 2520
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060009D9 RID: 2521
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060009DA RID: 2522
		// (set) Token: 0x060009DB RID: 2523
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060009DC RID: 2524
		// (set) Token: 0x060009DD RID: 2525
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060009DE RID: 2526
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060009DF RID: 2527
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060009E0 RID: 2528
		// (set) Token: 0x060009E1 RID: 2529
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060009E2 RID: 2530
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x060009E3 RID: 2531
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x060009E4 RID: 2532
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x060009E5 RID: 2533
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x060009E6 RID: 2534
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundColumns();

		// Token: 0x060009E7 RID: 2535
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundDatatypes();

		// Token: 0x060009E8 RID: 2536
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060009E9 RID: 2537
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060009EA RID: 2538
		public virtual extern Application _Rule2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060009EB RID: 2539
		public virtual extern _IVSQLDMOStdObject _Rule2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060009EC RID: 2540
		// (set) Token: 0x060009ED RID: 2541
		public virtual extern int _Rule2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060009EE RID: 2542
		public virtual extern SQLDMO_OBJECT_TYPE _Rule2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060009EF RID: 2543
		public virtual extern Properties _Rule2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060009F0 RID: 2544
		// (set) Token: 0x060009F1 RID: 2545
		public virtual extern string _Rule2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060009F2 RID: 2546
		// (set) Token: 0x060009F3 RID: 2547
		public virtual extern string _Rule2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060009F4 RID: 2548
		public virtual extern string _Rule2_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060009F5 RID: 2549
		public virtual extern int _Rule2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060009F6 RID: 2550
		// (set) Token: 0x060009F7 RID: 2551
		public virtual extern string _Rule2_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060009F8 RID: 2552
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule2_BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x060009F9 RID: 2553
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule2_BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x060009FA RID: 2554
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule2_UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x060009FB RID: 2555
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule2_UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x060009FC RID: 2556
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Rule2_ListBoundColumns();

		// Token: 0x060009FD RID: 2557
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Rule2_ListBoundDatatypes();

		// Token: 0x060009FE RID: 2558
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule2_Remove();

		// Token: 0x060009FF RID: 2559
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Rule2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000A00 RID: 2560
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
