using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000B5 RID: 181
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10020D00-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class StoredProcedureClass : _StoredProcedure, StoredProcedure, _StoredProcedure2
	{
		// Token: 0x060008DD RID: 2269
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern StoredProcedureClass();

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060008DE RID: 2270
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060008DF RID: 2271
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060008E0 RID: 2272
		// (set) Token: 0x060008E1 RID: 2273
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060008E2 RID: 2274
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060008E3 RID: 2275
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060008E4 RID: 2276
		// (set) Token: 0x060008E5 RID: 2277
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060008E6 RID: 2278
		[DispId(11)]
		public virtual extern bool SystemObject { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060008E7 RID: 2279
		// (set) Token: 0x060008E8 RID: 2280
		[DispId(12)]
		public virtual extern SQLDMO_PROCEDURE_TYPE Type { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060008E9 RID: 2281
		// (set) Token: 0x060008EA RID: 2282
		[DispId(13)]
		public virtual extern bool Startup { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060008EB RID: 2283
		// (set) Token: 0x060008EC RID: 2284
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060008ED RID: 2285
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060008EE RID: 2286
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060008EF RID: 2287
		// (set) Token: 0x060008F0 RID: 2288
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060008F1 RID: 2289
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060008F2 RID: 2290
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060008F3 RID: 2291
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_Execute);

		// Token: 0x060008F4 RID: 2292
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060008F5 RID: 2293
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumParameters();

		// Token: 0x060008F6 RID: 2294
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060008F7 RID: 2295
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060008F8 RID: 2296
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060008F9 RID: 2297
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060008FA RID: 2298
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060008FB RID: 2299
		[DispId(19)]
		public virtual extern bool QuotedIdentifierStatus { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060008FC RID: 2300
		[DispId(20)]
		public virtual extern bool AnsiNullsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060008FD RID: 2301
		public virtual extern Application _StoredProcedure2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060008FE RID: 2302
		public virtual extern _IVSQLDMOStdObject _StoredProcedure2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060008FF RID: 2303
		// (set) Token: 0x06000900 RID: 2304
		public virtual extern int _StoredProcedure2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000901 RID: 2305
		public virtual extern SQLDMO_OBJECT_TYPE _StoredProcedure2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000902 RID: 2306
		public virtual extern Properties _StoredProcedure2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000903 RID: 2307
		// (set) Token: 0x06000904 RID: 2308
		public virtual extern string _StoredProcedure2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000905 RID: 2309
		public virtual extern bool _StoredProcedure2_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000906 RID: 2310
		// (set) Token: 0x06000907 RID: 2311
		public virtual extern SQLDMO_PROCEDURE_TYPE _StoredProcedure2_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000908 RID: 2312
		// (set) Token: 0x06000909 RID: 2313
		public virtual extern bool _StoredProcedure2_Startup { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600090A RID: 2314
		// (set) Token: 0x0600090B RID: 2315
		public virtual extern string _StoredProcedure2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600090C RID: 2316
		public virtual extern string _StoredProcedure2_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x0600090D RID: 2317
		public virtual extern int _StoredProcedure2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600090E RID: 2318
		// (set) Token: 0x0600090F RID: 2319
		public virtual extern string _StoredProcedure2_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000910 RID: 2320
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure2_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000911 RID: 2321
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure2_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000912 RID: 2322
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _StoredProcedure2_ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_Execute);

		// Token: 0x06000913 RID: 2323
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _StoredProcedure2_ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000914 RID: 2324
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _StoredProcedure2_EnumParameters();

		// Token: 0x06000915 RID: 2325
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure2_Remove();

		// Token: 0x06000916 RID: 2326
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _StoredProcedure2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000917 RID: 2327
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _StoredProcedure2_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000918 RID: 2328
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure2_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x06000919 RID: 2329
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure2_Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600091A RID: 2330
		public virtual extern bool _StoredProcedure2_QuotedIdentifierStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600091B RID: 2331
		// (set) Token: 0x0600091C RID: 2332
		public virtual extern bool _StoredProcedure2_AnsiNullsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600091D RID: 2333
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600091E RID: 2334
		public virtual extern bool Encrypted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
