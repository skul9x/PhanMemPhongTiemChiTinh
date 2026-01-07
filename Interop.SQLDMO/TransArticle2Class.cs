using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200020B RID: 523
	[TypeLibType(2)]
	[Guid("100302C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class TransArticle2Class : _TransArticle2, TransArticle2, _TransArticle
	{
		// Token: 0x06002ECE RID: 11982
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransArticle2Class();

		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x06002ECF RID: 11983
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06002ED0 RID: 11984
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06002ED1 RID: 11985
		// (set) Token: 0x06002ED2 RID: 11986
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06002ED3 RID: 11987
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06002ED4 RID: 11988
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06002ED5 RID: 11989
		// (set) Token: 0x06002ED6 RID: 11990
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x06002ED7 RID: 11991
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x06002ED8 RID: 11992
		// (set) Token: 0x06002ED9 RID: 11993
		[DispId(11)]
		public virtual extern string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x06002EDA RID: 11994
		// (set) Token: 0x06002EDB RID: 11995
		[DispId(12)]
		public virtual extern string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x06002EDC RID: 11996
		// (set) Token: 0x06002EDD RID: 11997
		[DispId(13)]
		public virtual extern string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x06002EDE RID: 11998
		[DispId(14)]
		public virtual extern bool ReplicateAllColumns { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06002EDF RID: 11999
		// (set) Token: 0x06002EE0 RID: 12000
		[DispId(15)]
		public virtual extern string SnapshotObjectOwner { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x06002EE1 RID: 12001
		// (set) Token: 0x06002EE2 RID: 12002
		[DispId(16)]
		public virtual extern string SnapshotObjectName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x06002EE3 RID: 12003
		// (set) Token: 0x06002EE4 RID: 12004
		[DispId(17)]
		public virtual extern SQLDMO_ARTICLE_TYPE ArticleType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x06002EE5 RID: 12005
		// (set) Token: 0x06002EE6 RID: 12006
		[DispId(18)]
		public virtual extern string InsertCommand { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x06002EE7 RID: 12007
		// (set) Token: 0x06002EE8 RID: 12008
		[DispId(19)]
		public virtual extern string UpdateCommand { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x06002EE9 RID: 12009
		// (set) Token: 0x06002EEA RID: 12010
		[DispId(20)]
		public virtual extern string DeleteCommand { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x06002EEB RID: 12011
		// (set) Token: 0x06002EEC RID: 12012
		[DispId(21)]
		public virtual extern string ReplicationFilterProcOwner { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x06002EED RID: 12013
		// (set) Token: 0x06002EEE RID: 12014
		[DispId(22)]
		public virtual extern string ReplicationFilterProcName { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x06002EEF RID: 12015
		// (set) Token: 0x06002EF0 RID: 12016
		[DispId(23)]
		public virtual extern string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06002EF1 RID: 12017
		// (set) Token: 0x06002EF2 RID: 12018
		[DispId(24)]
		public virtual extern string DestinationOwnerName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x06002EF3 RID: 12019
		// (set) Token: 0x06002EF4 RID: 12020
		[DispId(25)]
		public virtual extern string DestinationObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001753 RID: 5971
		// (get) Token: 0x06002EF5 RID: 12021
		// (set) Token: 0x06002EF6 RID: 12022
		[DispId(26)]
		public virtual extern SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x06002EF7 RID: 12023
		// (set) Token: 0x06002EF8 RID: 12024
		[DispId(27)]
		public virtual extern string FilterClause { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x06002EF9 RID: 12025
		// (set) Token: 0x06002EFA RID: 12026
		[DispId(28)]
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x06002EFB RID: 12027
		// (set) Token: 0x06002EFC RID: 12028
		[DispId(29)]
		public virtual extern SQLDMO_COMMANDOPTION_TYPE CommandOptions { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x06002EFD RID: 12029
		[DispId(50)]
		public virtual extern TransSubscriptions TransSubscriptions { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002EFE RID: 12030
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002EFF RID: 12031
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListReplicatedColumns();

		// Token: 0x06002F00 RID: 12032
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06002F01 RID: 12033
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06002F02 RID: 12034
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06002F03 RID: 12035
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06002F04 RID: 12036
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06002F05 RID: 12037
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x06002F06 RID: 12038
		// (set) Token: 0x06002F07 RID: 12039
		[DispId(30)]
		public virtual extern bool AutoIdentityRange { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x06002F08 RID: 12040
		// (set) Token: 0x06002F09 RID: 12041
		[DispId(31)]
		public virtual extern string PublisherIdentityRangeSize { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x06002F0A RID: 12042
		// (set) Token: 0x06002F0B RID: 12043
		[DispId(32)]
		public virtual extern string SubscriberIdentityRangeSize { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x06002F0C RID: 12044
		// (set) Token: 0x06002F0D RID: 12045
		[DispId(33)]
		public virtual extern int IdentityRangeThreshold { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x06002F0E RID: 12046
		public virtual extern Application _TransArticle_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x06002F0F RID: 12047
		public virtual extern _IVSQLDMOStdObject _TransArticle_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x06002F10 RID: 12048
		// (set) Token: 0x06002F11 RID: 12049
		public virtual extern int _TransArticle_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x06002F12 RID: 12050
		public virtual extern SQLDMO_OBJECT_TYPE _TransArticle_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x06002F13 RID: 12051
		public virtual extern Properties _TransArticle_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x06002F14 RID: 12052
		// (set) Token: 0x06002F15 RID: 12053
		public virtual extern string _TransArticle_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x06002F16 RID: 12054
		public virtual extern int _TransArticle_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x06002F17 RID: 12055
		// (set) Token: 0x06002F18 RID: 12056
		public virtual extern string _TransArticle_SourceObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x06002F19 RID: 12057
		// (set) Token: 0x06002F1A RID: 12058
		public virtual extern string _TransArticle_SourceObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x06002F1B RID: 12059
		// (set) Token: 0x06002F1C RID: 12060
		public virtual extern string _TransArticle_Description { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x06002F1D RID: 12061
		public virtual extern bool _TransArticle_ReplicateAllColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x06002F1E RID: 12062
		// (set) Token: 0x06002F1F RID: 12063
		public virtual extern string _TransArticle_SnapshotObjectOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x06002F20 RID: 12064
		// (set) Token: 0x06002F21 RID: 12065
		public virtual extern string _TransArticle_SnapshotObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x06002F22 RID: 12066
		// (set) Token: 0x06002F23 RID: 12067
		public virtual extern SQLDMO_ARTICLE_TYPE _TransArticle_ArticleType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x06002F24 RID: 12068
		// (set) Token: 0x06002F25 RID: 12069
		public virtual extern string _TransArticle_InsertCommand { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x06002F26 RID: 12070
		// (set) Token: 0x06002F27 RID: 12071
		public virtual extern string _TransArticle_UpdateCommand { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x06002F28 RID: 12072
		// (set) Token: 0x06002F29 RID: 12073
		public virtual extern string _TransArticle_DeleteCommand { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x06002F2A RID: 12074
		// (set) Token: 0x06002F2B RID: 12075
		public virtual extern string _TransArticle_ReplicationFilterProcOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x06002F2C RID: 12076
		// (set) Token: 0x06002F2D RID: 12077
		public virtual extern string _TransArticle_ReplicationFilterProcName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x06002F2E RID: 12078
		// (set) Token: 0x06002F2F RID: 12079
		public virtual extern string _TransArticle_CreationScriptPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x06002F30 RID: 12080
		// (set) Token: 0x06002F31 RID: 12081
		public virtual extern string _TransArticle_DestinationOwnerName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x06002F32 RID: 12082
		// (set) Token: 0x06002F33 RID: 12083
		public virtual extern string _TransArticle_DestinationObjectName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x06002F34 RID: 12084
		// (set) Token: 0x06002F35 RID: 12085
		public virtual extern SQLDMO_PREARTICLE_TYPE _TransArticle_PreCreationMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x06002F36 RID: 12086
		// (set) Token: 0x06002F37 RID: 12087
		public virtual extern string _TransArticle_FilterClause { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x06002F38 RID: 12088
		// (set) Token: 0x06002F39 RID: 12089
		public virtual extern SQLDMO_CREATIONSCRIPT_TYPE _TransArticle_CreationScriptOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x06002F3A RID: 12090
		// (set) Token: 0x06002F3B RID: 12091
		public virtual extern SQLDMO_COMMANDOPTION_TYPE _TransArticle_CommandOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x06002F3C RID: 12092
		public virtual extern TransSubscriptions _TransArticle_TransSubscriptions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002F3D RID: 12093
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle_Remove();

		// Token: 0x06002F3E RID: 12094
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _TransArticle_ListReplicatedColumns();

		// Token: 0x06002F3F RID: 12095
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle_AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06002F40 RID: 12096
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle_RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06002F41 RID: 12097
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle_BeginAlter();

		// Token: 0x06002F42 RID: 12098
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle_DoAlter();

		// Token: 0x06002F43 RID: 12099
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _TransArticle_CancelAlter();

		// Token: 0x06002F44 RID: 12100
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _TransArticle_ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);
	}
}
