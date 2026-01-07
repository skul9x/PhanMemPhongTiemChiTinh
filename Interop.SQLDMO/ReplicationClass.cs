using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000148 RID: 328
	[ClassInterface(0)]
	[Guid("10031000-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComSourceInterfaces("SQLDMO.ReplicationSink\0\0")]
	[ComImport]
	public class ReplicationClass : _Replication, Replication, ReplicationSink_Event, _Replication2
	{
		// Token: 0x060015CD RID: 5581
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ReplicationClass();

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x060015CE RID: 5582
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x060015CF RID: 5583
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x060015D0 RID: 5584
		// (set) Token: 0x060015D1 RID: 5585
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x060015D2 RID: 5586
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x060015D3 RID: 5587
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x060015D4 RID: 5588
		[DispId(10)]
		public virtual extern Publisher Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x060015D5 RID: 5589
		[DispId(11)]
		public virtual extern Subscriber Subscriber { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x060015D6 RID: 5590
		[DispId(12)]
		public virtual extern Distributor Distributor { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060015D7 RID: 5591
		[DispId(50)]
		public virtual extern ReplicationDatabases ReplicationDatabases { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060015D8 RID: 5592
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060015D9 RID: 5593
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDataSourceNames();

		// Token: 0x060015DA RID: 5594
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Uninstall([In] [Optional] bool bIgnoreDistributor);

		// Token: 0x060015DB RID: 5595
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumCustomResolvers([MarshalAs(UnmanagedType.BStr)] [In] string Distributor);

		// Token: 0x060015DC RID: 5596
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidateDataSource([MarshalAs(UnmanagedType.BStr)] [In] string DataSourceName, [MarshalAs(UnmanagedType.BStr)] [In] string Login, [MarshalAs(UnmanagedType.BStr)] [In] string Password, [In] [Optional] SQLDMO_SUBSCRIBER_TYPE SubscriberType);

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060015DD RID: 5597
		public virtual extern Application _Replication2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060015DE RID: 5598
		public virtual extern _IVSQLDMOStdObject _Replication2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060015DF RID: 5599
		// (set) Token: 0x060015E0 RID: 5600
		public virtual extern int _Replication2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060015E1 RID: 5601
		public virtual extern SQLDMO_OBJECT_TYPE _Replication2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060015E2 RID: 5602
		public virtual extern Properties _Replication2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060015E3 RID: 5603
		public virtual extern Publisher _Replication2_Publisher { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060015E4 RID: 5604
		public virtual extern Subscriber _Replication2_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060015E5 RID: 5605
		public virtual extern Distributor _Replication2_Distributor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060015E6 RID: 5606
		public virtual extern ReplicationDatabases _Replication2_ReplicationDatabases { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060015E7 RID: 5607
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Replication2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x060015E8 RID: 5608
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Replication2_EnumDataSourceNames();

		// Token: 0x060015E9 RID: 5609
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Replication2_Uninstall([In] [Optional] bool bIgnoreDistributor);

		// Token: 0x060015EA RID: 5610
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Replication2_EnumCustomResolvers([MarshalAs(UnmanagedType.BStr)] [In] string Distributor);

		// Token: 0x060015EB RID: 5611
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Replication2_ValidateDataSource([MarshalAs(UnmanagedType.BStr)] [In] string DataSourceName, [MarshalAs(UnmanagedType.BStr)] [In] string Login, [MarshalAs(UnmanagedType.BStr)] [In] string Password, [In] [Optional] SQLDMO_SUBSCRIBER_TYPE SubscriberType);

		// Token: 0x060015EC RID: 5612
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AttachSubscriptionDatabase([MarshalAs(UnmanagedType.BStr)] [In] string szDatabaseName, [MarshalAs(UnmanagedType.BStr)] [In] string szFileName, [In] SQLDMO_SECURITY_TYPE SubscriberSecurityType, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberLogin, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberPassword);

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060015ED RID: 5613
		// (remove) Token: 0x060015EE RID: 5614
		public virtual extern event ReplicationSink_StatusMessageEventHandler StatusMessage;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060015EF RID: 5615
		// (remove) Token: 0x060015F0 RID: 5616
		public virtual extern event ReplicationSink_PercentCompleteEventHandler PercentComplete;
	}
}
