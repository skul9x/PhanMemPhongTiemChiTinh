using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E6 RID: 230
	[ClassInterface(0)]
	[TypeLibType(2)]
	[DefaultMember("DBFiles")]
	[Guid("10022C00-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class FileGroupClass : _FileGroup, FileGroup, _FileGroup2
	{
		// Token: 0x06000D64 RID: 3428
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FileGroupClass();

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06000D65 RID: 3429
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000D66 RID: 3430
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000D67 RID: 3431
		// (set) Token: 0x06000D68 RID: 3432
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000D69 RID: 3433
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06000D6A RID: 3434
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06000D6B RID: 3435
		// (set) Token: 0x06000D6C RID: 3436
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06000D6D RID: 3437
		[DispId(0)]
		[IndexerName("DBFiles")]
		public virtual extern DBFiles DBFiles { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06000D6E RID: 3438
		[DispId(10)]
		public virtual extern int Size { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06000D6F RID: 3439
		[DispId(11)]
		public virtual extern int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000D70 RID: 3440
		// (set) Token: 0x06000D71 RID: 3441
		[DispId(12)]
		public virtual extern bool ReadOnly { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D72 RID: 3442
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000D73 RID: 3443
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumObjects();

		// Token: 0x06000D74 RID: 3444
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFiles();

		// Token: 0x06000D75 RID: 3445
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckFilegroup();

		// Token: 0x06000D76 RID: 3446
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckFilegroupDataOnly();

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000D77 RID: 3447
		// (set) Token: 0x06000D78 RID: 3448
		[DispId(13)]
		public virtual extern bool Default { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06000D79 RID: 3449
		public virtual extern Application _FileGroup2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06000D7A RID: 3450
		public virtual extern _IVSQLDMOStdObject _FileGroup2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06000D7B RID: 3451
		// (set) Token: 0x06000D7C RID: 3452
		public virtual extern int _FileGroup2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06000D7D RID: 3453
		public virtual extern SQLDMO_OBJECT_TYPE _FileGroup2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06000D7E RID: 3454
		public virtual extern Properties _FileGroup2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06000D7F RID: 3455
		// (set) Token: 0x06000D80 RID: 3456
		public virtual extern string _FileGroup2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06000D81 RID: 3457
		public virtual extern DBFiles _FileGroup2_DBFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06000D82 RID: 3458
		public virtual extern int _FileGroup2_Size { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06000D83 RID: 3459
		public virtual extern int _FileGroup2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06000D84 RID: 3460
		// (set) Token: 0x06000D85 RID: 3461
		public virtual extern bool _FileGroup2_ReadOnly { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D86 RID: 3462
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FileGroup2_Remove();

		// Token: 0x06000D87 RID: 3463
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _FileGroup2_EnumObjects();

		// Token: 0x06000D88 RID: 3464
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _FileGroup2_EnumFiles();

		// Token: 0x06000D89 RID: 3465
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FileGroup2_CheckFilegroup();

		// Token: 0x06000D8A RID: 3466
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FileGroup2_CheckFilegroupDataOnly();

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06000D8B RID: 3467
		// (set) Token: 0x06000D8C RID: 3468
		public virtual extern bool _FileGroup2_Default { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D8D RID: 3469
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckFilegroupWithResult();

		// Token: 0x06000D8E RID: 3470
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckFilegroupDataOnlyWithResult();
	}
}
