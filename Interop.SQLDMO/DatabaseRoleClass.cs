using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000EF RID: 239
	[Guid("10023100-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class DatabaseRoleClass : _DatabaseRole, DatabaseRole, _DatabaseRole2
	{
		// Token: 0x06000E05 RID: 3589
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DatabaseRoleClass();

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06000E06 RID: 3590
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06000E07 RID: 3591
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06000E08 RID: 3592
		// (set) Token: 0x06000E09 RID: 3593
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06000E0A RID: 3594
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06000E0B RID: 3595
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06000E0C RID: 3596
		// (set) Token: 0x06000E0D RID: 3597
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06000E0E RID: 3598
		// (set) Token: 0x06000E0F RID: 3599
		[DispId(10)]
		public virtual extern string Password { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06000E10 RID: 3600
		// (set) Token: 0x06000E11 RID: 3601
		[DispId(11)]
		public virtual extern bool AppRole { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E12 RID: 3602
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000E13 RID: 3603
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDatabaseRoleMember();

		// Token: 0x06000E14 RID: 3604
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E15 RID: 3605
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DropMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E16 RID: 3606
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000E17 RID: 3607
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFixedDatabaseRolePermission();

		// Token: 0x06000E18 RID: 3608
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsFixedRole();

		// Token: 0x06000E19 RID: 3609
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000E1A RID: 3610
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06000E1B RID: 3611
		public virtual extern Application _DatabaseRole2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06000E1C RID: 3612
		public virtual extern _IVSQLDMOStdObject _DatabaseRole2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06000E1D RID: 3613
		// (set) Token: 0x06000E1E RID: 3614
		public virtual extern int _DatabaseRole2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06000E1F RID: 3615
		public virtual extern SQLDMO_OBJECT_TYPE _DatabaseRole2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06000E20 RID: 3616
		public virtual extern Properties _DatabaseRole2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06000E21 RID: 3617
		// (set) Token: 0x06000E22 RID: 3618
		public virtual extern string _DatabaseRole2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06000E23 RID: 3619
		// (set) Token: 0x06000E24 RID: 3620
		public virtual extern string _DatabaseRole2_Password { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06000E25 RID: 3621
		// (set) Token: 0x06000E26 RID: 3622
		public virtual extern bool _DatabaseRole2_AppRole { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E27 RID: 3623
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DatabaseRole2_Remove();

		// Token: 0x06000E28 RID: 3624
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DatabaseRole2_EnumDatabaseRoleMember();

		// Token: 0x06000E29 RID: 3625
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DatabaseRole2_AddMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E2A RID: 3626
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DatabaseRole2_DropMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E2B RID: 3627
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _DatabaseRole2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000E2C RID: 3628
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DatabaseRole2_EnumFixedDatabaseRolePermission();

		// Token: 0x06000E2D RID: 3629
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _DatabaseRole2_IsFixedRole();

		// Token: 0x06000E2E RID: 3630
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _DatabaseRole2_ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000E2F RID: 3631
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _DatabaseRole2_ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06000E30 RID: 3632
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
