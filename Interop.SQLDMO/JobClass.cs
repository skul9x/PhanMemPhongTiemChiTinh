using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000123 RID: 291
	[DefaultMember("JobSteps")]
	[Guid("10040800-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class JobClass : _Job, Job
	{
		// Token: 0x060012A0 RID: 4768
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern JobClass();

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x060012A1 RID: 4769
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x060012A2 RID: 4770
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x060012A3 RID: 4771
		// (set) Token: 0x060012A4 RID: 4772
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x060012A5 RID: 4773
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x060012A6 RID: 4774
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x060012A7 RID: 4775
		[DispId(0)]
		[IndexerName("JobSteps")]
		public virtual extern JobSteps JobSteps { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x060012A8 RID: 4776
		[DispId(13)]
		public virtual extern string JobID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x060012A9 RID: 4777
		[DispId(14)]
		public virtual extern string OriginatingServer { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x060012AA RID: 4778
		// (set) Token: 0x060012AB RID: 4779
		[DispId(15)]
		public virtual extern string Name { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x060012AC RID: 4780
		// (set) Token: 0x060012AD RID: 4781
		[DispId(16)]
		public virtual extern bool Enabled { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x060012AE RID: 4782
		// (set) Token: 0x060012AF RID: 4783
		[DispId(17)]
		public virtual extern int StartStepID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x060012B0 RID: 4784
		// (set) Token: 0x060012B1 RID: 4785
		[DispId(18)]
		public virtual extern string Description { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x060012B2 RID: 4786
		// (set) Token: 0x060012B3 RID: 4787
		[DispId(19)]
		public virtual extern string Category { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x060012B4 RID: 4788
		// (set) Token: 0x060012B5 RID: 4789
		[DispId(20)]
		public virtual extern string Owner { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x060012B6 RID: 4790
		// (set) Token: 0x060012B7 RID: 4791
		[DispId(21)]
		public virtual extern SQLDMO_COMPLETION_TYPE EventlogLevel { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x060012B8 RID: 4792
		// (set) Token: 0x060012B9 RID: 4793
		[DispId(22)]
		public virtual extern SQLDMO_COMPLETION_TYPE EmailLevel { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x060012BA RID: 4794
		// (set) Token: 0x060012BB RID: 4795
		[DispId(23)]
		public virtual extern string OperatorToEmail { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x060012BC RID: 4796
		[DispId(25)]
		public virtual extern string DateCreated { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x060012BD RID: 4797
		[DispId(26)]
		public virtual extern string DateLastModified { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060012BE RID: 4798
		[DispId(27)]
		public virtual extern int LastRunDate { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060012BF RID: 4799
		[DispId(28)]
		public virtual extern int LastRunTime { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060012C0 RID: 4800
		[DispId(29)]
		public virtual extern SQLDMO_JOBOUTCOME_TYPE LastRunOutcome { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x060012C1 RID: 4801
		[DispId(30)]
		public virtual extern SQLDMO_JOBEXECUTION_STATUS CurrentRunStatus { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060012C2 RID: 4802
		[DispId(31)]
		public virtual extern string CurrentRunStep { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060012C3 RID: 4803
		// (set) Token: 0x060012C4 RID: 4804
		[DispId(32)]
		public virtual extern SQLDMO_COMPLETION_TYPE NetSendLevel { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x060012C5 RID: 4805
		// (set) Token: 0x060012C6 RID: 4806
		[DispId(34)]
		public virtual extern SQLDMO_COMPLETION_TYPE DeleteLevel { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x060012C7 RID: 4807
		[DispId(35)]
		public virtual extern bool HasStep { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060012C8 RID: 4808
		[DispId(36)]
		public virtual extern bool HasServer { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060012C9 RID: 4809
		[DispId(37)]
		public virtual extern SQLDMO_JOB_TYPE Type { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060012CA RID: 4810
		[DispId(38)]
		public virtual extern JobSchedules JobSchedules { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x060012CB RID: 4811
		[DispId(39)]
		public virtual extern bool HasSchedule { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x060012CC RID: 4812
		[DispId(40)]
		public virtual extern int VersionNumber { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x060012CD RID: 4813
		[DispId(41)]
		public virtual extern int NextRunDate { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x060012CE RID: 4814
		[DispId(42)]
		public virtual extern int NextRunTime { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x060012CF RID: 4815
		[DispId(43)]
		public virtual extern int CurrentRunRetryAttempt { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x060012D0 RID: 4816
		[DispId(44)]
		public virtual extern int NextRunScheduleID { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060012D1 RID: 4817
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060012D2 RID: 4818
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060012D3 RID: 4819
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060012D4 RID: 4820
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060012D5 RID: 4821
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x060012D6 RID: 4822
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyToTargetServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x060012D7 RID: 4823
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveFromTargetServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x060012D8 RID: 4824
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumTargetServers();

		// Token: 0x060012D9 RID: 4825
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyToTargetServerGroup([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x060012DA RID: 4826
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumHistory([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobHistoryFilter);

		// Token: 0x060012DB RID: 4827
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PurgeHistory();

		// Token: 0x060012DC RID: 4828
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Invoke();

		// Token: 0x060012DD RID: 4829
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddStepToJob([MarshalAs(UnmanagedType.Interface)] [In] JobStep JobStep);

		// Token: 0x060012DE RID: 4830
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveFromTargetServerGroup([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x060012DF RID: 4831
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAllJobSteps();

		// Token: 0x060012E0 RID: 4832
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Start([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Val);

		// Token: 0x060012E1 RID: 4833
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Stop();

		// Token: 0x060012E2 RID: 4834
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAllJobSchedules();

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x060012E3 RID: 4835
		// (set) Token: 0x060012E4 RID: 4836
		[DispId(45)]
		public virtual extern SQLDMO_COMPLETION_TYPE PageLevel { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x060012E5 RID: 4837
		// (set) Token: 0x060012E6 RID: 4838
		[DispId(46)]
		public virtual extern string OperatorToNetSend { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x060012E7 RID: 4839
		// (set) Token: 0x060012E8 RID: 4840
		[DispId(47)]
		public virtual extern string OperatorToPage { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060012E9 RID: 4841
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAlerts();

		// Token: 0x060012EA RID: 4842
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
