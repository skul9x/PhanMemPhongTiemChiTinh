using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D9 RID: 217
	[TypeLibType(4288)]
	[Guid("10022206-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface DBOption : _IVSQLDMOStdObject
	{
		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000C01 RID: 3073
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000C02 RID: 3074
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06000C03 RID: 3075
		// (set) Token: 0x06000C04 RID: 3076
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06000C05 RID: 3077
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06000C06 RID: 3078
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000C07 RID: 3079
		// (set) Token: 0x06000C08 RID: 3080
		[DispId(10)]
		bool SelectIntoBulkCopy { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000C09 RID: 3081
		// (set) Token: 0x06000C0A RID: 3082
		[DispId(11)]
		bool DBOUseOnly { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000C0B RID: 3083
		// (set) Token: 0x06000C0C RID: 3084
		[DispId(13)]
		bool ReadOnly { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000C0D RID: 3085
		// (set) Token: 0x06000C0E RID: 3086
		[DispId(14)]
		bool SingleUser { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000C0F RID: 3087
		// (set) Token: 0x06000C10 RID: 3088
		[DispId(15)]
		bool TruncateLogOnCheckpoint { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000C11 RID: 3089
		// (set) Token: 0x06000C12 RID: 3090
		[DispId(17)]
		bool ColumnsNullByDefault { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000C13 RID: 3091
		// (set) Token: 0x06000C14 RID: 3092
		[DispId(18)]
		bool Offline { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C15 RID: 3093
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000C16 RID: 3094
		// (set) Token: 0x06000C17 RID: 3095
		[DispId(20)]
		bool RecursiveTriggers { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000C18 RID: 3096
		// (set) Token: 0x06000C19 RID: 3097
		[DispId(21)]
		bool AutoShrink { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000C1A RID: 3098
		// (set) Token: 0x06000C1B RID: 3099
		[DispId(22)]
		bool CompareNull { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000C1C RID: 3100
		// (set) Token: 0x06000C1D RID: 3101
		[DispId(23)]
		bool ContactNull { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000C1E RID: 3102
		// (set) Token: 0x06000C1F RID: 3103
		[DispId(24)]
		bool CursorCloseOnCommit { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000C20 RID: 3104
		// (set) Token: 0x06000C21 RID: 3105
		[DispId(25)]
		bool DefaultCursor { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000C22 RID: 3106
		// (set) Token: 0x06000C23 RID: 3107
		[DispId(26)]
		bool QuoteDelimiter { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000C24 RID: 3108
		// (set) Token: 0x06000C25 RID: 3109
		[DispId(27)]
		bool AssignmentDiag { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000C26 RID: 3110
		// (set) Token: 0x06000C27 RID: 3111
		[DispId(28)]
		bool TornPageDetection { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000C28 RID: 3112
		// (set) Token: 0x06000C29 RID: 3113
		[DispId(29)]
		bool AutoClose { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000C2A RID: 3114
		// (set) Token: 0x06000C2B RID: 3115
		[DispId(30)]
		bool AutoCreateStat { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000C2C RID: 3116
		// (set) Token: 0x06000C2D RID: 3117
		[DispId(31)]
		bool AutoUpdateStat { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
