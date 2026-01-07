using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200011F RID: 287
	[ClassInterface(0)]
	[Guid("10040600-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class AlertClass : _Alert, Alert
	{
		// Token: 0x06001223 RID: 4643
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern AlertClass();

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001224 RID: 4644
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06001225 RID: 4645
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06001226 RID: 4646
		// (set) Token: 0x06001227 RID: 4647
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06001228 RID: 4648
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06001229 RID: 4649
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x0600122A RID: 4650
		// (set) Token: 0x0600122B RID: 4651
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x0600122C RID: 4652
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x0600122D RID: 4653
		[DispId(11)]
		public virtual extern string EventSource { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x0600122E RID: 4654
		[DispId(12)]
		public virtual extern int EventCategoryID { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x0600122F RID: 4655
		[DispId(13)]
		public virtual extern int EventID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001230 RID: 4656
		// (set) Token: 0x06001231 RID: 4657
		[DispId(14)]
		public virtual extern int MessageID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001232 RID: 4658
		// (set) Token: 0x06001233 RID: 4659
		[DispId(15)]
		public virtual extern int Severity { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06001234 RID: 4660
		// (set) Token: 0x06001235 RID: 4661
		[DispId(16)]
		public virtual extern bool Enabled { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06001236 RID: 4662
		// (set) Token: 0x06001237 RID: 4663
		[DispId(17)]
		public virtual extern int DelayBetweenResponses { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06001238 RID: 4664
		// (set) Token: 0x06001239 RID: 4665
		[DispId(18)]
		public virtual extern DateTime LastOccurrenceDate { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x0600123A RID: 4666
		// (set) Token: 0x0600123B RID: 4667
		[DispId(19)]
		public virtual extern DateTime LastResponseDate { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x0600123C RID: 4668
		// (set) Token: 0x0600123D RID: 4669
		[DispId(20)]
		public virtual extern string NotificationMessage { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x0600123E RID: 4670
		// (set) Token: 0x0600123F RID: 4671
		[DispId(21)]
		public virtual extern SQLDMO_NOTIFY_TYPE IncludeEventDescription { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001240 RID: 4672
		// (set) Token: 0x06001241 RID: 4673
		[DispId(22)]
		public virtual extern string DatabaseName { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001242 RID: 4674
		// (set) Token: 0x06001243 RID: 4675
		[DispId(23)]
		public virtual extern string EventDescriptionKeyword { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001244 RID: 4676
		[DispId(24)]
		public virtual extern int OccurrenceCount { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001245 RID: 4677
		[DispId(25)]
		public virtual extern DateTime CountResetDate { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001246 RID: 4678
		[DispId(26)]
		public virtual extern string JobName { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001247 RID: 4679
		[DispId(27)]
		public virtual extern int HasNotification { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001248 RID: 4680
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddNotification([MarshalAs(UnmanagedType.BStr)] [In] string OperatorName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x06001249 RID: 4681
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateNotification([MarshalAs(UnmanagedType.BStr)] [In] string OperatorName, [In] SQLDMO_NOTIFY_TYPE NotifyMethod);

		// Token: 0x0600124A RID: 4682
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveNotification([MarshalAs(UnmanagedType.BStr)] [In] string OperatorName);

		// Token: 0x0600124B RID: 4683
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumNotifications([In] SQLDMO_NOTIFY_TYPE NotifyMethod, [In] SQLDMO_ENUMNOTIFY_TYPE OperatorsToEnum, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OperatorName);

		// Token: 0x0600124C RID: 4684
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600124D RID: 4685
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x0600124E RID: 4686
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x0600124F RID: 4687
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001250 RID: 4688
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001251 RID: 4689
		// (set) Token: 0x06001252 RID: 4690
		[DispId(29)]
		public virtual extern bool RaiseSNMPTrap { [DispId(29)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001253 RID: 4691
		// (set) Token: 0x06001254 RID: 4692
		[DispId(30)]
		public virtual extern string PerformanceCondition { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001255 RID: 4693
		// (set) Token: 0x06001256 RID: 4694
		[DispId(31)]
		public virtual extern string JobID { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001257 RID: 4695
		// (set) Token: 0x06001258 RID: 4696
		[DispId(32)]
		public virtual extern string Category { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001259 RID: 4697
		[DispId(33)]
		public virtual extern SQLDMO_ALERT_TYPE Type { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600125A RID: 4698
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetOccurrenceCount();

		// Token: 0x0600125B RID: 4699
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
