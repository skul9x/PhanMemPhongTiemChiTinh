using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F0 RID: 752
	[TypeLibType(4288)]
	[Guid("CDB0FF41-E862-47BB-AE77-3FA7B1AE3189")]
	[ComImport]
	public interface ChartFont
	{
		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x0600224E RID: 8782
		// (set) Token: 0x0600224F RID: 8783
		[DispId(1610743808)]
		object Background { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06002250 RID: 8784
		// (set) Token: 0x06002251 RID: 8785
		[DispId(1610743810)]
		object Bold { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06002252 RID: 8786
		// (set) Token: 0x06002253 RID: 8787
		[DispId(1610743812)]
		object Color { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x06002254 RID: 8788
		// (set) Token: 0x06002255 RID: 8789
		[DispId(1610743814)]
		object ColorIndex { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x06002256 RID: 8790
		// (set) Token: 0x06002257 RID: 8791
		[DispId(1610743816)]
		object FontStyle { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06002258 RID: 8792
		// (set) Token: 0x06002259 RID: 8793
		[DispId(1610743818)]
		object Italic { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x0600225A RID: 8794
		// (set) Token: 0x0600225B RID: 8795
		[DispId(1610743820)]
		object Name { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x0600225C RID: 8796
		// (set) Token: 0x0600225D RID: 8797
		[DispId(1610743822)]
		object OutlineFont { [DispId(1610743822)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x0600225E RID: 8798
		// (set) Token: 0x0600225F RID: 8799
		[DispId(1610743824)]
		object Shadow { [TypeLibFunc(64)] [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06002260 RID: 8800
		// (set) Token: 0x06002261 RID: 8801
		[DispId(1610743826)]
		object Size { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06002262 RID: 8802
		// (set) Token: 0x06002263 RID: 8803
		[DispId(1610743828)]
		object StrikeThrough { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06002264 RID: 8804
		// (set) Token: 0x06002265 RID: 8805
		[DispId(1610743830)]
		object Subscript { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06002266 RID: 8806
		// (set) Token: 0x06002267 RID: 8807
		[DispId(1610743832)]
		object Superscript { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06002268 RID: 8808
		// (set) Token: 0x06002269 RID: 8809
		[DispId(1610743834)]
		object Underline { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x0600226A RID: 8810
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x0600226B RID: 8811
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x0600226C RID: 8812
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
