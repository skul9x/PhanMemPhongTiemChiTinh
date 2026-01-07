using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001D3 RID: 467
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10020BC1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class User2Class : _User2, User2, _User
	{
		// Token: 0x0600274C RID: 10060
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern User2Class();

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x0600274D RID: 10061
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x0600274E RID: 10062
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x0600274F RID: 10063
		// (set) Token: 0x06002750 RID: 10064
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x06002751 RID: 10065
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x06002752 RID: 10066
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x06002753 RID: 10067
		// (set) Token: 0x06002754 RID: 10068
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06002755 RID: 10069
		[DispId(12)]
		public virtual extern bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06002756 RID: 10070
		// (set) Token: 0x06002757 RID: 10071
		[DispId(14)]
		public virtual extern string Login { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06002758 RID: 10072
		// (set) Token: 0x06002759 RID: 10073
		[DispId(15)]
		public virtual extern string Group { [TypeLibFunc(64)] [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x0600275A RID: 10074
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600275B RID: 10075
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x0600275C RID: 10076
		[TypeLibFunc(64)]
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x0600275D RID: 10077
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListAliases();

		// Token: 0x0600275E RID: 10078
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListOwnedObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x0600275F RID: 10079
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x06002760 RID: 10080
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06002761 RID: 10081
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002762 RID: 10082
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x06002763 RID: 10083
		// (set) Token: 0x06002764 RID: 10084
		[DispId(17)]
		public virtual extern string Role { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002765 RID: 10085
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListMembers();

		// Token: 0x06002766 RID: 10086
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool IsMember([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseRole);

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x06002767 RID: 10087
		[DispId(18)]
		public virtual extern bool HasDBAccess { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002768 RID: 10088
		[DispId(111)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GrantNTUserDBAccess();

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x06002769 RID: 10089
		[DispId(19)]
		public virtual extern bool IsDeleted { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600276A RID: 10090
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ListObjectColumnPermissions();

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x0600276B RID: 10091
		public virtual extern Application _User_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x0600276C RID: 10092
		public virtual extern _IVSQLDMOStdObject _User_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x0600276D RID: 10093
		// (set) Token: 0x0600276E RID: 10094
		public virtual extern int _User_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x0600276F RID: 10095
		public virtual extern SQLDMO_OBJECT_TYPE _User_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x06002770 RID: 10096
		public virtual extern Properties _User_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x06002771 RID: 10097
		// (set) Token: 0x06002772 RID: 10098
		public virtual extern string _User_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06002773 RID: 10099
		public virtual extern bool _User_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06002774 RID: 10100
		// (set) Token: 0x06002775 RID: 10101
		public virtual extern string _User_Login { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x06002776 RID: 10102
		// (set) Token: 0x06002777 RID: 10103
		public virtual extern string _User_Group { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x06002778 RID: 10104
		public virtual extern int _User_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002779 RID: 10105
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User_AddAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x0600277A RID: 10106
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User_RemoveAlias([MarshalAs(UnmanagedType.BStr)] [In] string LoginNames);

		// Token: 0x0600277B RID: 10107
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User_ListAliases();

		// Token: 0x0600277C RID: 10108
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User_ListOwnedObjects([In] SQLDMO_OBJECT_TYPE ObjectTypes = SQLDMO_OBJECT_TYPE.SQLDMOObj_AllDatabaseObjects, [In] SQLDMO_OBJSORT_TYPE SortBy = SQLDMO_OBJSORT_TYPE.SQLDMOObjSort_Name);

		// Token: 0x0600277D RID: 10109
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User_ListDatabasePermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllDatabasePrivs);

		// Token: 0x0600277E RID: 10110
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _User_ListObjectPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x0600277F RID: 10111
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User_Remove();

		// Token: 0x06002780 RID: 10112
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _User_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06002781 RID: 10113
		// (set) Token: 0x06002782 RID: 10114
		public virtual extern string _User_Role { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002783 RID: 10115
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _User_ListMembers();

		// Token: 0x06002784 RID: 10116
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool _User_IsMember([MarshalAs(UnmanagedType.BStr)] [In] string DatabaseRole);

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06002785 RID: 10117
		public virtual extern bool _User_HasDBAccess { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002786 RID: 10118
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _User_GrantNTUserDBAccess();
	}
}
