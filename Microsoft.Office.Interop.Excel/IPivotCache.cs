using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000122 RID: 290
	[Guid("0002441C-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotCache
	{
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000A27 RID: 2599
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000A28 RID: 2600
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000A29 RID: 2601
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000A2A RID: 2602
		// (set) Token: 0x06000A2B RID: 2603
		[DispId(1427)]
		bool BackgroundQuery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000A2C RID: 2604
		// (set) Token: 0x06000A2D RID: 2605
		[DispId(1432)]
		object Connection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000A2E RID: 2606
		// (set) Token: 0x06000A2F RID: 2607
		[DispId(1477)]
		bool EnableRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000A30 RID: 2608
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000A31 RID: 2609
		[DispId(372)]
		int MemoryUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000A32 RID: 2610
		// (set) Token: 0x06000A33 RID: 2611
		[DispId(1428)]
		bool OptimizeCache { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000A34 RID: 2612
		[DispId(1478)]
		int RecordCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A35 RID: 2613
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000A36 RID: 2614
		[DispId(696)]
		DateTime RefreshDate { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000A37 RID: 2615
		[DispId(697)]
		string RefreshName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000A38 RID: 2616
		// (set) Token: 0x06000A39 RID: 2617
		[DispId(1479)]
		bool RefreshOnFileOpen { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000A3A RID: 2618
		// (set) Token: 0x06000A3B RID: 2619
		[DispId(1480)]
		object Sql { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000A3C RID: 2620
		// (set) Token: 0x06000A3D RID: 2621
		[DispId(1481)]
		bool SavePassword { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000A3E RID: 2622
		// (set) Token: 0x06000A3F RID: 2623
		[DispId(686)]
		object SourceData { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000A40 RID: 2624
		// (set) Token: 0x06000A41 RID: 2625
		[DispId(1829)]
		object CommandText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000A42 RID: 2626
		// (set) Token: 0x06000A43 RID: 2627
		[DispId(1830)]
		XlCmdType CommandType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000A44 RID: 2628
		[DispId(1831)]
		XlQueryType QueryType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000A45 RID: 2629
		// (set) Token: 0x06000A46 RID: 2630
		[DispId(1832)]
		bool MaintainConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000A47 RID: 2631
		// (set) Token: 0x06000A48 RID: 2632
		[DispId(1833)]
		int RefreshPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000A49 RID: 2633
		// (set) Token: 0x06000A4A RID: 2634
		[DispId(1165)]
		object Recordset { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x06000A4B RID: 2635
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000A4C RID: 2636
		// (set) Token: 0x06000A4D RID: 2637
		[DispId(1835)]
		object LocalConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000A4E RID: 2638
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable CreatePivotTable([MarshalAs(UnmanagedType.Struct)] [In] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DefaultVersion);

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000A4F RID: 2639
		// (set) Token: 0x06000A50 RID: 2640
		[DispId(1837)]
		bool UseLocalConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000A51 RID: 2641
		[DispId(2074)]
		object ADOConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000A52 RID: 2642
		[DispId(2075)]
		bool IsConnected { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A53 RID: 2643
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MakeConnection();

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000A54 RID: 2644
		[DispId(2077)]
		bool OLAP { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000A55 RID: 2645
		[DispId(685)]
		XlPivotTableSourceType SourceType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000A56 RID: 2646
		// (set) Token: 0x06000A57 RID: 2647
		[DispId(2078)]
		XlPivotTableMissingItems MissingItemsLimit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000A58 RID: 2648
		// (set) Token: 0x06000A59 RID: 2649
		[DispId(2079)]
		string SourceConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000A5A RID: 2650
		[DispId(2080)]
		string SourceDataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000A5B RID: 2651
		// (set) Token: 0x06000A5C RID: 2652
		[DispId(2081)]
		XlRobustConnect RobustConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000A5D RID: 2653
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000A5E RID: 2654
		[DispId(2544)]
		WorkbookConnection WorkbookConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000A5F RID: 2655
		[DispId(392)]
		XlPivotTableVersionList Version { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000A60 RID: 2656
		// (set) Token: 0x06000A61 RID: 2657
		[DispId(2545)]
		bool UpgradeOnRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
