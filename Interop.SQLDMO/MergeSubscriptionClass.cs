using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000194 RID: 404
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10030600-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class MergeSubscriptionClass : _MergeSubscription, MergeSubscription, _MergeSubscription2
	{
		// Token: 0x06001E17 RID: 7703
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergeSubscriptionClass();

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06001E18 RID: 7704
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06001E19 RID: 7705
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06001E1A RID: 7706
		// (set) Token: 0x06001E1B RID: 7707
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06001E1C RID: 7708
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06001E1D RID: 7709
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06001E1E RID: 7710
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06001E1F RID: 7711
		// (set) Token: 0x06001E20 RID: 7712
		[DispId(10)]
		public virtual extern string Subscriber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06001E21 RID: 7713
		// (set) Token: 0x06001E22 RID: 7714
		[DispId(11)]
		public virtual extern string SubscriptionDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06001E23 RID: 7715
		// (set) Token: 0x06001E24 RID: 7716
		[DispId(12)]
		public virtual extern SQLDMO_SUBSTATUS_TYPE Status { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06001E25 RID: 7717
		// (set) Token: 0x06001E26 RID: 7718
		[DispId(13)]
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE SubscriberType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06001E27 RID: 7719
		// (set) Token: 0x06001E28 RID: 7720
		[DispId(14)]
		public virtual extern float Priority { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06001E29 RID: 7721
		[DispId(15)]
		public virtual extern Schedule MergeSchedule { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06001E2A RID: 7722
		// (set) Token: 0x06001E2B RID: 7723
		[DispId(16)]
		public virtual extern SQLDMO_SUBSYNC_TYPE SyncType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06001E2C RID: 7724
		[DispId(17)]
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE SubscriptionType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06001E2D RID: 7725
		[DispId(18)]
		public virtual extern string MergeJobID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06001E2E RID: 7726
		// (set) Token: 0x06001E2F RID: 7727
		[DispId(19)]
		public virtual extern string Description { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EF8 RID: 3832
		// (set) Token: 0x06001E30 RID: 7728
		[DispId(20)]
		public virtual extern bool EnabledForSyncMgr { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E31 RID: 7729
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001E32 RID: 7730
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001E33 RID: 7731
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001E34 RID: 7732
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001E35 RID: 7733
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001E36 RID: 7734
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize();

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06001E37 RID: 7735
		public virtual extern Application _MergeSubscription2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06001E38 RID: 7736
		public virtual extern _IVSQLDMOStdObject _MergeSubscription2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06001E39 RID: 7737
		// (set) Token: 0x06001E3A RID: 7738
		public virtual extern int _MergeSubscription2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06001E3B RID: 7739
		public virtual extern SQLDMO_OBJECT_TYPE _MergeSubscription2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06001E3C RID: 7740
		public virtual extern Properties _MergeSubscription2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06001E3D RID: 7741
		public virtual extern string _MergeSubscription2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06001E3E RID: 7742
		// (set) Token: 0x06001E3F RID: 7743
		public virtual extern string _MergeSubscription2_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06001E40 RID: 7744
		// (set) Token: 0x06001E41 RID: 7745
		public virtual extern string _MergeSubscription2_SubscriptionDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06001E42 RID: 7746
		// (set) Token: 0x06001E43 RID: 7747
		public virtual extern SQLDMO_SUBSTATUS_TYPE _MergeSubscription2_Status { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06001E44 RID: 7748
		// (set) Token: 0x06001E45 RID: 7749
		public virtual extern SQLDMO_MERGESUBSCRIBER_TYPE _MergeSubscription2_SubscriberType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06001E46 RID: 7750
		// (set) Token: 0x06001E47 RID: 7751
		public virtual extern float _MergeSubscription2_Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06001E48 RID: 7752
		public virtual extern Schedule _MergeSubscription2_MergeSchedule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06001E49 RID: 7753
		// (set) Token: 0x06001E4A RID: 7754
		public virtual extern SQLDMO_SUBSYNC_TYPE _MergeSubscription2_SyncType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06001E4B RID: 7755
		public virtual extern SQLDMO_SUBSCRIPTION_TYPE _MergeSubscription2_SubscriptionType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06001E4C RID: 7756
		public virtual extern string _MergeSubscription2_MergeJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06001E4D RID: 7757
		// (set) Token: 0x06001E4E RID: 7758
		public virtual extern string _MergeSubscription2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F09 RID: 3849
		// (set) Token: 0x06001E4F RID: 7759
		public virtual extern bool _MergeSubscription2_EnabledForSyncMgr { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E50 RID: 7760
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription2_Remove();

		// Token: 0x06001E51 RID: 7761
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription2_BeginAlter();

		// Token: 0x06001E52 RID: 7762
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription2_DoAlter();

		// Token: 0x06001E53 RID: 7763
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription2_CancelAlter();

		// Token: 0x06001E54 RID: 7764
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _MergeSubscription2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001E55 RID: 7765
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _MergeSubscription2_ReInitialize();

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06001E56 RID: 7766
		// (set) Token: 0x06001E57 RID: 7767
		public virtual extern bool AgentOffload { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06001E58 RID: 7768
		// (set) Token: 0x06001E59 RID: 7769
		public virtual extern string AgentOffloadServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06001E5A RID: 7770
		// (set) Token: 0x06001E5B RID: 7771
		public virtual extern bool UseInteractiveResolver { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E5C RID: 7772
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReInitialize2([In] [Optional] bool bUploadFirst);
	}
}
