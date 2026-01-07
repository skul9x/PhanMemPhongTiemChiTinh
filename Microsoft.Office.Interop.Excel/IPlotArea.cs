using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200019F RID: 415
	[TypeLibType(4112)]
	[Guid("000208CB-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPlotArea
	{
		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06001C88 RID: 7304
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06001C89 RID: 7305
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06001C8A RID: 7306
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06001C8B RID: 7307
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C8C RID: 7308
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06001C8D RID: 7309
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C8E RID: 7310
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06001C8F RID: 7311
		// (set) Token: 0x06001C90 RID: 7312
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06001C91 RID: 7313
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06001C92 RID: 7314
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06001C93 RID: 7315
		// (set) Token: 0x06001C94 RID: 7316
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06001C95 RID: 7317
		// (set) Token: 0x06001C96 RID: 7318
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06001C97 RID: 7319
		// (set) Token: 0x06001C98 RID: 7320
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06001C99 RID: 7321
		[DispId(2654)]
		double _InsideLeft { [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06001C9A RID: 7322
		[DispId(2655)]
		double _InsideTop { [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06001C9B RID: 7323
		[DispId(2656)]
		double _InsideWidth { [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06001C9C RID: 7324
		[DispId(2657)]
		double _InsideHeight { [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06001C9D RID: 7325
		// (set) Token: 0x06001C9E RID: 7326
		[DispId(1667)]
		double InsideLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06001C9F RID: 7327
		// (set) Token: 0x06001CA0 RID: 7328
		[DispId(1668)]
		double InsideTop { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06001CA1 RID: 7329
		// (set) Token: 0x06001CA2 RID: 7330
		[DispId(1669)]
		double InsideWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06001CA3 RID: 7331
		// (set) Token: 0x06001CA4 RID: 7332
		[DispId(1670)]
		double InsideHeight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06001CA5 RID: 7333
		// (set) Token: 0x06001CA6 RID: 7334
		[DispId(133)]
		XlChartElementPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06001CA7 RID: 7335
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
