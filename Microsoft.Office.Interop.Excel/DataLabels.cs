using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002AA RID: 682
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000208B3-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface DataLabels
	{
		// Token: 0x17001C6C RID: 7276
		// (get) Token: 0x0600398E RID: 14734
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C6D RID: 7277
		// (get) Token: 0x0600398F RID: 14735
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C6E RID: 7278
		// (get) Token: 0x06003990 RID: 14736
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001C6F RID: 7279
		// (get) Token: 0x06003991 RID: 14737
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003992 RID: 14738
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001C70 RID: 7280
		// (get) Token: 0x06003993 RID: 14739
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003994 RID: 14740
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001C71 RID: 7281
		// (get) Token: 0x06003995 RID: 14741
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C72 RID: 7282
		// (get) Token: 0x06003996 RID: 14742
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003997 RID: 14743
		[DispId(65545)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy9();

		// Token: 0x06003998 RID: 14744
		[DispId(65546)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy10();

		// Token: 0x17001C73 RID: 7283
		// (get) Token: 0x06003999 RID: 14745
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C74 RID: 7284
		// (get) Token: 0x0600399A RID: 14746
		// (set) Token: 0x0600399B RID: 14747
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600399C RID: 14748
		[DispId(65549)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy13();

		// Token: 0x17001C75 RID: 7285
		// (get) Token: 0x0600399D RID: 14749
		// (set) Token: 0x0600399E RID: 14750
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C76 RID: 7286
		// (get) Token: 0x0600399F RID: 14751
		// (set) Token: 0x060039A0 RID: 14752
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060039A1 RID: 14753
		[DispId(65552)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy16();

		// Token: 0x060039A2 RID: 14754
		[TypeLibFunc(1089)]
		[DispId(65553)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy17();

		// Token: 0x17001C77 RID: 7287
		// (get) Token: 0x060039A3 RID: 14755
		// (set) Token: 0x060039A4 RID: 14756
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C78 RID: 7288
		// (get) Token: 0x060039A5 RID: 14757
		// (set) Token: 0x060039A6 RID: 14758
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C79 RID: 7289
		// (get) Token: 0x060039A7 RID: 14759
		// (set) Token: 0x060039A8 RID: 14760
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C7A RID: 7290
		// (get) Token: 0x060039A9 RID: 14761
		// (set) Token: 0x060039AA RID: 14762
		[DispId(135)]
		bool AutoText { [DispId(135)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C7B RID: 7291
		// (get) Token: 0x060039AB RID: 14763
		// (set) Token: 0x060039AC RID: 14764
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001C7C RID: 7292
		// (get) Token: 0x060039AD RID: 14765
		// (set) Token: 0x060039AE RID: 14766
		[DispId(194)]
		bool NumberFormatLinked { [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C7D RID: 7293
		// (get) Token: 0x060039AF RID: 14767
		// (set) Token: 0x060039B0 RID: 14768
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C7E RID: 7294
		// (get) Token: 0x060039B1 RID: 14769
		// (set) Token: 0x060039B2 RID: 14770
		[DispId(171)]
		bool ShowLegendKey { [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C7F RID: 7295
		// (get) Token: 0x060039B3 RID: 14771
		// (set) Token: 0x060039B4 RID: 14772
		[DispId(108)]
		object Type { [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(108)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C80 RID: 7296
		// (get) Token: 0x060039B5 RID: 14773
		// (set) Token: 0x060039B6 RID: 14774
		[DispId(133)]
		XlDataLabelPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C81 RID: 7297
		// (get) Token: 0x060039B7 RID: 14775
		// (set) Token: 0x060039B8 RID: 14776
		[DispId(2022)]
		bool ShowSeriesName { [DispId(2022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2022)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C82 RID: 7298
		// (get) Token: 0x060039B9 RID: 14777
		// (set) Token: 0x060039BA RID: 14778
		[DispId(2023)]
		bool ShowCategoryName { [DispId(2023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2023)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C83 RID: 7299
		// (get) Token: 0x060039BB RID: 14779
		// (set) Token: 0x060039BC RID: 14780
		[DispId(2024)]
		bool ShowValue { [DispId(2024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C84 RID: 7300
		// (get) Token: 0x060039BD RID: 14781
		// (set) Token: 0x060039BE RID: 14782
		[DispId(2025)]
		bool ShowPercentage { [DispId(2025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2025)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C85 RID: 7301
		// (get) Token: 0x060039BF RID: 14783
		// (set) Token: 0x060039C0 RID: 14784
		[DispId(2026)]
		bool ShowBubbleSize { [DispId(2026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2026)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001C86 RID: 7302
		// (get) Token: 0x060039C1 RID: 14785
		// (set) Token: 0x060039C2 RID: 14786
		[DispId(2027)]
		object Separator { [DispId(2027)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2027)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001C87 RID: 7303
		// (get) Token: 0x060039C3 RID: 14787
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060039C4 RID: 14788
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DataLabel Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060039C5 RID: 14789
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060039C6 RID: 14790
		[TypeLibFunc(1024)]
		[DispId(0)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DataLabel _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17001C88 RID: 7304
		// (get) Token: 0x060039C7 RID: 14791
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
