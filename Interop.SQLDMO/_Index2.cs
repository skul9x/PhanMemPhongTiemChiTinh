using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200009B RID: 155
	[Guid("10020E16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Index2 : _Index
	{
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600062C RID: 1580
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600062D RID: 1581
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600062E RID: 1582
		// (set) Token: 0x0600062F RID: 1583
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000630 RID: 1584
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000631 RID: 1585
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000632 RID: 1586
		// (set) Token: 0x06000633 RID: 1587
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002FF RID: 767
		// (set) Token: 0x06000634 RID: 1588
		[DispId(11)]
		string IndexedColumns { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000635 RID: 1589
		[DispId(12)]
		int SpaceUsed { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000636 RID: 1590
		// (set) Token: 0x06000637 RID: 1591
		[DispId(14)]
		SQLDMO_INDEX_TYPE Type { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000638 RID: 1592
		[DispId(15)]
		int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000639 RID: 1593
		// (set) Token: 0x0600063A RID: 1594
		[DispId(16)]
		int FillFactor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600063B RID: 1595
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStatistics();

		// Token: 0x0600063C RID: 1596
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListIndexedColumns();

		// Token: 0x0600063D RID: 1597
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600063E RID: 1598
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Rebuild();

		// Token: 0x0600063F RID: 1599
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000640 RID: 1600
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RecalcSpaceUsage();

		// Token: 0x06000641 RID: 1601
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumStatistics();

		// Token: 0x06000642 RID: 1602
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateCreationSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table TargetTable);

		// Token: 0x06000643 RID: 1603
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckIndex();

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000644 RID: 1604
		// (set) Token: 0x06000645 RID: 1605
		[DispId(17)]
		string FileGroup { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000646 RID: 1606
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table pTable);

		// Token: 0x06000647 RID: 1607
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000648 RID: 1608
		[DispId(18)]
		bool IsFullTextKey { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000649 RID: 1609
		// (set) Token: 0x0600064A RID: 1610
		[DispId(19)]
		bool NoRecompute { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600064B RID: 1611
		// (set) Token: 0x0600064C RID: 1612
		[DispId(20)]
		bool StatisticsIndex { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600064D RID: 1613
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckIndexWithResult();

		// Token: 0x0600064E RID: 1614
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetIndexedColumnDESC([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName, [In] bool Descending);

		// Token: 0x0600064F RID: 1615
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GetIndexedColumnDESC([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000650 RID: 1616
		[DispId(21)]
		bool IsOnComputed { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000651 RID: 1617
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateCreationSQLOnView([MarshalAs(UnmanagedType.Interface)] [In] _View TargetView);

		// Token: 0x06000652 RID: 1618
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQLOnView([MarshalAs(UnmanagedType.Interface)] [In] _View pView);

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000653 RID: 1619
		[DispId(22)]
		bool IndexOnTable { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
