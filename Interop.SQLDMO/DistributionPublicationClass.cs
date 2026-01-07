using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200015D RID: 349
	[ClassInterface(0)]
	[TypeLibType(2)]
	[Guid("10032100-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class DistributionPublicationClass : _DistributionPublication, DistributionPublication, _DistributionPublication2
	{
		// Token: 0x06001721 RID: 5921
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionPublicationClass();

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06001722 RID: 5922
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06001723 RID: 5923
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06001724 RID: 5924
		// (set) Token: 0x06001725 RID: 5925
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06001726 RID: 5926
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06001727 RID: 5927
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001728 RID: 5928
		// (set) Token: 0x06001729 RID: 5929
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x0600172A RID: 5930
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x0600172B RID: 5931
		// (set) Token: 0x0600172C RID: 5932
		[DispId(11)]
		public virtual extern string PublicationDB { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x0600172D RID: 5933
		// (set) Token: 0x0600172E RID: 5934
		[DispId(12)]
		public virtual extern SQLDMO_PUBLICATION_TYPE PublicationType { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600172F RID: 5935
		// (set) Token: 0x06001730 RID: 5936
		[DispId(14)]
		public virtual extern SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06001731 RID: 5937
		// (set) Token: 0x06001732 RID: 5938
		[DispId(15)]
		public virtual extern string SnapshotAgent { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06001733 RID: 5939
		// (set) Token: 0x06001734 RID: 5940
		[DispId(16)]
		public virtual extern string LogReaderAgent { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06001735 RID: 5941
		// (set) Token: 0x06001736 RID: 5942
		[DispId(17)]
		public virtual extern string Description { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06001737 RID: 5943
		// (set) Token: 0x06001738 RID: 5944
		[DispId(18)]
		public virtual extern string VendorName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06001739 RID: 5945
		[DispId(50)]
		public virtual extern DistributionArticles DistributionArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x0600173A RID: 5946
		[DispId(51)]
		public virtual extern DistributionSubscriptions DistributionSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600173B RID: 5947
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600173C RID: 5948
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600173D RID: 5949
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600173E RID: 5950
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x0600173F RID: 5951
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptionViews();

		// Token: 0x06001740 RID: 5952
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSnapshotAgentView();

		// Token: 0x06001741 RID: 5953
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumLogReaderAgentView();

		// Token: 0x06001742 RID: 5954
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001743 RID: 5955
		public virtual extern Application _DistributionPublication2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001744 RID: 5956
		public virtual extern _IVSQLDMOStdObject _DistributionPublication2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001745 RID: 5957
		// (set) Token: 0x06001746 RID: 5958
		public virtual extern int _DistributionPublication2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06001747 RID: 5959
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionPublication2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06001748 RID: 5960
		public virtual extern Properties _DistributionPublication2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06001749 RID: 5961
		// (set) Token: 0x0600174A RID: 5962
		public virtual extern string _DistributionPublication2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600174B RID: 5963
		public virtual extern int _DistributionPublication2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600174C RID: 5964
		// (set) Token: 0x0600174D RID: 5965
		public virtual extern string _DistributionPublication2_PublicationDB { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x0600174E RID: 5966
		// (set) Token: 0x0600174F RID: 5967
		public virtual extern SQLDMO_PUBLICATION_TYPE _DistributionPublication2_PublicationType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001750 RID: 5968
		// (set) Token: 0x06001751 RID: 5969
		public virtual extern SQLDMO_PUBATTRIB_TYPE _DistributionPublication2_PublicationAttributes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06001752 RID: 5970
		// (set) Token: 0x06001753 RID: 5971
		public virtual extern string _DistributionPublication2_SnapshotAgent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06001754 RID: 5972
		// (set) Token: 0x06001755 RID: 5973
		public virtual extern string _DistributionPublication2_LogReaderAgent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001756 RID: 5974
		// (set) Token: 0x06001757 RID: 5975
		public virtual extern string _DistributionPublication2_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06001758 RID: 5976
		// (set) Token: 0x06001759 RID: 5977
		public virtual extern string _DistributionPublication2_VendorName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x0600175A RID: 5978
		public virtual extern DistributionArticles _DistributionPublication2_DistributionArticles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x0600175B RID: 5979
		public virtual extern DistributionSubscriptions _DistributionPublication2_DistributionSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600175C RID: 5980
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication2_Remove();

		// Token: 0x0600175D RID: 5981
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication2_BeginAlter();

		// Token: 0x0600175E RID: 5982
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication2_DoAlter();

		// Token: 0x0600175F RID: 5983
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication2_CancelAlter();

		// Token: 0x06001760 RID: 5984
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublication2_EnumSubscriptionViews();

		// Token: 0x06001761 RID: 5985
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublication2_EnumSnapshotAgentView();

		// Token: 0x06001762 RID: 5986
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _DistributionPublication2_EnumLogReaderAgentView();

		// Token: 0x06001763 RID: 5987
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionPublication2_GetAgentsStatus(out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06001764 RID: 5988
		// (set) Token: 0x06001765 RID: 5989
		public virtual extern SQLDMO_THIRDPARTYOPTION_TYPE ThirdPartyOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06001766 RID: 5990
		public virtual extern string SnapshotJobID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001767 RID: 5991
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumQueueReaderAgentView();

		// Token: 0x06001768 RID: 5992
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumSubscriptionViews2([In] [Optional] bool fExcludeAnonymous);

		// Token: 0x06001769 RID: 5993
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void GetAgentsStatus2([In] bool fExcludeAnonymous, out SQLDMO_TASKSTATUS_TYPE pRetValStatus, [MarshalAs(UnmanagedType.BStr)] out string pRetValTimeStamp);
	}
}
