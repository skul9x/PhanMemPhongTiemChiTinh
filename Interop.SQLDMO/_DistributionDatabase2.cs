using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000170 RID: 368
	[Guid("10031316-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _DistributionDatabase2 : _DistributionDatabase
	{
		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06001929 RID: 6441
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x0600192A RID: 6442
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x0600192B RID: 6443
		// (set) Token: 0x0600192C RID: 6444
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x0600192D RID: 6445
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x0600192E RID: 6446
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x0600192F RID: 6447
		// (set) Token: 0x06001930 RID: 6448
		[DispId(10)]
		string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06001931 RID: 6449
		// (set) Token: 0x06001932 RID: 6450
		[DispId(14)]
		int MinDistributionRetention { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06001933 RID: 6451
		// (set) Token: 0x06001934 RID: 6452
		[DispId(15)]
		int MaxDistributionRetention { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06001935 RID: 6453
		// (set) Token: 0x06001936 RID: 6454
		[DispId(16)]
		int HistoryRetention { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06001937 RID: 6455
		[DispId(17)]
		string HistoryCleanupTaskName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06001938 RID: 6456
		[DispId(18)]
		string DistributionCleanupTaskName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06001939 RID: 6457
		[DispId(20)]
		SQLDMO_TASKSTATUS_TYPE AgentsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x0600193A RID: 6458
		// (set) Token: 0x0600193B RID: 6459
		[DispId(21)]
		string DataFolder { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x0600193C RID: 6460
		// (set) Token: 0x0600193D RID: 6461
		[DispId(22)]
		string DataFile { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x0600193E RID: 6462
		// (set) Token: 0x0600193F RID: 6463
		[DispId(23)]
		int DataFileSize { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06001940 RID: 6464
		// (set) Token: 0x06001941 RID: 6465
		[DispId(24)]
		string LogFolder { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06001942 RID: 6466
		// (set) Token: 0x06001943 RID: 6467
		[DispId(25)]
		string LogFile { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06001944 RID: 6468
		// (set) Token: 0x06001945 RID: 6469
		[DispId(26)]
		int LogFileSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8A RID: 3210
		// (set) Token: 0x06001946 RID: 6470
		[DispId(27)]
		SQLDMO_SECURITY_TYPE SecurityMode { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8B RID: 3211
		// (set) Token: 0x06001947 RID: 6471
		[DispId(28)]
		string StandardLogin { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C8C RID: 3212
		// (set) Token: 0x06001948 RID: 6472
		[DispId(29)]
		string StandardPassword { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001949 RID: 6473
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600194A RID: 6474
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600194B RID: 6475
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x0600194C RID: 6476
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x0600194D RID: 6477
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x0600194E RID: 6478
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x0600194F RID: 6479
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumQueueReaderAgentSessions([In] int lPublicationID, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x06001950 RID: 6480
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumQueueReaderAgentSessionDetails([In] int lPublicationID, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x06001951 RID: 6481
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAgentErrorRecords([In] int ErrorID);
	}
}
