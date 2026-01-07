using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001A7 RID: 423
	[Guid("10031016-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Replication2 : _Replication
	{
		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06002117 RID: 8471
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06002118 RID: 8472
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06002119 RID: 8473
		// (set) Token: 0x0600211A RID: 8474
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x0600211B RID: 8475
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x0600211C RID: 8476
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x0600211D RID: 8477
		[DispId(10)]
		Publisher Publisher { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x0600211E RID: 8478
		[DispId(11)]
		Subscriber Subscriber { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x0600211F RID: 8479
		[DispId(12)]
		Distributor Distributor { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06002120 RID: 8480
		[DispId(50)]
		ReplicationDatabases ReplicationDatabases { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002121 RID: 8481
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002122 RID: 8482
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDataSourceNames();

		// Token: 0x06002123 RID: 8483
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Uninstall([In] [Optional] bool bIgnoreDistributor);

		// Token: 0x06002124 RID: 8484
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumCustomResolvers([MarshalAs(UnmanagedType.BStr)] [In] string Distributor);

		// Token: 0x06002125 RID: 8485
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ValidateDataSource([MarshalAs(UnmanagedType.BStr)] [In] string DataSourceName, [MarshalAs(UnmanagedType.BStr)] [In] string Login, [MarshalAs(UnmanagedType.BStr)] [In] string Password, [In] [Optional] SQLDMO_SUBSCRIBER_TYPE SubscriberType);

		// Token: 0x06002126 RID: 8486
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AttachSubscriptionDatabase([MarshalAs(UnmanagedType.BStr)] [In] string szDatabaseName, [MarshalAs(UnmanagedType.BStr)] [In] string szFileName, [In] SQLDMO_SECURITY_TYPE SubscriberSecurityType, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberLogin, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberPassword);
	}
}
