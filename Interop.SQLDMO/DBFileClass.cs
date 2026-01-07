using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000EA RID: 234
	[Guid("10022D00-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class DBFileClass : _DBFile, DBFile
	{
		// Token: 0x06000DAF RID: 3503
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DBFileClass();

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06000DB0 RID: 3504
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06000DB1 RID: 3505
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06000DB2 RID: 3506
		// (set) Token: 0x06000DB3 RID: 3507
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06000DB4 RID: 3508
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06000DB5 RID: 3509
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06000DB6 RID: 3510
		// (set) Token: 0x06000DB7 RID: 3511
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06000DB8 RID: 3512
		// (set) Token: 0x06000DB9 RID: 3513
		[DispId(10)]
		public virtual extern string PhysicalName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06000DBA RID: 3514
		// (set) Token: 0x06000DBB RID: 3515
		[DispId(11)]
		public virtual extern bool PrimaryFile { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06000DBC RID: 3516
		// (set) Token: 0x06000DBD RID: 3517
		[DispId(12)]
		public virtual extern int FileGrowth { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06000DBE RID: 3518
		// (set) Token: 0x06000DBF RID: 3519
		[DispId(13)]
		public virtual extern int MaximumSize { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06000DC0 RID: 3520
		[DispId(14)]
		public virtual extern int SpaceAvailableInMB { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06000DC1 RID: 3521
		// (set) Token: 0x06000DC2 RID: 3522
		[DispId(15)]
		public virtual extern int Size { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06000DC3 RID: 3523
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06000DC4 RID: 3524
		// (set) Token: 0x06000DC5 RID: 3525
		[DispId(17)]
		public virtual extern SQLDMO_GROWTH_TYPE FileGrowthType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06000DC6 RID: 3526
		[DispId(18)]
		public virtual extern float FileGrowthInKB { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000DC7 RID: 3527
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000DC8 RID: 3528
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06000DC9 RID: 3529
		[DispId(19)]
		public virtual extern float SizeInKB { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
