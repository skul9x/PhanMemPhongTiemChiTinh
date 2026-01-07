using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200011B RID: 283
	[TypeLibType(2)]
	[Guid("10040200-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class OperatorClass : _Operator, Operator
	{
		// Token: 0x060011B5 RID: 4533
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern OperatorClass();

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x060011B6 RID: 4534
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x060011B7 RID: 4535
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x060011B8 RID: 4536
		// (set) Token: 0x060011B9 RID: 4537
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060011BA RID: 4538
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060011BB RID: 4539
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060011BC RID: 4540
		// (set) Token: 0x060011BD RID: 4541
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060011BE RID: 4542
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x060011BF RID: 4543
		// (set) Token: 0x060011C0 RID: 4544
		[DispId(11)]
		public virtual extern bool Enabled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060011C1 RID: 4545
		// (set) Token: 0x060011C2 RID: 4546
		[DispId(12)]
		public virtual extern string EmailAddress { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x060011C3 RID: 4547
		[DispId(13)]
		public virtual extern DateTime LastEmailDate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060011C4 RID: 4548
		// (set) Token: 0x060011C5 RID: 4549
		[DispId(14)]
		public virtual extern string PagerAddress { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x060011C6 RID: 4550
		[DispId(15)]
		public virtual extern DateTime LastPageDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x060011C7 RID: 4551
		// (set) Token: 0x060011C8 RID: 4552
		[DispId(16)]
		public virtual extern DateTime WeekdayPagerStartTime { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x060011C9 RID: 4553
		// (set) Token: 0x060011CA RID: 4554
		[DispId(17)]
		public virtual extern DateTime WeekdayPagerEndTime { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060011CB RID: 4555
		// (set) Token: 0x060011CC RID: 4556
		[DispId(18)]
		public virtual extern DateTime SaturdayPagerStartTime { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x060011CD RID: 4557
		// (set) Token: 0x060011CE RID: 4558
		[DispId(19)]
		public virtual extern DateTime SaturdayPagerEndTime { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060011CF RID: 4559
		// (set) Token: 0x060011D0 RID: 4560
		[DispId(20)]
		public virtual extern DateTime SundayPagerStartTime { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x060011D1 RID: 4561
		// (set) Token: 0x060011D2 RID: 4562
		[DispId(21)]
		public virtual extern DateTime SundayPagerEndTime { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x060011D3 RID: 4563
		// (set) Token: 0x060011D4 RID: 4564
		[DispId(22)]
		public virtual extern SQLDMO_WEEKDAY_TYPE PagerDays { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x060011D5 RID: 4565
		// (set) Token: 0x060011D6 RID: 4566
		[DispId(23)]
		public virtual extern string Category { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x060011D7 RID: 4567
		// (set) Token: 0x060011D8 RID: 4568
		[DispId(24)]
		public virtual extern string NetSendAddress { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x060011D9 RID: 4569
		[DispId(25)]
		public virtual extern int LastNetSendDate { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x060011DA RID: 4570
		[DispId(26)]
		public virtual extern int LastNetSendTime { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060011DB RID: 4571
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddNotification([MarshalAs(UnmanagedType.BStr)] [In] string AlertName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x060011DC RID: 4572
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateNotification([MarshalAs(UnmanagedType.BStr)] [In] string AlertName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x060011DD RID: 4573
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveNotification([MarshalAs(UnmanagedType.BStr)] [In] string AlertName);

		// Token: 0x060011DE RID: 4574
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumNotifications([In] SQLDMO_NOTIFY_TYPE NotifyMethod, [In] SQLDMO_ENUMNOTIFY_TYPE AlertsToEnum, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertName);

		// Token: 0x060011DF RID: 4575
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName);

		// Token: 0x060011E0 RID: 4576
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060011E1 RID: 4577
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060011E2 RID: 4578
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060011E3 RID: 4579
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x060011E4 RID: 4580
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060011E5 RID: 4581
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumJobNotifications();
	}
}
