using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200027A RID: 634
	[InterfaceType(2)]
	[Guid("000208AA-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface RoutingSlip
	{
		// Token: 0x1700198E RID: 6542
		// (get) Token: 0x06003421 RID: 13345
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700198F RID: 6543
		// (get) Token: 0x06003422 RID: 13346
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001990 RID: 6544
		// (get) Token: 0x06003423 RID: 13347
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001991 RID: 6545
		// (get) Token: 0x06003424 RID: 13348
		// (set) Token: 0x06003425 RID: 13349
		[DispId(955)]
		XlRoutingSlipDelivery Delivery { [DispId(955)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(955)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001992 RID: 6546
		// (get) Token: 0x06003426 RID: 13350
		// (set) Token: 0x06003427 RID: 13351
		[DispId(954)]
		object Message { [DispId(954)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(954)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001993 RID: 6547
		// (get) Token: 0x06003428 RID: 13352
		// (set) Token: 0x06003429 RID: 13353
		[DispId(952)]
		object Recipients { [DispId(952)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(952)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x0600342A RID: 13354
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reset();

		// Token: 0x17001994 RID: 6548
		// (get) Token: 0x0600342B RID: 13355
		// (set) Token: 0x0600342C RID: 13356
		[DispId(956)]
		bool ReturnWhenDone { [DispId(956)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(956)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001995 RID: 6549
		// (get) Token: 0x0600342D RID: 13357
		[DispId(958)]
		XlRoutingSlipStatus Status { [DispId(958)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001996 RID: 6550
		// (get) Token: 0x0600342E RID: 13358
		// (set) Token: 0x0600342F RID: 13359
		[DispId(953)]
		object Subject { [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001997 RID: 6551
		// (get) Token: 0x06003430 RID: 13360
		// (set) Token: 0x06003431 RID: 13361
		[DispId(957)]
		bool TrackStatus { [DispId(957)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(957)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
