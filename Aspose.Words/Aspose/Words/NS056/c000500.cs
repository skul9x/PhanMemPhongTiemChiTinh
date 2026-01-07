using System;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000489 RID: 1161
	internal class c000500
	{
		// Token: 0x060029B1 RID: 10673 RVA: 0x000EA154 File Offset: 0x000E8354
		internal static void m000006(c0004f0 p0)
		{
			Document f000ade = p0.p00012c.f000ade;
			c0001d1 p = f000ade.p000619;
			c0004e6 p2 = p0.p000277;
			p2.m0007c7();
			c000500.m000d3e(p, p2);
			c000500.m000d39(p, p2);
			c000500.m000d3a(f000ade.ViewOptions, p2);
			c000500.m000cd8(p0, f000ade);
			c000500.m000d3d(p, p2);
			c000500.m000d3f(p, p2);
			c000500.m000d40(p, p2);
			c000500.m0008c0(p, p2);
			c000500.m0008bc(p.f0009bf, p2);
			c000500.m000d41(p, p2);
			c000500.m000d42(p, p2);
			c000500.m000d43(p, p2);
			c000500.m000d44(p, p2);
			p2.m0007c7();
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x000EA1EC File Offset: 0x000E83EC
		private static void m000d39(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc3("\\deftab", p0.f0009c0, 720);
			p1.m000cc3("\\hyphhotz", p0.f0009c3, 360, true);
			p1.m000cc3("\\hyphconsec", p0.f0009c2, 0);
			p1.m000cc4("\\hyphcaps0", p0.f0009c4);
			p1.m000cc4("\\hyphauto", p0.f0009c1);
			p1.m000cc4("\\fracwidth", p0.f0009a0);
			p1.m000cc9("\\*\\template", p0.f0009ae);
			p1.m000cc4("\\psover", p0.f00099f);
			p1.m000cc4("\\doctemp", p0.f000a02);
			p1.m000cc3("\\deflang1033");
			p1.m000cc3("\\deflangfe2052");
			p1.m000cc3("\\adeflang1025");
			p1.m000cc3("\\doctype", (int)p0.f0009b6, 0);
			p1.m000cc4("\\fromhtml", p0.f0009f8);
			p1.m000cc3(c0003c3.m000b62(p0.f0009d7));
			p1.m000cc4("\\showplaceholdtext", p0.f0009e9);
			p1.m000cc4("\\showxmlerrors1", !p0.f0009ea);
			p1.m000cc4("\\stylelockqfset", p0.f0009b0);
			p1.m000cc4("\\stylelocktheme", p0.f0009b1);
			if (p0.f0009b2 != 20516)
			{
				p1.m000cc7("\\*\\wgrffmtfilter");
				p1.m000ccf((short)p0.f0009b2);
				p1.m000cc8();
			}
			p1.m000cc3("\\stylesortmethod", p0.f0009b3, 1);
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x000EA378 File Offset: 0x000E8578
		private static void m000d3a(ViewOptions p0, c0004e6 p1)
		{
			p1.m000cc3("\\viewkind", (int)p0.ViewType, 4);
			p1.m000cc3("\\viewscale", p0.ZoomPercent);
			p1.m000cc3("\\viewzk", (int)p0.ZoomType, 0);
			p1.m000cc4("\\viewbksp1", p0.DisplayBackgroundShape);
			p1.m000cc4("\\viewnobound1", p0.DoNotDisplayPageBoundaries);
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x000EA3DC File Offset: 0x000E85DC
		private static void m000cd8(c0004f0 p0, Document p1)
		{
			c0004e6 p2 = p0.p000277;
			p2.m000cc3("\\fet", c000500.m000d3c(p0));
			c000500.m000d3b(p0, "\\*\\ftnsep", p1.p00061c.get_p000013(enum0000ad.f000360));
			c000500.m000d3b(p0, "\\*\\ftnsepc", p1.p00061c.get_p000013(enum0000ad.f000361));
			c000500.m000d3b(p0, "\\*\\ftncn", p1.p00061c.get_p000013(enum0000ad.f000362));
			c000500.m000d3b(p0, "\\*\\aftnsep", p1.p00061c.get_p000013(enum0000ad.f000363));
			c000500.m000d3b(p0, "\\*\\aftnsepc", p1.p00061c.get_p000013(enum0000ad.f000364));
			c000500.m000d3b(p0, "\\*\\aftncn", p1.p00061c.get_p000013(enum0000ad.f000365));
			c000212 f0009f = p1.p000619.f0009f1;
			p2.m000cc3(c0003c3.m000b56(f0009f.m0006ed(2500)));
			p2.m000cc3(c0003c3.m000b58(f0009f.m0006ed(2600)));
			object obj = f0009f.m0006ed(2520);
			if (obj != null)
			{
				p2.m000cc3("\\ftnstart", (int)obj, 1);
			}
			object obj2 = f0009f.m0006ed(2620);
			if (obj2 != null)
			{
				p2.m000cc3("\\aftnstart", (int)obj2, 1);
			}
			p2.m000cc3(c0003c3.m000b5a(f0009f.m0006ed(2510)));
			p2.m000cc3(c0003c3.m000b5c(f0009f.m0006ed(2610)));
			p2.m000cc3(c0003c3.m000b5e(f0009f.m0006ed(2530)));
			p2.m000cc3(c0003c3.m000b60(f0009f.m0006ed(2630)));
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x000EA560 File Offset: 0x000E8760
		private static void m000d3b(c0004f0 p0, string p1, c0000af p2)
		{
			if (p2 == null)
			{
				return;
			}
			p0.p000277.m000cc7(p1);
			Paragraph paragraph = p2.FirstChild as Paragraph;
			if (paragraph != null)
			{
				p0.p00038f.VisitParagraphStart(paragraph);
				SpecialChar specialChar = paragraph.FirstChild as SpecialChar;
				if (specialChar != null)
				{
					p0.p00038f.VisitSpecialChar(specialChar);
				}
				p0.p00038f.VisitParagraphEnd(paragraph);
			}
			p0.p000277.m000cc8();
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x000EA5D0 File Offset: 0x000E87D0
		private static int m000d3c(c0004f0 p0)
		{
			if (p0.p000393 <= 0)
			{
				return 0;
			}
			if (p0.p000392 > 0)
			{
				return 2;
			}
			return 1;
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x000EA5EC File Offset: 0x000E87EC
		private static void m000d3d(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc4("\\facingp", p0.f0009ca);
			p1.m000cc4("\\margmirror", p0.f0009a6);
			p1.m000cc4("\\gutterprl", p0.p00013a && p0.f0009aa);
			p1.m000cc4("\\widowctrl", p0.f0009fa);
			p1.m000cc4("\\twoonone", p0.f0009d8);
			p1.m000cc4("\\bookfold", p0.f0009cc);
			p1.m000cc4("\\bookfoldrev", p0.f0009cb);
			if (p0.f0009cc || p0.f0009cb)
			{
				p1.m000cc3("\\bookfoldsheets", p0.f0009cd);
			}
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x000EA69C File Offset: 0x000E889C
		private static void m000d3e(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc4("\\linkstyles", p0.f0009af);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000EA6B0 File Offset: 0x000E88B0
		private static void m000d3f(c0001d1 p0, c0004e6 p1)
		{
			CompatibilityOptions f0009f = p0.f0009f2;
			p1.m000cc4("\\nospaceforul", !f0009f.SpaceForUL);
			p1.m000cc4("\\nolnhtadjtbl", !f0009f.AdjustLineHeightInTable);
			p1.m000cc4("\\alntblind", !f0009f.AlignTablesRowByRow);
			p1.m000cc4("\\lyttblrtgr", !f0009f.LayoutTableRowsApart);
			p1.m000cc4("\\nogrowautofit", !f0009f.GrowAutofit);
			p1.m000cc4("\\oldas", f0009f.p0002d3);
			p1.m000cc4("\\dntblnsbdb", !f0009f.BalanceSingleByteDoubleByteWidth);
			p1.m000cc4("\\otblrul", f0009f.UseSingleBorderforContiguousCells);
			p1.m000cc4("\\noxlattoyen", !f0009f.DoNotLeaveBackslashAlone);
			p1.m000cc4("\\wpjst", f0009f.WPJustification);
			p1.m000cc4("\\notabind", f0009f.NoTabHangInd);
			p1.m000cc4("\\noextrasprl", f0009f.NoSpaceRaiseLower);
			p1.m000cc4("\\nolead", f0009f.NoLeading);
			p1.m000cc4("\\wrppunct", !f0009f.DoNotWrapTextWithPunct);
			p1.m000cc4("\\nocolbal", f0009f.NoColumnBalance);
			p1.m000cc4("\\transmf", f0009f.TransparentMetafiles);
			p1.m000cc4("\\nobrkwrptbl", !f0009f.DoNotBreakWrappedTables);
			p1.m000cc4("\\lytexcttp", f0009f.NoExtraLineSpacing);
			p1.m000cc4("\\expshrtn", !f0009f.DoNotExpandShiftReturn);
			p1.m000cc4("\\snaptogridincell", !f0009f.DoNotSnapToGridInCell);
			p1.m000cc4("\\asianbrkrule", !f0009f.DoNotUseEastAsianBreakRules);
			p1.m000cc4("\\htmautsp", !f0009f.DoNotUseHTMLParagraphAutoSpacing);
			p1.m000cc4("\\noultrlspc", !f0009f.UlTrailSpace);
			p1.m000cc4("\\truncex", f0009f.SpacingInWholePoints);
			p1.m000cc4("\\useltbaln", !f0009f.ForgetLastTabAlignment);
			p1.m000cc4("\\splytwnine", !f0009f.p0002d1);
			p1.m000cc4("\\ftnlytwnine", !f0009f.p0002d2);
			p1.m000cc4("\\lytcalctblwd", !f0009f.LayoutRawTableWidth);
			p1.m000cc4("\\oldlinewrap", f0009f.p0002d0);
			p1.m000cc4("\\bdbfhdr", f0009f.BrintBodyTextBeforeHeader);
			p1.m000cc4("\\prcolbl", f0009f.PrintColBlack);
			p1.m000cc4("\\allowfieldendsel", !f0009f.SelectFldWithFirstOrLastChar);
			p1.m000cc4("\\wpsp", f0009f.WPSpaceWidth);
			p1.m000cc4("\\brkfrm", f0009f.ShowBreaksInFrames);
			p1.m000cc4("\\subfontbysize", f0009f.SubFontBySize);
			p1.m000cc4("\\sprsbsp", f0009f.SuppressBottomSpacing);
			p1.m000cc4("\\sprstsp", f0009f.SuppressTopSpacing);
			p1.m000cc4("\\sprstsm", f0009f.SuppressSpacingAtTopOfPage);
			p1.m000cc4("\\sprslnsp", f0009f.SuppressTopSpacingWP);
			p1.m000cc4("\\sprsspbf", f0009f.SuppressSpBfAfterPgBrk);
			p1.m000cc4("\\swpbdr", f0009f.SwapBordersFacingPgs);
			p1.m000cc4("\\cvmme", f0009f.ConvMailMergeEsc);
			p1.m000cc4("\\truncatefontheight", f0009f.p0002cf);
			p1.m000cc4("\\msmcap", f0009f.MWSmallCaps);
			p1.m000cc4("\\ApplyBrkRules", f0009f.ApplyBreakingRules);
			p1.m000cc4("\\lytprtmet", f0009f.UsePrinterMetrics);
			p1.m000cc4("\\newtblstyruls", !f0009f.p0002d5);
			p1.m000cc4("\\bdrrlswsix", f0009f.DoNotSuppressParagraphBorders);
			p1.m000cc4("\\lnbrkrule", !f0009f.p0002d4);
			p1.m000cc4("\\wraptrsp", f0009f.WrapTrailSpaces);
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x000EAA58 File Offset: 0x000E8C58
		private static void m000d40(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc4("\\formshade", !p0.f0009d5);
			p1.m000cc4("\\printdata", p0.f0009a1);
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x000EAA80 File Offset: 0x000E8C80
		private static void m0008c0(c0001d1 p0, c0004e6 p1)
		{
			c0001e4 f0009be = p0.f0009be;
			bool flag = false;
			if (f0009be.p000152 != ProtectionType.NoProtection)
			{
				switch (f0009be.p000152)
				{
				case ProtectionType.AllowOnlyRevisions:
					p1.m000cc3("\\revprot");
					break;
				case ProtectionType.AllowOnlyComments:
					p1.m000cc3("\\annotprot");
					flag = true;
					break;
				case ProtectionType.AllowOnlyFormFields:
					p1.m000cc3("\\formprot");
					break;
				case ProtectionType.ReadOnly:
					p1.m000cc3("\\annotprot");
					flag = true;
					p1.m000cc3("\\readprot");
					break;
				}
				p1.m000cc4("\\enforceprot1", f0009be.p000151);
				p1.m000cc3("\\protlevel", (int)f0009be.p000152);
			}
			if (f0009be.p000153)
			{
				p1.m000cc4("\\annotprot", !flag);
				p1.m000cc3("\\stylelock");
				p1.m000cc3("\\stylelockenforced");
				p1.m000cc3("\\stylelockbackcomp");
				p1.m000cc4("\\autofmtoverride", p0.f0009be.p000155);
			}
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x000EAB74 File Offset: 0x000E8D74
		private static void m0008bc(WriteProtection p0, c0004e6 p1)
		{
			p1.m000cc4("\\readonlyrecommended", p0.ReadOnlyRecommended);
			p0.m0006ae();
			c0004ff.m000006(p1, "\\*\\writereservhash", p0.p000157);
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x000EABA0 File Offset: 0x000E8DA0
		private static void m000d41(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc4("\\revisions", p0.f0009b8);
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x000EABB4 File Offset: 0x000E8DB4
		private static void m000d42(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc4("\\nojkernpunct", !p0.f0009d6);
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x000EABCC File Offset: 0x000E8DCC
		private static void m000d43(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc3("\\dghspace", p0.f0009ce, 120, true);
			p1.m000cc3("\\dgvspace", p0.f0009cf, 120, true);
			p1.m000cc3("\\dghorigin", p0.f0009d3, 1701, true);
			p1.m000cc3("\\dgvorigin", p0.f0009d4, 1984, true);
			p1.m000cc3("\\dghshow", p0.f0009d0, 3);
			p1.m000cc3("\\dgvshow", p0.f0009d1, 0);
			p1.m000cc4("\\dgmargin", p0.f0009d2);
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x000EAC64 File Offset: 0x000E8E64
		private static void m000d44(c0001d1 p0, c0004e6 p1)
		{
			p1.m000cc4("\\pgbrdrhead", !p0.f0009a8);
			p1.m000cc4("\\pgbrdrfoot", !p0.f0009a9);
			p1.m000cc4("\\pgbrdrsnap", p0.f0009a7);
		}
	}
}
