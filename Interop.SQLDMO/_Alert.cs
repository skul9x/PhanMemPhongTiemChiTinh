using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000121 RID: 289
	[Guid("10040606-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Alert : _IVSQLDMOStdObject
	{
		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x0600125C RID: 4700
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x0600125D RID: 4701
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x0600125E RID: 4702
		// (set) Token: 0x0600125F RID: 4703
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001260 RID: 4704
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001261 RID: 4705
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001262 RID: 4706
		// (set) Token: 0x06001263 RID: 4707
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001264 RID: 4708
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001265 RID: 4709
		[DispId(11)]
		string EventSource { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001266 RID: 4710
		[DispId(12)]
		int EventCategoryID { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06001267 RID: 4711
		[DispId(13)]
		int EventID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001268 RID: 4712
		// (set) Token: 0x06001269 RID: 4713
		[DispId(14)]
		int MessageID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x0600126A RID: 4714
		// (set) Token: 0x0600126B RID: 4715
		[DispId(15)]
		int Severity { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x0600126C RID: 4716
		// (set) Token: 0x0600126D RID: 4717
		[DispId(16)]
		bool Enabled { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x0600126E RID: 4718
		// (set) Token: 0x0600126F RID: 4719
		[DispId(17)]
		int DelayBetweenResponses { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001270 RID: 4720
		// (set) Token: 0x06001271 RID: 4721
		[DispId(18)]
		DateTime LastOccurrenceDate { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001272 RID: 4722
		// (set) Token: 0x06001273 RID: 4723
		[DispId(19)]
		DateTime LastResponseDate { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001274 RID: 4724
		// (set) Token: 0x06001275 RID: 4725
		[DispId(20)]
		string NotificationMessage { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001276 RID: 4726
		// (set) Token: 0x06001277 RID: 4727
		[DispId(21)]
		SQLDMO_NOTIFY_TYPE IncludeEventDescription { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001278 RID: 4728
		// (set) Token: 0x06001279 RID: 4729
		[DispId(22)]
		string DatabaseName { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x0600127A RID: 4730
		// (set) Token: 0x0600127B RID: 4731
		[DispId(23)]
		string EventDescriptionKeyword { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x0600127C RID: 4732
		[DispId(24)]
		int OccurrenceCount { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x0600127D RID: 4733
		[DispId(25)]
		DateTime CountResetDate { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600127E RID: 4734
		[DispId(26)]
		string JobName { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x0600127F RID: 4735
		[DispId(27)]
		int HasNotification { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001280 RID: 4736
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNotification([MarshalAs(UnmanagedType.BStr)] [In] string OperatorName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x06001281 RID: 4737
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateNotification([MarshalAs(UnmanagedType.BStr)] [In] string OperatorName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x06001282 RID: 4738
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNotification([MarshalAs(UnmanagedType.BStr)] [In] string OperatorName);

		// Token: 0x06001283 RID: 4739
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumNotifications([In] SQLDMO_NOTIFY_TYPE NotifyMethod, [In] SQLDMO_ENUMNOTIFY_TYPE OperatorsToEnum, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OperatorName);

		// Token: 0x06001284 RID: 4740
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001285 RID: 4741
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001286 RID: 4742
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001287 RID: 4743
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001288 RID: 4744
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06001289 RID: 4745
		// (set) Token: 0x0600128A RID: 4746
		[DispId(29)]
		bool RaiseSNMPTrap { [TypeLibFunc(64)] [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x0600128B RID: 4747
		// (set) Token: 0x0600128C RID: 4748
		[DispId(30)]
		string PerformanceCondition { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x0600128D RID: 4749
		// (set) Token: 0x0600128E RID: 4750
		[DispId(31)]
		string JobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x0600128F RID: 4751
		// (set) Token: 0x06001290 RID: 4752
		[DispId(32)]
		string Category { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001291 RID: 4753
		[DispId(33)]
		SQLDMO_ALERT_TYPE Type { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001292 RID: 4754
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetOccurrenceCount();

		// Token: 0x06001293 RID: 4755
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
