using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000129 RID: 297
	[TypeLibType(4288)]
	[Guid("10040906-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _JobStep : _IVSQLDMOStdObject
	{
		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06001376 RID: 4982
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06001377 RID: 4983
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06001378 RID: 4984
		// (set) Token: 0x06001379 RID: 4985
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x0600137A RID: 4986
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x0600137B RID: 4987
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x0600137C RID: 4988
		// (set) Token: 0x0600137D RID: 4989
		[DispId(13)]
		int StepID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x0600137E RID: 4990
		// (set) Token: 0x0600137F RID: 4991
		[DispId(14)]
		string Name { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06001380 RID: 4992
		// (set) Token: 0x06001381 RID: 4993
		[DispId(15)]
		string SubSystem { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06001382 RID: 4994
		// (set) Token: 0x06001383 RID: 4995
		[DispId(16)]
		string Command { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06001384 RID: 4996
		// (set) Token: 0x06001385 RID: 4997
		[DispId(17)]
		int Flags { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06001386 RID: 4998
		// (set) Token: 0x06001387 RID: 4999
		[DispId(18)]
		string AdditionalParameters { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001388 RID: 5000
		// (set) Token: 0x06001389 RID: 5001
		[DispId(19)]
		int CmdExecSuccessCode { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x0600138A RID: 5002
		// (set) Token: 0x0600138B RID: 5003
		[DispId(21)]
		SQLDMO_JOBSTEPACTION_TYPE OnSuccessAction { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x0600138C RID: 5004
		// (set) Token: 0x0600138D RID: 5005
		[DispId(22)]
		int OnSuccessStep { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600138E RID: 5006
		// (set) Token: 0x0600138F RID: 5007
		[DispId(23)]
		SQLDMO_JOBSTEPACTION_TYPE OnFailAction { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06001390 RID: 5008
		// (set) Token: 0x06001391 RID: 5009
		[DispId(24)]
		int OnFailStep { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001392 RID: 5010
		// (set) Token: 0x06001393 RID: 5011
		[DispId(25)]
		string Server { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06001394 RID: 5012
		// (set) Token: 0x06001395 RID: 5013
		[DispId(26)]
		string DatabaseName { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001396 RID: 5014
		// (set) Token: 0x06001397 RID: 5015
		[DispId(27)]
		string DatabaseUserName { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06001398 RID: 5016
		// (set) Token: 0x06001399 RID: 5017
		[DispId(28)]
		int RetryAttempts { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x0600139A RID: 5018
		// (set) Token: 0x0600139B RID: 5019
		[DispId(29)]
		int RetryInterval { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x0600139C RID: 5020
		// (set) Token: 0x0600139D RID: 5021
		[DispId(30)]
		SQLDMO_RUNPRIORITY_TYPE OSRunPriority { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x0600139E RID: 5022
		[DispId(31)]
		SQLDMO_JOBOUTCOME_TYPE LastRunOutcome { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x0600139F RID: 5023
		[DispId(32)]
		int LastRunDuration { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x060013A0 RID: 5024
		[DispId(33)]
		int LastRunRetries { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x060013A1 RID: 5025
		[DispId(34)]
		int LastRunDate { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x060013A2 RID: 5026
		[DispId(35)]
		int LastRunTime { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x060013A3 RID: 5027
		// (set) Token: 0x060013A4 RID: 5028
		[DispId(36)]
		string OutputFileName { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060013A5 RID: 5029
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060013A6 RID: 5030
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060013A7 RID: 5031
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060013A8 RID: 5032
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x060013A9 RID: 5033
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
