using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000090 RID: 144
	public enum WdCompatibility
	{
		// Token: 0x040007C0 RID: 1984
		wdNoTabHangIndent = 1,
		// Token: 0x040007C1 RID: 1985
		wdNoSpaceRaiseLower,
		// Token: 0x040007C2 RID: 1986
		wdPrintColBlack,
		// Token: 0x040007C3 RID: 1987
		wdWrapTrailSpaces,
		// Token: 0x040007C4 RID: 1988
		wdNoColumnBalance,
		// Token: 0x040007C5 RID: 1989
		wdConvMailMergeEsc,
		// Token: 0x040007C6 RID: 1990
		wdSuppressSpBfAfterPgBrk,
		// Token: 0x040007C7 RID: 1991
		wdSuppressTopSpacing,
		// Token: 0x040007C8 RID: 1992
		wdOrigWordTableRules,
		// Token: 0x040007C9 RID: 1993
		wdTransparentMetafiles,
		// Token: 0x040007CA RID: 1994
		wdShowBreaksInFrames,
		// Token: 0x040007CB RID: 1995
		wdSwapBordersFacingPages,
		// Token: 0x040007CC RID: 1996
		wdLeaveBackslashAlone,
		// Token: 0x040007CD RID: 1997
		wdExpandShiftReturn,
		// Token: 0x040007CE RID: 1998
		wdDontULTrailSpace,
		// Token: 0x040007CF RID: 1999
		wdDontBalanceSingleByteDoubleByteWidth,
		// Token: 0x040007D0 RID: 2000
		wdSuppressTopSpacingMac5,
		// Token: 0x040007D1 RID: 2001
		wdSpacingInWholePoints,
		// Token: 0x040007D2 RID: 2002
		wdPrintBodyTextBeforeHeader,
		// Token: 0x040007D3 RID: 2003
		wdNoLeading,
		// Token: 0x040007D4 RID: 2004
		wdNoSpaceForUL,
		// Token: 0x040007D5 RID: 2005
		wdMWSmallCaps,
		// Token: 0x040007D6 RID: 2006
		wdNoExtraLineSpacing,
		// Token: 0x040007D7 RID: 2007
		wdTruncateFontHeight,
		// Token: 0x040007D8 RID: 2008
		wdSubFontBySize,
		// Token: 0x040007D9 RID: 2009
		wdUsePrinterMetrics,
		// Token: 0x040007DA RID: 2010
		wdWW6BorderRules,
		// Token: 0x040007DB RID: 2011
		wdExactOnTop,
		// Token: 0x040007DC RID: 2012
		wdSuppressBottomSpacing,
		// Token: 0x040007DD RID: 2013
		wdWPSpaceWidth,
		// Token: 0x040007DE RID: 2014
		wdWPJustification,
		// Token: 0x040007DF RID: 2015
		wdLineWrapLikeWord6,
		// Token: 0x040007E0 RID: 2016
		wdShapeLayoutLikeWW8,
		// Token: 0x040007E1 RID: 2017
		wdFootnoteLayoutLikeWW8,
		// Token: 0x040007E2 RID: 2018
		wdDontUseHTMLParagraphAutoSpacing,
		// Token: 0x040007E3 RID: 2019
		wdDontAdjustLineHeightInTable,
		// Token: 0x040007E4 RID: 2020
		wdForgetLastTabAlignment,
		// Token: 0x040007E5 RID: 2021
		wdAutospaceLikeWW7,
		// Token: 0x040007E6 RID: 2022
		wdAlignTablesRowByRow,
		// Token: 0x040007E7 RID: 2023
		wdLayoutRawTableWidth,
		// Token: 0x040007E8 RID: 2024
		wdLayoutTableRowsApart,
		// Token: 0x040007E9 RID: 2025
		wdUseWord97LineBreakingRules,
		// Token: 0x040007EA RID: 2026
		wdDontBreakWrappedTables,
		// Token: 0x040007EB RID: 2027
		wdDontSnapTextToGridInTableWithObjects,
		// Token: 0x040007EC RID: 2028
		wdSelectFieldWithFirstOrLastCharacter,
		// Token: 0x040007ED RID: 2029
		wdApplyBreakingRules,
		// Token: 0x040007EE RID: 2030
		wdDontWrapTextWithPunctuation,
		// Token: 0x040007EF RID: 2031
		wdDontUseAsianBreakRulesInGrid,
		// Token: 0x040007F0 RID: 2032
		wdUseWord2002TableStyleRules,
		// Token: 0x040007F1 RID: 2033
		wdGrowAutofit,
		// Token: 0x040007F2 RID: 2034
		wdUseNormalStyleForList,
		// Token: 0x040007F3 RID: 2035
		wdDontUseIndentAsNumberingTabStop,
		// Token: 0x040007F4 RID: 2036
		wdFELineBreak11,
		// Token: 0x040007F5 RID: 2037
		wdAllowSpaceOfSameStyleInTable,
		// Token: 0x040007F6 RID: 2038
		wdWW11IndentRules,
		// Token: 0x040007F7 RID: 2039
		wdDontAutofitConstrainedTables,
		// Token: 0x040007F8 RID: 2040
		wdAutofitLikeWW11,
		// Token: 0x040007F9 RID: 2041
		wdUnderlineTabInNumList,
		// Token: 0x040007FA RID: 2042
		wdHangulWidthLikeWW11,
		// Token: 0x040007FB RID: 2043
		wdSplitPgBreakAndParaMark,
		// Token: 0x040007FC RID: 2044
		wdDontVertAlignCellWithShape,
		// Token: 0x040007FD RID: 2045
		wdDontBreakConstrainedForcedTables,
		// Token: 0x040007FE RID: 2046
		wdDontVertAlignInTextbox,
		// Token: 0x040007FF RID: 2047
		wdWord11KerningPairs,
		// Token: 0x04000800 RID: 2048
		wdCachedColBalance,
		// Token: 0x04000801 RID: 2049
		wdDisableOTKerning,
		// Token: 0x04000802 RID: 2050
		wdFlipMirrorIndents,
		// Token: 0x04000803 RID: 2051
		wdDontOverrideTableStyleFontSzAndJustification
	}
}
