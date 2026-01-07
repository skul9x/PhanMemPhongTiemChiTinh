using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS045;

namespace Aspose.Words.NS059
{
	// Token: 0x020004BA RID: 1210
	internal class c000531
	{
		// Token: 0x06002BB9 RID: 11193 RVA: 0x000FA4F4 File Offset: 0x000F86F4
		private c000531()
		{
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000FA4FC File Offset: 0x000F86FC
		internal static void m000006(c000528 p0)
		{
			Document p00001f = p0.p00001f;
			c0001d1 p = p00001f.p000619;
			c000529 p2 = p0.p000277;
			p2.m000708("w:docPr");
			p2.m000a33("w:view", c0000e0.m000270(p00001f.ViewOptions.ViewType));
			c000531.m0008bd(p00001f.ViewOptions, p2);
			p2.m000a36("w:removePersonalInformation", p.f00099e);
			p2.m000a36("w:dontDisplayPageBoundaries", p00001f.ViewOptions.DoNotDisplayPageBoundaries);
			p2.m000a36("w:displayBackgroundShape", p00001f.ViewOptions.DisplayBackgroundShape);
			p2.m000a36("w:printFormsData", p.f0009a1);
			p2.m000a36("w:embedTrueTypeFonts", p.f0009a2);
			p2.m000a36("w:saveSubsetFonts", p.f0009a4);
			p2.m000a36("w:saveFormsData", p.f0009a5);
			p2.m000a36("w:mirrorMargins", p.f0009a6);
			p2.m000a36("w:alignBordersAndEdges", p.f0009a7);
			p2.m000a36("w:bordersDontSurroundHeader", p.f0009a8);
			p2.m000a36("w:bordersDontSurroundFooter", p.f0009a9);
			p2.m000a36("w:gutterAtTop", p.f0009aa);
			c000531.m0008be(p, p2);
			p2.m000a36("w:formsDesign", p00001f.ViewOptions.FormsDesign);
			p2.m000a34("w:attachedTemplate", p.f0009ae);
			p2.m000a33("w:documentType", c0000e0.m000274(p.f0009b6));
			if (p.f0009b2 != 20516)
			{
				p2.m000a33("w:stylePaneFormatFilter", p.f0009b2.ToString("X4"));
			}
			c000531.m0008bf(p.f0009b7, p2);
			p2.m000a36("w:trackRevisions", p.f0009b8);
			c000531.m0008c0(p.f0009be, p2);
			p2.m000a33("w:defaultTabStop", p.f0009c0);
			p2.m000a36("w:autoHyphenation", p.f0009c1);
			p2.m000a35("w:consecutiveHyphenLimit", p.f0009c2);
			p2.m000a33("w:hyphenationZone", p.f0009c3, 360);
			p2.m000a36("w:doNotHyphenateCaps", p.f0009c4);
			p2.m000a36("w:evenAndOddHeaders", p.f0009ca);
			p2.m000a33("w:drawingGridHorizontalSpacing", p.f0009ce, 180);
			p2.m000a33("w:drawingGridVerticalSpacing", p.f0009cf, 180);
			p2.m000a33("w:displayHorizontalDrawingGridEvery", p.f0009d0, 1);
			p2.m000a33("w:displayVerticalDrawingGridEvery", p.f0009d1, 1);
			p2.m000a36("w:useMarginsForDrawingGridOrigin", !p.f0009d2);
			if (!p.f0009d2)
			{
				p2.m000a33("w:drawingGridHorizontalOrigin", p.f0009d3, 1800);
				p2.m000a33("w:drawingGridVerticalOrigin", p.f0009d4, 1440);
			}
			p2.m000a36("w:doNotShadeFormData", p.f0009d5);
			p2.m000a36("w:punctuationKerning", p.f0009d6);
			p2.m000a33("w:characterSpacingControl", c0000e0.m00026c(p.f0009d7));
			p2.m000a36("w:printTwoOnOne", p.f0009d8);
			p2.m000a36("w:strictFirstAndLastChars", p.f0009d9);
			p2.m000a33("w:noLineBreaksAfter", p.f0009da);
			p2.m000a33("w:noLineBreaksBefore", p.f0009db);
			c000532.m00016e(p0, p.f0009f1, true);
			p2.m000a36("w:doNotEmbedSystemFonts", p.f0009a3);
			p2.m000a36("w:showEnvelope", p.f0009c5);
			p2.m000a33("w:validateAgainstSchema", p.f0009e6);
			p2.m000a36("w:saveInvalidXML", p.f0009e7);
			p2.m000a36("w:ignoreMixedContent", p.f0009e8);
			p2.m000a36("w:saveThroughXSLT", p.f0009ec);
			p2.m000a36("w:optimizeForBrowser", p.f0009dd);
			p2.m000a36("w:relyOnVML", p.f0009de);
			p2.m000a36("w:allowPNG", p.f0009df);
			p2.m000a36("w:doNotRelyOnCSS", p.f0009e0);
			p2.m000a36("w:doNotSaveWebPagesAsSingleFile", p.f0009e1);
			p2.m000a36("w:doNotOrganizeInFolder", p.f0009e2);
			p2.m000a36("w:doNotUseLongFileNames", p.f0009e3);
			if (p.f0009e4 != 96)
			{
				p2.m000a33("w:pixelsPerInch", p.f0009e4);
			}
			if (p.f0009e5 != enum0001ba.f00091a)
			{
				p2.m000a33("w:targetScreenSz", c0001b3.m0005e7(p.f0009e5));
			}
			p2.m000a36("w:alwaysMergeEmptyNamespace", p.f0009ed);
			p2.m000a36("w:alwaysShowPlaceholderText", p.f0009e9);
			p2.m000a36("w:autoFormatOverride", p.f0009be.p000155);
			p2.m000a36("w:bookFoldPrinting", p.f0009cc);
			p2.m000a36("w:bookFoldRevPrinting", p.f0009cb);
			if (p.f0009cc || p.f0009cb)
			{
				p2.m000a33("w:bookFoldPrintingSheets", p.f0009cd);
			}
			p2.m000a36("w:doNotUnderlineInvalidXML", p.f0009ea);
			p2.m000a36("w:linkStyles", p.f0009af);
			p2.m000a36("w:printFractionalCharacterWidth", p.f0009a0);
			p2.m000a36("w:printPostScriptOverText", p.f00099f);
			c000531.m0008c2(p.f0009f2, p2);
			c000531.m0008c3(p00001f.Variables, p2);
			p2.m000709();
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x000FAA3C File Offset: 0x000F8C3C
		private static void m0008bd(ViewOptions p0, c000367 p1)
		{
			p1.m000708("w:zoom");
			if (p0.ZoomType != ZoomType.Custom)
			{
				p1.m000a3a("w:val", c0000e0.m000272(p0.ZoomType));
			}
			p1.m000a3a("w:percent", p0.ZoomPercent);
			p1.m000709();
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x000FAA8C File Offset: 0x000F8C8C
		private static void m0008be(c0001d1 p0, c000367 p1)
		{
			p1.m000a37("w:proofState", new object[]
			{
				"w:spelling",
				c0000e0.m00026e(p0.f0009ac),
				"w:grammar",
				c0000e0.m00026e(p0.f0009ad)
			});
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x000FAAD8 File Offset: 0x000F8CD8
		private static void m0008bf(c0001ef p0, c000367 p1)
		{
			if (p0.f000a91 == enum0001f4.f000aaa)
			{
				return;
			}
			p1.m000708("w:mailMerge");
			p1.m000a33("w:mainDocumentType", c0000e0.m000276(p0.f000a91));
			p1.m000a33("w:linkToQuery", p0.f000a92);
			p1.m000a33("w:dataType", c0000e0.m00027a(p0.f000a93));
			p1.m000a33("w:defaultSQL", p0.f000a94);
			p1.m000a33("w:connectString", p0.f000a95);
			p1.m000a33("w:query", p0.f000a96);
			p1.m000a33("w:dataSource", p0.f000a97);
			p1.m000a33("w:headerSource", p0.f000a98);
			p1.m000a36("w:doNotSuppressBlankLines", p0.f000a99);
			p1.m000a33("w:destination", c0000e0.m000278(p0.f000a9a));
			p1.m000a33("w:addressFieldName", p0.f000a9b);
			p1.m000a33("w:mailSubject", p0.f000a9c);
			p1.m000a36("w:mailAsAttachment", p0.f000a9d);
			p1.m000a36("w:viewMergedData", p0.f000a9e);
			p1.m000a33("w:activeRecord", p0.f000a9f);
			p1.m000a33("w:checkErrors", p0.f000aa0);
			p1.m000709();
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x000FAC20 File Offset: 0x000F8E20
		private static void m0008c0(c0001e4 p0, c000367 p1)
		{
			if (p0.p000150 == ProtectionType.NoProtection)
			{
				return;
			}
			p1.m000708("w:documentProtection");
			p1.m000a3a("w:edit", c0000e0.m00026a(p0.p000150));
			p1.m000a3b("w:formatting", p0.p000153);
			p1.m000a3b("w:enforcement", p0.p000151);
			p1.m000a3a("w:unprotectPassword", c0001b6.m0005f5(p0.p000156));
			p1.m000709();
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x000FAC98 File Offset: 0x000F8E98
		private static void m0008c2(CompatibilityOptions p0, c000367 p1)
		{
			p1.m000708("w:compat");
			p1.m000a36("w:origWordTableRules", p0.UseSingleBorderforContiguousCells);
			p1.m000a36("w:wpJustification", p0.WPJustification);
			p1.m000a36("w:noTabHangInd", p0.NoTabHangInd);
			p1.m000a36("w:noLeading", p0.NoLeading);
			p1.m000a36("w:spaceForUL", p0.SpaceForUL);
			p1.m000a36("w:noColumnBalance", p0.NoColumnBalance);
			p1.m000a36("w:balanceSingleByteDoubleByteWidth", p0.BalanceSingleByteDoubleByteWidth);
			p1.m000a36("w:transparentMetafiles", p0.TransparentMetafiles);
			p1.m000a36("w:noExtraLineSpacing", p0.NoExtraLineSpacing);
			p1.m000a36("w:doNotLeaveBackslashAlone", p0.DoNotLeaveBackslashAlone);
			p1.m000a36("w:ulTrailSpace", p0.UlTrailSpace);
			p1.m000a36("w:doNotExpandShiftReturn", p0.DoNotExpandShiftReturn);
			p1.m000a36("w:spacingInWholePoints", p0.SpacingInWholePoints);
			p1.m000a36("w:lineWrapLikeWord6", p0.p0002d0);
			p1.m000a36("w:printBodyTextBeforeHeader", p0.BrintBodyTextBeforeHeader);
			p1.m000a36("w:printColBlack", p0.PrintColBlack);
			p1.m000a36("w:wpSpaceWidth", p0.WPSpaceWidth);
			p1.m000a36("w:showBreaksInFrames", p0.ShowBreaksInFrames);
			p1.m000a36("w:subFontBySize", p0.SubFontBySize);
			p1.m000a36("w:suppressBottomSpacing", p0.SuppressBottomSpacing);
			p1.m000a36("w:suppressTopSpacing", p0.SuppressTopSpacing);
			p1.m000a36("w:suppressTopSpacingMac5", p0.SuppressSpacingAtTopOfPage);
			p1.m000a36("w:suppressTopSpacingWP", p0.SuppressTopSpacingWP);
			p1.m000a36("w:suppressSpBfAfterPgBrk", p0.SuppressSpBfAfterPgBrk);
			p1.m000a36("w:swapBordersFacingPages", p0.SwapBordersFacingPgs);
			p1.m000a36("w:convMailMergeEsc", p0.ConvMailMergeEsc);
			p1.m000a36("w:truncateFontHeight", p0.p0002cf);
			p1.m000a36("w:mwSmallCaps", p0.MWSmallCaps);
			p1.m000a36("w:usePrinterMetrics", p0.UsePrinterMetrics);
			p1.m000a36("w:ww6BorderRules", p0.DoNotSuppressParagraphBorders);
			p1.m000a36("w:wrapTrailSpaces", p0.WrapTrailSpaces);
			p1.m000a36("w:footnoteLayoutLikeWW8", p0.p0002d2);
			p1.m000a36("w:shapeLayoutLikeWW8", p0.p0002d1);
			p1.m000a36("w:alignTablesRowByRow", p0.AlignTablesRowByRow);
			p1.m000a36("w:forgetLastTabAlignment", p0.ForgetLastTabAlignment);
			p1.m000a36("w:adjustLineHeightInTable", p0.AdjustLineHeightInTable);
			p1.m000a36("w:autoSpaceLikeWord95", p0.p0002d3);
			p1.m000a36("w:noSpaceRaiseLower", p0.NoSpaceRaiseLower);
			p1.m000a36("w:doNotUseHTMLParagraphAutoSpacing", p0.DoNotUseHTMLParagraphAutoSpacing);
			p1.m000a36("w:layoutRawTableWidth", p0.LayoutRawTableWidth);
			p1.m000a36("w:layoutTableRowsApart", p0.LayoutTableRowsApart);
			p1.m000a36("w:useWord97LineBreakingRules", p0.p0002d4);
			p1.m000a36("w:breakWrappedTables", !p0.DoNotBreakWrappedTables);
			p1.m000a36("w:snapToGridInCell", !p0.DoNotSnapToGridInCell);
			p1.m000a36("w:dontAllowFieldEndSelect", p0.SelectFldWithFirstOrLastChar);
			p1.m000a36("w:applyBreakingRules", p0.ApplyBreakingRules);
			p1.m000a36("w:wrapTextWithPunct", !p0.DoNotWrapTextWithPunct);
			p1.m000a36("w:useAsianBreakRules", !p0.DoNotUseEastAsianBreakRules);
			p1.m000a36("w:useWord2002TableStyleRules", p0.p0002d5);
			p1.m000a36("w:dontGrowAutofit", !p0.GrowAutofit);
			p1.m000709();
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000FB018 File Offset: 0x000F9218
		private static void m0008c3(VariableCollection p0, c000367 p1)
		{
			if (p0.Count > 0)
			{
				p1.m000708("w:docVars");
				foreach (object obj in p0)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					p1.m000a37("w:docVar", new object[]
					{
						"w:name",
						dictionaryEntry.Key.ToString(),
						"w:val",
						dictionaryEntry.Value.ToString()
					});
				}
				p1.m000709();
			}
		}
	}
}
