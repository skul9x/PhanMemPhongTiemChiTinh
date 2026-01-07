using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000125 RID: 293
	[Guid("10040806-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("JobSteps")]
	[ComImport]
	public interface _Job : _IVSQLDMOStdObject
	{
		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x060012EB RID: 4843
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x060012EC RID: 4844
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x060012ED RID: 4845
		// (set) Token: 0x060012EE RID: 4846
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x060012EF RID: 4847
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060012F0 RID: 4848
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060012F1 RID: 4849
		[DispId(0)]
		[IndexerName("JobSteps")]
		JobSteps JobSteps { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060012F2 RID: 4850
		[DispId(13)]
		string JobID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060012F3 RID: 4851
		[DispId(14)]
		string OriginatingServer { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060012F4 RID: 4852
		// (set) Token: 0x060012F5 RID: 4853
		[DispId(15)]
		string Name { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060012F6 RID: 4854
		// (set) Token: 0x060012F7 RID: 4855
		[DispId(16)]
		bool Enabled { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060012F8 RID: 4856
		// (set) Token: 0x060012F9 RID: 4857
		[DispId(17)]
		int StartStepID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060012FA RID: 4858
		// (set) Token: 0x060012FB RID: 4859
		[DispId(18)]
		string Description { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060012FC RID: 4860
		// (set) Token: 0x060012FD RID: 4861
		[DispId(19)]
		string Category { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060012FE RID: 4862
		// (set) Token: 0x060012FF RID: 4863
		[DispId(20)]
		string Owner { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06001300 RID: 4864
		// (set) Token: 0x06001301 RID: 4865
		[DispId(21)]
		SQLDMO_COMPLETION_TYPE EventlogLevel { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06001302 RID: 4866
		// (set) Token: 0x06001303 RID: 4867
		[DispId(22)]
		SQLDMO_COMPLETION_TYPE EmailLevel { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06001304 RID: 4868
		// (set) Token: 0x06001305 RID: 4869
		[DispId(23)]
		string OperatorToEmail { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06001306 RID: 4870
		[DispId(25)]
		string DateCreated { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06001307 RID: 4871
		[DispId(26)]
		string DateLastModified { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06001308 RID: 4872
		[DispId(27)]
		int LastRunDate { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06001309 RID: 4873
		[DispId(28)]
		int LastRunTime { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x0600130A RID: 4874
		[DispId(29)]
		SQLDMO_JOBOUTCOME_TYPE LastRunOutcome { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x0600130B RID: 4875
		[DispId(30)]
		SQLDMO_JOBEXECUTION_STATUS CurrentRunStatus { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x0600130C RID: 4876
		[DispId(31)]
		string CurrentRunStep { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600130D RID: 4877
		// (set) Token: 0x0600130E RID: 4878
		[DispId(32)]
		SQLDMO_COMPLETION_TYPE NetSendLevel { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x0600130F RID: 4879
		// (set) Token: 0x06001310 RID: 4880
		[DispId(34)]
		SQLDMO_COMPLETION_TYPE DeleteLevel { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06001311 RID: 4881
		[DispId(35)]
		bool HasStep { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06001312 RID: 4882
		[DispId(36)]
		bool HasServer { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06001313 RID: 4883
		[DispId(37)]
		SQLDMO_JOB_TYPE Type { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06001314 RID: 4884
		[DispId(38)]
		JobSchedules JobSchedules { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001315 RID: 4885
		[DispId(39)]
		bool HasSchedule { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001316 RID: 4886
		[DispId(40)]
		int VersionNumber { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001317 RID: 4887
		[DispId(41)]
		int NextRunDate { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001318 RID: 4888
		[DispId(42)]
		int NextRunTime { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001319 RID: 4889
		[DispId(43)]
		int CurrentRunRetryAttempt { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600131A RID: 4890
		[DispId(44)]
		int NextRunScheduleID { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600131B RID: 4891
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600131C RID: 4892
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x0600131D RID: 4893
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x0600131E RID: 4894
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x0600131F RID: 4895
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06001320 RID: 4896
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyToTargetServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x06001321 RID: 4897
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveFromTargetServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x06001322 RID: 4898
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumTargetServers();

		// Token: 0x06001323 RID: 4899
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyToTargetServerGroup([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x06001324 RID: 4900
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumHistory([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobHistoryFilter);

		// Token: 0x06001325 RID: 4901
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PurgeHistory();

		// Token: 0x06001326 RID: 4902
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Invoke();

		// Token: 0x06001327 RID: 4903
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddStepToJob([MarshalAs(UnmanagedType.Interface)] [In] JobStep JobStep);

		// Token: 0x06001328 RID: 4904
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveFromTargetServerGroup([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x06001329 RID: 4905
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAllJobSteps();

		// Token: 0x0600132A RID: 4906
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Val);

		// Token: 0x0600132B RID: 4907
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x0600132C RID: 4908
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAllJobSchedules();

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600132D RID: 4909
		// (set) Token: 0x0600132E RID: 4910
		[DispId(45)]
		SQLDMO_COMPLETION_TYPE PageLevel { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600132F RID: 4911
		// (set) Token: 0x06001330 RID: 4912
		[DispId(46)]
		string OperatorToNetSend { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06001331 RID: 4913
		// (set) Token: 0x06001332 RID: 4914
		[DispId(47)]
		string OperatorToPage { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001333 RID: 4915
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAlerts();

		// Token: 0x06001334 RID: 4916
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
