using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200029F RID: 671
	[Guid("00020848-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface Axis
	{
		// Token: 0x17001B7D RID: 7037
		// (get) Token: 0x060037DD RID: 14301
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B7E RID: 7038
		// (get) Token: 0x060037DE RID: 14302
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x060037DF RID: 14303
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B80 RID: 7040
		// (get) Token: 0x060037E0 RID: 14304
		// (set) Token: 0x060037E1 RID: 14305
		[DispId(45)]
		bool AxisBetweenCategories { [DispId(45)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B81 RID: 7041
		// (get) Token: 0x060037E2 RID: 14306
		[DispId(47)]
		XlAxisGroup AxisGroup { [DispId(47)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B82 RID: 7042
		// (get) Token: 0x060037E3 RID: 14307
		[DispId(82)]
		AxisTitle AxisTitle { [DispId(82)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x060037E4 RID: 14308
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B84 RID: 7044
		// (get) Token: 0x060037E5 RID: 14309
		// (set) Token: 0x060037E6 RID: 14310
		[DispId(156)]
		object CategoryNames { [DispId(156)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(156)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B85 RID: 7045
		// (get) Token: 0x060037E7 RID: 14311
		// (set) Token: 0x060037E8 RID: 14312
		[DispId(42)]
		XlAxisCrosses Crosses { [DispId(42)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x060037E9 RID: 14313
		// (set) Token: 0x060037EA RID: 14314
		[DispId(43)]
		double CrossesAt { [DispId(43)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060037EB RID: 14315
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x060037EC RID: 14316
		// (set) Token: 0x060037ED RID: 14317
		[DispId(24)]
		bool HasMajorGridlines { [DispId(24)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x060037EE RID: 14318
		// (set) Token: 0x060037EF RID: 14319
		[DispId(25)]
		bool HasMinorGridlines { [DispId(25)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x060037F0 RID: 14320
		// (set) Token: 0x060037F1 RID: 14321
		[DispId(54)]
		bool HasTitle { [DispId(54)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(54)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x060037F2 RID: 14322
		[DispId(89)]
		Gridlines MajorGridlines { [DispId(89)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x060037F3 RID: 14323
		// (set) Token: 0x060037F4 RID: 14324
		[DispId(26)]
		XlTickMark MajorTickMark { [DispId(26)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B8C RID: 7052
		// (get) Token: 0x060037F5 RID: 14325
		// (set) Token: 0x060037F6 RID: 14326
		[DispId(37)]
		double MajorUnit { [DispId(37)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B8D RID: 7053
		// (get) Token: 0x060037F7 RID: 14327
		// (set) Token: 0x060037F8 RID: 14328
		[DispId(38)]
		bool MajorUnitIsAuto { [DispId(38)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B8E RID: 7054
		// (get) Token: 0x060037F9 RID: 14329
		// (set) Token: 0x060037FA RID: 14330
		[DispId(35)]
		double MaximumScale { [DispId(35)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B8F RID: 7055
		// (get) Token: 0x060037FB RID: 14331
		// (set) Token: 0x060037FC RID: 14332
		[DispId(36)]
		bool MaximumScaleIsAuto { [DispId(36)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B90 RID: 7056
		// (get) Token: 0x060037FD RID: 14333
		// (set) Token: 0x060037FE RID: 14334
		[DispId(33)]
		double MinimumScale { [DispId(33)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x060037FF RID: 14335
		// (set) Token: 0x06003800 RID: 14336
		[DispId(34)]
		bool MinimumScaleIsAuto { [DispId(34)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B92 RID: 7058
		// (get) Token: 0x06003801 RID: 14337
		[DispId(90)]
		Gridlines MinorGridlines { [DispId(90)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B93 RID: 7059
		// (get) Token: 0x06003802 RID: 14338
		// (set) Token: 0x06003803 RID: 14339
		[DispId(27)]
		XlTickMark MinorTickMark { [DispId(27)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B94 RID: 7060
		// (get) Token: 0x06003804 RID: 14340
		// (set) Token: 0x06003805 RID: 14341
		[DispId(39)]
		double MinorUnit { [DispId(39)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(39)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B95 RID: 7061
		// (get) Token: 0x06003806 RID: 14342
		// (set) Token: 0x06003807 RID: 14343
		[DispId(40)]
		bool MinorUnitIsAuto { [DispId(40)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B96 RID: 7062
		// (get) Token: 0x06003808 RID: 14344
		// (set) Token: 0x06003809 RID: 14345
		[DispId(44)]
		bool ReversePlotOrder { [DispId(44)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B97 RID: 7063
		// (get) Token: 0x0600380A RID: 14346
		// (set) Token: 0x0600380B RID: 14347
		[DispId(41)]
		XlScaleType ScaleType { [DispId(41)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600380C RID: 14348
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001B98 RID: 7064
		// (get) Token: 0x0600380D RID: 14349
		// (set) Token: 0x0600380E RID: 14350
		[DispId(28)]
		XlTickLabelPosition TickLabelPosition { [DispId(28)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B99 RID: 7065
		// (get) Token: 0x0600380F RID: 14351
		[DispId(91)]
		TickLabels TickLabels { [DispId(91)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B9A RID: 7066
		// (get) Token: 0x06003810 RID: 14352
		// (set) Token: 0x06003811 RID: 14353
		[DispId(29)]
		int TickLabelSpacing { [DispId(29)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B9B RID: 7067
		// (get) Token: 0x06003812 RID: 14354
		// (set) Token: 0x06003813 RID: 14355
		[DispId(31)]
		int TickMarkSpacing { [DispId(31)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B9C RID: 7068
		// (get) Token: 0x06003814 RID: 14356
		// (set) Token: 0x06003815 RID: 14357
		[DispId(108)]
		XlAxisType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B9D RID: 7069
		// (get) Token: 0x06003816 RID: 14358
		// (set) Token: 0x06003817 RID: 14359
		[DispId(1647)]
		XlTimeUnit BaseUnit { [DispId(1647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B9E RID: 7070
		// (get) Token: 0x06003818 RID: 14360
		// (set) Token: 0x06003819 RID: 14361
		[DispId(1648)]
		bool BaseUnitIsAuto { [DispId(1648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B9F RID: 7071
		// (get) Token: 0x0600381A RID: 14362
		// (set) Token: 0x0600381B RID: 14363
		[DispId(1649)]
		XlTimeUnit MajorUnitScale { [DispId(1649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA0 RID: 7072
		// (get) Token: 0x0600381C RID: 14364
		// (set) Token: 0x0600381D RID: 14365
		[DispId(1650)]
		XlTimeUnit MinorUnitScale { [DispId(1650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA1 RID: 7073
		// (get) Token: 0x0600381E RID: 14366
		// (set) Token: 0x0600381F RID: 14367
		[DispId(1651)]
		XlCategoryType CategoryType { [DispId(1651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA2 RID: 7074
		// (get) Token: 0x06003820 RID: 14368
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BA3 RID: 7075
		// (get) Token: 0x06003821 RID: 14369
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BA4 RID: 7076
		// (get) Token: 0x06003822 RID: 14370
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BA5 RID: 7077
		// (get) Token: 0x06003823 RID: 14371
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BA6 RID: 7078
		// (get) Token: 0x06003824 RID: 14372
		// (set) Token: 0x06003825 RID: 14373
		[DispId(1886)]
		XlDisplayUnit DisplayUnit { [DispId(1886)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1886)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA7 RID: 7079
		// (get) Token: 0x06003826 RID: 14374
		// (set) Token: 0x06003827 RID: 14375
		[DispId(1887)]
		double DisplayUnitCustom { [DispId(1887)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1887)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA8 RID: 7080
		// (get) Token: 0x06003828 RID: 14376
		// (set) Token: 0x06003829 RID: 14377
		[DispId(1888)]
		bool HasDisplayUnitLabel { [DispId(1888)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1888)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BA9 RID: 7081
		// (get) Token: 0x0600382A RID: 14378
		[DispId(1889)]
		DisplayUnitLabel DisplayUnitLabel { [DispId(1889)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BAA RID: 7082
		// (get) Token: 0x0600382B RID: 14379
		// (set) Token: 0x0600382C RID: 14380
		[DispId(2646)]
		double LogBase { [DispId(2646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BAB RID: 7083
		// (get) Token: 0x0600382D RID: 14381
		// (set) Token: 0x0600382E RID: 14382
		[DispId(2647)]
		bool TickLabelSpacingIsAuto { [DispId(2647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BAC RID: 7084
		// (get) Token: 0x0600382F RID: 14383
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
