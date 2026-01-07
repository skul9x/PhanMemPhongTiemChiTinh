using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000138 RID: 312
	[Guid("10041406-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface JobHistoryFilter : _IVSQLDMOStdObject
	{
		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06001470 RID: 5232
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06001471 RID: 5233
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001472 RID: 5234
		// (set) Token: 0x06001473 RID: 5235
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001474 RID: 5236
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06001475 RID: 5237
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06001476 RID: 5238
		// (set) Token: 0x06001477 RID: 5239
		[DispId(9)]
		string JobName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001478 RID: 5240
		// (set) Token: 0x06001479 RID: 5241
		[DispId(10)]
		int StartRunDate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x0600147A RID: 5242
		// (set) Token: 0x0600147B RID: 5243
		[DispId(12)]
		SQLDMO_JOBOUTCOME_TYPE OutcomeTypes { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x0600147C RID: 5244
		// (set) Token: 0x0600147D RID: 5245
		[DispId(14)]
		int SQLMessageID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x0600147E RID: 5246
		// (set) Token: 0x0600147F RID: 5247
		[DispId(15)]
		int SQLSeverity { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06001480 RID: 5248
		// (set) Token: 0x06001481 RID: 5249
		[DispId(16)]
		int MinimumRunDuration { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06001482 RID: 5250
		// (set) Token: 0x06001483 RID: 5251
		[DispId(17)]
		bool OldestFirst { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06001484 RID: 5252
		// (set) Token: 0x06001485 RID: 5253
		[DispId(18)]
		int EndRunDate { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06001486 RID: 5254
		// (set) Token: 0x06001487 RID: 5255
		[DispId(19)]
		int MinimumRetries { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06001488 RID: 5256
		// (set) Token: 0x06001489 RID: 5257
		[DispId(20)]
		int StartRunTime { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x0600148A RID: 5258
		// (set) Token: 0x0600148B RID: 5259
		[DispId(21)]
		int EndRunTime { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x0600148C RID: 5260
		// (set) Token: 0x0600148D RID: 5261
		[DispId(23)]
		string JobID { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
