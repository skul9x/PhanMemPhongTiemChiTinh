using System;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000615 RID: 1557
	[Flags]
	public enum UpperMidCodeCharts : long
	{
		// Token: 0x040029FD RID: 10749
		None = 0L,
		// Token: 0x040029FE RID: 10750
		CyrillicExtendedA = 1L,
		// Token: 0x040029FF RID: 10751
		SupplementalPunctuation = 2L,
		// Token: 0x04002A00 RID: 10752
		CjkRadicalsSupplement = 4L,
		// Token: 0x04002A01 RID: 10753
		KangxiRadicals = 8L,
		// Token: 0x04002A02 RID: 10754
		IdeographicDescriptionCharacters = 16L,
		// Token: 0x04002A03 RID: 10755
		CjkSymbolsAndPunctuation = 32L,
		// Token: 0x04002A04 RID: 10756
		Hiragana = 64L,
		// Token: 0x04002A05 RID: 10757
		Katakana = 128L,
		// Token: 0x04002A06 RID: 10758
		Bopomofo = 256L,
		// Token: 0x04002A07 RID: 10759
		HangulCompatibilityJamo = 512L,
		// Token: 0x04002A08 RID: 10760
		Kanbun = 1024L,
		// Token: 0x04002A09 RID: 10761
		BopomofoExtended = 2048L,
		// Token: 0x04002A0A RID: 10762
		CjkStrokes = 4096L,
		// Token: 0x04002A0B RID: 10763
		KatakanaPhoneticExtensions = 8192L,
		// Token: 0x04002A0C RID: 10764
		EnclosedCjkLettersAndMonths = 16384L,
		// Token: 0x04002A0D RID: 10765
		CjkCompatibility = 32768L,
		// Token: 0x04002A0E RID: 10766
		CjkUnifiedIdeographsExtensionA = 65536L,
		// Token: 0x04002A0F RID: 10767
		YijingHexagramSymbols = 131072L,
		// Token: 0x04002A10 RID: 10768
		CjkUnifiedIdeographs = 262144L,
		// Token: 0x04002A11 RID: 10769
		YiSyllables = 524288L,
		// Token: 0x04002A12 RID: 10770
		YiRadicals = 1048576L,
		// Token: 0x04002A13 RID: 10771
		Lisu = 2097152L,
		// Token: 0x04002A14 RID: 10772
		Vai = 4194304L,
		// Token: 0x04002A15 RID: 10773
		CyrillicExtendedB = 8388608L,
		// Token: 0x04002A16 RID: 10774
		Bamum = 16777216L,
		// Token: 0x04002A17 RID: 10775
		ModifierToneLetters = 33554432L,
		// Token: 0x04002A18 RID: 10776
		LatinExtendedD = 67108864L,
		// Token: 0x04002A19 RID: 10777
		SylotiNagri = 134217728L,
		// Token: 0x04002A1A RID: 10778
		CommonIndicNumberForms = 268435456L,
		// Token: 0x04002A1B RID: 10779
		Phagspa = 536870912L,
		// Token: 0x04002A1C RID: 10780
		Saurashtra = 1073741824L
	}
}
