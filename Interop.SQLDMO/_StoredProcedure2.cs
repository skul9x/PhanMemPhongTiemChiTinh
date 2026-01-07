using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000B8 RID: 184
	[Guid("10020D16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _StoredProcedure2 : _IVSQLDMOStdObject
	{
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600093E RID: 2366
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600093F RID: 2367
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000940 RID: 2368
		// (set) Token: 0x06000941 RID: 2369
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000942 RID: 2370
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000943 RID: 2371
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000944 RID: 2372
		// (set) Token: 0x06000945 RID: 2373
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000946 RID: 2374
		[DispId(11)]
		bool SystemObject { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000947 RID: 2375
		// (set) Token: 0x06000948 RID: 2376
		[DispId(12)]
		SQLDMO_PROCEDURE_TYPE Type { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000949 RID: 2377
		// (set) Token: 0x0600094A RID: 2378
		[DispId(13)]
		bool Startup { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600094B RID: 2379
		// (set) Token: 0x0600094C RID: 2380
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x0600094D RID: 2381
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600094E RID: 2382
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600094F RID: 2383
		// (set) Token: 0x06000950 RID: 2384
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000951 RID: 2385
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000952 RID: 2386
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000953 RID: 2387
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_Execute);

		// Token: 0x06000954 RID: 2388
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000955 RID: 2389
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumParameters();

		// Token: 0x06000956 RID: 2390
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000957 RID: 2391
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000958 RID: 2392
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000959 RID: 2393
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x0600095A RID: 2394
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600095B RID: 2395
		[DispId(19)]
		bool QuotedIdentifierStatus { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600095C RID: 2396
		// (set) Token: 0x0600095D RID: 2397
		[DispId(20)]
		bool AnsiNullsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x0600095E RID: 2398
		[DispId(22)]
		bool IsDeleted { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600095F RID: 2399
		[DispId(23)]
		bool Encrypted { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
