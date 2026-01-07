using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000F1 RID: 241
	[Guid("10023106-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _DatabaseRole : _IVSQLDMOStdObject
	{
		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06000E31 RID: 3633
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06000E32 RID: 3634
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06000E33 RID: 3635
		// (set) Token: 0x06000E34 RID: 3636
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06000E35 RID: 3637
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06000E36 RID: 3638
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06000E37 RID: 3639
		// (set) Token: 0x06000E38 RID: 3640
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06000E39 RID: 3641
		// (set) Token: 0x06000E3A RID: 3642
		[DispId(10)]
		string Password { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06000E3B RID: 3643
		// (set) Token: 0x06000E3C RID: 3644
		[DispId(11)]
		bool AppRole { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E3D RID: 3645
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000E3E RID: 3646
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDatabaseRoleMember();

		// Token: 0x06000E3F RID: 3647
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E40 RID: 3648
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DropMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E41 RID: 3649
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000E42 RID: 3650
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFixedDatabaseRolePermission();

		// Token: 0x06000E43 RID: 3651
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsFixedRole();

		// Token: 0x06000E44 RID: 3652
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000E45 RID: 3653
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);
	}
}
