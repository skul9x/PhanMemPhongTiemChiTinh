using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200011D RID: 285
	[Guid("10040206-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Operator : _IVSQLDMOStdObject
	{
		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060011E6 RID: 4582
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060011E7 RID: 4583
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x060011E8 RID: 4584
		// (set) Token: 0x060011E9 RID: 4585
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x060011EA RID: 4586
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x060011EB RID: 4587
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x060011EC RID: 4588
		// (set) Token: 0x060011ED RID: 4589
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060011EE RID: 4590
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060011EF RID: 4591
		// (set) Token: 0x060011F0 RID: 4592
		[DispId(11)]
		bool Enabled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060011F1 RID: 4593
		// (set) Token: 0x060011F2 RID: 4594
		[DispId(12)]
		string EmailAddress { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x060011F3 RID: 4595
		[DispId(13)]
		DateTime LastEmailDate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x060011F4 RID: 4596
		// (set) Token: 0x060011F5 RID: 4597
		[DispId(14)]
		string PagerAddress { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060011F6 RID: 4598
		[DispId(15)]
		DateTime LastPageDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060011F7 RID: 4599
		// (set) Token: 0x060011F8 RID: 4600
		[DispId(16)]
		DateTime WeekdayPagerStartTime { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060011F9 RID: 4601
		// (set) Token: 0x060011FA RID: 4602
		[DispId(17)]
		DateTime WeekdayPagerEndTime { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060011FB RID: 4603
		// (set) Token: 0x060011FC RID: 4604
		[DispId(18)]
		DateTime SaturdayPagerStartTime { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060011FD RID: 4605
		// (set) Token: 0x060011FE RID: 4606
		[DispId(19)]
		DateTime SaturdayPagerEndTime { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060011FF RID: 4607
		// (set) Token: 0x06001200 RID: 4608
		[DispId(20)]
		DateTime SundayPagerStartTime { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001201 RID: 4609
		// (set) Token: 0x06001202 RID: 4610
		[DispId(21)]
		DateTime SundayPagerEndTime { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06001203 RID: 4611
		// (set) Token: 0x06001204 RID: 4612
		[DispId(22)]
		SQLDMO_WEEKDAY_TYPE PagerDays { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06001205 RID: 4613
		// (set) Token: 0x06001206 RID: 4614
		[DispId(23)]
		string Category { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06001207 RID: 4615
		// (set) Token: 0x06001208 RID: 4616
		[DispId(24)]
		string NetSendAddress { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001209 RID: 4617
		[DispId(25)]
		int LastNetSendDate { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x0600120A RID: 4618
		[DispId(26)]
		int LastNetSendTime { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600120B RID: 4619
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNotification([MarshalAs(UnmanagedType.BStr)] [In] string AlertName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x0600120C RID: 4620
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateNotification([MarshalAs(UnmanagedType.BStr)] [In] string AlertName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x0600120D RID: 4621
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNotification([MarshalAs(UnmanagedType.BStr)] [In] string AlertName);

		// Token: 0x0600120E RID: 4622
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumNotifications([In] SQLDMO_NOTIFY_TYPE NotifyMethod, [In] SQLDMO_ENUMNOTIFY_TYPE AlertsToEnum, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertName);

		// Token: 0x0600120F RID: 4623
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewName);

		// Token: 0x06001210 RID: 4624
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001211 RID: 4625
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001212 RID: 4626
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001213 RID: 4627
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06001214 RID: 4628
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06001215 RID: 4629
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumJobNotifications();
	}
}
