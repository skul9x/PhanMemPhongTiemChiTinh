using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000217 RID: 535
	[ClassInterface(0)]
	[TypeLibType(2)]
	[Guid("100311C1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class MergePullSubscription2Class : _MergePullSubscription2, MergePullSubscription2, _MergePullSubscription
	{
		// Token: 0x06003137 RID: 12599
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergePullSubscription2Class();

		// Token: 0x17001877 RID: 6263
		// (get) Token: 0x06003138 RID: 12600
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001878 RID: 6264
		// (get) Token: 0x06003139 RID: 12601
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001879 RID: 6265
		// (get) Token: 0x0600313A RID: 12602
		// (set) Token: 0x0600313B RID: 12603
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700187A RID: 6266
		// (get) Token: 0x0600313C RID: 12604
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700187B RID: 6267
		// (get) Token: 0x0600313D RID: 12605
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700187C RID: 6268
		// (get) Token: 0x0600313E RID: 12606
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700187D RID: 6269
		// (get) Token: 0x0600313F RID: 12607
		// (set) Token: 0x06003140 RID: 12608
		[DispId(10)]
		public virtual extern string Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700187E RID: 6270
		// (get) Token: 0x06003141 RID: 12609
		// (set) Token: 0x06003142 RID: 12610
		[DispId(11)]
		public virtual extern string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700187F RID: 6271
		// (get) Token: 0x06003143 RID: 12611
		// (set) Token: 0x06003144 RID: 12612
		[DispId(12)]
		public virtual extern string Publication { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001880 RID: 6272
		// (get) Token: 0x06003145 RID: 12613
		// (set) Token: 0x06003146 RID: 12614
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001881 RID: 6273
		// (get) Token: 0x06003147 RID: 12615
		// (set) Token: 0x06003148 RID: 12616
		[DispId(14)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x06003149 RID: 12617
		// (set) Token: 0x0600314A RID: 12618
		[DispId(15)]
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001883 RID: 6275
		// (get) Token: 0x0600314B RID: 12619
		// (set) Token: 0x0600314C RID: 12620
		[DispId(16)]
		public virtual extern string Distributor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001884 RID: 6276
		// (get) Token: 0x0600314D RID: 12621
		[DispId(17)]
		public virtual extern ReplicationSecurity PublisherSecurity { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001885 RID: 6277
		// (get) Token: 0x0600314E RID: 12622
		[DispId(18)]
		public virtual extern ReplicationSecurity DistributorSecurity { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001886 RID: 6278
		// (set) Token: 0x0600314F RID: 12623
		[DispId(19)]
		public virtual extern SQLDMO_SECURITY_TYPE SubscriberSecurityMode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001887 RID: 6279
		// (set) Token: 0x06003150 RID: 12624
		[DispId(20)]
		public virtual extern string SubscriberLogin { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001888 RID: 6280
		// (set) Token: 0x06003151 RID: 12625
		[DispId(21)]
		public virtual extern string SubscriberPassword { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001889 RID: 6281
		// (get) Token: 0x06003152 RID: 12626
		// (set) Token: 0x06003153 RID: 12627
		[DispId(22)]
		public virtual extern bool EnabledForSyncMgr { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700188A RID: 6282
		// (get) Token: 0x06003154 RID: 12628
		// (set) Token: 0x06003155 RID: 12629
		[DispId(23)]
		public virtual extern string FTPAddress { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700188B RID: 6283
		// (get) Token: 0x06003156 RID: 12630
		// (set) Token: 0x06003157 RID: 12631
		[DispId(24)]
		public virtual extern uint FTPPort { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700188C RID: 6284
		// (get) Token: 0x06003158 RID: 12632
		// (set) Token: 0x06003159 RID: 12633
		[DispId(25)]
		public virtual extern string FTPLogin { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700188D RID: 6285
		// (set) Token: 0x0600315A RID: 12634
		[DispId(26)]
		public virtual extern string FTPPassword { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700188E RID: 6286
		// (get) Token: 0x0600315B RID: 12635
		[DispId(30)]
		public virtual extern Schedule MergeSchedule { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700188F RID: 6287
		// (get) Token: 0x0600315C RID: 12636
		[DispId(31)]
		public virtual extern string MergeJobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001890 RID: 6288
		// (get) Token: 0x0600315D RID: 12637
		// (set) Token: 0x0600315E RID: 12638
		[DispId(32)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001891 RID: 6289
		// (get) Token: 0x0600315F RID: 12639
		// (set) Token: 0x06003160 RID: 12640
		[DispId(33)]
		public virtual extern float Priority { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003161 RID: 12641
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06003162 RID: 12642
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06003163 RID: 12643
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06003164 RID: 12644
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06003165 RID: 12645
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06003166 RID: 12646
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumJobInfo();

		// Token: 0x06003167 RID: 12647
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x17001892 RID: 6290
		// (get) Token: 0x06003168 RID: 12648
		[DispId(34)]
		public virtual extern string LastMergedTime { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001893 RID: 6291
		// (get) Token: 0x06003169 RID: 12649
		// (set) Token: 0x0600316A RID: 12650
		[DispId(35)]
		public virtual extern string AltSnapshotFolder { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001894 RID: 6292
		// (get) Token: 0x0600316B RID: 12651
		// (set) Token: 0x0600316C RID: 12652
		[DispId(36)]
		public virtual extern string WorkingDirectory { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001895 RID: 6293
		// (get) Token: 0x0600316D RID: 12653
		// (set) Token: 0x0600316E RID: 12654
		[DispId(37)]
		public virtual extern bool UseFTP { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001896 RID: 6294
		// (get) Token: 0x0600316F RID: 12655
		// (set) Token: 0x06003170 RID: 12656
		[DispId(38)]
		public virtual extern bool AgentOffload { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001897 RID: 6295
		// (get) Token: 0x06003171 RID: 12657
		// (set) Token: 0x06003172 RID: 12658
		[DispId(39)]
		public virtual extern string AgentOffloadServer { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001898 RID: 6296
		// (get) Token: 0x06003173 RID: 12659
		// (set) Token: 0x06003174 RID: 12660
		[DispId(40)]
		public virtual extern bool UseInteractiveResolver { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001899 RID: 6297
		// (get) Token: 0x06003175 RID: 12661
		[DispId(41)]
		public virtual extern string SubscriptionID { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700189A RID: 6298
		// (get) Token: 0x06003176 RID: 12662
		// (set) Token: 0x06003177 RID: 12663
		[DispId(42)]
		public virtual extern string DynamicSnapshotLocation { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700189B RID: 6299
		// (get) Token: 0x06003178 RID: 12664
		[DispId(43)]
		public virtual extern SQLDMO_TASKSTATUS_TYPE LastMergedStatus { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700189C RID: 6300
		// (get) Token: 0x06003179 RID: 12665
		[DispId(44)]
		public virtual extern string LastMergedSummary { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600317A RID: 12666
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize2([In] [Optional] bool bUploadFirst);

		// Token: 0x0600317B RID: 12667
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAlternatePublishers();

		// Token: 0x1700189D RID: 6301
		// (get) Token: 0x0600317C RID: 12668
		public virtual extern Application _MergePullSubscription_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x0600317D RID: 12669
		public virtual extern _IVSQLDMOStdObject _MergePullSubscription_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x0600317E RID: 12670
		// (set) Token: 0x0600317F RID: 12671
		public virtual extern int _MergePullSubscription_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x06003180 RID: 12672
		public virtual extern SQLDMO_OBJECT_TYPE _MergePullSubscription_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x06003181 RID: 12673
		public virtual extern Properties _MergePullSubscription_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x06003182 RID: 12674
		public virtual extern string _MergePullSubscription_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170018A3 RID: 6307
		// (get) Token: 0x06003183 RID: 12675
		// (set) Token: 0x06003184 RID: 12676
		public virtual extern string _MergePullSubscription_Publisher { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018A4 RID: 6308
		// (get) Token: 0x06003185 RID: 12677
		// (set) Token: 0x06003186 RID: 12678
		public virtual extern string _MergePullSubscription_PublicationDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018A5 RID: 6309
		// (get) Token: 0x06003187 RID: 12679
		// (set) Token: 0x06003188 RID: 12680
		public virtual extern string _MergePullSubscription_Publication { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018A6 RID: 6310
		// (get) Token: 0x06003189 RID: 12681
		// (set) Token: 0x0600318A RID: 12682
		public virtual extern string _MergePullSubscription_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018A7 RID: 6311
		// (get) Token: 0x0600318B RID: 12683
		// (set) Token: 0x0600318C RID: 12684
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _MergePullSubscription_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x0600318D RID: 12685
		// (set) Token: 0x0600318E RID: 12686
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE _MergePullSubscription_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x0600318F RID: 12687
		// (set) Token: 0x06003190 RID: 12688
		public virtual extern string _MergePullSubscription_Distributor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018AA RID: 6314
		// (get) Token: 0x06003191 RID: 12689
		public virtual extern ReplicationSecurity _MergePullSubscription_PublisherSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018AB RID: 6315
		// (get) Token: 0x06003192 RID: 12690
		public virtual extern ReplicationSecurity _MergePullSubscription_DistributorSecurity { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018AC RID: 6316
		// (set) Token: 0x06003193 RID: 12691
		public virtual extern SQLDMO_SECURITY_TYPE _MergePullSubscription_SubscriberSecurityMode { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018AD RID: 6317
		// (set) Token: 0x06003194 RID: 12692
		public virtual extern string _MergePullSubscription_SubscriberLogin { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018AE RID: 6318
		// (set) Token: 0x06003195 RID: 12693
		public virtual extern string _MergePullSubscription_SubscriberPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x06003196 RID: 12694
		// (set) Token: 0x06003197 RID: 12695
		public virtual extern bool _MergePullSubscription_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018B0 RID: 6320
		// (get) Token: 0x06003198 RID: 12696
		// (set) Token: 0x06003199 RID: 12697
		public virtual extern string _MergePullSubscription_FTPAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018B1 RID: 6321
		// (get) Token: 0x0600319A RID: 12698
		// (set) Token: 0x0600319B RID: 12699
		public virtual extern uint _MergePullSubscription_FTPPort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018B2 RID: 6322
		// (get) Token: 0x0600319C RID: 12700
		// (set) Token: 0x0600319D RID: 12701
		public virtual extern string _MergePullSubscription_FTPLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018B3 RID: 6323
		// (set) Token: 0x0600319E RID: 12702
		public virtual extern string _MergePullSubscription_FTPPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018B4 RID: 6324
		// (get) Token: 0x0600319F RID: 12703
		public virtual extern Schedule _MergePullSubscription_MergeSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018B5 RID: 6325
		// (get) Token: 0x060031A0 RID: 12704
		public virtual extern string _MergePullSubscription_MergeJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170018B6 RID: 6326
		// (get) Token: 0x060031A1 RID: 12705
		// (set) Token: 0x060031A2 RID: 12706
		public virtual extern SQLDMO_SUBSYNC_TYPE _MergePullSubscription_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018B7 RID: 6327
		// (get) Token: 0x060031A3 RID: 12707
		// (set) Token: 0x060031A4 RID: 12708
		public virtual extern float _MergePullSubscription_Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060031A5 RID: 12709
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription_Remove();

		// Token: 0x060031A6 RID: 12710
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription_BeginAlter();

		// Token: 0x060031A7 RID: 12711
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription_DoAlter();

		// Token: 0x060031A8 RID: 12712
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription_CancelAlter();

		// Token: 0x060031A9 RID: 12713
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergePullSubscription_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060031AA RID: 12714
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _MergePullSubscription_EnumJobInfo();

		// Token: 0x060031AB RID: 12715
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergePullSubscription_ReInitialize();
	}
}
