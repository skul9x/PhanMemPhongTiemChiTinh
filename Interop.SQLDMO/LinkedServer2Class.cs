using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001FB RID: 507
	[ClassInterface(0)]
	[Guid("100233C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class LinkedServer2Class : _LinkedServer2, LinkedServer2, _LinkedServer
	{
		// Token: 0x06002CAD RID: 11437
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LinkedServer2Class();

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06002CAE RID: 11438
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x06002CAF RID: 11439
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06002CB0 RID: 11440
		// (set) Token: 0x06002CB1 RID: 11441
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06002CB2 RID: 11442
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06002CB3 RID: 11443
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x06002CB4 RID: 11444
		// (set) Token: 0x06002CB5 RID: 11445
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x06002CB6 RID: 11446
		// (set) Token: 0x06002CB7 RID: 11447
		[DispId(11)]
		public virtual extern string ProductName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x06002CB8 RID: 11448
		[DispId(12)]
		public virtual extern LinkedServerLogins LinkedServerLogins { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x06002CB9 RID: 11449
		// (set) Token: 0x06002CBA RID: 11450
		[DispId(13)]
		public virtual extern string ProviderName { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x06002CBB RID: 11451
		// (set) Token: 0x06002CBC RID: 11452
		[DispId(14)]
		public virtual extern string DataSource { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x06002CBD RID: 11453
		// (set) Token: 0x06002CBE RID: 11454
		[DispId(15)]
		public virtual extern string Location { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x06002CBF RID: 11455
		// (set) Token: 0x06002CC0 RID: 11456
		[DispId(16)]
		public virtual extern string ProviderString { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x06002CC1 RID: 11457
		[DispId(17)]
		public virtual extern SQLDMO_SRVOPTION_TYPE Options { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002CC2 RID: 11458
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002CC3 RID: 11459
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002CC4 RID: 11460
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002CC5 RID: 11461
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06002CC6 RID: 11462
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x06002CC7 RID: 11463
		// (set) Token: 0x06002CC8 RID: 11464
		[DispId(18)]
		public virtual extern string Catalog { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002CC9 RID: 11465
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableType);

		// Token: 0x06002CCA RID: 11466
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnName);

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x06002CCB RID: 11467
		// (set) Token: 0x06002CCC RID: 11468
		[DispId(19)]
		public virtual extern bool DropLogins { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x06002CCD RID: 11469
		// (set) Token: 0x06002CCE RID: 11470
		[DispId(20)]
		public virtual extern string CollationName { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002CCF RID: 11471
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002CD0 RID: 11472
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x06002CD1 RID: 11473
		// (set) Token: 0x06002CD2 RID: 11474
		[DispId(21)]
		public virtual extern int ConnectTimeout { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x06002CD3 RID: 11475
		// (set) Token: 0x06002CD4 RID: 11476
		[DispId(22)]
		public virtual extern int QueryTimeout { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x06002CD5 RID: 11477
		public virtual extern Application _LinkedServer_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x06002CD6 RID: 11478
		public virtual extern _IVSQLDMOStdObject _LinkedServer_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x06002CD7 RID: 11479
		// (set) Token: 0x06002CD8 RID: 11480
		public virtual extern int _LinkedServer_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x06002CD9 RID: 11481
		public virtual extern SQLDMO_OBJECT_TYPE _LinkedServer_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x06002CDA RID: 11482
		public virtual extern Properties _LinkedServer_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x06002CDB RID: 11483
		// (set) Token: 0x06002CDC RID: 11484
		public virtual extern string _LinkedServer_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x06002CDD RID: 11485
		// (set) Token: 0x06002CDE RID: 11486
		public virtual extern string _LinkedServer_ProductName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x06002CDF RID: 11487
		public virtual extern LinkedServerLogins _LinkedServer_LinkedServerLogins { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x06002CE0 RID: 11488
		// (set) Token: 0x06002CE1 RID: 11489
		public virtual extern string _LinkedServer_ProviderName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x06002CE2 RID: 11490
		// (set) Token: 0x06002CE3 RID: 11491
		public virtual extern string _LinkedServer_DataSource { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x06002CE4 RID: 11492
		// (set) Token: 0x06002CE5 RID: 11493
		public virtual extern string _LinkedServer_Location { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x06002CE6 RID: 11494
		// (set) Token: 0x06002CE7 RID: 11495
		public virtual extern string _LinkedServer_ProviderString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x06002CE8 RID: 11496
		public virtual extern SQLDMO_SRVOPTION_TYPE _LinkedServer_Options { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002CE9 RID: 11497
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LinkedServer_Remove();

		// Token: 0x06002CEA RID: 11498
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LinkedServer_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002CEB RID: 11499
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002CEC RID: 11500
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06002CED RID: 11501
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LinkedServer_SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x06002CEE RID: 11502
		// (set) Token: 0x06002CEF RID: 11503
		public virtual extern string _LinkedServer_Catalog { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002CF0 RID: 11504
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer_EnumTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableType);

		// Token: 0x06002CF1 RID: 11505
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer_EnumColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnName);

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06002CF2 RID: 11506
		// (set) Token: 0x06002CF3 RID: 11507
		public virtual extern bool _LinkedServer_DropLogins { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
