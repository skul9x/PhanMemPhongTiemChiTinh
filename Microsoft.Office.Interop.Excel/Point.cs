using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002A6 RID: 678
	[TypeLibType(4096)]
	[Guid("0002086A-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface Point
	{
		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x060038BF RID: 14527
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x060038C0 RID: 14528
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x060038C1 RID: 14529
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060038C2 RID: 14530
		[DispId(151)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines);

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x060038C3 RID: 14531
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060038C4 RID: 14532
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060038C5 RID: 14533
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x060038C6 RID: 14534
		[DispId(158)]
		DataLabel DataLabel { [DispId(158)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060038C7 RID: 14535
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001C08 RID: 7176
		// (get) Token: 0x060038C8 RID: 14536
		// (set) Token: 0x060038C9 RID: 14537
		[DispId(182)]
		int Explosion { [DispId(182)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(182)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C09 RID: 7177
		// (get) Token: 0x060038CA RID: 14538
		// (set) Token: 0x060038CB RID: 14539
		[DispId(77)]
		bool HasDataLabel { [DispId(77)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x060038CC RID: 14540
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x060038CD RID: 14541
		// (set) Token: 0x060038CE RID: 14542
		[DispId(132)]
		bool InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x060038CF RID: 14543
		// (set) Token: 0x060038D0 RID: 14544
		[DispId(73)]
		int MarkerBackgroundColor { [DispId(73)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x060038D1 RID: 14545
		// (set) Token: 0x060038D2 RID: 14546
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [DispId(74)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C0E RID: 7182
		// (get) Token: 0x060038D3 RID: 14547
		// (set) Token: 0x060038D4 RID: 14548
		[DispId(75)]
		int MarkerForegroundColor { [DispId(75)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C0F RID: 7183
		// (get) Token: 0x060038D5 RID: 14549
		// (set) Token: 0x060038D6 RID: 14550
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [DispId(76)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C10 RID: 7184
		// (get) Token: 0x060038D7 RID: 14551
		// (set) Token: 0x060038D8 RID: 14552
		[DispId(231)]
		int MarkerSize { [DispId(231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C11 RID: 7185
		// (get) Token: 0x060038D9 RID: 14553
		// (set) Token: 0x060038DA RID: 14554
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [DispId(72)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060038DB RID: 14555
		[DispId(211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste();

		// Token: 0x17001C12 RID: 7186
		// (get) Token: 0x060038DC RID: 14556
		// (set) Token: 0x060038DD RID: 14557
		[DispId(161)]
		XlChartPictureType PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C13 RID: 7187
		// (get) Token: 0x060038DE RID: 14558
		// (set) Token: 0x060038DF RID: 14559
		[DispId(162)]
		int PictureUnit { [DispId(162)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060038E0 RID: 14560
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001C14 RID: 7188
		// (get) Token: 0x060038E1 RID: 14561
		// (set) Token: 0x060038E2 RID: 14562
		[DispId(1659)]
		bool ApplyPictToSides { [DispId(1659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C15 RID: 7189
		// (get) Token: 0x060038E3 RID: 14563
		// (set) Token: 0x060038E4 RID: 14564
		[DispId(1660)]
		bool ApplyPictToFront { [DispId(1660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C16 RID: 7190
		// (get) Token: 0x060038E5 RID: 14565
		// (set) Token: 0x060038E6 RID: 14566
		[DispId(1661)]
		bool ApplyPictToEnd { [DispId(1661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C17 RID: 7191
		// (get) Token: 0x060038E7 RID: 14567
		// (set) Token: 0x060038E8 RID: 14568
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C18 RID: 7192
		// (get) Token: 0x060038E9 RID: 14569
		// (set) Token: 0x060038EA RID: 14570
		[DispId(1662)]
		bool SecondaryPlot { [DispId(1662)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1662)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C19 RID: 7193
		// (get) Token: 0x060038EB RID: 14571
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060038EC RID: 14572
		[DispId(1922)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyDataLabels([In] XlDataLabelsType Type = XlDataLabelsType.xlDataLabelsShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LegendKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasLeaderLines, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowSeriesName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowCategoryName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowValue, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowPercentage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowBubbleSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Separator);

		// Token: 0x17001C1A RID: 7194
		// (get) Token: 0x060038ED RID: 14573
		// (set) Token: 0x060038EE RID: 14574
		[DispId(1665)]
		bool Has3DEffect { [DispId(1665)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1665)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C1B RID: 7195
		// (get) Token: 0x060038EF RID: 14575
		// (set) Token: 0x060038F0 RID: 14576
		[DispId(2649)]
		double PictureUnit2 { [DispId(2649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C1C RID: 7196
		// (get) Token: 0x060038F1 RID: 14577
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
