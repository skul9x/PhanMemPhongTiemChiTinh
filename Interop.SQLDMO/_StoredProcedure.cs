using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000B7 RID: 183
	[TypeLibType(4288)]
	[Guid("10020D06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _StoredProcedure : _IVSQLDMOStdObject
	{
		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600091F RID: 2335
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000920 RID: 2336
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000921 RID: 2337
		// (set) Token: 0x06000922 RID: 2338
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000923 RID: 2339
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000924 RID: 2340
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000925 RID: 2341
		// (set) Token: 0x06000926 RID: 2342
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000927 RID: 2343
		[DispId(11)]
		bool SystemObject { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000928 RID: 2344
		// (set) Token: 0x06000929 RID: 2345
		[DispId(12)]
		SQLDMO_PROCEDURE_TYPE Type { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600092A RID: 2346
		// (set) Token: 0x0600092B RID: 2347
		[DispId(13)]
		bool Startup { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600092C RID: 2348
		// (set) Token: 0x0600092D RID: 2349
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600092E RID: 2350
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600092F RID: 2351
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000930 RID: 2352
		// (set) Token: 0x06000931 RID: 2353
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000932 RID: 2354
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000933 RID: 2355
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000934 RID: 2356
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_Execute);

		// Token: 0x06000935 RID: 2357
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000936 RID: 2358
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumParameters();

		// Token: 0x06000937 RID: 2359
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000938 RID: 2360
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000939 RID: 2361
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x0600093A RID: 2362
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x0600093B RID: 2363
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600093C RID: 2364
		[DispId(19)]
		bool QuotedIdentifierStatus { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600093D RID: 2365
		[DispId(20)]
		bool AnsiNullsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
