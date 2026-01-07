using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000301 RID: 769
	[TypeLibType(4288)]
	[Guid("8B0E45DB-3A7B-42EE-9D17-A92AF69B79C1")]
	[ComImport]
	public interface AxisTitle
	{
		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x06002498 RID: 9368
		// (set) Token: 0x06002499 RID: 9369
		[DispId(1610743808)]
		string Caption { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x0600249A RID: 9370
		[DispId(1610743810)]
		ChartCharacters Characters { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x0600249B RID: 9371
		[DispId(1610743811)]
		ChartFont Font { [DispId(1610743811)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x0600249C RID: 9372
		// (set) Token: 0x0600249D RID: 9373
		[DispId(1610743812)]
		object HorizontalAlignment { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x0600249E RID: 9374
		// (set) Token: 0x0600249F RID: 9375
		[DispId(1610743814)]
		double Left { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x060024A0 RID: 9376
		// (set) Token: 0x060024A1 RID: 9377
		[DispId(1610743816)]
		object Orientation { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x060024A2 RID: 9378
		// (set) Token: 0x060024A3 RID: 9379
		[DispId(1610743818)]
		bool Shadow { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x060024A4 RID: 9380
		// (set) Token: 0x060024A5 RID: 9381
		[DispId(1610743820)]
		string Text { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x060024A6 RID: 9382
		// (set) Token: 0x060024A7 RID: 9383
		[DispId(1610743822)]
		double Top { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x060024A8 RID: 9384
		// (set) Token: 0x060024A9 RID: 9385
		[DispId(1610743824)]
		object VerticalAlignment { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x060024AA RID: 9386
		// (set) Token: 0x060024AB RID: 9387
		[DispId(1610743826)]
		int ReadingOrder { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x060024AC RID: 9388
		// (set) Token: 0x060024AD RID: 9389
		[DispId(1610743828)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743828)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x060024AE RID: 9390
		[DispId(1610743830)]
		Interior Interior { [TypeLibFunc(64)] [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x060024AF RID: 9391
		[DispId(1610743831)]
		ChartFillFormat Fill { [DispId(1610743831)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060024B0 RID: 9392
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x060024B1 RID: 9393
		[DispId(1610743833)]
		ChartBorder Border { [DispId(1610743833)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x060024B2 RID: 9394
		[DispId(1610743834)]
		string Name { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x060024B3 RID: 9395
		[DispId(1610743835)]
		object Parent { [DispId(1610743835)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060024B4 RID: 9396
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x060024B5 RID: 9397
		// (set) Token: 0x060024B6 RID: 9398
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x060024B7 RID: 9399
		// (set) Token: 0x060024B8 RID: 9400
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x060024B9 RID: 9401
		[DispId(1610743841)]
		ChartFormat Format { [DispId(1610743841)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x060024BA RID: 9402
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x060024BB RID: 9403
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x060024BC RID: 9404
		[DispId(1610743842)]
		double Height { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x060024BD RID: 9405
		[DispId(1610743845)]
		double Width { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x060024BE RID: 9406
		// (set) Token: 0x060024BF RID: 9407
		[DispId(1610743846)]
		string Formula { [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x060024C0 RID: 9408
		// (set) Token: 0x060024C1 RID: 9409
		[DispId(1610743848)]
		string FormulaR1C1 { [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x060024C2 RID: 9410
		// (set) Token: 0x060024C3 RID: 9411
		[DispId(1610743850)]
		string FormulaLocal { [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743850)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x060024C4 RID: 9412
		// (set) Token: 0x060024C5 RID: 9413
		[DispId(1610743852)]
		string FormulaR1C1Local { [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
