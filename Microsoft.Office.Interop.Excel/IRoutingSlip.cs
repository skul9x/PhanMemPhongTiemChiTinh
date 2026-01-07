using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200015E RID: 350
	[Guid("000208AA-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IRoutingSlip
	{
		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x060015FE RID: 5630
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x060015FF RID: 5631
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06001600 RID: 5632
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06001601 RID: 5633
		// (set) Token: 0x06001602 RID: 5634
		[DispId(955)]
		XlRoutingSlipDelivery Delivery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06001603 RID: 5635
		// (set) Token: 0x06001604 RID: 5636
		[DispId(954)]
		object Message { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06001605 RID: 5637
		// (set) Token: 0x06001606 RID: 5638
		[DispId(952)]
		object Recipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x06001607 RID: 5639
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reset();

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001608 RID: 5640
		// (set) Token: 0x06001609 RID: 5641
		[DispId(956)]
		bool ReturnWhenDone { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x0600160A RID: 5642
		[DispId(958)]
		XlRoutingSlipStatus Status { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x0600160B RID: 5643
		// (set) Token: 0x0600160C RID: 5644
		[DispId(953)]
		object Subject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x0600160D RID: 5645
		// (set) Token: 0x0600160E RID: 5646
		[DispId(957)]
		bool TrackStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
