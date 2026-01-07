using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000221 RID: 545
	[TypeLibType(4288)]
	[Guid("10040416-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface JobServer2 : JobServer
	{
		// Token: 0x17001927 RID: 6439
		// (get) Token: 0x06003272 RID: 12914
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001928 RID: 6440
		// (get) Token: 0x06003273 RID: 12915
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001929 RID: 6441
		// (get) Token: 0x06003274 RID: 12916
		// (set) Token: 0x06003275 RID: 12917
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700192A RID: 6442
		// (get) Token: 0x06003276 RID: 12918
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700192B RID: 6443
		// (get) Token: 0x06003277 RID: 12919
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700192C RID: 6444
		// (get) Token: 0x06003278 RID: 12920
		[DispId(11)]
		SQLDMO_SVCSTATUS_TYPE Status { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700192D RID: 6445
		// (get) Token: 0x06003279 RID: 12921
		// (set) Token: 0x0600327A RID: 12922
		[DispId(12)]
		bool AutoStart { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700192E RID: 6446
		// (get) Token: 0x0600327B RID: 12923
		[DispId(14)]
		AlertSystem AlertSystem { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700192F RID: 6447
		// (get) Token: 0x0600327C RID: 12924
		[DispId(19)]
		Operators Operators { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001930 RID: 6448
		// (get) Token: 0x0600327D RID: 12925
		[DispId(20)]
		Alerts Alerts { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001931 RID: 6449
		// (get) Token: 0x0600327E RID: 12926
		[DispId(21)]
		Jobs Jobs { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001932 RID: 6450
		// (get) Token: 0x0600327F RID: 12927
		[DispId(22)]
		TargetServers TargetServers { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001933 RID: 6451
		// (get) Token: 0x06003280 RID: 12928
		[DispId(23)]
		TargetServerGroups TargetServerGroups { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001934 RID: 6452
		// (get) Token: 0x06003281 RID: 12929
		[DispId(24)]
		JobFilter JobFilter { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001935 RID: 6453
		// (get) Token: 0x06003282 RID: 12930
		[DispId(25)]
		JobHistoryFilter JobHistoryFilter { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001936 RID: 6454
		// (get) Token: 0x06003283 RID: 12931
		[DispId(28)]
		JobCategories JobCategories { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001937 RID: 6455
		// (get) Token: 0x06003284 RID: 12932
		[DispId(29)]
		string MSXServerName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x06003285 RID: 12933
		[DispId(30)]
		SQLDMO_JOBSERVER_TYPE Type { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x06003286 RID: 12934
		[DispId(31)]
		string StartupAccount { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x06003287 RID: 12935
		[DispId(32)]
		AlertCategories AlertCategories { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700193B RID: 6459
		// (get) Token: 0x06003288 RID: 12936
		[DispId(33)]
		OperatorCategories OperatorCategories { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003289 RID: 12937
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x0600328A RID: 12938
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start();

		// Token: 0x0600328B RID: 12939
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSubSystems();

		// Token: 0x0600328C RID: 12940
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReAssignJobsByLogin([MarshalAs(UnmanagedType.BStr)] [In] string OldLogin, [MarshalAs(UnmanagedType.BStr)] [In] string NewLogin);

		// Token: 0x0600328D RID: 12941
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveJobsByLogin([MarshalAs(UnmanagedType.BStr)] [In] string Login);

		// Token: 0x0600328E RID: 12942
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600328F RID: 12943
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06003290 RID: 12944
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06003291 RID: 12945
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06003292 RID: 12946
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobHistory([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobHistoryFilter);

		// Token: 0x06003293 RID: 12947
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PurgeJobHistory([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobHistoryFilter);

		// Token: 0x06003294 RID: 12948
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobFilter);

		// Token: 0x06003295 RID: 12949
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveJobsByServer([MarshalAs(UnmanagedType.BStr)] [In] string Login);

		// Token: 0x06003296 RID: 12950
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MSXEnlist([MarshalAs(UnmanagedType.BStr)] [In] string TSXServerName, [MarshalAs(UnmanagedType.BStr)] [In] string Location);

		// Token: 0x06003297 RID: 12951
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MSXDefect();

		// Token: 0x06003298 RID: 12952
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveJobByID([MarshalAs(UnmanagedType.BStr)] [In] string JobID);

		// Token: 0x06003299 RID: 12953
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void StartMonitor([MarshalAs(UnmanagedType.BStr)] [In] string NetSendAddress, [In] int RestartAttempts);

		// Token: 0x0600329A RID: 12954
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void StopMonitor();

		// Token: 0x0600329B RID: 12955
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Job GetJobByID([MarshalAs(UnmanagedType.BStr)] [In] string JobID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Flag);

		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x0600329C RID: 12956
		[DispId(34)]
		string ServiceName { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
