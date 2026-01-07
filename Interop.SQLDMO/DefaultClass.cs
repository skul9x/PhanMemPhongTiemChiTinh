using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000BA RID: 186
	[Guid("10020900-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class DefaultClass : _Default, Default, _Default2
	{
		// Token: 0x0600096C RID: 2412
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DefaultClass();

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x0600096D RID: 2413
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x0600096E RID: 2414
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x0600096F RID: 2415
		// (set) Token: 0x06000970 RID: 2416
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000971 RID: 2417
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000972 RID: 2418
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000973 RID: 2419
		// (set) Token: 0x06000974 RID: 2420
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000975 RID: 2421
		// (set) Token: 0x06000976 RID: 2422
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000977 RID: 2423
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000978 RID: 2424
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000979 RID: 2425
		// (set) Token: 0x0600097A RID: 2426
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600097B RID: 2427
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x0600097C RID: 2428
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x0600097D RID: 2429
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x0600097E RID: 2430
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x0600097F RID: 2431
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundColumns();

		// Token: 0x06000980 RID: 2432
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundDatatypes();

		// Token: 0x06000981 RID: 2433
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000982 RID: 2434
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000983 RID: 2435
		public virtual extern Application _Default2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000984 RID: 2436
		public virtual extern _IVSQLDMOStdObject _Default2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000985 RID: 2437
		// (set) Token: 0x06000986 RID: 2438
		public virtual extern int _Default2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000987 RID: 2439
		public virtual extern SQLDMO_OBJECT_TYPE _Default2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000988 RID: 2440
		public virtual extern Properties _Default2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000989 RID: 2441
		// (set) Token: 0x0600098A RID: 2442
		public virtual extern string _Default2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x0600098B RID: 2443
		// (set) Token: 0x0600098C RID: 2444
		public virtual extern string _Default2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x0600098D RID: 2445
		public virtual extern string _Default2_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x0600098E RID: 2446
		public virtual extern int _Default2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x0600098F RID: 2447
		// (set) Token: 0x06000990 RID: 2448
		public virtual extern string _Default2_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000991 RID: 2449
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Default2_BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06000992 RID: 2450
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Default2_BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06000993 RID: 2451
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Default2_UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06000994 RID: 2452
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Default2_UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06000995 RID: 2453
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Default2_ListBoundColumns();

		// Token: 0x06000996 RID: 2454
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Default2_ListBoundDatatypes();

		// Token: 0x06000997 RID: 2455
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Default2_Remove();

		// Token: 0x06000998 RID: 2456
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Default2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000999 RID: 2457
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
