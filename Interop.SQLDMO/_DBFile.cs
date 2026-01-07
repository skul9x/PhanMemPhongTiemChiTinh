using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000EC RID: 236
	[Guid("10022D06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _DBFile : _IVSQLDMOStdObject
	{
		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06000DCA RID: 3530
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06000DCB RID: 3531
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06000DCC RID: 3532
		// (set) Token: 0x06000DCD RID: 3533
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06000DCE RID: 3534
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06000DCF RID: 3535
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06000DD0 RID: 3536
		// (set) Token: 0x06000DD1 RID: 3537
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06000DD2 RID: 3538
		// (set) Token: 0x06000DD3 RID: 3539
		[DispId(10)]
		string PhysicalName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06000DD4 RID: 3540
		// (set) Token: 0x06000DD5 RID: 3541
		[DispId(11)]
		bool PrimaryFile { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06000DD6 RID: 3542
		// (set) Token: 0x06000DD7 RID: 3543
		[DispId(12)]
		int FileGrowth { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06000DD8 RID: 3544
		// (set) Token: 0x06000DD9 RID: 3545
		[DispId(13)]
		int MaximumSize { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06000DDA RID: 3546
		[DispId(14)]
		int SpaceAvailableInMB { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06000DDB RID: 3547
		// (set) Token: 0x06000DDC RID: 3548
		[DispId(15)]
		int Size { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06000DDD RID: 3549
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06000DDE RID: 3550
		// (set) Token: 0x06000DDF RID: 3551
		[DispId(17)]
		SQLDMO_GROWTH_TYPE FileGrowthType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06000DE0 RID: 3552
		[DispId(18)]
		float FileGrowthInKB { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000DE1 RID: 3553
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000DE2 RID: 3554
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06000DE3 RID: 3555
		[DispId(19)]
		float SizeInKB { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
