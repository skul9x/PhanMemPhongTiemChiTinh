using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000178 RID: 376
	[ClassInterface(0)]
	[Guid("10030100-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class TransPublicationClass : _TransPublication, TransPublication, _TransPublication2
	{
		// Token: 0x060019AF RID: 6575
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransPublicationClass();

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x060019B0 RID: 6576
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060019B1 RID: 6577
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060019B2 RID: 6578
		// (set) Token: 0x060019B3 RID: 6579
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x060019B4 RID: 6580
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x060019B5 RID: 6581
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x060019B6 RID: 6582
		// (set) Token: 0x060019B7 RID: 6583
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x060019B8 RID: 6584
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x060019B9 RID: 6585
		// (set) Token: 0x060019BA RID: 6586
		[DispId(11)]
		public virtual extern string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x060019BB RID: 6587
		// (set) Token: 0x060019BC RID: 6588
		[DispId(12)]
		public virtual extern bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x060019BD RID: 6589
		// (set) Token: 0x060019BE RID: 6590
		[DispId(13)]
		public virtual extern int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x060019BF RID: 6591
		// (set) Token: 0x060019C0 RID: 6592
		[DispId(14)]
		public virtual extern SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x060019C1 RID: 6593
		// (set) Token: 0x060019C2 RID: 6594
		[DispId(15)]
		public virtual extern bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x060019C3 RID: 6595
		[DispId(16)]
		public virtual extern Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x060019C4 RID: 6596
		[DispId(17)]
		public virtual extern string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x060019C5 RID: 6597
		// (set) Token: 0x060019C6 RID: 6598
		[DispId(18)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x060019C7 RID: 6599
		[DispId(20)]
		public virtual extern bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x060019C8 RID: 6600
		// (set) Token: 0x060019C9 RID: 6601
		[DispId(30)]
		public virtual extern bool AllowSynchronousTransactions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x060019CA RID: 6602
		// (set) Token: 0x060019CB RID: 6603
		[DispId(31)]
		public virtual extern bool AutogenerateSyncProcedures { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x060019CC RID: 6604
		// (set) Token: 0x060019CD RID: 6605
		[DispId(32)]
		public virtual extern SQLDMO_REPFREQ_TYPE ReplicationFrequency { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x060019CE RID: 6606
		[DispId(50)]
		public virtual extern TransArticles TransArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x060019CF RID: 6607
		[DispId(51)]
		public virtual extern TransSubscriptions TransSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019D0 RID: 6608
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060019D1 RID: 6609
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060019D2 RID: 6610
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060019D3 RID: 6611
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060019D4 RID: 6612
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ActivateSubscriptions();

		// Token: 0x060019D5 RID: 6613
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060019D6 RID: 6614
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptions();

		// Token: 0x060019D7 RID: 6615
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RefreshChildren();

		// Token: 0x060019D8 RID: 6616
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitializeAllSubscriptions();

		// Token: 0x060019D9 RID: 6617
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x060019DA RID: 6618
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x060019DB RID: 6619
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x060019DC RID: 6620
		public virtual extern Application _TransPublication2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x060019DD RID: 6621
		public virtual extern _IVSQLDMOStdObject _TransPublication2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x060019DE RID: 6622
		// (set) Token: 0x060019DF RID: 6623
		public virtual extern int _TransPublication2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x060019E0 RID: 6624
		public virtual extern SQLDMO_OBJECT_TYPE _TransPublication2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x060019E1 RID: 6625
		public virtual extern Properties _TransPublication2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x060019E2 RID: 6626
		// (set) Token: 0x060019E3 RID: 6627
		public virtual extern string _TransPublication2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x060019E4 RID: 6628
		public virtual extern int _TransPublication2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x060019E5 RID: 6629
		// (set) Token: 0x060019E6 RID: 6630
		public virtual extern string _TransPublication2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x060019E7 RID: 6631
		// (set) Token: 0x060019E8 RID: 6632
		public virtual extern bool _TransPublication2_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x060019E9 RID: 6633
		// (set) Token: 0x060019EA RID: 6634
		public virtual extern int _TransPublication2_RetentionPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x060019EB RID: 6635
		// (set) Token: 0x060019EC RID: 6636
		public virtual extern SQLDMO_INITIALSYNC_TYPE _TransPublication2_SnapshotMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x060019ED RID: 6637
		// (set) Token: 0x060019EE RID: 6638
		public virtual extern bool _TransPublication2_SnapshotAvailable { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x060019EF RID: 6639
		public virtual extern Schedule _TransPublication2_SnapshotSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x060019F0 RID: 6640
		public virtual extern string _TransPublication2_SnapshotJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x060019F1 RID: 6641
		// (set) Token: 0x060019F2 RID: 6642
		public virtual extern SQLDMO_PUBATTRIB_TYPE _TransPublication2_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x060019F3 RID: 6643
		public virtual extern bool _TransPublication2_HasSubscription { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x060019F4 RID: 6644
		// (set) Token: 0x060019F5 RID: 6645
		public virtual extern bool _TransPublication2_AllowSynchronousTransactions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x060019F6 RID: 6646
		// (set) Token: 0x060019F7 RID: 6647
		public virtual extern bool _TransPublication2_AutogenerateSyncProcedures { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x060019F8 RID: 6648
		// (set) Token: 0x060019F9 RID: 6649
		public virtual extern SQLDMO_REPFREQ_TYPE _TransPublication2_ReplicationFrequency { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x060019FA RID: 6650
		public virtual extern TransArticles _TransPublication2_TransArticles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x060019FB RID: 6651
		public virtual extern TransSubscriptions _TransPublication2_TransSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019FC RID: 6652
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_Remove();

		// Token: 0x060019FD RID: 6653
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_BeginAlter();

		// Token: 0x060019FE RID: 6654
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_DoAlter();

		// Token: 0x060019FF RID: 6655
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_CancelAlter();

		// Token: 0x06001A00 RID: 6656
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_ActivateSubscriptions();

		// Token: 0x06001A01 RID: 6657
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransPublication2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001A02 RID: 6658
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _TransPublication2_EnumSubscriptions();

		// Token: 0x06001A03 RID: 6659
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_RefreshChildren();

		// Token: 0x06001A04 RID: 6660
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_ReInitializeAllSubscriptions();

		// Token: 0x06001A05 RID: 6661
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _TransPublication2_EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06001A06 RID: 6662
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001A07 RID: 6663
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransPublication2_RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06001A08 RID: 6664
		// (set) Token: 0x06001A09 RID: 6665
		public virtual extern bool AllowQueuedTransactions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06001A0A RID: 6666
		// (set) Token: 0x06001A0B RID: 6667
		public virtual extern string AltSnapshotFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06001A0C RID: 6668
		// (set) Token: 0x06001A0D RID: 6669
		public virtual extern string PreSnapshotScript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06001A0E RID: 6670
		// (set) Token: 0x06001A0F RID: 6671
		public virtual extern string PostSnapshotScript { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06001A10 RID: 6672
		// (set) Token: 0x06001A11 RID: 6673
		public virtual extern string FTPAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06001A12 RID: 6674
		// (set) Token: 0x06001A13 RID: 6675
		public virtual extern int FTPPort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06001A14 RID: 6676
		// (set) Token: 0x06001A15 RID: 6677
		public virtual extern string FTPSubdirectory { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06001A16 RID: 6678
		// (set) Token: 0x06001A17 RID: 6679
		public virtual extern string FTPLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CF6 RID: 3318
		// (set) Token: 0x06001A18 RID: 6680
		public virtual extern string FTPPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06001A19 RID: 6681
		// (set) Token: 0x06001A1A RID: 6682
		public virtual extern bool AllowDTS { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06001A1B RID: 6683
		// (set) Token: 0x06001A1C RID: 6684
		public virtual extern bool CentralizedConflicts { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06001A1D RID: 6685
		// (set) Token: 0x06001A1E RID: 6686
		public virtual extern int ConflictRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06001A1F RID: 6687
		// (set) Token: 0x06001A20 RID: 6688
		public virtual extern SQLDMO_CONFLICTPOLICY_TYPE ConflictPolicy { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06001A21 RID: 6689
		// (set) Token: 0x06001A22 RID: 6690
		public virtual extern SQLDMO_REPLQUEUE_TYPE QueueType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06001A23 RID: 6691
		public virtual extern SQLDMO_REPLCOMPLEVEL_TYPE CompatibilityLevel { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06001A24 RID: 6692
		// (set) Token: 0x06001A25 RID: 6693
		public virtual extern bool InActiveDirectory { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001A26 RID: 6694
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string BrowseSnapshotFolder([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberDB);

		// Token: 0x06001A27 RID: 6695
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidatePublication([In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption, [In] [Optional] SQLDMO_VALIDATIONMETHOD_TYPE ValidationMethod, [In] [Optional] bool fShutDownAgent);

		// Token: 0x06001A28 RID: 6696
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidateSubscriptions([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberNames, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDBs, [In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption, [In] [Optional] SQLDMO_VALIDATIONMETHOD_TYPE ValidationMethod, [In] [Optional] bool fShutDownAgent);

		// Token: 0x06001A29 RID: 6697
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplicateUserDefinedScript([MarshalAs(UnmanagedType.BStr)] [In] string szScriptFilePath);

		// Token: 0x06001A2A RID: 6698
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopySnapshot([MarshalAs(UnmanagedType.BStr)] [In] string szDestinationFolder, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberDB);
	}
}
