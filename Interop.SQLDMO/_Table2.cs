using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000B2 RID: 178
	[TypeLibType(4288)]
	[Guid("10020416-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Columns")]
	[ComImport]
	public interface _Table2 : _Table
	{
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x0600086B RID: 2155
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x0600086C RID: 2156
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600086D RID: 2157
		// (set) Token: 0x0600086E RID: 2158
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x0600086F RID: 2159
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000870 RID: 2160
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000871 RID: 2161
		// (set) Token: 0x06000872 RID: 2162
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000873 RID: 2163
		[DispId(0)]
		[IndexerName("Columns")]
		Columns Columns { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000874 RID: 2164
		[DispId(10)]
		int DataSpaceUsed { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000875 RID: 2165
		[DispId(11)]
		int IndexSpaceUsed { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000876 RID: 2166
		[DispId(12)]
		SQLDMO_TABLEATT_TYPE Attributes { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000877 RID: 2167
		[DispId(13)]
		Keys Keys { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000878 RID: 2168
		// (set) Token: 0x06000879 RID: 2169
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600087A RID: 2170
		[DispId(15)]
		int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600087B RID: 2171
		[DispId(16)]
		string CreateDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600087C RID: 2172
		[DispId(17)]
		Key PrimaryKey { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600087D RID: 2173
		[DispId(18)]
		Indexes Indexes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600087E RID: 2174
		[DispId(19)]
		Triggers Triggers { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x0600087F RID: 2175
		[DispId(20)]
		Checks Checks { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000880 RID: 2176
		[DispId(21)]
		_Index ClusteredIndex { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000881 RID: 2177
		[DispId(22)]
		bool SystemObject { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000882 RID: 2178
		[DispId(23)]
		int Rows { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000883 RID: 2179
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06000884 RID: 2180
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06000885 RID: 2181
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06000886 RID: 2182
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReCompileReferences();

		// Token: 0x06000887 RID: 2183
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grant([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string GranteeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000888 RID: 2184
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Revoke([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string RevokeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RevokeGrantOption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AsRole);

		// Token: 0x06000889 RID: 2185
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPermissions([In] SQLDMO_PRIVILEGE_TYPE PrivilegeTypes = SQLDMO_PRIVILEGE_TYPE.SQLDMOPriv_AllObjectPrivs);

		// Token: 0x0600088A RID: 2186
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x0600088B RID: 2187
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTable();

		// Token: 0x0600088C RID: 2188
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TruncateData();

		// Token: 0x0600088D RID: 2189
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStatistics();

		// Token: 0x0600088E RID: 2190
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600088F RID: 2191
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencedKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencedTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000890 RID: 2192
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencedTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000891 RID: 2193
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencingKeys([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReferencingTableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000892 RID: 2194
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumReferencingTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAllCandidates);

		// Token: 0x06000893 RID: 2195
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x06000894 RID: 2196
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertColumn([MarshalAs(UnmanagedType.Interface)] [In] _Column NewColumn, [MarshalAs(UnmanagedType.BStr)] [In] string BeforeColumnName);

		// Token: 0x06000895 RID: 2197
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecalcSpaceUsage();

		// Token: 0x06000896 RID: 2198
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumLastStatisticsUpdates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IndexName);

		// Token: 0x06000897 RID: 2199
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000898 RID: 2200
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlterWithNoCheck();

		// Token: 0x06000899 RID: 2201
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600089A RID: 2202
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ImportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x0600089B RID: 2203
		[DispId(128)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ExportData([MarshalAs(UnmanagedType.Interface)] [In] _BulkCopy Bcp);

		// Token: 0x0600089C RID: 2204
		[DispId(129)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RebuildIndexes([In] SQLDMO_INDEX_TYPE SortedDataType = SQLDMO_INDEX_TYPE.SQLDMOIndex_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FillFactor);

		// Token: 0x0600089D RID: 2205
		[DispId(130)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckIdentityValue();

		// Token: 0x0600089E RID: 2206
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTableDataOnly();

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x0600089F RID: 2207
		[DispId(24)]
		bool InAlter { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060008A0 RID: 2208
		// (set) Token: 0x060008A1 RID: 2209
		[DispId(25)]
		string FileGroup { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060008A2 RID: 2210
		// (set) Token: 0x060008A3 RID: 2211
		[DispId(26)]
		string TextFileGroup { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060008A4 RID: 2212
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deny([In] SQLDMO_PRIVILEGE_TYPE Privileges, [MarshalAs(UnmanagedType.BStr)] [In] string DenyeeNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object GrantGrant);

		// Token: 0x060008A5 RID: 2213
		[DispId(133)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x060008A6 RID: 2214
		[TypeLibFunc(64)]
		[DispId(134)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFast();

		// Token: 0x060008A7 RID: 2215
		[TypeLibFunc(64)]
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckTextAllocsFull();

		// Token: 0x060008A8 RID: 2216
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStatisticsWith([In] SQLDMO_STAT_AFFECT_TYPE AffectType, [In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060008A9 RID: 2217
		// (set) Token: 0x060008AA RID: 2218
		[DispId(27)]
		bool FullTextIndex { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060008AB RID: 2219
		// (set) Token: 0x060008AC RID: 2220
		[DispId(28)]
		string UniqueIndexForFullText { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060008AD RID: 2221
		// (set) Token: 0x060008AE RID: 2222
		[DispId(29)]
		string FullTextCatalogName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060008AF RID: 2223
		// (set) Token: 0x060008B0 RID: 2224
		[DispId(30)]
		bool FullTextIndexActive { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060008B1 RID: 2225
		[DispId(31)]
		int FullTextKeyColumn { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008B2 RID: 2226
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListAvailableUniqueIndexesForFullText();

		// Token: 0x060008B3 RID: 2227
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string FullTextIndexScript();

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060008B4 RID: 2228
		[DispId(32)]
		bool HasClusteredIndex { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060008B5 RID: 2229
		[DispId(33)]
		bool HasIndex { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060008B6 RID: 2230
		[DispId(34)]
		bool FakeSystemTable { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008B7 RID: 2231
		[DispId(139)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckTableWithResult();

		// Token: 0x060008B8 RID: 2232
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckTableDataOnlyWithResult();

		// Token: 0x060008B9 RID: 2233
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUserColumnPermissions([MarshalAs(UnmanagedType.BStr)] [In] string UserName);

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060008BA RID: 2234
		// (set) Token: 0x060008BB RID: 2235
		[DispId(35)]
		bool TableFullTextChangeTrackingOn { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060008BC RID: 2236
		// (set) Token: 0x060008BD RID: 2237
		[DispId(36)]
		bool TableFullTextUpdateIndexOn { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008BE RID: 2238
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FullTextUpdateIndex();

		// Token: 0x060008BF RID: 2239
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FullTextPopulation([In] SQLDMO_FULLTEXT_POPULATE_TYPE Type);

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060008C0 RID: 2240
		[DispId(37)]
		SQLDMO_FULLTEXT_POPULATE_STATUS FullTextPopulateStatus { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060008C1 RID: 2241
		[DispId(38)]
		bool QuotedIdentifierStatus { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060008C2 RID: 2242
		[DispId(39)]
		bool AnsiNullsStatus { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060008C3 RID: 2243
		[DispId(40)]
		bool IsDeleted { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008C4 RID: 2244
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListColumnPermissions();
	}
}
