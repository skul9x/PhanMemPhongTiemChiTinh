using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E8 RID: 232
	[Guid("10022C06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[DefaultMember("DBFiles")]
	[ComImport]
	public interface _FileGroup : _IVSQLDMOStdObject
	{
		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06000D8F RID: 3471
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06000D90 RID: 3472
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06000D91 RID: 3473
		// (set) Token: 0x06000D92 RID: 3474
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06000D93 RID: 3475
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06000D94 RID: 3476
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06000D95 RID: 3477
		// (set) Token: 0x06000D96 RID: 3478
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06000D97 RID: 3479
		[DispId(0)]
		[IndexerName("DBFiles")]
		DBFiles DBFiles { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06000D98 RID: 3480
		[DispId(10)]
		int Size { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06000D99 RID: 3481
		[DispId(11)]
		int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06000D9A RID: 3482
		// (set) Token: 0x06000D9B RID: 3483
		[DispId(12)]
		bool ReadOnly { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D9C RID: 3484
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000D9D RID: 3485
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumObjects();

		// Token: 0x06000D9E RID: 3486
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumFiles();

		// Token: 0x06000D9F RID: 3487
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckFilegroup();

		// Token: 0x06000DA0 RID: 3488
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CheckFilegroupDataOnly();

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06000DA1 RID: 3489
		// (set) Token: 0x06000DA2 RID: 3490
		[DispId(13)]
		bool Default { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
