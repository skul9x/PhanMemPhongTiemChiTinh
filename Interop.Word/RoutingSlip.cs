using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000CB RID: 203
	[Guid("00020969-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface RoutingSlip
	{
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600024C RID: 588
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600024D RID: 589
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600024E RID: 590
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600024F RID: 591
		// (set) Token: 0x06000250 RID: 592
		[DispId(1)]
		string Subject { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000251 RID: 593
		// (set) Token: 0x06000252 RID: 594
		[DispId(2)]
		string Message { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000253 RID: 595
		// (set) Token: 0x06000254 RID: 596
		[DispId(3)]
		WdRoutingSlipDelivery Delivery { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000255 RID: 597
		// (set) Token: 0x06000256 RID: 598
		[DispId(4)]
		bool TrackStatus { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000257 RID: 599
		// (set) Token: 0x06000258 RID: 600
		[DispId(5)]
		WdProtectionType Protect { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000259 RID: 601
		// (set) Token: 0x0600025A RID: 602
		[DispId(6)]
		bool ReturnWhenDone { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600025B RID: 603
		[DispId(7)]
		WdRoutingSlipStatus Status { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600025C RID: 604
		[DispId(9)]
		object Recipients { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x0600025D RID: 605
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x0600025E RID: 606
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddRecipient([MarshalAs(UnmanagedType.BStr)] [In] string Recipient);
	}
}
