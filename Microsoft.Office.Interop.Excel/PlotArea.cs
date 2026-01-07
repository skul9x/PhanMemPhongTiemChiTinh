using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002BB RID: 699
	[Guid("000208CB-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface PlotArea
	{
		// Token: 0x17001D1E RID: 7454
		// (get) Token: 0x06003AAB RID: 15019
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D1F RID: 7455
		// (get) Token: 0x06003AAC RID: 15020
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D20 RID: 7456
		// (get) Token: 0x06003AAD RID: 15021
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001D21 RID: 7457
		// (get) Token: 0x06003AAE RID: 15022
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003AAF RID: 15023
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001D22 RID: 7458
		// (get) Token: 0x06003AB0 RID: 15024
		[DispId(128)]
		Border Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003AB1 RID: 15025
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001D23 RID: 7459
		// (get) Token: 0x06003AB2 RID: 15026
		// (set) Token: 0x06003AB3 RID: 15027
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D24 RID: 7460
		// (get) Token: 0x06003AB4 RID: 15028
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D25 RID: 7461
		// (get) Token: 0x06003AB5 RID: 15029
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D26 RID: 7462
		// (get) Token: 0x06003AB6 RID: 15030
		// (set) Token: 0x06003AB7 RID: 15031
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D27 RID: 7463
		// (get) Token: 0x06003AB8 RID: 15032
		// (set) Token: 0x06003AB9 RID: 15033
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D28 RID: 7464
		// (get) Token: 0x06003ABA RID: 15034
		// (set) Token: 0x06003ABB RID: 15035
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D29 RID: 7465
		// (get) Token: 0x06003ABC RID: 15036
		[DispId(2654)]
		double _InsideLeft { [TypeLibFunc(1088)] [DispId(2654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D2A RID: 7466
		// (get) Token: 0x06003ABD RID: 15037
		[DispId(2655)]
		double _InsideTop { [TypeLibFunc(1088)] [DispId(2655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D2B RID: 7467
		// (get) Token: 0x06003ABE RID: 15038
		[DispId(2656)]
		double _InsideWidth { [TypeLibFunc(1088)] [DispId(2656)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D2C RID: 7468
		// (get) Token: 0x06003ABF RID: 15039
		[DispId(2657)]
		double _InsideHeight { [DispId(2657)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D2D RID: 7469
		// (get) Token: 0x06003AC0 RID: 15040
		// (set) Token: 0x06003AC1 RID: 15041
		[DispId(1667)]
		double InsideLeft { [DispId(1667)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1667)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D2E RID: 7470
		// (get) Token: 0x06003AC2 RID: 15042
		// (set) Token: 0x06003AC3 RID: 15043
		[DispId(1668)]
		double InsideTop { [DispId(1668)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1668)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D2F RID: 7471
		// (get) Token: 0x06003AC4 RID: 15044
		// (set) Token: 0x06003AC5 RID: 15045
		[DispId(1669)]
		double InsideWidth { [DispId(1669)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1669)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D30 RID: 7472
		// (get) Token: 0x06003AC6 RID: 15046
		// (set) Token: 0x06003AC7 RID: 15047
		[DispId(1670)]
		double InsideHeight { [DispId(1670)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1670)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D31 RID: 7473
		// (get) Token: 0x06003AC8 RID: 15048
		// (set) Token: 0x06003AC9 RID: 15049
		[DispId(133)]
		XlChartElementPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D32 RID: 7474
		// (get) Token: 0x06003ACA RID: 15050
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
