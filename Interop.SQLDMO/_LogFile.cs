using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D7 RID: 215
	[TypeLibType(4288)]
	[Guid("10022E06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _LogFile : _IVSQLDMOStdObject
	{
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000BD4 RID: 3028
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000BD5 RID: 3029
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000BD6 RID: 3030
		// (set) Token: 0x06000BD7 RID: 3031
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000BD8 RID: 3032
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000BD9 RID: 3033
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000BDA RID: 3034
		// (set) Token: 0x06000BDB RID: 3035
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000BDC RID: 3036
		// (set) Token: 0x06000BDD RID: 3037
		[DispId(10)]
		string PhysicalName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000BDE RID: 3038
		// (set) Token: 0x06000BDF RID: 3039
		[DispId(12)]
		int Size { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000BE0 RID: 3040
		[DispId(13)]
		int ID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000BE1 RID: 3041
		// (set) Token: 0x06000BE2 RID: 3042
		[DispId(14)]
		int FileGrowth { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000BE3 RID: 3043
		// (set) Token: 0x06000BE4 RID: 3044
		[DispId(15)]
		SQLDMO_GROWTH_TYPE FileGrowthType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000BE5 RID: 3045
		[DispId(16)]
		float FileGrowthInKB { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000BE6 RID: 3046
		// (set) Token: 0x06000BE7 RID: 3047
		[DispId(17)]
		int MaximumSize { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BE8 RID: 3048
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000BE9 RID: 3049
		[DispId(18)]
		float SizeInKB { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
