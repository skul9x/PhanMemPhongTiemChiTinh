using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001D7 RID: 471
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10020EC1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class Index2Class : _Index2, Index2, _Index
	{
		// Token: 0x060027C9 RID: 10185
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Index2Class();

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x060027CA RID: 10186
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x060027CB RID: 10187
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x060027CC RID: 10188
		// (set) Token: 0x060027CD RID: 10189
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x060027CE RID: 10190
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x060027CF RID: 10191
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x060027D0 RID: 10192
		// (set) Token: 0x060027D1 RID: 10193
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013D4 RID: 5076
		// (set) Token: 0x060027D2 RID: 10194
		[DispId(11)]
		public virtual extern string IndexedColumns { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x060027D3 RID: 10195
		[DispId(12)]
		public virtual extern int SpaceUsed { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x060027D4 RID: 10196
		// (set) Token: 0x060027D5 RID: 10197
		[DispId(14)]
		public virtual extern SQLDMO_INDEX_TYPE Type { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x060027D6 RID: 10198
		[DispId(15)]
		public virtual extern int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x060027D7 RID: 10199
		// (set) Token: 0x060027D8 RID: 10200
		[DispId(16)]
		public virtual extern int FillFactor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060027D9 RID: 10201
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatistics();

		// Token: 0x060027DA RID: 10202
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListIndexedColumns();

		// Token: 0x060027DB RID: 10203
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060027DC RID: 10204
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Rebuild();

		// Token: 0x060027DD RID: 10205
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060027DE RID: 10206
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecalcSpaceUsage();

		// Token: 0x060027DF RID: 10207
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumStatistics();

		// Token: 0x060027E0 RID: 10208
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateCreationSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table TargetTable);

		// Token: 0x060027E1 RID: 10209
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckIndex();

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x060027E2 RID: 10210
		// (set) Token: 0x060027E3 RID: 10211
		[DispId(17)]
		public virtual extern string FileGroup { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060027E4 RID: 10212
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table pTable);

		// Token: 0x060027E5 RID: 10213
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x060027E6 RID: 10214
		[DispId(18)]
		public virtual extern bool IsFullTextKey { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x060027E7 RID: 10215
		// (set) Token: 0x060027E8 RID: 10216
		[DispId(19)]
		public virtual extern bool NoRecompute { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x060027E9 RID: 10217
		// (set) Token: 0x060027EA RID: 10218
		[DispId(20)]
		public virtual extern bool StatisticsIndex { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060027EB RID: 10219
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckIndexWithResult();

		// Token: 0x060027EC RID: 10220
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetIndexedColumnDESC([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName, [In] bool Descending);

		// Token: 0x060027ED RID: 10221
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool GetIndexedColumnDESC([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x060027EE RID: 10222
		[DispId(21)]
		public virtual extern bool IsOnComputed { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060027EF RID: 10223
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateCreationSQLOnView([MarshalAs(UnmanagedType.Interface)] [In] _View TargetView);

		// Token: 0x060027F0 RID: 10224
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQLOnView([MarshalAs(UnmanagedType.Interface)] [In] _View pView);

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x060027F1 RID: 10225
		[DispId(22)]
		public virtual extern bool IndexOnTable { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x060027F2 RID: 10226
		public virtual extern Application _Index_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x060027F3 RID: 10227
		public virtual extern _IVSQLDMOStdObject _Index_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x060027F4 RID: 10228
		// (set) Token: 0x060027F5 RID: 10229
		public virtual extern int _Index_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x060027F6 RID: 10230
		public virtual extern SQLDMO_OBJECT_TYPE _Index_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x060027F7 RID: 10231
		public virtual extern Properties _Index_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x060027F8 RID: 10232
		// (set) Token: 0x060027F9 RID: 10233
		public virtual extern string _Index_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013E5 RID: 5093
		// (set) Token: 0x060027FA RID: 10234
		public virtual extern string _Index_IndexedColumns { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x060027FB RID: 10235
		public virtual extern int _Index_SpaceUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x060027FC RID: 10236
		// (set) Token: 0x060027FD RID: 10237
		public virtual extern SQLDMO_INDEX_TYPE _Index_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x060027FE RID: 10238
		public virtual extern int _Index_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x060027FF RID: 10239
		// (set) Token: 0x06002800 RID: 10240
		public virtual extern int _Index_FillFactor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002801 RID: 10241
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index_UpdateStatistics();

		// Token: 0x06002802 RID: 10242
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Index_ListIndexedColumns();

		// Token: 0x06002803 RID: 10243
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index_Remove();

		// Token: 0x06002804 RID: 10244
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index_Rebuild();

		// Token: 0x06002805 RID: 10245
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002806 RID: 10246
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index_RecalcSpaceUsage();

		// Token: 0x06002807 RID: 10247
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Index_EnumStatistics();

		// Token: 0x06002808 RID: 10248
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index_GenerateCreationSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table TargetTable);

		// Token: 0x06002809 RID: 10249
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index_CheckIndex();

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x0600280A RID: 10250
		// (set) Token: 0x0600280B RID: 10251
		public virtual extern string _Index_FileGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600280C RID: 10252
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index_GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table pTable);

		// Token: 0x0600280D RID: 10253
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index_UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x0600280E RID: 10254
		public virtual extern bool _Index_IsFullTextKey { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x0600280F RID: 10255
		// (set) Token: 0x06002810 RID: 10256
		public virtual extern bool _Index_NoRecompute { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x06002811 RID: 10257
		// (set) Token: 0x06002812 RID: 10258
		public virtual extern bool _Index_StatisticsIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
