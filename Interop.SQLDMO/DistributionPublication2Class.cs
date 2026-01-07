using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200021B RID: 539
	[ClassInterface(0)]
	[Guid("100321C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class DistributionPublication2Class : _DistributionPublication2, DistributionPublication2, _DistributionPublication
	{
		// Token: 0x060031D1 RID: 12753
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionPublication2Class();

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x060031D2 RID: 12754
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x060031D3 RID: 12755
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x060031D4 RID: 12756
		// (set) Token: 0x060031D5 RID: 12757
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x060031D6 RID: 12758
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x060031D7 RID: 12759
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x060031D8 RID: 12760
		// (set) Token: 0x060031D9 RID: 12761
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x060031DA RID: 12762
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x060031DB RID: 12763
		// (set) Token: 0x060031DC RID: 12764
		[DispId(11)]
		public virtual extern string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x060031DD RID: 12765
		// (set) Token: 0x060031DE RID: 12766
		[DispId(12)]
		public virtual extern SQLDMO_PUBLICATION_TYPE PublicationType { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x060031DF RID: 12767
		// (set) Token: 0x060031E0 RID: 12768
		[DispId(14)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x060031E1 RID: 12769
		// (set) Token: 0x060031E2 RID: 12770
		[DispId(15)]
		public virtual extern string SnapshotAgent { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x060031E3 RID: 12771
		// (set) Token: 0x060031E4 RID: 12772
		[DispId(16)]
		public virtual extern string LogReaderAgent { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x060031E5 RID: 12773
		// (set) Token: 0x060031E6 RID: 12774
		[DispId(17)]
		public virtual extern string Description { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x060031E7 RID: 12775
		// (set) Token: 0x060031E8 RID: 12776
		[DispId(18)]
		public virtual extern string VendorName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x060031E9 RID: 12777
		[DispId(50)]
		public virtual extern DistributionArticles DistributionArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x060031EA RID: 12778
		[DispId(51)]
		public virtual extern DistributionSubscriptions DistributionSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060031EB RID: 12779
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060031EC RID: 12780
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060031ED RID: 12781
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060031EE RID: 12782
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060031EF RID: 12783
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptionViews();

		// Token: 0x060031F0 RID: 12784
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentView();

		// Token: 0x060031F1 RID: 12785
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentView();

		// Token: 0x060031F2 RID: 12786
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x060031F3 RID: 12787
		// (set) Token: 0x060031F4 RID: 12788
		[DispId(19)]
		public virtual extern SQLDMO_THIRDPARTYOPTION_TYPE ThirdPartyOptions { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x060031F5 RID: 12789
		[DispId(20)]
		public virtual extern string SnapshotJobID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060031F6 RID: 12790
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumQueueReaderAgentView();

		// Token: 0x060031F7 RID: 12791
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptionViews2([In] [Optional] bool fExcludeAnonymous);

		// Token: 0x060031F8 RID: 12792
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus2([In] bool fExcludeAnonymous, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x060031F9 RID: 12793
		public virtual extern Application _DistributionPublication_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x060031FA RID: 12794
		public virtual extern _IVSQLDMOStdObject _DistributionPublication_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x060031FB RID: 12795
		// (set) Token: 0x060031FC RID: 12796
		public virtual extern int _DistributionPublication_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x060031FD RID: 12797
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionPublication_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x060031FE RID: 12798
		public virtual extern Properties _DistributionPublication_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x060031FF RID: 12799
		// (set) Token: 0x06003200 RID: 12800
		public virtual extern string _DistributionPublication_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x06003201 RID: 12801
		public virtual extern int _DistributionPublication_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x06003202 RID: 12802
		// (set) Token: 0x06003203 RID: 12803
		public virtual extern string _DistributionPublication_PublicationDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x06003204 RID: 12804
		// (set) Token: 0x06003205 RID: 12805
		public virtual extern SQLDMO_PUBLICATION_TYPE _DistributionPublication_PublicationType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x06003206 RID: 12806
		// (set) Token: 0x06003207 RID: 12807
		public virtual extern SQLDMO_PUBATTRIB_TYPE _DistributionPublication_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018F1 RID: 6385
		// (get) Token: 0x06003208 RID: 12808
		// (set) Token: 0x06003209 RID: 12809
		public virtual extern string _DistributionPublication_SnapshotAgent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x0600320A RID: 12810
		// (set) Token: 0x0600320B RID: 12811
		public virtual extern string _DistributionPublication_LogReaderAgent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x0600320C RID: 12812
		// (set) Token: 0x0600320D RID: 12813
		public virtual extern string _DistributionPublication_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018F4 RID: 6388
		// (get) Token: 0x0600320E RID: 12814
		// (set) Token: 0x0600320F RID: 12815
		public virtual extern string _DistributionPublication_VendorName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018F5 RID: 6389
		// (get) Token: 0x06003210 RID: 12816
		public virtual extern DistributionArticles _DistributionPublication_DistributionArticles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018F6 RID: 6390
		// (get) Token: 0x06003211 RID: 12817
		public virtual extern DistributionSubscriptions _DistributionPublication_DistributionSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003212 RID: 12818
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication_Remove();

		// Token: 0x06003213 RID: 12819
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication_BeginAlter();

		// Token: 0x06003214 RID: 12820
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication_DoAlter();

		// Token: 0x06003215 RID: 12821
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication_CancelAlter();

		// Token: 0x06003216 RID: 12822
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublication_EnumSubscriptionViews();

		// Token: 0x06003217 RID: 12823
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublication_EnumSnapshotAgentView();

		// Token: 0x06003218 RID: 12824
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublication_EnumLogReaderAgentView();

		// Token: 0x06003219 RID: 12825
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication_GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);
	}
}
