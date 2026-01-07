using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000ED RID: 237
	[TypeLibType(4288)]
	[Guid("10022C16-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("DBFiles")]
	[ComImport]
	public interface _FileGroup2 : _FileGroup
	{
		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06000DE4 RID: 3556
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06000DE5 RID: 3557
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06000DE6 RID: 3558
		// (set) Token: 0x06000DE7 RID: 3559
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06000DE8 RID: 3560
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06000DE9 RID: 3561
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06000DEA RID: 3562
		// (set) Token: 0x06000DEB RID: 3563
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06000DEC RID: 3564
		[DispId(0)]
		[IndexerName("DBFiles")]
		DBFiles DBFiles { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06000DED RID: 3565
		[DispId(10)]
		int Size { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06000DEE RID: 3566
		[DispId(11)]
		int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06000DEF RID: 3567
		// (set) Token: 0x06000DF0 RID: 3568
		[DispId(12)]
		bool ReadOnly { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000DF1 RID: 3569
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000DF2 RID: 3570
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumObjects();

		// Token: 0x06000DF3 RID: 3571
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFiles();

		// Token: 0x06000DF4 RID: 3572
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckFilegroup();

		// Token: 0x06000DF5 RID: 3573
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckFilegroupDataOnly();

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06000DF6 RID: 3574
		// (set) Token: 0x06000DF7 RID: 3575
		[DispId(13)]
		bool Default { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000DF8 RID: 3576
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckFilegroupWithResult();

		// Token: 0x06000DF9 RID: 3577
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults CheckFilegroupDataOnlyWithResult();
	}
}
