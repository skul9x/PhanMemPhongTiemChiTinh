using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001FF RID: 511
	[ComSourceInterfaces("SQLDMO.ReplicationSink\0\0")]
	[Guid("100310C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class Replication2Class : _Replication2, Replication2, ReplicationSink_Event, _Replication
	{
		// Token: 0x06002D28 RID: 11560
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Replication2Class();

		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06002D29 RID: 11561
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x06002D2A RID: 11562
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x06002D2B RID: 11563
		// (set) Token: 0x06002D2C RID: 11564
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x06002D2D RID: 11565
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06002D2E RID: 11566
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06002D2F RID: 11567
		[DispId(10)]
		public virtual extern Publisher Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x06002D30 RID: 11568
		[DispId(11)]
		public virtual extern Subscriber Subscriber { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x06002D31 RID: 11569
		[DispId(12)]
		public virtual extern Distributor Distributor { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x06002D32 RID: 11570
		[DispId(50)]
		public virtual extern ReplicationDatabases ReplicationDatabases { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002D33 RID: 11571
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002D34 RID: 11572
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDataSourceNames();

		// Token: 0x06002D35 RID: 11573
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Uninstall([In] [Optional] bool bIgnoreDistributor);

		// Token: 0x06002D36 RID: 11574
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumCustomResolvers([MarshalAs(UnmanagedType.BStr)] [In] string Distributor);

		// Token: 0x06002D37 RID: 11575
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ValidateDataSource([MarshalAs(UnmanagedType.BStr)] [In] string DataSourceName, [MarshalAs(UnmanagedType.BStr)] [In] string Login, [MarshalAs(UnmanagedType.BStr)] [In] string Password, [In] [Optional] SQLDMO_SUBSCRIBER_TYPE SubscriberType);

		// Token: 0x06002D38 RID: 11576
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AttachSubscriptionDatabase([MarshalAs(UnmanagedType.BStr)] [In] string szDatabaseName, [MarshalAs(UnmanagedType.BStr)] [In] string szFileName, [In] SQLDMO_SECURITY_TYPE SubscriberSecurityType, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberLogin, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberPassword);

		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x06002D39 RID: 11577
		public virtual extern Application _Replication_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x06002D3A RID: 11578
		public virtual extern _IVSQLDMOStdObject _Replication_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700168B RID: 5771
		// (get) Token: 0x06002D3B RID: 11579
		// (set) Token: 0x06002D3C RID: 11580
		public virtual extern int _Replication_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x06002D3D RID: 11581
		public virtual extern SQLDMO_OBJECT_TYPE _Replication_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x06002D3E RID: 11582
		public virtual extern Properties _Replication_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x06002D3F RID: 11583
		public virtual extern Publisher _Replication_Publisher { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x06002D40 RID: 11584
		public virtual extern Subscriber _Replication_Subscriber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x06002D41 RID: 11585
		public virtual extern Distributor _Replication_Distributor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x06002D42 RID: 11586
		public virtual extern ReplicationDatabases _Replication_ReplicationDatabases { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002D43 RID: 11587
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Replication_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002D44 RID: 11588
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Replication_EnumDataSourceNames();

		// Token: 0x06002D45 RID: 11589
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Replication_Uninstall([In] [Optional] bool bIgnoreDistributor);

		// Token: 0x06002D46 RID: 11590
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Replication_EnumCustomResolvers([MarshalAs(UnmanagedType.BStr)] [In] string Distributor);

		// Token: 0x06002D47 RID: 11591
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Replication_ValidateDataSource([MarshalAs(UnmanagedType.BStr)] [In] string DataSourceName, [MarshalAs(UnmanagedType.BStr)] [In] string Login, [MarshalAs(UnmanagedType.BStr)] [In] string Password, [In] [Optional] SQLDMO_SUBSCRIBER_TYPE SubscriberType);

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06002D48 RID: 11592
		// (remove) Token: 0x06002D49 RID: 11593
		public virtual extern event ReplicationSink_StatusMessageEventHandler StatusMessage;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06002D4A RID: 11594
		// (remove) Token: 0x06002D4B RID: 11595
		public virtual extern event ReplicationSink_PercentCompleteEventHandler PercentComplete;
	}
}
