using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000FC RID: 252
	[Guid("10023706-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _UserDefinedFunction : _IVSQLDMOStdObject
	{
		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06000F71 RID: 3953
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06000F72 RID: 3954
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06000F73 RID: 3955
		// (set) Token: 0x06000F74 RID: 3956
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06000F75 RID: 3957
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06000F76 RID: 3958
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06000F77 RID: 3959
		// (set) Token: 0x06000F78 RID: 3960
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06000F79 RID: 3961
		[DispId(10)]
		bool SystemObject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06000F7A RID: 3962
		// (set) Token: 0x06000F7B RID: 3963
		[DispId(12)]
		string Owner { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06000F7C RID: 3964
		[DispId(13)]
		string CreateDate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06000F7D RID: 3965
		[DispId(14)]
		int ID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06000F7E RID: 3966
		// (set) Token: 0x06000F7F RID: 3967
		[DispId(15)]
		string Text { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06000F80 RID: 3968
		[DispId(16)]
		bool QuotedIdentifierStatus { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06000F81 RID: 3969
		// (set) Token: 0x06000F82 RID: 3970
		[DispId(17)]
		bool AnsiNullsStatus { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000F83 RID: 3971
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000F84 RID: 3972
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000F85 RID: 3973
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x06000F86 RID: 3974
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x06000F87 RID: 3975
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumParameters();

		// Token: 0x06000F88 RID: 3976
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000F89 RID: 3977
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000F8A RID: 3978
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000F8B RID: 3979
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x06000F8C RID: 3980
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06000F8D RID: 3981
		[DispId(18)]
		SQLDMO_UDF_TYPE Type { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06000F8E RID: 3982
		[DispId(19)]
		bool IsDeterministic { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06000F8F RID: 3983
		[DispId(20)]
		bool IsSchemaBound { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F90 RID: 3984
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumOutputs();

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06000F91 RID: 3985
		[DispId(22)]
		bool IsDeleted { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06000F92 RID: 3986
		[DispId(23)]
		bool Encrypted { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
