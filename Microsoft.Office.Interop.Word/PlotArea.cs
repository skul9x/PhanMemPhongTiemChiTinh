using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E6 RID: 742
	[TypeLibType(4288)]
	[Guid("56AFD330-440C-4F4C-A39C-ED306D084D5F")]
	[ComImport]
	public interface PlotArea
	{
		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x060021BE RID: 8638
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060021BF RID: 8639
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x060021C0 RID: 8640
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x060021C1 RID: 8641
		[DispId(128)]
		ChartBorder Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060021C2 RID: 8642
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x060021C3 RID: 8643
		// (set) Token: 0x060021C4 RID: 8644
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x060021C5 RID: 8645
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x060021C6 RID: 8646
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x060021C7 RID: 8647
		// (set) Token: 0x060021C8 RID: 8648
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x060021C9 RID: 8649
		// (set) Token: 0x060021CA RID: 8650
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x060021CB RID: 8651
		// (set) Token: 0x060021CC RID: 8652
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x060021CD RID: 8653
		// (set) Token: 0x060021CE RID: 8654
		[DispId(1667)]
		double InsideLeft { [DispId(1667)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1667)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x060021CF RID: 8655
		// (set) Token: 0x060021D0 RID: 8656
		[DispId(1668)]
		double InsideTop { [DispId(1668)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1668)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x060021D1 RID: 8657
		// (set) Token: 0x060021D2 RID: 8658
		[DispId(1669)]
		double InsideWidth { [DispId(1669)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1669)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x060021D3 RID: 8659
		// (set) Token: 0x060021D4 RID: 8660
		[DispId(1670)]
		double InsideHeight { [DispId(1670)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1670)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x060021D5 RID: 8661
		// (set) Token: 0x060021D6 RID: 8662
		[DispId(1671)]
		XlChartElementPosition Position { [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x060021D7 RID: 8663
		[DispId(1610743833)]
		ChartFormat Format { [DispId(1610743833)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x060021D8 RID: 8664
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x060021D9 RID: 8665
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
