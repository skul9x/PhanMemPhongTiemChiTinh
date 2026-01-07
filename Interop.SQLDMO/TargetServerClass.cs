using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000130 RID: 304
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10041000-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class TargetServerClass : _TargetServer, TargetServer
	{
		// Token: 0x06001404 RID: 5124
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TargetServerClass();

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06001405 RID: 5125
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06001406 RID: 5126
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06001407 RID: 5127
		// (set) Token: 0x06001408 RID: 5128
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001409 RID: 5129
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x0600140A RID: 5130
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x0600140B RID: 5131
		[DispId(10)]
		public virtual extern int ServerID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x0600140C RID: 5132
		[DispId(11)]
		public virtual extern string ServerName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x0600140D RID: 5133
		[DispId(12)]
		public virtual extern string EnlistDate { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x0600140E RID: 5134
		[DispId(13)]
		public virtual extern string LastPollDate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600140F RID: 5135
		[DispId(14)]
		public virtual extern int Status { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06001410 RID: 5136
		// (set) Token: 0x06001411 RID: 5137
		[DispId(15)]
		public virtual extern string Location { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06001412 RID: 5138
		[DispId(16)]
		public virtual extern int TimeZoneAdjustment { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06001413 RID: 5139
		[DispId(17)]
		public virtual extern int PendingInstructions { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06001414 RID: 5140
		[DispId(18)]
		public virtual extern string LocalTime { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06001415 RID: 5141
		[DispId(19)]
		public virtual extern int PollingInterval { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001416 RID: 5142
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();
	}
}
