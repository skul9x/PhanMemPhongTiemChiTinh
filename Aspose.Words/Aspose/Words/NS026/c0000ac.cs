using System;
using Aspose.Words.Lists;

namespace Aspose.Words.NS026
{
	// Token: 0x020002C5 RID: 709
	internal class c0000ac
	{
		// Token: 0x060018E0 RID: 6368 RVA: 0x00074470 File Offset: 0x00072670
		private c0000ac()
		{
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x00074478 File Offset: 0x00072678
		internal static List m00019e(ListCollection p0, ListTemplate p1)
		{
			switch (p1)
			{
			case ListTemplate.BulletDefault:
				return c0000ac.m00019f(p0);
			case ListTemplate.BulletCircle:
				return c0000ac.m00019f(p0, "o", "Courier New");
			case ListTemplate.BulletSquare:
				return c0000ac.m00019f(p0, "", "Wingdings");
			case ListTemplate.BulletDiamonds:
				return c0000ac.m00019f(p0, "", "Wingdings");
			case ListTemplate.BulletArrowHead:
				return c0000ac.m00019f(p0, "", "Wingdings");
			case ListTemplate.BulletTick:
				return c0000ac.m00019f(p0, "", "Wingdings");
			case ListTemplate.NumberDefault:
				return c0000ac.m0001a0(p0);
			case ListTemplate.NumberArabicParenthesis:
				return c0000ac.m0001a0(p0, NumberStyle.Arabic, "\0)", ListLevelAlignment.Left);
			case ListTemplate.NumberUppercaseRomanDot:
				return c0000ac.m0001a0(p0, NumberStyle.UppercaseRoman, "\0.", ListLevelAlignment.Right);
			case ListTemplate.NumberUppercaseLetterDot:
				return c0000ac.m0001a0(p0, NumberStyle.UppercaseLetter, "\0.", ListLevelAlignment.Left);
			case ListTemplate.NumberLowercaseLetterParenthesis:
				return c0000ac.m0001a0(p0, NumberStyle.LowercaseLetter, "\0)", ListLevelAlignment.Left);
			case ListTemplate.NumberLowercaseLetterDot:
				return c0000ac.m0001a0(p0, NumberStyle.LowercaseLetter, "\0.", ListLevelAlignment.Left);
			case ListTemplate.NumberLowercaseRomanDot:
				return c0000ac.m0001a0(p0, NumberStyle.LowercaseRoman, "\0.", ListLevelAlignment.Right);
			case ListTemplate.OutlineNumbers:
				return c0000ac.m0001a1(p0);
			case ListTemplate.OutlineLegal:
				return c0000ac.m0001a2(p0);
			case ListTemplate.OutlineBullets:
				return c0000ac.m0001a3(p0);
			case ListTemplate.OutlineHeadingsArticleSection:
				return c0000ac.m0001a4(p0);
			case ListTemplate.OutlineHeadingsLegal:
				return c0000ac.m0001a5(p0);
			case ListTemplate.OutlineHeadingsNumbers:
				return c0000ac.m0001a6(p0);
			case ListTemplate.OutlineHeadingsChapter:
				return c0000ac.m0001a7(p0);
			default:
				throw new ArgumentException("template");
			}
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x000745D4 File Offset: 0x000727D4
		private static List m00019f(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098f);
			c0000ac.m0001a8(list, 0, "Symbol", "", 720, 720, -360);
			c0000ac.m0001a8(list, 1, "Courier New", "o", 1440, 1440, -360);
			c0000ac.m0001a8(list, 2, "Wingdings", "", 2160, 2160, -360);
			c0000ac.m0001a8(list, 3, "Symbol", "", 2880, 2880, -360);
			c0000ac.m0001a8(list, 4, "Courier New", "o", 3600, 3600, -360);
			c0000ac.m0001a8(list, 5, "Wingdings", "", 4320, 4320, -360);
			c0000ac.m0001a8(list, 6, "Symbol", "", 5040, 5040, -360);
			c0000ac.m0001a8(list, 7, "Courier New", "o", 5760, 5760, -360);
			c0000ac.m0001a8(list, 8, "Wingdings", "", 6480, 6480, -360);
			return list;
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x0007470C File Offset: 0x0007290C
		private static List m00019f(ListCollection p0, string p1, string p2)
		{
			List list = c0000ac.m00019f(p0);
			list.ListLevels[0].NumberFormat = p1;
			list.ListLevels[0].p00017e.p0005a6 = p2;
			list.ListLevels[0].p00017e.p0005a8 = p2;
			return list;
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00074764 File Offset: 0x00072964
		private static List m0001a0(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098f);
			c0000ac.m0001a9(list, 0, NumberStyle.Arabic, "\0.", ListLevelAlignment.Left, 720, 720, -360);
			c0000ac.m0001a9(list, 1, NumberStyle.LowercaseLetter, "\u0001.", ListLevelAlignment.Left, 1440, 1440, -360);
			c0000ac.m0001a9(list, 2, NumberStyle.LowercaseRoman, "\u0002.", ListLevelAlignment.Right, 2160, 2160, -180);
			c0000ac.m0001a9(list, 3, NumberStyle.Arabic, "\u0003.", ListLevelAlignment.Left, 2880, 2880, -360);
			c0000ac.m0001a9(list, 4, NumberStyle.LowercaseLetter, "\u0004.", ListLevelAlignment.Left, 3600, 3600, -360);
			c0000ac.m0001a9(list, 5, NumberStyle.LowercaseRoman, "\u0005.", ListLevelAlignment.Right, 4320, 4320, -180);
			c0000ac.m0001a9(list, 6, NumberStyle.Arabic, "\u0006.", ListLevelAlignment.Left, 5040, 5040, -360);
			c0000ac.m0001a9(list, 7, NumberStyle.LowercaseLetter, "\a.", ListLevelAlignment.Left, 5760, 5760, -360);
			c0000ac.m0001a9(list, 8, NumberStyle.LowercaseRoman, "\b.", ListLevelAlignment.Right, 6480, 6480, -180);
			return list;
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00074880 File Offset: 0x00072A80
		private static List m0001a0(ListCollection p0, NumberStyle p1, string p2, ListLevelAlignment p3)
		{
			List list = c0000ac.m0001a0(p0);
			list.ListLevels[0].NumberStyle = p1;
			list.ListLevels[0].NumberFormat = p2;
			list.ListLevels[0].Alignment = p3;
			return list;
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x000748CC File Offset: 0x00072ACC
		private static List m0001a1(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098e);
			c0000ac.m0001a9(list, 0, NumberStyle.Arabic, "\0)", ListLevelAlignment.Left, 360, 360, -360);
			c0000ac.m0001a9(list, 1, NumberStyle.LowercaseLetter, "\u0001)", ListLevelAlignment.Left, 720, 720, -360);
			c0000ac.m0001a9(list, 2, NumberStyle.LowercaseRoman, "\u0002)", ListLevelAlignment.Left, 1080, 1080, -360);
			c0000ac.m0001a9(list, 3, NumberStyle.Arabic, "(\u0003)", ListLevelAlignment.Left, 1440, 1440, -360);
			c0000ac.m0001a9(list, 4, NumberStyle.LowercaseLetter, "(\u0004)", ListLevelAlignment.Left, 1800, 1800, -360);
			c0000ac.m0001a9(list, 5, NumberStyle.LowercaseRoman, "(\u0005)", ListLevelAlignment.Left, 2160, 2160, -360);
			c0000ac.m0001a9(list, 6, NumberStyle.Arabic, "\u0006.", ListLevelAlignment.Left, 2520, 2520, -360);
			c0000ac.m0001a9(list, 7, NumberStyle.LowercaseLetter, "\a.", ListLevelAlignment.Left, 2880, 2880, -360);
			c0000ac.m0001a9(list, 8, NumberStyle.LowercaseRoman, "\b.", ListLevelAlignment.Left, 3240, 3240, -360);
			return list;
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x000749E8 File Offset: 0x00072BE8
		private static List m0001a2(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098e);
			c0000ac.m0001a9(list, 0, NumberStyle.Arabic, "\0.", ListLevelAlignment.Left, 360, 360, -360);
			c0000ac.m0001a9(list, 1, NumberStyle.Arabic, "\0.\u0001.", ListLevelAlignment.Left, 792, 792, -432);
			c0000ac.m0001a9(list, 2, NumberStyle.Arabic, "\0.\u0001.\u0002.", ListLevelAlignment.Left, 1440, 1224, -504);
			c0000ac.m0001a9(list, 3, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.", ListLevelAlignment.Left, 1800, 1728, -648);
			c0000ac.m0001a9(list, 4, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.", ListLevelAlignment.Left, 2520, 2232, -792);
			c0000ac.m0001a9(list, 5, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005.", ListLevelAlignment.Left, 2880, 2736, -936);
			c0000ac.m0001a9(list, 6, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005.\u0006.", ListLevelAlignment.Left, 3600, 3240, -1080);
			c0000ac.m0001a9(list, 7, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005.\u0006.\a.", ListLevelAlignment.Left, 3960, 3744, -1224);
			c0000ac.m0001a9(list, 8, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005.\u0006.\a.\b.", ListLevelAlignment.Left, 4680, 4320, -1440);
			return list;
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00074B04 File Offset: 0x00072D04
		private static List m0001a3(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098e);
			c0000ac.m0001a8(list, 0, "Wingdings", "", 360, 360, -360);
			c0000ac.m0001a8(list, 1, "Wingdings", "", 720, 720, -360);
			c0000ac.m0001a8(list, 2, "Wingdings", "", 1080, 1080, -360);
			c0000ac.m0001a8(list, 3, "Symbol", "", 1440, 1440, -360);
			c0000ac.m0001a8(list, 4, "Symbol", "", 1800, 1800, -360);
			c0000ac.m0001a8(list, 5, "Wingdings", "", 2160, 2160, -360);
			c0000ac.m0001a8(list, 6, "Wingdings", "", 2520, 2520, -360);
			c0000ac.m0001a8(list, 7, "Symbol", "", 2880, 2880, -360);
			c0000ac.m0001a8(list, 8, "Symbol", "", 3240, 3240, -360);
			return list;
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00074C3C File Offset: 0x00072E3C
		private static List m0001a4(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098e);
			c0000ac.m0001a9(list, 0, NumberStyle.UppercaseRoman, "Article \0.", ListLevelAlignment.Left, 1800, 0, 0, 1, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 1, NumberStyle.LeadingZero, "Section \0.\u0001", ListLevelAlignment.Left, 1800, 0, 0, 2, ListTrailingCharacter.Tab);
			list.ListLevels[1].IsLegal = true;
			c0000ac.m0001a9(list, 2, NumberStyle.LowercaseLetter, "(\u0002)", ListLevelAlignment.Left, 720, 720, -432, 3, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 3, NumberStyle.LowercaseRoman, "(\u0003)", ListLevelAlignment.Right, 864, 864, -144, 4, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 4, NumberStyle.Arabic, "\u0004)", ListLevelAlignment.Left, 1008, 1008, -432, 5, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 5, NumberStyle.LowercaseLetter, "\u0005)", ListLevelAlignment.Left, 1152, 1152, -432, 6, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 6, NumberStyle.LowercaseRoman, "\u0006)", ListLevelAlignment.Right, 1296, 1296, -288, 7, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 7, NumberStyle.LowercaseLetter, "\a.", ListLevelAlignment.Left, 1440, 1440, -432, 8, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 8, NumberStyle.LowercaseRoman, "\b.", ListLevelAlignment.Right, 1584, 1584, -144, 9, ListTrailingCharacter.Tab);
			return list;
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x00074D70 File Offset: 0x00072F70
		private static List m0001a5(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098e);
			c0000ac.m0001a9(list, 0, NumberStyle.Arabic, "\0", ListLevelAlignment.Left, 432, 432, -432, 1, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 1, NumberStyle.Arabic, "\0.\u0001", ListLevelAlignment.Left, 576, 576, -576, 2, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 2, NumberStyle.Arabic, "\0.\u0001.\u0002", ListLevelAlignment.Left, 720, 720, -720, 3, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 3, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003", ListLevelAlignment.Left, 864, 864, -864, 4, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 4, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004", ListLevelAlignment.Left, 1008, 1008, -1008, 5, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 5, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005", ListLevelAlignment.Left, 1152, 1152, -1152, 6, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 6, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005.\u0006", ListLevelAlignment.Left, 1296, 1296, -1296, 7, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 7, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005.\u0006.\a", ListLevelAlignment.Left, 1440, 1440, -1440, 8, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 8, NumberStyle.Arabic, "\0.\u0001.\u0002.\u0003.\u0004.\u0005.\u0006.\a.\b", ListLevelAlignment.Left, 1584, 1584, -1584, 9, ListTrailingCharacter.Tab);
			return list;
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00074EA0 File Offset: 0x000730A0
		private static List m0001a6(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098e);
			c0000ac.m0001a9(list, 0, NumberStyle.UppercaseRoman, "\0.", ListLevelAlignment.Left, 360, 0, 0, 1, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 1, NumberStyle.UppercaseLetter, "\u0001.", ListLevelAlignment.Left, 1080, 720, 0, 2, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 2, NumberStyle.Arabic, "\u0002.", ListLevelAlignment.Left, 1800, 1440, 0, 3, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 3, NumberStyle.LowercaseLetter, "\u0003)", ListLevelAlignment.Left, 2520, 2160, 0, 4, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 4, NumberStyle.Arabic, "(\u0004)", ListLevelAlignment.Left, 3240, 2880, 0, 5, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 5, NumberStyle.LowercaseLetter, "(\u0005)", ListLevelAlignment.Left, 3960, 3600, 0, 6, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 6, NumberStyle.LowercaseRoman, "(\u0006)", ListLevelAlignment.Left, 4680, 4320, 0, 7, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 7, NumberStyle.LowercaseLetter, "(\a)", ListLevelAlignment.Left, 5400, 5040, 0, 8, ListTrailingCharacter.Tab);
			c0000ac.m0001a9(list, 8, NumberStyle.LowercaseRoman, "(\b)", ListLevelAlignment.Left, 6120, 5760, 0, 9, ListTrailingCharacter.Tab);
			return list;
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x00074FA8 File Offset: 0x000731A8
		private static List m0001a7(ListCollection p0)
		{
			List list = p0.m000c16(enum0001cf.f00098e);
			c0000ac.m0001a9(list, 0, NumberStyle.Arabic, "Chapter \0", ListLevelAlignment.Left, 0, 0, 0, 1, ListTrailingCharacter.Space);
			c0000ac.m0001a9(list, 1, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 2, ListTrailingCharacter.Nothing);
			c0000ac.m0001a9(list, 2, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 3, ListTrailingCharacter.Nothing);
			c0000ac.m0001a9(list, 3, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 4, ListTrailingCharacter.Nothing);
			c0000ac.m0001a9(list, 4, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 5, ListTrailingCharacter.Nothing);
			c0000ac.m0001a9(list, 5, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 6, ListTrailingCharacter.Nothing);
			c0000ac.m0001a9(list, 6, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 7, ListTrailingCharacter.Nothing);
			c0000ac.m0001a9(list, 7, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 8, ListTrailingCharacter.Nothing);
			c0000ac.m0001a9(list, 8, NumberStyle.None, "", ListLevelAlignment.Left, 0, 0, 0, 9, ListTrailingCharacter.Nothing);
			return list;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x0007508C File Offset: 0x0007328C
		private static void m0001a8(List p0, int p1, string p2, string p3, int p4, int p5, int p6)
		{
			ListLevel listLevel = p0.ListLevels[p1];
			listLevel.StartAt = 1;
			listLevel.NumberStyle = NumberStyle.Bullet;
			listLevel.NumberFormat = p3;
			listLevel.Alignment = ListLevelAlignment.Left;
			listLevel.TrailingCharacter = ListTrailingCharacter.Tab;
			listLevel.f0015dd = -p6;
			listLevel.f0015db = true;
			listLevel.f0015d8 = 4095;
			listLevel.RestartAfterLevel = p1 - 1;
			listLevel.p00017d.p0005d3 = p5;
			listLevel.p00017d.p0005d4 = p6;
			TabStopCollection tabStopCollection = new TabStopCollection();
			tabStopCollection.HasTolerances = true;
			listLevel.p00017d.p00021c = tabStopCollection;
			TabStop tabStop = new TabStop(p4, TabAlignment.List, TabLeader.None);
			tabStopCollection.Add(tabStop);
			listLevel.p00017e.p0005a6 = p2;
			listLevel.p00017e.p0005a8 = p2;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x0007514C File Offset: 0x0007334C
		private static void m0001a9(List p0, int p1, NumberStyle p2, string p3, ListLevelAlignment p4, int p5, int p6, int p7)
		{
			c0000ac.m0001a9(p0, p1, p2, p3, p4, p5, p6, p7, 4095, ListTrailingCharacter.Tab);
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x00075170 File Offset: 0x00073370
		private static void m0001a9(List p0, int p1, NumberStyle p2, string p3, ListLevelAlignment p4, int p5, int p6, int p7, int p8, ListTrailingCharacter p9)
		{
			ListLevel listLevel = p0.ListLevels[p1];
			listLevel.StartAt = 1;
			listLevel.NumberStyle = p2;
			listLevel.NumberFormat = p3;
			listLevel.Alignment = p4;
			listLevel.TrailingCharacter = p9;
			listLevel.f0015dd = -p7;
			listLevel.f0015db = true;
			listLevel.f0015d8 = p8;
			listLevel.RestartAfterLevel = p1 - 1;
			listLevel.p00017d.p0005d3 = p6;
			listLevel.p00017d.p0005d4 = p7;
			TabStopCollection tabStopCollection = new TabStopCollection();
			tabStopCollection.HasTolerances = true;
			listLevel.p00017d.p00021c = tabStopCollection;
			if (p9 == ListTrailingCharacter.Tab)
			{
				TabStop tabStop = new TabStop(p5, TabAlignment.List, TabLeader.None);
				tabStopCollection.Add(tabStop);
			}
		}

		// Token: 0x0400178B RID: 6027
		private const string f000355 = "Symbol";

		// Token: 0x0400178C RID: 6028
		private const string f000356 = "";

		// Token: 0x0400178D RID: 6029
		private const string f000357 = "";

		// Token: 0x0400178E RID: 6030
		private const string f000358 = "o";

		// Token: 0x0400178F RID: 6031
		private const string f000359 = "Courier New";

		// Token: 0x04001790 RID: 6032
		private const string f00035a = "Wingdings";

		// Token: 0x04001791 RID: 6033
		private const string f00035b = "";

		// Token: 0x04001792 RID: 6034
		private const string f00035c = "";

		// Token: 0x04001793 RID: 6035
		private const string f00035d = "";

		// Token: 0x04001794 RID: 6036
		private const string f00035e = "";
	}
}
