using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000300 RID: 768
	[TypeLibType(4288)]
	[Guid("C1AD33E4-F088-40A9-9D2F-D94017D115C4")]
	[ComImport]
	public interface ChartTitle
	{
		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x0600246A RID: 9322
		// (set) Token: 0x0600246B RID: 9323
		[DispId(1610743808)]
		string Caption { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x0600246C RID: 9324
		[DispId(1610743810)]
		ChartCharacters Characters { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x0600246D RID: 9325
		[DispId(1610743811)]
		ChartFont Font { [DispId(1610743811)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x0600246E RID: 9326
		// (set) Token: 0x0600246F RID: 9327
		[DispId(1610743812)]
		object HorizontalAlignment { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x06002470 RID: 9328
		// (set) Token: 0x06002471 RID: 9329
		[DispId(1610743814)]
		double Left { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x06002472 RID: 9330
		// (set) Token: 0x06002473 RID: 9331
		[DispId(1610743816)]
		object Orientation { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x06002474 RID: 9332
		// (set) Token: 0x06002475 RID: 9333
		[DispId(1610743818)]
		bool Shadow { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x06002476 RID: 9334
		// (set) Token: 0x06002477 RID: 9335
		[DispId(1610743820)]
		string Text { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06002478 RID: 9336
		// (set) Token: 0x06002479 RID: 9337
		[DispId(1610743822)]
		double Top { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x0600247A RID: 9338
		// (set) Token: 0x0600247B RID: 9339
		[DispId(1610743824)]
		object VerticalAlignment { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x0600247C RID: 9340
		// (set) Token: 0x0600247D RID: 9341
		[DispId(1610743826)]
		int ReadingOrder { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x0600247E RID: 9342
		// (set) Token: 0x0600247F RID: 9343
		[DispId(1610743828)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743828)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x06002480 RID: 9344
		[DispId(1610743830)]
		Interior Interior { [TypeLibFunc(64)] [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06002481 RID: 9345
		[DispId(1610743831)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1610743831)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002482 RID: 9346
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06002483 RID: 9347
		[DispId(1610743833)]
		ChartBorder Border { [DispId(1610743833)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06002484 RID: 9348
		[DispId(1610743834)]
		string Name { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06002485 RID: 9349
		[DispId(1610743835)]
		object Parent { [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002486 RID: 9350
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06002487 RID: 9351
		// (set) Token: 0x06002488 RID: 9352
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x06002489 RID: 9353
		// (set) Token: 0x0600248A RID: 9354
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x0600248B RID: 9355
		[DispId(1610743841)]
		ChartFormat Format { [DispId(1610743841)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600248C RID: 9356
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x0600248D RID: 9357
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x0600248E RID: 9358
		[DispId(1610743842)]
		double Height { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x0600248F RID: 9359
		[DispId(1610743845)]
		double Width { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06002490 RID: 9360
		// (set) Token: 0x06002491 RID: 9361
		[DispId(1610743846)]
		string Formula { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06002492 RID: 9362
		// (set) Token: 0x06002493 RID: 9363
		[DispId(1610743848)]
		string FormulaR1C1 { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06002494 RID: 9364
		// (set) Token: 0x06002495 RID: 9365
		[DispId(1610743850)]
		string FormulaLocal { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06002496 RID: 9366
		// (set) Token: 0x06002497 RID: 9367
		[DispId(1610743852)]
		string FormulaR1C1Local { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
