using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E5 RID: 229
	[Guid("00020952-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _Font
	{
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060006F1 RID: 1777
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060006F2 RID: 1778
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060006F3 RID: 1779
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060006F4 RID: 1780
		[DispId(10)]
		Font Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060006F5 RID: 1781
		// (set) Token: 0x060006F6 RID: 1782
		[DispId(130)]
		int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060006F7 RID: 1783
		// (set) Token: 0x060006F8 RID: 1784
		[DispId(131)]
		int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060006F9 RID: 1785
		// (set) Token: 0x060006FA RID: 1786
		[DispId(132)]
		int Hidden { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060006FB RID: 1787
		// (set) Token: 0x060006FC RID: 1788
		[DispId(133)]
		int SmallCaps { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060006FD RID: 1789
		// (set) Token: 0x060006FE RID: 1790
		[DispId(134)]
		int AllCaps { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060006FF RID: 1791
		// (set) Token: 0x06000700 RID: 1792
		[DispId(135)]
		int StrikeThrough { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000701 RID: 1793
		// (set) Token: 0x06000702 RID: 1794
		[DispId(136)]
		int DoubleStrikeThrough { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000703 RID: 1795
		// (set) Token: 0x06000704 RID: 1796
		[DispId(137)]
		WdColorIndex ColorIndex { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000705 RID: 1797
		// (set) Token: 0x06000706 RID: 1798
		[DispId(138)]
		int Subscript { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000707 RID: 1799
		// (set) Token: 0x06000708 RID: 1800
		[DispId(139)]
		int Superscript { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000709 RID: 1801
		// (set) Token: 0x0600070A RID: 1802
		[DispId(140)]
		WdUnderline Underline { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600070B RID: 1803
		// (set) Token: 0x0600070C RID: 1804
		[DispId(141)]
		float Size { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x0600070D RID: 1805
		// (set) Token: 0x0600070E RID: 1806
		[DispId(142)]
		string Name { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600070F RID: 1807
		// (set) Token: 0x06000710 RID: 1808
		[DispId(143)]
		int Position { [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000711 RID: 1809
		// (set) Token: 0x06000712 RID: 1810
		[DispId(144)]
		float Spacing { [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000713 RID: 1811
		// (set) Token: 0x06000714 RID: 1812
		[DispId(145)]
		int Scaling { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000715 RID: 1813
		// (set) Token: 0x06000716 RID: 1814
		[DispId(146)]
		int Shadow { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000717 RID: 1815
		// (set) Token: 0x06000718 RID: 1816
		[DispId(147)]
		int Outline { [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000719 RID: 1817
		// (set) Token: 0x0600071A RID: 1818
		[DispId(148)]
		int Emboss { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x0600071B RID: 1819
		// (set) Token: 0x0600071C RID: 1820
		[DispId(149)]
		float Kerning { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x0600071D RID: 1821
		// (set) Token: 0x0600071E RID: 1822
		[DispId(150)]
		int Engrave { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x0600071F RID: 1823
		// (set) Token: 0x06000720 RID: 1824
		[DispId(151)]
		WdAnimation Animation { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000721 RID: 1825
		// (set) Token: 0x06000722 RID: 1826
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000723 RID: 1827
		[DispId(153)]
		Shading Shading { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000724 RID: 1828
		// (set) Token: 0x06000725 RID: 1829
		[DispId(154)]
		WdEmphasisMark EmphasisMark { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000726 RID: 1830
		// (set) Token: 0x06000727 RID: 1831
		[DispId(155)]
		bool DisableCharacterSpaceGrid { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000728 RID: 1832
		// (set) Token: 0x06000729 RID: 1833
		[DispId(156)]
		string NameFarEast { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x0600072A RID: 1834
		// (set) Token: 0x0600072B RID: 1835
		[DispId(157)]
		string NameAscii { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600072C RID: 1836
		// (set) Token: 0x0600072D RID: 1837
		[DispId(158)]
		string NameOther { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600072E RID: 1838
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Grow();

		// Token: 0x0600072F RID: 1839
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Shrink();

		// Token: 0x06000730 RID: 1840
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x06000731 RID: 1841
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAsTemplateDefault();

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000732 RID: 1842
		// (set) Token: 0x06000733 RID: 1843
		[DispId(159)]
		WdColor Color { [TypeLibFunc(64)] [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000734 RID: 1844
		// (set) Token: 0x06000735 RID: 1845
		[DispId(160)]
		int BoldBi { [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000736 RID: 1846
		// (set) Token: 0x06000737 RID: 1847
		[DispId(161)]
		int ItalicBi { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000738 RID: 1848
		// (set) Token: 0x06000739 RID: 1849
		[DispId(162)]
		float SizeBi { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x0600073A RID: 1850
		// (set) Token: 0x0600073B RID: 1851
		[DispId(163)]
		string NameBi { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x0600073C RID: 1852
		// (set) Token: 0x0600073D RID: 1853
		[DispId(164)]
		WdColorIndex ColorIndexBi { [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600073E RID: 1854
		// (set) Token: 0x0600073F RID: 1855
		[DispId(165)]
		WdColor DiacriticColor { [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000740 RID: 1856
		// (set) Token: 0x06000741 RID: 1857
		[DispId(166)]
		WdColor UnderlineColor { [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000742 RID: 1858
		// (set) Token: 0x06000743 RID: 1859
		[DispId(167)]
		GlowFormat Glow { [DispId(167)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(167)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000744 RID: 1860
		// (set) Token: 0x06000745 RID: 1861
		[DispId(168)]
		ReflectionFormat Reflection { [DispId(168)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(168)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000746 RID: 1862
		// (set) Token: 0x06000747 RID: 1863
		[DispId(169)]
		ShadowFormat TextShadow { [DispId(169)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(169)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000748 RID: 1864
		// (set) Token: 0x06000749 RID: 1865
		[DispId(170)]
		FillFormat Fill { [DispId(170)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(170)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600074A RID: 1866
		// (set) Token: 0x0600074B RID: 1867
		[DispId(171)]
		LineFormat Line { [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(171)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x0600074C RID: 1868
		// (set) Token: 0x0600074D RID: 1869
		[DispId(172)]
		ThreeDFormat ThreeD { [DispId(172)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(172)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x0600074E RID: 1870
		[DispId(173)]
		ColorFormat TextColor { [DispId(173)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x0600074F RID: 1871
		// (set) Token: 0x06000750 RID: 1872
		[DispId(174)]
		WdLigatures Ligatures { [DispId(174)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(174)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000751 RID: 1873
		// (set) Token: 0x06000752 RID: 1874
		[DispId(175)]
		WdNumberForm NumberForm { [DispId(175)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(175)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000753 RID: 1875
		// (set) Token: 0x06000754 RID: 1876
		[DispId(176)]
		WdNumberSpacing NumberSpacing { [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000755 RID: 1877
		// (set) Token: 0x06000756 RID: 1878
		[DispId(177)]
		int ContextualAlternates { [DispId(177)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(177)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000757 RID: 1879
		// (set) Token: 0x06000758 RID: 1880
		[DispId(178)]
		WdStylisticSet StylisticSet { [DispId(178)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(178)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
