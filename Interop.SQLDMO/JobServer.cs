using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000118 RID: 280
	[TypeLibType(4288)]
	[Guid("10040406-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface JobServer : _IVSQLDMOStdObject
	{
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001162 RID: 4450
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001163 RID: 4451
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001164 RID: 4452
		// (set) Token: 0x06001165 RID: 4453
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001166 RID: 4454
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001167 RID: 4455
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001168 RID: 4456
		[DispId(11)]
		SQLDMO_SVCSTATUS_TYPE Status { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001169 RID: 4457
		// (set) Token: 0x0600116A RID: 4458
		[DispId(12)]
		bool AutoStart { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x0600116B RID: 4459
		[DispId(14)]
		AlertSystem AlertSystem { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x0600116C RID: 4460
		[DispId(19)]
		Operators Operators { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x0600116D RID: 4461
		[DispId(20)]
		Alerts Alerts { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x0600116E RID: 4462
		[DispId(21)]
		Jobs Jobs { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600116F RID: 4463
		[DispId(22)]
		TargetServers TargetServers { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001170 RID: 4464
		[DispId(23)]
		TargetServerGroups TargetServerGroups { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001171 RID: 4465
		[DispId(24)]
		JobFilter JobFilter { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001172 RID: 4466
		[DispId(25)]
		JobHistoryFilter JobHistoryFilter { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001173 RID: 4467
		[DispId(28)]
		JobCategories JobCategories { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001174 RID: 4468
		[DispId(29)]
		string MSXServerName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001175 RID: 4469
		[DispId(30)]
		SQLDMO_JOBSERVER_TYPE Type { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001176 RID: 4470
		[DispId(31)]
		string StartupAccount { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001177 RID: 4471
		[DispId(32)]
		AlertCategories AlertCategories { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001178 RID: 4472
		[DispId(33)]
		OperatorCategories OperatorCategories { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001179 RID: 4473
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x0600117A RID: 4474
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start();

		// Token: 0x0600117B RID: 4475
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSubSystems();

		// Token: 0x0600117C RID: 4476
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReAssignJobsByLogin([MarshalAs(UnmanagedType.BStr)] [In] string OldLogin, [MarshalAs(UnmanagedType.BStr)] [In] string NewLogin);

		// Token: 0x0600117D RID: 4477
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveJobsByLogin([MarshalAs(UnmanagedType.BStr)] [In] string Login);

		// Token: 0x0600117E RID: 4478
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600117F RID: 4479
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001180 RID: 4480
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001181 RID: 4481
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001182 RID: 4482
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobHistory([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobHistoryFilter);

		// Token: 0x06001183 RID: 4483
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PurgeJobHistory([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobHistoryFilter);

		// Token: 0x06001184 RID: 4484
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object JobFilter);

		// Token: 0x06001185 RID: 4485
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveJobsByServer([MarshalAs(UnmanagedType.BStr)] [In] string Login);

		// Token: 0x06001186 RID: 4486
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MSXEnlist([MarshalAs(UnmanagedType.BStr)] [In] string TSXServerName, [MarshalAs(UnmanagedType.BStr)] [In] string Location);

		// Token: 0x06001187 RID: 4487
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MSXDefect();

		// Token: 0x06001188 RID: 4488
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveJobByID([MarshalAs(UnmanagedType.BStr)] [In] string JobID);

		// Token: 0x06001189 RID: 4489
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void StartMonitor([MarshalAs(UnmanagedType.BStr)] [In] string NetSendAddress, [In] int RestartAttempts);

		// Token: 0x0600118A RID: 4490
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void StopMonitor();

		// Token: 0x0600118B RID: 4491
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Job GetJobByID([MarshalAs(UnmanagedType.BStr)] [In] string JobID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Flag);
	}
}
