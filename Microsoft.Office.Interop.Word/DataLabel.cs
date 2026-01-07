using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002FA RID: 762
	[TypeLibType(4288)]
	[Guid("1FD94DF1-3569-4465-94FF-E8B22D28EEB0")]
	[ComImport]
	public interface DataLabel
	{
		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x0600237B RID: 9083
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x0600237C RID: 9084
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600237D RID: 9085
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x0600237E RID: 9086
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600237F RID: 9087
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06002380 RID: 9088
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06002381 RID: 9089
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06002382 RID: 9090
		// (set) Token: 0x06002383 RID: 9091
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06002384 RID: 9092
		[DispId(603)]
		ChartCharacters Characters { [DispId(603)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06002385 RID: 9093
		[DispId(146)]
		ChartFont Font { [DispId(146)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06002386 RID: 9094
		// (set) Token: 0x06002387 RID: 9095
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06002388 RID: 9096
		// (set) Token: 0x06002389 RID: 9097
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x0600238A RID: 9098
		// (set) Token: 0x0600238B RID: 9099
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x0600238C RID: 9100
		// (set) Token: 0x0600238D RID: 9101
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x0600238E RID: 9102
		// (set) Token: 0x0600238F RID: 9103
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06002390 RID: 9104
		// (set) Token: 0x06002391 RID: 9105
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06002392 RID: 9106
		// (set) Token: 0x06002393 RID: 9107
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06002394 RID: 9108
		// (set) Token: 0x06002395 RID: 9109
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06002396 RID: 9110
		// (set) Token: 0x06002397 RID: 9111
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06002398 RID: 9112
		// (set) Token: 0x06002399 RID: 9113
		[DispId(135)]
		bool AutoText { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x0600239A RID: 9114
		// (set) Token: 0x0600239B RID: 9115
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x0600239C RID: 9116
		// (set) Token: 0x0600239D RID: 9117
		[DispId(194)]
		bool NumberFormatLinked { [DispId(194)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(194)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x0600239E RID: 9118
		// (set) Token: 0x0600239F RID: 9119
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x060023A0 RID: 9120
		// (set) Token: 0x060023A1 RID: 9121
		[DispId(171)]
		bool ShowLegendKey { [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x060023A2 RID: 9122
		// (set) Token: 0x060023A3 RID: 9123
		[DispId(108)]
		object Type { [DispId(108)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x060023A4 RID: 9124
		// (set) Token: 0x060023A5 RID: 9125
		[DispId(133)]
		XlDataLabelPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x060023A6 RID: 9126
		// (set) Token: 0x060023A7 RID: 9127
		[DispId(2022)]
		bool ShowSeriesName { [DispId(2022)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2022)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x060023A8 RID: 9128
		// (set) Token: 0x060023A9 RID: 9129
		[DispId(2023)]
		bool ShowCategoryName { [DispId(2023)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2023)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x060023AA RID: 9130
		// (set) Token: 0x060023AB RID: 9131
		[DispId(2024)]
		bool ShowValue { [DispId(2024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x060023AC RID: 9132
		// (set) Token: 0x060023AD RID: 9133
		[DispId(2025)]
		bool ShowPercentage { [DispId(2025)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2025)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x060023AE RID: 9134
		// (set) Token: 0x060023AF RID: 9135
		[DispId(2026)]
		bool ShowBubbleSize { [DispId(2026)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2026)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x060023B0 RID: 9136
		// (set) Token: 0x060023B1 RID: 9137
		[DispId(2027)]
		object Separator { [DispId(2027)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2027)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x060023B2 RID: 9138
		[DispId(1610743863)]
		ChartFormat Format { [DispId(1610743863)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x060023B3 RID: 9139
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x060023B4 RID: 9140
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x060023B5 RID: 9141
		[DispId(1610743864)]
		double Height { [DispId(1610743864)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x060023B6 RID: 9142
		[DispId(2030)]
		double Width { [DispId(2030)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x060023B7 RID: 9143
		// (set) Token: 0x060023B8 RID: 9144
		[DispId(2031)]
		string Formula { [DispId(2031)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2031)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x060023B9 RID: 9145
		// (set) Token: 0x060023BA RID: 9146
		[DispId(2032)]
		string FormulaR1C1 { [DispId(2032)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2032)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x060023BB RID: 9147
		// (set) Token: 0x060023BC RID: 9148
		[DispId(2033)]
		string FormulaLocal { [DispId(2033)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2033)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x060023BD RID: 9149
		// (set) Token: 0x060023BE RID: 9150
		[DispId(2034)]
		string FormulaR1C1Local { [DispId(2034)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2034)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
