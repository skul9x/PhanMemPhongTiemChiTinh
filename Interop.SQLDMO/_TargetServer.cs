using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000132 RID: 306
	[TypeLibType(4288)]
	[Guid("10041006-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _TargetServer : _IVSQLDMOStdObject
	{
		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001417 RID: 5143
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06001418 RID: 5144
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001419 RID: 5145
		// (set) Token: 0x0600141A RID: 5146
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x0600141B RID: 5147
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600141C RID: 5148
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x0600141D RID: 5149
		[DispId(10)]
		int ServerID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600141E RID: 5150
		[DispId(11)]
		string ServerName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600141F RID: 5151
		[DispId(12)]
		string EnlistDate { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001420 RID: 5152
		[DispId(13)]
		string LastPollDate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001421 RID: 5153
		[DispId(14)]
		int Status { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001422 RID: 5154
		// (set) Token: 0x06001423 RID: 5155
		[DispId(15)]
		string Location { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06001424 RID: 5156
		[DispId(16)]
		int TimeZoneAdjustment { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06001425 RID: 5157
		[DispId(17)]
		int PendingInstructions { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06001426 RID: 5158
		[DispId(18)]
		string LocalTime { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06001427 RID: 5159
		[DispId(19)]
		int PollingInterval { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001428 RID: 5160
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
