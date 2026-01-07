using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000F2 RID: 242
	[TypeLibType(4288)]
	[Guid("10023116-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _DatabaseRole2 : _DatabaseRole
	{
		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06000E46 RID: 3654
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06000E47 RID: 3655
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06000E48 RID: 3656
		// (set) Token: 0x06000E49 RID: 3657
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06000E4A RID: 3658
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06000E4B RID: 3659
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06000E4C RID: 3660
		// (set) Token: 0x06000E4D RID: 3661
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06000E4E RID: 3662
		// (set) Token: 0x06000E4F RID: 3663
		[DispId(10)]
		string Password { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06000E50 RID: 3664
		// (set) Token: 0x06000E51 RID: 3665
		[DispId(11)]
		bool AppRole { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E52 RID: 3666
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000E53 RID: 3667
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDatabaseRoleMember();

		// Token: 0x06000E54 RID: 3668
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E55 RID: 3669
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DropMember([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000E56 RID: 3670
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000E57 RID: 3671
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFixedDatabaseRolePermission();

		// Token: 0x06000E58 RID: 3672
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsFixedRole();

		// Token: 0x06000E59 RID: 3673
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06000E5A RID: 3674
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06000E5B RID: 3675
		[DispId(12)]
		bool IsDeleted { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
