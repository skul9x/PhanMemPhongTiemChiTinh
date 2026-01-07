using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000303 RID: 771
	[TypeLibType(4288)]
	[Guid("935D59F5-E365-4F92-B7F5-1C499A63ECA8")]
	[ComImport]
	public interface TickLabels
	{
		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x060024F4 RID: 9460
		[DispId(1610743808)]
		object Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060024F5 RID: 9461
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x060024F6 RID: 9462
		[DispId(1610743810)]
		ChartFont Font { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x060024F7 RID: 9463
		[DispId(1610743811)]
		string Name { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x060024F8 RID: 9464
		// (set) Token: 0x060024F9 RID: 9465
		[DispId(1610743812)]
		string NumberFormat { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x060024FA RID: 9466
		// (set) Token: 0x060024FB RID: 9467
		[DispId(1610743814)]
		bool NumberFormatLinked { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x060024FC RID: 9468
		// (set) Token: 0x060024FD RID: 9469
		[DispId(1610743816)]
		object NumberFormatLocal { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x060024FE RID: 9470
		// (set) Token: 0x060024FF RID: 9471
		[DispId(1610743818)]
		XlTickLabelOrientation Orientation { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002500 RID: 9472
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x06002501 RID: 9473
		// (set) Token: 0x06002502 RID: 9474
		[DispId(1610743821)]
		int ReadingOrder { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x06002503 RID: 9475
		// (set) Token: 0x06002504 RID: 9476
		[DispId(1610743823)]
		object AutoScaleFont { [DispId(1610743823)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743823)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x06002505 RID: 9477
		[DispId(1610743825)]
		int Depth { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x06002506 RID: 9478
		// (set) Token: 0x06002507 RID: 9479
		[DispId(1610743826)]
		int Offset { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x06002508 RID: 9480
		// (set) Token: 0x06002509 RID: 9481
		[DispId(1610743828)]
		int Alignment { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x0600250A RID: 9482
		// (set) Token: 0x0600250B RID: 9483
		[DispId(1610743830)]
		bool MultiLevel { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x0600250C RID: 9484
		[DispId(1610743832)]
		ChartFormat Format { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x0600250D RID: 9485
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x0600250E RID: 9486
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
