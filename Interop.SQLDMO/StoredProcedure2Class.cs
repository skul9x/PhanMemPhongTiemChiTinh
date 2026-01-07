using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001D5 RID: 469
	[Guid("10020DC1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class StoredProcedure2Class : _StoredProcedure2, StoredProcedure2, _StoredProcedure
	{
		// Token: 0x06002787 RID: 10119
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern StoredProcedure2Class();

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x06002788 RID: 10120
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x06002789 RID: 10121
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x0600278A RID: 10122
		// (set) Token: 0x0600278B RID: 10123
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x0600278C RID: 10124
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x0600278D RID: 10125
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x0600278E RID: 10126
		// (set) Token: 0x0600278F RID: 10127
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x06002790 RID: 10128
		[DispId(11)]
		public virtual extern bool SystemObject { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06002791 RID: 10129
		// (set) Token: 0x06002792 RID: 10130
		[DispId(12)]
		public virtual extern SQLDMO_PROCEDURE_TYPE Type { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06002793 RID: 10131
		// (set) Token: 0x06002794 RID: 10132
		[DispId(13)]
		public virtual extern bool Startup { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06002795 RID: 10133
		// (set) Token: 0x06002796 RID: 10134
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06002797 RID: 10135
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06002798 RID: 10136
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x06002799 RID: 10137
		// (set) Token: 0x0600279A RID: 10138
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600279B RID: 10139
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x0600279C RID: 10140
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x0600279D RID: 10141
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_Execute);

		// Token: 0x0600279E RID: 10142
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x0600279F RID: 10143
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumParameters();

		// Token: 0x060027A0 RID: 10144
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060027A1 RID: 10145
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060027A2 RID: 10146
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060027A3 RID: 10147
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060027A4 RID: 10148
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x060027A5 RID: 10149
		[DispId(19)]
		public virtual extern bool QuotedIdentifierStatus { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x060027A6 RID: 10150
		// (set) Token: 0x060027A7 RID: 10151
		[DispId(20)]
		public virtual extern bool AnsiNullsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x060027A8 RID: 10152
		[DispId(22)]
		public virtual extern bool IsDeleted { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x060027A9 RID: 10153
		[DispId(23)]
		public virtual extern bool Encrypted { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x060027AA RID: 10154
		public virtual extern Application _StoredProcedure_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x060027AB RID: 10155
		public virtual extern _IVSQLDMOStdObject _StoredProcedure_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x060027AC RID: 10156
		// (set) Token: 0x060027AD RID: 10157
		public virtual extern int _StoredProcedure_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x060027AE RID: 10158
		public virtual extern SQLDMO_OBJECT_TYPE _StoredProcedure_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x060027AF RID: 10159
		public virtual extern Properties _StoredProcedure_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x060027B0 RID: 10160
		// (set) Token: 0x060027B1 RID: 10161
		public virtual extern string _StoredProcedure_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x060027B2 RID: 10162
		public virtual extern bool _StoredProcedure_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x060027B3 RID: 10163
		// (set) Token: 0x060027B4 RID: 10164
		public virtual extern SQLDMO_PROCEDURE_TYPE _StoredProcedure_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x060027B5 RID: 10165
		// (set) Token: 0x060027B6 RID: 10166
		public virtual extern bool _StoredProcedure_Startup { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x060027B7 RID: 10167
		// (set) Token: 0x060027B8 RID: 10168
		public virtual extern string _StoredProcedure_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x060027B9 RID: 10169
		public virtual extern string _StoredProcedure_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x060027BA RID: 10170
		public virtual extern int _StoredProcedure_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x060027BB RID: 10171
		// (set) Token: 0x060027BC RID: 10172
		public virtual extern string _StoredProcedure_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060027BD RID: 10173
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure_Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060027BE RID: 10174
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure_Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060027BF RID: 10175
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _StoredProcedure_ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_Execute);

		// Token: 0x060027C0 RID: 10176
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _StoredProcedure_ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060027C1 RID: 10177
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _StoredProcedure_EnumParameters();

		// Token: 0x060027C2 RID: 10178
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure_Remove();

		// Token: 0x060027C3 RID: 10179
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _StoredProcedure_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060027C4 RID: 10180
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _StoredProcedure_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060027C5 RID: 10181
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure_Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060027C6 RID: 10182
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _StoredProcedure_Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060027C7 RID: 10183
		public virtual extern bool _StoredProcedure_QuotedIdentifierStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x060027C8 RID: 10184
		public virtual extern bool _StoredProcedure_AnsiNullsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
