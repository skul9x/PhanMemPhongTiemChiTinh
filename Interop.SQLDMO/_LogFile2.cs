using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D8 RID: 216
	[Guid("10022E16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _LogFile2 : _LogFile
	{
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000BEA RID: 3050
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000BEB RID: 3051
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000BEC RID: 3052
		// (set) Token: 0x06000BED RID: 3053
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000BEE RID: 3054
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000BEF RID: 3055
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000BF0 RID: 3056
		// (set) Token: 0x06000BF1 RID: 3057
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000BF2 RID: 3058
		// (set) Token: 0x06000BF3 RID: 3059
		[DispId(10)]
		string PhysicalName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000BF4 RID: 3060
		// (set) Token: 0x06000BF5 RID: 3061
		[DispId(12)]
		int Size { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000BF6 RID: 3062
		[DispId(13)]
		int ID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000BF7 RID: 3063
		// (set) Token: 0x06000BF8 RID: 3064
		[DispId(14)]
		int FileGrowth { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000BF9 RID: 3065
		// (set) Token: 0x06000BFA RID: 3066
		[DispId(15)]
		SQLDMO_GROWTH_TYPE FileGrowthType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000BFB RID: 3067
		[DispId(16)]
		float FileGrowthInKB { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000BFC RID: 3068
		// (set) Token: 0x06000BFD RID: 3069
		[DispId(17)]
		int MaximumSize { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BFE RID: 3070
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000BFF RID: 3071
		[DispId(18)]
		float SizeInKB { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C00 RID: 3072
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();
	}
}
