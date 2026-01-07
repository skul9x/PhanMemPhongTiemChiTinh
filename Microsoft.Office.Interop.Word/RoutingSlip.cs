using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CB RID: 203
	[Guid("00020969-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface RoutingSlip
	{
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000347 RID: 839
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000348 RID: 840
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000349 RID: 841
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600034A RID: 842
		// (set) Token: 0x0600034B RID: 843
		[DispId(1)]
		string Subject { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600034C RID: 844
		// (set) Token: 0x0600034D RID: 845
		[DispId(2)]
		string Message { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600034E RID: 846
		// (set) Token: 0x0600034F RID: 847
		[DispId(3)]
		WdRoutingSlipDelivery Delivery { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000350 RID: 848
		// (set) Token: 0x06000351 RID: 849
		[DispId(4)]
		bool TrackStatus { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000352 RID: 850
		// (set) Token: 0x06000353 RID: 851
		[DispId(5)]
		WdProtectionType Protect { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000354 RID: 852
		// (set) Token: 0x06000355 RID: 853
		[DispId(6)]
		bool ReturnWhenDone { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000356 RID: 854
		[DispId(7)]
		WdRoutingSlipStatus Status { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000357 RID: 855
		[DispId(9)]
		object Recipients { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000358 RID: 856
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000359 RID: 857
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddRecipient([MarshalAs(UnmanagedType.BStr)] [In] string Recipient);
	}
}
