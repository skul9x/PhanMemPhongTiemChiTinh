using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002AF RID: 687
	[Guid("000208BE-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface Trendline
	{
		// Token: 0x17001CB4 RID: 7348
		// (get) Token: 0x06003A0C RID: 14860
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CB5 RID: 7349
		// (get) Token: 0x06003A0D RID: 14861
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CB6 RID: 7350
		// (get) Token: 0x06003A0E RID: 14862
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001CB7 RID: 7351
		// (get) Token: 0x06003A0F RID: 14863
		// (set) Token: 0x06003A10 RID: 14864
		[DispId(185)]
		int Backward { [TypeLibFunc(64)] [DispId(185)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(185)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CB8 RID: 7352
		// (get) Token: 0x06003A11 RID: 14865
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003A12 RID: 14866
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001CB9 RID: 7353
		// (get) Token: 0x06003A13 RID: 14867
		[DispId(158)]
		DataLabel DataLabel { [DispId(158)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003A14 RID: 14868
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001CBA RID: 7354
		// (get) Token: 0x06003A15 RID: 14869
		// (set) Token: 0x06003A16 RID: 14870
		[DispId(190)]
		bool DisplayEquation { [DispId(190)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(190)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBB RID: 7355
		// (get) Token: 0x06003A17 RID: 14871
		// (set) Token: 0x06003A18 RID: 14872
		[DispId(189)]
		bool DisplayRSquared { [DispId(189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBC RID: 7356
		// (get) Token: 0x06003A19 RID: 14873
		// (set) Token: 0x06003A1A RID: 14874
		[DispId(191)]
		int Forward { [TypeLibFunc(64)] [DispId(191)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(191)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBD RID: 7357
		// (get) Token: 0x06003A1B RID: 14875
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CBE RID: 7358
		// (get) Token: 0x06003A1C RID: 14876
		// (set) Token: 0x06003A1D RID: 14877
		[DispId(186)]
		double Intercept { [DispId(186)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(186)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CBF RID: 7359
		// (get) Token: 0x06003A1E RID: 14878
		// (set) Token: 0x06003A1F RID: 14879
		[DispId(187)]
		bool InterceptIsAuto { [DispId(187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CC0 RID: 7360
		// (get) Token: 0x06003A20 RID: 14880
		// (set) Token: 0x06003A21 RID: 14881
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001CC1 RID: 7361
		// (get) Token: 0x06003A22 RID: 14882
		// (set) Token: 0x06003A23 RID: 14883
		[DispId(188)]
		bool NameIsAuto { [DispId(188)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(188)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CC2 RID: 7362
		// (get) Token: 0x06003A24 RID: 14884
		// (set) Token: 0x06003A25 RID: 14885
		[DispId(192)]
		int Order { [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CC3 RID: 7363
		// (get) Token: 0x06003A26 RID: 14886
		// (set) Token: 0x06003A27 RID: 14887
		[DispId(184)]
		int Period { [DispId(184)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(184)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003A28 RID: 14888
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001CC4 RID: 7364
		// (get) Token: 0x06003A29 RID: 14889
		// (set) Token: 0x06003A2A RID: 14890
		[DispId(108)]
		XlTrendlineType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CC5 RID: 7365
		// (get) Token: 0x06003A2B RID: 14891
		// (set) Token: 0x06003A2C RID: 14892
		[DispId(2650)]
		double Backward2 { [DispId(2650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CC6 RID: 7366
		// (get) Token: 0x06003A2D RID: 14893
		// (set) Token: 0x06003A2E RID: 14894
		[DispId(2651)]
		double Forward2 { [DispId(2651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001CC7 RID: 7367
		// (get) Token: 0x06003A2F RID: 14895
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
