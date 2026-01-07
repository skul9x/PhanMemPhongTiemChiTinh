using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000117 RID: 279
	[Guid("0002091E-0000-0000-C000-000000000046")]
	[DefaultMember("Type")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMergeField
	{
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060009A2 RID: 2466
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060009A3 RID: 2467
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060009A4 RID: 2468
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060009A5 RID: 2469
		[DispId(0)]
		[IndexerName("Type")]
		WdFieldType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060009A6 RID: 2470
		// (set) Token: 0x060009A7 RID: 2471
		[DispId(3)]
		bool Locked { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060009A8 RID: 2472
		// (set) Token: 0x060009A9 RID: 2473
		[DispId(5)]
		Range Code { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060009AA RID: 2474
		[DispId(8)]
		MailMergeField Next { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060009AB RID: 2475
		[DispId(9)]
		MailMergeField Previous { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060009AC RID: 2476
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060009AD RID: 2477
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x060009AE RID: 2478
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x060009AF RID: 2479
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
