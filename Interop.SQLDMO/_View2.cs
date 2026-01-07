using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A7 RID: 167
	[TypeLibType(4288)]
	[Guid("10020716-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _View2 : _IVSQLDMOStdObject
	{
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000799 RID: 1945
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600079A RID: 1946
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x0600079B RID: 1947
		// (set) Token: 0x0600079C RID: 1948
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600079D RID: 1949
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600079E RID: 1950
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600079F RID: 1951
		// (set) Token: 0x060007A0 RID: 1952
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060007A1 RID: 1953
		// (set) Token: 0x060007A2 RID: 1954
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060007A3 RID: 1955
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060007A4 RID: 1956
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060007A5 RID: 1957
		// (set) Token: 0x060007A6 RID: 1958
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060007A7 RID: 1959
		[DispId(22)]
		bool SystemObject { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007A8 RID: 1960
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060007A9 RID: 1961
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x060007AA RID: 1962
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060007AB RID: 1963
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060007AC RID: 1964
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x060007AD RID: 1965
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x060007AE RID: 1966
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x060007AF RID: 1967
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListColumns();

		// Token: 0x060007B0 RID: 1968
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x060007B1 RID: 1969
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060007B2 RID: 1970
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060007B3 RID: 1971
		[DispId(23)]
		bool QuotedIdentifierStatus { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060007B4 RID: 1972
		// (set) Token: 0x060007B5 RID: 1973
		[DispId(24)]
		bool AnsiNullsStatus { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007B6 RID: 1974
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserColumnPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060007B7 RID: 1975
		[DispId(25)]
		Indexes Indexes { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060007B8 RID: 1976
		[DispId(26)]
		_Index ClusteredIndex { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060007B9 RID: 1977
		[DispId(27)]
		bool IsSchemaBound { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060007BA RID: 1978
		[DispId(28)]
		Triggers Triggers { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060007BB RID: 1979
		[DispId(30)]
		bool IsDeleted { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007BC RID: 1980
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListColumnPermissions();

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060007BD RID: 1981
		[DispId(31)]
		bool Encrypted { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
