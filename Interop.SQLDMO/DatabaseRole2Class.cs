using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001F7 RID: 503
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("100231C1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class DatabaseRole2Class : _DatabaseRole2, DatabaseRole2, _DatabaseRole
	{
		// Token: 0x06002C08 RID: 11272
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DatabaseRole2Class();

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x06002C09 RID: 11273
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x06002C0A RID: 11274
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06002C0B RID: 11275
		// (set) Token: 0x06002C0C RID: 11276
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06002C0D RID: 11277
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06002C0E RID: 11278
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06002C0F RID: 11279
		// (set) Token: 0x06002C10 RID: 11280
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06002C11 RID: 11281
		// (set) Token: 0x06002C12 RID: 11282
		[DispId(10)]
		public virtual extern string Password { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x06002C13 RID: 11283
		// (set) Token: 0x06002C14 RID: 11284
		[DispId(11)]
		public virtual extern bool AppRole { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002C15 RID: 11285
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002C16 RID: 11286
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDatabaseRoleMember();

		// Token: 0x06002C17 RID: 11287
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06002C18 RID: 11288
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DropMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06002C19 RID: 11289
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002C1A RID: 11290
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFixedDatabaseRolePermission();

		// Token: 0x06002C1B RID: 11291
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsFixedRole();

		// Token: 0x06002C1C RID: 11292
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06002C1D RID: 11293
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x06002C1E RID: 11294
		[DispId(12)]
		public virtual extern bool IsDeleted { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x06002C1F RID: 11295
		public virtual extern Application _DatabaseRole_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x06002C20 RID: 11296
		public virtual extern _IVSQLDMOStdObject _DatabaseRole_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x06002C21 RID: 11297
		// (set) Token: 0x06002C22 RID: 11298
		public virtual extern int _DatabaseRole_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x06002C23 RID: 11299
		public virtual extern SQLDMO_OBJECT_TYPE _DatabaseRole_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x06002C24 RID: 11300
		public virtual extern Properties _DatabaseRole_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x06002C25 RID: 11301
		// (set) Token: 0x06002C26 RID: 11302
		public virtual extern string _DatabaseRole_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x06002C27 RID: 11303
		// (set) Token: 0x06002C28 RID: 11304
		public virtual extern string _DatabaseRole_Password { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x06002C29 RID: 11305
		// (set) Token: 0x06002C2A RID: 11306
		public virtual extern bool _DatabaseRole_AppRole { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002C2B RID: 11307
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DatabaseRole_Remove();

		// Token: 0x06002C2C RID: 11308
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DatabaseRole_EnumDatabaseRoleMember();

		// Token: 0x06002C2D RID: 11309
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DatabaseRole_AddMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06002C2E RID: 11310
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DatabaseRole_DropMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06002C2F RID: 11311
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _DatabaseRole_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002C30 RID: 11312
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DatabaseRole_EnumFixedDatabaseRolePermission();

		// Token: 0x06002C31 RID: 11313
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _DatabaseRole_IsFixedRole();

		// Token: 0x06002C32 RID: 11314
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _DatabaseRole_ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06002C33 RID: 11315
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _DatabaseRole_ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);
	}
}
