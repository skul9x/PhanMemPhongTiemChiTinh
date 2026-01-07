using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001DF RID: 479
	[Guid("10022216-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DBOption2 : DBOption
	{
		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060028AD RID: 10413
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060028AE RID: 10414
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060028AF RID: 10415
		// (set) Token: 0x060028B0 RID: 10416
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x060028B1 RID: 10417
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x060028B2 RID: 10418
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x060028B3 RID: 10419
		// (set) Token: 0x060028B4 RID: 10420
		[DispId(10)]
		bool SelectIntoBulkCopy { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x060028B5 RID: 10421
		// (set) Token: 0x060028B6 RID: 10422
		[DispId(11)]
		bool DBOUseOnly { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x060028B7 RID: 10423
		// (set) Token: 0x060028B8 RID: 10424
		[DispId(13)]
		bool ReadOnly { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x060028B9 RID: 10425
		// (set) Token: 0x060028BA RID: 10426
		[DispId(14)]
		bool SingleUser { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x060028BB RID: 10427
		// (set) Token: 0x060028BC RID: 10428
		[DispId(15)]
		bool TruncateLogOnCheckpoint { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x060028BD RID: 10429
		// (set) Token: 0x060028BE RID: 10430
		[DispId(17)]
		bool ColumnsNullByDefault { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x060028BF RID: 10431
		// (set) Token: 0x060028C0 RID: 10432
		[DispId(18)]
		bool Offline { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060028C1 RID: 10433
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x060028C2 RID: 10434
		// (set) Token: 0x060028C3 RID: 10435
		[DispId(20)]
		bool RecursiveTriggers { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x060028C4 RID: 10436
		// (set) Token: 0x060028C5 RID: 10437
		[DispId(21)]
		bool AutoShrink { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x060028C6 RID: 10438
		// (set) Token: 0x060028C7 RID: 10439
		[DispId(22)]
		bool CompareNull { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x060028C8 RID: 10440
		// (set) Token: 0x060028C9 RID: 10441
		[DispId(23)]
		bool ContactNull { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x060028CA RID: 10442
		// (set) Token: 0x060028CB RID: 10443
		[DispId(24)]
		bool CursorCloseOnCommit { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x060028CC RID: 10444
		// (set) Token: 0x060028CD RID: 10445
		[DispId(25)]
		bool DefaultCursor { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x060028CE RID: 10446
		// (set) Token: 0x060028CF RID: 10447
		[DispId(26)]
		bool QuoteDelimiter { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x060028D0 RID: 10448
		// (set) Token: 0x060028D1 RID: 10449
		[DispId(27)]
		bool AssignmentDiag { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x060028D2 RID: 10450
		// (set) Token: 0x060028D3 RID: 10451
		[DispId(28)]
		bool TornPageDetection { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x060028D4 RID: 10452
		// (set) Token: 0x060028D5 RID: 10453
		[DispId(29)]
		bool AutoClose { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x060028D6 RID: 10454
		// (set) Token: 0x060028D7 RID: 10455
		[DispId(30)]
		bool AutoCreateStat { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x060028D8 RID: 10456
		// (set) Token: 0x060028D9 RID: 10457
		[DispId(31)]
		bool AutoUpdateStat { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x060028DA RID: 10458
		// (set) Token: 0x060028DB RID: 10459
		[DispId(32)]
		SQLDMO_RECOVERY_TYPE RecoveryModel { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x060028DC RID: 10460
		// (set) Token: 0x060028DD RID: 10461
		[DispId(33)]
		bool DBChaining { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
