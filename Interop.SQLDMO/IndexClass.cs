using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000097 RID: 151
	[Guid("10020E00-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class IndexClass : _Index, Index, _Index2
	{
		// Token: 0x060005A8 RID: 1448
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern IndexClass();

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060005A9 RID: 1449
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060005AA RID: 1450
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060005AB RID: 1451
		// (set) Token: 0x060005AC RID: 1452
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060005AD RID: 1453
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060005AE RID: 1454
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060005AF RID: 1455
		// (set) Token: 0x060005B0 RID: 1456
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C4 RID: 708
		// (set) Token: 0x060005B1 RID: 1457
		[DispId(11)]
		public virtual extern string IndexedColumns { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060005B2 RID: 1458
		[DispId(12)]
		public virtual extern int SpaceUsed { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060005B3 RID: 1459
		// (set) Token: 0x060005B4 RID: 1460
		[DispId(14)]
		public virtual extern SQLDMO_INDEX_TYPE Type { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060005B5 RID: 1461
		[DispId(15)]
		public virtual extern int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060005B6 RID: 1462
		// (set) Token: 0x060005B7 RID: 1463
		[DispId(16)]
		public virtual extern int FillFactor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005B8 RID: 1464
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatistics();

		// Token: 0x060005B9 RID: 1465
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListIndexedColumns();

		// Token: 0x060005BA RID: 1466
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060005BB RID: 1467
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Rebuild();

		// Token: 0x060005BC RID: 1468
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060005BD RID: 1469
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecalcSpaceUsage();

		// Token: 0x060005BE RID: 1470
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumStatistics();

		// Token: 0x060005BF RID: 1471
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateCreationSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table TargetTable);

		// Token: 0x060005C0 RID: 1472
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckIndex();

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060005C1 RID: 1473
		// (set) Token: 0x060005C2 RID: 1474
		[DispId(17)]
		public virtual extern string FileGroup { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060005C3 RID: 1475
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table pTable);

		// Token: 0x060005C4 RID: 1476
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060005C5 RID: 1477
		[DispId(18)]
		public virtual extern bool IsFullTextKey { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060005C6 RID: 1478
		// (set) Token: 0x060005C7 RID: 1479
		[DispId(19)]
		public virtual extern bool NoRecompute { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060005C8 RID: 1480
		// (set) Token: 0x060005C9 RID: 1481
		[DispId(20)]
		public virtual extern bool StatisticsIndex { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060005CA RID: 1482
		public virtual extern Application _Index2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060005CB RID: 1483
		public virtual extern _IVSQLDMOStdObject _Index2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060005CC RID: 1484
		// (set) Token: 0x060005CD RID: 1485
		public virtual extern int _Index2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060005CE RID: 1486
		public virtual extern SQLDMO_OBJECT_TYPE _Index2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060005CF RID: 1487
		public virtual extern Properties _Index2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060005D0 RID: 1488
		// (set) Token: 0x060005D1 RID: 1489
		public virtual extern string _Index2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D3 RID: 723
		// (set) Token: 0x060005D2 RID: 1490
		public virtual extern string _Index2_IndexedColumns { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060005D3 RID: 1491
		public virtual extern int _Index2_SpaceUsed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060005D4 RID: 1492
		// (set) Token: 0x060005D5 RID: 1493
		public virtual extern SQLDMO_INDEX_TYPE _Index2_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060005D6 RID: 1494
		public virtual extern int _Index2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060005D7 RID: 1495
		// (set) Token: 0x060005D8 RID: 1496
		public virtual extern int _Index2_FillFactor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005D9 RID: 1497
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index2_UpdateStatistics();

		// Token: 0x060005DA RID: 1498
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Index2_ListIndexedColumns();

		// Token: 0x060005DB RID: 1499
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index2_Remove();

		// Token: 0x060005DC RID: 1500
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index2_Rebuild();

		// Token: 0x060005DD RID: 1501
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060005DE RID: 1502
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index2_RecalcSpaceUsage();

		// Token: 0x060005DF RID: 1503
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Index2_EnumStatistics();

		// Token: 0x060005E0 RID: 1504
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index2_GenerateCreationSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table TargetTable);

		// Token: 0x060005E1 RID: 1505
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index2_CheckIndex();

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060005E2 RID: 1506
		// (set) Token: 0x060005E3 RID: 1507
		public virtual extern string _Index2_FileGroup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060005E4 RID: 1508
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Index2_GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Table pTable);

		// Token: 0x060005E5 RID: 1509
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Index2_UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060005E6 RID: 1510
		public virtual extern bool _Index2_IsFullTextKey { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060005E7 RID: 1511
		// (set) Token: 0x060005E8 RID: 1512
		public virtual extern bool _Index2_NoRecompute { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060005E9 RID: 1513
		// (set) Token: 0x060005EA RID: 1514
		public virtual extern bool _Index2_StatisticsIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060005EB RID: 1515
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckIndexWithResult();

		// Token: 0x060005EC RID: 1516
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetIndexedColumnDESC([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName, [In] bool Descending);

		// Token: 0x060005ED RID: 1517
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool GetIndexedColumnDESC([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060005EE RID: 1518
		public virtual extern bool IsOnComputed { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005EF RID: 1519
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateCreationSQLOnView([MarshalAs(UnmanagedType.Interface)] [In] _View TargetView);

		// Token: 0x060005F0 RID: 1520
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQLOnView([MarshalAs(UnmanagedType.Interface)] [In] _View pView);

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060005F1 RID: 1521
		public virtual extern bool IndexOnTable { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
