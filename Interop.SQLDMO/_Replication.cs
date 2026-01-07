using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200014D RID: 333
	[TypeLibType(4288)]
	[Guid("10031006-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Replication : _IVSQLDMOStdObject
	{
		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060015F9 RID: 5625
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060015FA RID: 5626
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060015FB RID: 5627
		// (set) Token: 0x060015FC RID: 5628
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060015FD RID: 5629
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060015FE RID: 5630
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060015FF RID: 5631
		[DispId(10)]
		Publisher Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001600 RID: 5632
		[DispId(11)]
		Subscriber Subscriber { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001601 RID: 5633
		[DispId(12)]
		Distributor Distributor { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001602 RID: 5634
		[DispId(50)]
		ReplicationDatabases ReplicationDatabases { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001603 RID: 5635
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001604 RID: 5636
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDataSourceNames();

		// Token: 0x06001605 RID: 5637
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Uninstall([In] [Optional] bool bIgnoreDistributor);

		// Token: 0x06001606 RID: 5638
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumCustomResolvers([MarshalAs(UnmanagedType.BStr)] [In] string Distributor);

		// Token: 0x06001607 RID: 5639
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ValidateDataSource([MarshalAs(UnmanagedType.BStr)] [In] string DataSourceName, [MarshalAs(UnmanagedType.BStr)] [In] string Login, [MarshalAs(UnmanagedType.BStr)] [In] string Password, [In] [Optional] SQLDMO_SUBSCRIBER_TYPE SubscriberType);
	}
}
