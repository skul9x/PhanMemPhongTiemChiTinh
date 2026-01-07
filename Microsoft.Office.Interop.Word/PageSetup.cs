using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000127 RID: 295
	[TypeLibType(4288)]
	[Guid("00020971-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PageSetup
	{
		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06000C55 RID: 3157
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06000C56 RID: 3158
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06000C57 RID: 3159
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06000C58 RID: 3160
		// (set) Token: 0x06000C59 RID: 3161
		[DispId(100)]
		float TopMargin { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06000C5A RID: 3162
		// (set) Token: 0x06000C5B RID: 3163
		[DispId(101)]
		float BottomMargin { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06000C5C RID: 3164
		// (set) Token: 0x06000C5D RID: 3165
		[DispId(102)]
		float LeftMargin { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06000C5E RID: 3166
		// (set) Token: 0x06000C5F RID: 3167
		[DispId(103)]
		float RightMargin { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06000C60 RID: 3168
		// (set) Token: 0x06000C61 RID: 3169
		[DispId(104)]
		float Gutter { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06000C62 RID: 3170
		// (set) Token: 0x06000C63 RID: 3171
		[DispId(105)]
		float PageWidth { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06000C64 RID: 3172
		// (set) Token: 0x06000C65 RID: 3173
		[DispId(106)]
		float PageHeight { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06000C66 RID: 3174
		// (set) Token: 0x06000C67 RID: 3175
		[DispId(107)]
		WdOrientation Orientation { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06000C68 RID: 3176
		// (set) Token: 0x06000C69 RID: 3177
		[DispId(108)]
		WdPaperTray FirstPageTray { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06000C6A RID: 3178
		// (set) Token: 0x06000C6B RID: 3179
		[DispId(109)]
		WdPaperTray OtherPagesTray { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06000C6C RID: 3180
		// (set) Token: 0x06000C6D RID: 3181
		[DispId(110)]
		WdVerticalAlignment VerticalAlignment { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06000C6E RID: 3182
		// (set) Token: 0x06000C6F RID: 3183
		[DispId(111)]
		int MirrorMargins { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06000C70 RID: 3184
		// (set) Token: 0x06000C71 RID: 3185
		[DispId(112)]
		float HeaderDistance { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06000C72 RID: 3186
		// (set) Token: 0x06000C73 RID: 3187
		[DispId(113)]
		float FooterDistance { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06000C74 RID: 3188
		// (set) Token: 0x06000C75 RID: 3189
		[DispId(114)]
		WdSectionStart SectionStart { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06000C76 RID: 3190
		// (set) Token: 0x06000C77 RID: 3191
		[DispId(115)]
		int OddAndEvenPagesHeaderFooter { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06000C78 RID: 3192
		// (set) Token: 0x06000C79 RID: 3193
		[DispId(116)]
		int DifferentFirstPageHeaderFooter { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06000C7A RID: 3194
		// (set) Token: 0x06000C7B RID: 3195
		[DispId(117)]
		int SuppressEndnotes { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06000C7C RID: 3196
		// (set) Token: 0x06000C7D RID: 3197
		[DispId(118)]
		LineNumbering LineNumbering { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06000C7E RID: 3198
		// (set) Token: 0x06000C7F RID: 3199
		[DispId(119)]
		TextColumns TextColumns { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06000C80 RID: 3200
		// (set) Token: 0x06000C81 RID: 3201
		[DispId(120)]
		WdPaperSize PaperSize { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06000C82 RID: 3202
		// (set) Token: 0x06000C83 RID: 3203
		[DispId(121)]
		bool TwoPagesOnOne { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06000C84 RID: 3204
		// (set) Token: 0x06000C85 RID: 3205
		[DispId(122)]
		bool GutterOnTop { [DispId(122)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06000C86 RID: 3206
		// (set) Token: 0x06000C87 RID: 3207
		[DispId(123)]
		float CharsLine { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06000C88 RID: 3208
		// (set) Token: 0x06000C89 RID: 3209
		[DispId(124)]
		float LinesPage { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06000C8A RID: 3210
		// (set) Token: 0x06000C8B RID: 3211
		[DispId(128)]
		bool ShowGrid { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C8C RID: 3212
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TogglePortrait();

		// Token: 0x06000C8D RID: 3213
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAsTemplateDefault();

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06000C8E RID: 3214
		// (set) Token: 0x06000C8F RID: 3215
		[DispId(129)]
		WdGutterStyleOld GutterStyle { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06000C90 RID: 3216
		// (set) Token: 0x06000C91 RID: 3217
		[DispId(130)]
		WdSectionDirection SectionDirection { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06000C92 RID: 3218
		// (set) Token: 0x06000C93 RID: 3219
		[DispId(131)]
		WdLayoutMode LayoutMode { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06000C94 RID: 3220
		// (set) Token: 0x06000C95 RID: 3221
		[DispId(1222)]
		WdGutterStyle GutterPos { [DispId(1222)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1222)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06000C96 RID: 3222
		// (set) Token: 0x06000C97 RID: 3223
		[DispId(1223)]
		bool BookFoldPrinting { [DispId(1223)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1223)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06000C98 RID: 3224
		// (set) Token: 0x06000C99 RID: 3225
		[DispId(1224)]
		bool BookFoldRevPrinting { [DispId(1224)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1224)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06000C9A RID: 3226
		// (set) Token: 0x06000C9B RID: 3227
		[DispId(1225)]
		int BookFoldPrintingSheets { [DispId(1225)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1225)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
