using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000127 RID: 295
	[ClassInterface(0)]
	[Guid("10040900-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class JobStepClass : _JobStep, JobStep
	{
		// Token: 0x06001341 RID: 4929
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern JobStepClass();

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06001342 RID: 4930
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06001343 RID: 4931
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06001344 RID: 4932
		// (set) Token: 0x06001345 RID: 4933
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06001346 RID: 4934
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06001347 RID: 4935
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06001348 RID: 4936
		// (set) Token: 0x06001349 RID: 4937
		[DispId(13)]
		public virtual extern int StepID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x0600134A RID: 4938
		// (set) Token: 0x0600134B RID: 4939
		[DispId(14)]
		public virtual extern string Name { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x0600134C RID: 4940
		// (set) Token: 0x0600134D RID: 4941
		[DispId(15)]
		public virtual extern string SubSystem { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x0600134E RID: 4942
		// (set) Token: 0x0600134F RID: 4943
		[DispId(16)]
		public virtual extern string Command { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06001350 RID: 4944
		// (set) Token: 0x06001351 RID: 4945
		[DispId(17)]
		public virtual extern int Flags { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06001352 RID: 4946
		// (set) Token: 0x06001353 RID: 4947
		[DispId(18)]
		public virtual extern string AdditionalParameters { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06001354 RID: 4948
		// (set) Token: 0x06001355 RID: 4949
		[DispId(19)]
		public virtual extern int CmdExecSuccessCode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06001356 RID: 4950
		// (set) Token: 0x06001357 RID: 4951
		[DispId(21)]
		public virtual extern SQLDMO_JOBSTEPACTION_TYPE OnSuccessAction { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06001358 RID: 4952
		// (set) Token: 0x06001359 RID: 4953
		[DispId(22)]
		public virtual extern int OnSuccessStep { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x0600135A RID: 4954
		// (set) Token: 0x0600135B RID: 4955
		[DispId(23)]
		public virtual extern SQLDMO_JOBSTEPACTION_TYPE OnFailAction { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x0600135C RID: 4956
		// (set) Token: 0x0600135D RID: 4957
		[DispId(24)]
		public virtual extern int OnFailStep { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x0600135E RID: 4958
		// (set) Token: 0x0600135F RID: 4959
		[DispId(25)]
		public virtual extern string Server { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06001360 RID: 4960
		// (set) Token: 0x06001361 RID: 4961
		[DispId(26)]
		public virtual extern string DatabaseName { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06001362 RID: 4962
		// (set) Token: 0x06001363 RID: 4963
		[DispId(27)]
		public virtual extern string DatabaseUserName { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06001364 RID: 4964
		// (set) Token: 0x06001365 RID: 4965
		[DispId(28)]
		public virtual extern int RetryAttempts { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06001366 RID: 4966
		// (set) Token: 0x06001367 RID: 4967
		[DispId(29)]
		public virtual extern int RetryInterval { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06001368 RID: 4968
		// (set) Token: 0x06001369 RID: 4969
		[DispId(30)]
		public virtual extern SQLDMO_RUNPRIORITY_TYPE OSRunPriority { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x0600136A RID: 4970
		[DispId(31)]
		public virtual extern SQLDMO_JOBOUTCOME_TYPE LastRunOutcome { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x0600136B RID: 4971
		[DispId(32)]
		public virtual extern int LastRunDuration { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x0600136C RID: 4972
		[DispId(33)]
		public virtual extern int LastRunRetries { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x0600136D RID: 4973
		[DispId(34)]
		public virtual extern int LastRunDate { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x0600136E RID: 4974
		[DispId(35)]
		public virtual extern int LastRunTime { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x0600136F RID: 4975
		// (set) Token: 0x06001370 RID: 4976
		[DispId(36)]
		public virtual extern string OutputFileName { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001371 RID: 4977
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001372 RID: 4978
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001373 RID: 4979
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001374 RID: 4980
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001375 RID: 4981
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();
	}
}
