using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200015A RID: 346
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[Guid("000209A5-0000-0000-C000-000000000046")]
	[ComImport]
	public interface View
	{
		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06000E61 RID: 3681
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06000E62 RID: 3682
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06000E63 RID: 3683
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06000E64 RID: 3684
		// (set) Token: 0x06000E65 RID: 3685
		[DispId(0)]
		[IndexerName("Type")]
		WdViewType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06000E66 RID: 3686
		// (set) Token: 0x06000E67 RID: 3687
		[DispId(1)]
		bool FullScreen { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06000E68 RID: 3688
		// (set) Token: 0x06000E69 RID: 3689
		[DispId(2)]
		bool Draft { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06000E6A RID: 3690
		// (set) Token: 0x06000E6B RID: 3691
		[DispId(3)]
		bool ShowAll { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06000E6C RID: 3692
		// (set) Token: 0x06000E6D RID: 3693
		[DispId(4)]
		bool ShowFieldCodes { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06000E6E RID: 3694
		// (set) Token: 0x06000E6F RID: 3695
		[DispId(5)]
		bool MailMergeDataView { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06000E70 RID: 3696
		// (set) Token: 0x06000E71 RID: 3697
		[DispId(7)]
		bool Magnifier { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06000E72 RID: 3698
		// (set) Token: 0x06000E73 RID: 3699
		[DispId(8)]
		bool ShowFirstLineOnly { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06000E74 RID: 3700
		// (set) Token: 0x06000E75 RID: 3701
		[DispId(9)]
		bool ShowFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06000E76 RID: 3702
		[DispId(10)]
		Zoom Zoom { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06000E77 RID: 3703
		// (set) Token: 0x06000E78 RID: 3704
		[DispId(11)]
		bool ShowObjectAnchors { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06000E79 RID: 3705
		// (set) Token: 0x06000E7A RID: 3706
		[DispId(12)]
		bool ShowTextBoundaries { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06000E7B RID: 3707
		// (set) Token: 0x06000E7C RID: 3708
		[DispId(13)]
		bool ShowHighlight { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06000E7D RID: 3709
		// (set) Token: 0x06000E7E RID: 3710
		[DispId(14)]
		bool ShowDrawings { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06000E7F RID: 3711
		// (set) Token: 0x06000E80 RID: 3712
		[DispId(15)]
		bool ShowTabs { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06000E81 RID: 3713
		// (set) Token: 0x06000E82 RID: 3714
		[DispId(16)]
		bool ShowSpaces { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06000E83 RID: 3715
		// (set) Token: 0x06000E84 RID: 3716
		[DispId(17)]
		bool ShowParagraphs { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06000E85 RID: 3717
		// (set) Token: 0x06000E86 RID: 3718
		[DispId(18)]
		bool ShowHyphens { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06000E87 RID: 3719
		// (set) Token: 0x06000E88 RID: 3720
		[DispId(19)]
		bool ShowHiddenText { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06000E89 RID: 3721
		// (set) Token: 0x06000E8A RID: 3722
		[DispId(20)]
		bool WrapToWindow { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06000E8B RID: 3723
		// (set) Token: 0x06000E8C RID: 3724
		[DispId(21)]
		bool ShowPicturePlaceHolders { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06000E8D RID: 3725
		// (set) Token: 0x06000E8E RID: 3726
		[DispId(22)]
		bool ShowBookmarks { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06000E8F RID: 3727
		// (set) Token: 0x06000E90 RID: 3728
		[DispId(23)]
		WdFieldShading FieldShading { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06000E91 RID: 3729
		// (set) Token: 0x06000E92 RID: 3730
		[DispId(24)]
		bool ShowAnimation { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06000E93 RID: 3731
		// (set) Token: 0x06000E94 RID: 3732
		[DispId(25)]
		bool TableGridlines { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06000E95 RID: 3733
		// (set) Token: 0x06000E96 RID: 3734
		[DispId(26)]
		int EnlargeFontsLessThan { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06000E97 RID: 3735
		// (set) Token: 0x06000E98 RID: 3736
		[DispId(27)]
		bool ShowMainTextLayer { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06000E99 RID: 3737
		// (set) Token: 0x06000E9A RID: 3738
		[DispId(28)]
		WdSeekView SeekView { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06000E9B RID: 3739
		// (set) Token: 0x06000E9C RID: 3740
		[DispId(29)]
		WdSpecialPane SplitSpecial { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06000E9D RID: 3741
		// (set) Token: 0x06000E9E RID: 3742
		[DispId(30)]
		int BrowseToWindow { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06000E9F RID: 3743
		// (set) Token: 0x06000EA0 RID: 3744
		[DispId(31)]
		bool ShowOptionalBreaks { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000EA1 RID: 3745
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CollapseOutline([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000EA2 RID: 3746
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExpandOutline([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06000EA3 RID: 3747
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowAllHeadings();

		// Token: 0x06000EA4 RID: 3748
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowHeading([In] int Level);

		// Token: 0x06000EA5 RID: 3749
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousHeaderFooter();

		// Token: 0x06000EA6 RID: 3750
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextHeaderFooter();
	}
}
