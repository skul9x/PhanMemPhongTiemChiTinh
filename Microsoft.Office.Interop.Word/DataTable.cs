using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002FF RID: 767
	[TypeLibType(4288)]
	[Guid("DCE9F2C4-4C02-43BA-840E-B4276550EF79")]
	[ComImport]
	public interface DataTable
	{
		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06002458 RID: 9304
		// (set) Token: 0x06002459 RID: 9305
		[DispId(1610743808)]
		bool ShowLegendKey { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x0600245A RID: 9306
		// (set) Token: 0x0600245B RID: 9307
		[DispId(1610743810)]
		bool HasBorderHorizontal { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x0600245C RID: 9308
		// (set) Token: 0x0600245D RID: 9309
		[DispId(1610743812)]
		bool HasBorderVertical { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x0600245E RID: 9310
		// (set) Token: 0x0600245F RID: 9311
		[DispId(1610743814)]
		bool HasBorderOutline { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06002460 RID: 9312
		[DispId(1610743816)]
		ChartBorder Border { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06002461 RID: 9313
		[DispId(1610743817)]
		ChartFont Font { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002462 RID: 9314
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06002463 RID: 9315
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06002464 RID: 9316
		[DispId(1610743820)]
		object Parent { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06002465 RID: 9317
		// (set) Token: 0x06002466 RID: 9318
		[DispId(1610743821)]
		object AutoScaleFont { [DispId(1610743821)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743821)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x06002467 RID: 9319
		[DispId(1610743823)]
		ChartFormat Format { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x06002468 RID: 9320
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x06002469 RID: 9321
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
