using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000302 RID: 770
	[Guid("C04865A3-9F8A-486C-BB58-B4C3E6563136")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DisplayUnitLabel
	{
		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x060024C6 RID: 9414
		// (set) Token: 0x060024C7 RID: 9415
		[DispId(1610743808)]
		string Caption { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x060024C8 RID: 9416
		[DispId(1610743810)]
		ChartCharacters Characters { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x060024C9 RID: 9417
		[DispId(1610743811)]
		ChartFont Font { [DispId(1610743811)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x060024CA RID: 9418
		// (set) Token: 0x060024CB RID: 9419
		[DispId(1610743812)]
		object HorizontalAlignment { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x060024CC RID: 9420
		// (set) Token: 0x060024CD RID: 9421
		[DispId(1610743814)]
		double Left { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x060024CE RID: 9422
		// (set) Token: 0x060024CF RID: 9423
		[DispId(1610743816)]
		object Orientation { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x060024D0 RID: 9424
		// (set) Token: 0x060024D1 RID: 9425
		[DispId(1610743818)]
		bool Shadow { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x060024D2 RID: 9426
		// (set) Token: 0x060024D3 RID: 9427
		[DispId(1610743820)]
		string Text { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x060024D4 RID: 9428
		// (set) Token: 0x060024D5 RID: 9429
		[DispId(1610743822)]
		double Top { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x060024D6 RID: 9430
		// (set) Token: 0x060024D7 RID: 9431
		[DispId(1610743824)]
		object VerticalAlignment { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x060024D8 RID: 9432
		// (set) Token: 0x060024D9 RID: 9433
		[DispId(1610743826)]
		int ReadingOrder { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x060024DA RID: 9434
		// (set) Token: 0x060024DB RID: 9435
		[DispId(1610743828)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x060024DC RID: 9436
		[DispId(1610743830)]
		Interior Interior { [TypeLibFunc(64)] [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x060024DD RID: 9437
		[DispId(1610743831)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1610743831)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060024DE RID: 9438
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x060024DF RID: 9439
		[DispId(1610743833)]
		ChartBorder Border { [TypeLibFunc(64)] [DispId(1610743833)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x060024E0 RID: 9440
		[DispId(1610743834)]
		string Name { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x060024E1 RID: 9441
		[DispId(1610743835)]
		object Parent { [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060024E2 RID: 9442
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x060024E3 RID: 9443
		// (set) Token: 0x060024E4 RID: 9444
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x060024E5 RID: 9445
		// (set) Token: 0x060024E6 RID: 9446
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x060024E7 RID: 9447
		[DispId(1610743841)]
		ChartFormat Format { [DispId(1610743841)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x060024E8 RID: 9448
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x060024E9 RID: 9449
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x060024EA RID: 9450
		[DispId(1610743842)]
		double Height { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x060024EB RID: 9451
		[DispId(1610743845)]
		double Width { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x060024EC RID: 9452
		// (set) Token: 0x060024ED RID: 9453
		[DispId(1610743846)]
		string Formula { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x060024EE RID: 9454
		// (set) Token: 0x060024EF RID: 9455
		[DispId(1610743848)]
		string FormulaR1C1 { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x060024F0 RID: 9456
		// (set) Token: 0x060024F1 RID: 9457
		[DispId(1610743850)]
		string FormulaLocal { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x060024F2 RID: 9458
		// (set) Token: 0x060024F3 RID: 9459
		[DispId(1610743852)]
		string FormulaR1C1Local { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
