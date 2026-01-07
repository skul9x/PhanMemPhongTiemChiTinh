using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000118 RID: 280
	[Guid("0002091D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMergeDataSource
	{
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060009B0 RID: 2480
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060009B1 RID: 2481
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060009B2 RID: 2482
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060009B3 RID: 2483
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060009B4 RID: 2484
		[DispId(2)]
		string HeaderSourceName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060009B5 RID: 2485
		[DispId(3)]
		WdMailMergeDataSource Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060009B6 RID: 2486
		[DispId(4)]
		WdMailMergeDataSource HeaderSourceType { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060009B7 RID: 2487
		[DispId(5)]
		string ConnectString { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060009B8 RID: 2488
		// (set) Token: 0x060009B9 RID: 2489
		[DispId(6)]
		string QueryString { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060009BA RID: 2490
		// (set) Token: 0x060009BB RID: 2491
		[DispId(7)]
		WdMailMergeActiveRecord ActiveRecord { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060009BC RID: 2492
		// (set) Token: 0x060009BD RID: 2493
		[DispId(8)]
		int FirstRecord { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060009BE RID: 2494
		// (set) Token: 0x060009BF RID: 2495
		[DispId(9)]
		int LastRecord { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060009C0 RID: 2496
		[DispId(10)]
		MailMergeFieldNames FieldNames { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060009C1 RID: 2497
		[DispId(11)]
		MailMergeDataFields DataFields { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060009C2 RID: 2498
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool FindRecord([MarshalAs(UnmanagedType.BStr)] [In] string FindText, [MarshalAs(UnmanagedType.BStr)] [In] string Field);
	}
}
