using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS045;

namespace Aspose.Words.NS017
{
	// Token: 0x02000272 RID: 626
	internal class c0002bc
	{
		// Token: 0x06001506 RID: 5382 RVA: 0x0005ADE0 File Offset: 0x00058FE0
		private c0002bc()
		{
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x0005ADE8 File Offset: 0x00058FE8
		internal static void m000006(c000063 p0)
		{
			DocumentBase p00001f = p0.p00001f;
			c0001d1 p = p00001f.p000619;
			c00005f c00005f = p0.m001291("settings.xml", "application/vnd.openxmlformats-officedocument.wordprocessingml.settings+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/settings");
			p0.p000568 = c00005f;
			c00005f.m000706("w:settings");
			c00005f.m000710("xmlns:o", "urn:schemas-microsoft-com:office:office");
			c00005f.m000710("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			c00005f.m000710("xmlns:m", "http://schemas.openxmlformats.org/officeDocument/2006/math");
			c00005f.m000710("xmlns:v", "urn:schemas-microsoft-com:vml");
			c00005f.m000710("xmlns:w10", "urn:schemas-microsoft-com:office:word");
			c00005f.m000710("xmlns:w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			c00005f.m000710("xmlns:sl", "http://schemas.openxmlformats.org/schemaLibrary/2006/main");
			c00005f.m000a33("w:view", c0000ce.m00022d(p00001f.p00061a.ViewType));
			c0002bc.m0008bc(p.f0009bf, c00005f);
			c0002bc.m0008bd(p00001f.p00061a, c00005f);
			c00005f.m000a36("w:removePersonalInformation", p.f00099e);
			c00005f.m000a36("w:embedSystemFonts", !p.f0009a3);
			c00005f.m000a36("w:doNotDisplayPageBoundaries", p00001f.p00061a.DoNotDisplayPageBoundaries);
			c00005f.m000a36("w:displayBackgroundShape", p00001f.p00061a.DisplayBackgroundShape);
			c00005f.m000a36("w:printFormsData", p.f0009a1);
			c00005f.m000a36("w:embedTrueTypeFonts", p.f0009a2);
			c00005f.m000a36("w:saveSubsetFonts", p.f0009a4);
			c00005f.m000a36("w:saveFormsData", p.f0009a5);
			c00005f.m000a36("w:mirrorMargins", p.f0009a6);
			c00005f.m000a36("w:alignBordersAndEdges", p.f0009a7);
			c00005f.m000a36("w:bordersDoNotSurroundHeader", p.f0009a8);
			c00005f.m000a36("w:bordersDoNotSurroundFooter", p.f0009a9);
			c00005f.m000a36("w:gutterAtTop", p.f0009aa);
			c0002bc.m0008be(p, c00005f);
			c00005f.m000a36("w:formsDesign", p00001f.p00061a.FormsDesign);
			if (c0001c3.m00064e(p.f0009ae))
			{
				string p2 = c00005f.m001283("http://schemas.openxmlformats.org/officeDocument/2006/relationships/attachedTemplate", p.f0009ae, true);
				c00005f.m000708("w:attachedTemplate");
				c00005f.m000710("r:id", p2);
				c00005f.m000709();
			}
			c00005f.m000a33("w:documentType", c0000ce.m000231(p.f0009b6));
			c00005f.m000a36("w:styleLockQFSet", p.f0009b0);
			c00005f.m000a36("w:styleLockTheme", p.f0009b1);
			if (p.f0009b2 != 20516)
			{
				c00005f.m000a33("w:stylePaneFormatFilter", p.f0009b2.ToString("X4"));
			}
			if (p.f0009b3 != 1)
			{
				c00005f.m000a33("w:styleSortMethod", p.f0009b3.ToString("X4"));
			}
			c00005f.m000a36("w:trackRevisions", p.f0009b8);
			c00005f.m000a36("w:doNotTrackMoves", p.f0009b5);
			c0002bc.m0008c0(p.f0009be, c00005f);
			c00005f.m000a33("w:defaultTabStop", p.f0009c0);
			c00005f.m000a36("w:autoHyphenation", p.f0009c1);
			c00005f.m000a35("w:consecutiveHyphenLimit", p.f0009c2);
			c00005f.m000a33("w:hyphenationZone", p.f0009c3, 360);
			c00005f.m000a36("w:doNotHyphenateCaps", p.f0009c4);
			c00005f.m000a36("w:evenAndOddHeaders", p.f0009ca);
			c00005f.m000a33("w:drawingGridHorizontalSpacing", p.f0009ce, 180);
			c00005f.m000a33("w:drawingGridVerticalSpacing", p.f0009cf, 180);
			c00005f.m000a33("w:displayHorizontalDrawingGridEvery", p.f0009d0, 1);
			c00005f.m000a33("w:displayVerticalDrawingGridEvery", p.f0009d1, 1);
			c00005f.m000a36("w:doNotUseMarginsForDrawingGridOrigin", !p.f0009d2);
			if (!p.f0009d2)
			{
				c00005f.m000a33("w:drawingGridHorizontalOrigin", p.f0009d3, 1800);
				c00005f.m000a33("w:drawingGridVerticalOrigin", p.f0009d4, 1440);
			}
			c00005f.m000a36("w:doNotShadeFormData", p.f0009d5);
			c00005f.m000a36("w:noPunctuationKerning", !p.f0009d6);
			c00005f.m000a33("w:characterSpacingControl", c0000ce.m000229(p.f0009d7));
			c00005f.m000a36("w:printTwoOnOne", p.f0009d8);
			c00005f.m000a36("w:strictFirstAndLastChars", p.f0009d9);
			c00005f.m000a33("w:noLineBreaksAfter", p.f0009da);
			c00005f.m000a33("w:noLineBreaksBefore", p.f0009db);
			p0.m00016e(p.f0009f1, true);
			c00005f.m000a36("w:showEnvelope", p.f0009c5);
			c00005f.m000a36("w:doNotValidateAgainstSchema", !p.f0009e6);
			c00005f.m000a36("w:saveInvalidXml", p.f0009e7);
			c00005f.m000a36("w:ignoreMixedContent", p.f0009e8);
			c00005f.m000a36("w:saveThroughXslt", p.f0009ec);
			c00005f.m000a36("w:alwaysMergeEmptyNamespace", p.f0009ed);
			c00005f.m000a36("w:alwaysShowPlaceholderText", p.f0009e9);
			c00005f.m000a36("w:autoFormatOverride", p.f0009be.p000155);
			c00005f.m000a36("w:bookFoldPrinting", p.f0009cc);
			c00005f.m000a36("w:bookFoldRevPrinting", p.f0009cb);
			if (p.f0009cc || p.f0009cb)
			{
				c00005f.m000a33("w:bookFoldPrintingSheets", p.f0009cd);
			}
			c00005f.m000a36("w:doNotDemarcateInvalidXml", p.f0009ea);
			c00005f.m000a36("w:linkStyles", p.f0009af);
			c00005f.m000a36("w:printFractionalCharacterWidth", p.f0009a0);
			c00005f.m000a36("w:printPostScriptOverText", p.f00099f);
			c0002bc.m0008c2(p.f0009f2, c00005f);
			c0002bc.m0008c3(p00001f.p00061b, c00005f);
			c00005f.m000a36("w:uiCompat97To2003", p.f0009f2.p0002d6);
			bool flag = !p.f0009ba || !p.f0009bc || !p.f0009bd || !p.f0009bb || !p.f0009b9;
			if (flag)
			{
				c00005f.m000708("w:revisionView");
				c00005f.m000a3a("w:comments", p.f0009ba);
				c00005f.m000a3a("w:formatting", p.f0009bc);
				c00005f.m000a3a("w:inkAnnotations", p.f0009bd);
				c00005f.m000a3a("w:insDel", p.f0009bb);
				c00005f.m000a3a("w:markup", p.f0009b9);
				c00005f.m000709();
			}
			c00005f.m000707();
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x0005B438 File Offset: 0x00059638
		private static void m0008bc(WriteProtection p0, c000367 p1)
		{
			if (p0.ReadOnlyRecommended || p0.IsWriteProtected)
			{
				p1.m000708("w:writeProtection");
				p1.m000a3b("w:recommended", p0.ReadOnlyRecommended);
				p0.m0006ae();
				c0002bc.m0008c1(p0.p000157, p1);
				p1.m000709();
			}
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x0005B48C File Offset: 0x0005968C
		private static void m0008bd(ViewOptions p0, c000367 p1)
		{
			p1.m000708("w:zoom");
			if (p0.ZoomType != ZoomType.Custom)
			{
				p1.m000a3a("w:val", c0000ce.m00022f(p0.ZoomType));
			}
			p1.m000a3a("w:percent", p0.ZoomPercent);
			p1.m000709();
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x0005B4DC File Offset: 0x000596DC
		private static void m0008be(c0001d1 p0, c000367 p1)
		{
			p1.m000a37("w:proofState", new object[]
			{
				"w:spelling",
				c0000ce.m00022b(p0.f0009ac),
				"w:grammar",
				c0000ce.m00022b(p0.f0009ad)
			});
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0005B528 File Offset: 0x00059728
		private static void m0008bf(c0001ef p0, c00005f p1)
		{
			if (p0.f000a91 == enum0001f4.f000aaa)
			{
				return;
			}
			p1.m000708("w:mailMerge");
			p1.m000a33("w:mainDocumentType", c0000ce.m000233(p0.f000a91));
			p1.m000a33("w:linkToQuery", p0.f000a92);
			p1.m000a33("w:dataType", c0000ce.m000237(p0.f000a93));
			p1.m000a33("w:defaultSQL", p0.f000a94);
			p1.m000a33("w:connectString", p0.f000a95);
			p1.m000a33("w:query", p0.f000a96);
			p1.m000a33("w:dataSource", p0.f000a97);
			p1.m000a33("w:headerSource", p0.f000a98);
			p1.m000a36("w:doNotSuppressBlankLines", p0.f000a99);
			p1.m000a33("w:destination", c0000ce.m000235(p0.f000a9a));
			p1.m000a33("w:addressFieldName", p0.f000a9b);
			p1.m000a33("w:mailSubject", p0.f000a9c);
			p1.m000a36("w:mailAsAttachment", p0.f000a9d);
			p1.m000a36("w:viewMergedData", p0.f000a9e);
			p1.m000a33("w:activeRecord", p0.f000a9f);
			p1.m000a33("w:checkErrors", p0.f000aa0);
			p1.m000709();
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0005B670 File Offset: 0x00059870
		private static void m0008c0(c0001e4 p0, c000367 p1)
		{
			if (p0.p000150 == ProtectionType.NoProtection)
			{
				return;
			}
			p1.m000708("w:documentProtection");
			p1.m000a3a("w:edit", c0000ce.m000227(p0.p000150));
			p1.m000a3b("w:formatting", p0.p000153);
			p1.m000a3b("w:enforcement", p0.p000151);
			p0.m0006ae();
			c0002bc.m0008c1(p0.p000157, p1);
			p1.m000709();
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0005B6E4 File Offset: 0x000598E4
		private static void m0008c1(c00007d p0, c000367 p1)
		{
			if (p0.p00003f)
			{
				return;
			}
			p1.m000a3a("w:cryptProviderType", "rsaFull");
			p1.m000a3a("w:cryptAlgorithmClass", "hash");
			p1.m000a3a("w:cryptAlgorithmType", "typeAny");
			p1.m000a3a("w:cryptAlgorithmSid", p0.f00019b);
			p1.m000a3a("w:cryptSpinCount", p0.f00019c);
			p1.m000a3a("w:hash", Convert.ToBase64String(p0.f00019a));
			p1.m000a3a("w:salt", Convert.ToBase64String(p0.f000016));
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0005B778 File Offset: 0x00059978
		private static void m0008c2(CompatibilityOptions p0, c000367 p1)
		{
			p1.m000708("w:compat");
			p1.m000a36("w:useSingleBorderforContiguousCells", p0.UseSingleBorderforContiguousCells);
			p1.m000a36("w:wpJustification", p0.WPJustification);
			p1.m000a36("w:noTabHangInd", p0.NoTabHangInd);
			p1.m000a36("w:noLeading", p0.NoLeading);
			p1.m000a36("w:spaceForUL", p0.SpaceForUL);
			p1.m000a36("w:noColumnBalance", p0.NoColumnBalance);
			p1.m000a36("w:balanceSingleByteDoubleByteWidth", p0.BalanceSingleByteDoubleByteWidth);
			p1.m000a36("w:noExtraLineSpacing", p0.NoExtraLineSpacing);
			p1.m000a36("w:doNotLeaveBackslashAlone", p0.DoNotLeaveBackslashAlone);
			p1.m000a36("w:ulTrailSpace", p0.UlTrailSpace);
			p1.m000a36("w:doNotExpandShiftReturn", p0.DoNotExpandShiftReturn);
			p1.m000a36("w:spacingInWholePoints", p0.SpacingInWholePoints);
			p1.m000a36("w:lineWrapLikeWord6", p0.p0002d0);
			p1.m000a36("w:printBodyTextBeforeHeader", p0.BrintBodyTextBeforeHeader);
			p1.m000a36("w:printColBlack", p0.PrintColBlack);
			p1.m000a36("w:showBreaksInFrames", p0.ShowBreaksInFrames);
			p1.m000a36("w:subFontBySize", p0.SubFontBySize);
			p1.m000a36("w:suppressBottomSpacing", p0.SuppressBottomSpacing);
			p1.m000a36("w:suppressTopSpacing", p0.SuppressTopSpacing);
			p1.m000a36("w:suppressSpacingAtTopOfPage", p0.SuppressSpacingAtTopOfPage);
			p1.m000a36("w:suppressTopSpacingWP", p0.SuppressTopSpacingWP);
			p1.m000a36("w:suppressSpBfAfterPgBrk", p0.SuppressSpBfAfterPgBrk);
			p1.m000a36("w:swapBordersFacingPages", p0.SwapBordersFacingPgs);
			p1.m000a36("w:convMailMergeEsc", p0.ConvMailMergeEsc);
			p1.m000a36("w:truncateFontHeightsLikeWP6", p0.p0002cf);
			p1.m000a36("w:mwSmallCaps", p0.MWSmallCaps);
			p1.m000a36("w:usePrinterMetrics", p0.UsePrinterMetrics);
			p1.m000a36("w:doNotSuppressParagraphBorders", p0.DoNotSuppressParagraphBorders);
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
			p1.m000a36("w:useWord97LineBreakRules", p0.p0002d4);
			p1.m000a36("w:doNotBreakWrappedTables", p0.DoNotBreakWrappedTables);
			p1.m000a36("w:doNotSnapToGridInCell", p0.DoNotSnapToGridInCell);
			p1.m000a36("w:selectFldWithFirstOrLastChar", p0.SelectFldWithFirstOrLastChar);
			p1.m000a36("w:applyBreakingRules", p0.ApplyBreakingRules);
			p1.m000a36("w:doNotWrapTextWithPunct", p0.DoNotWrapTextWithPunct);
			p1.m000a36("w:doNotUseEastAsianBreakRules", p0.DoNotUseEastAsianBreakRules);
			p1.m000a36("w:useWord2002TableStyleRules", p0.p0002d5);
			p1.m000a36("w:growAutofit", p0.GrowAutofit);
			p1.m000a36("w:useFELayout", p0.UseFELayout);
			p1.m000a36("w:useNormalStyleForList", p0.UseNormalStyleForList);
			p1.m000a36("w:doNotUseIndentAsNumberingTabStop", p0.DoNotUseIndentAsNumberingTabStop);
			p1.m000a36("w:useAltKinsokuLineBreakRules", p0.UseAltKinsokuLineBreakRules);
			p1.m000a36("w:allowSpaceOfSameStyleInTable", p0.AllowSpaceOfSameStyleInTable);
			p1.m000a36("w:doNotSuppressIndentation", p0.DoNotSuppressIndentation);
			p1.m000a36("w:doNotAutofitConstrainedTables", p0.DoNotAutofitConstrainedTables);
			p1.m000a36("w:autofitToFirstFixedWidthCell", p0.AutofitToFirstFixedWidthCell);
			p1.m000a36("w:underlineTabInNumList", p0.UnderlineTabInNumList);
			p1.m000a36("w:displayHangulFixedWidth", p0.DisplayHangulFixedWidth);
			p1.m000a36("w:splitPgBreakAndParaMark", p0.SplitPgBreakAndParaMark);
			p1.m000a36("w:doNotVertAlignCellWithSp", p0.DoNotVertAlignCellWithSp);
			p1.m000a36("w:doNotBreakConstrainedForcedTable", p0.DoNotBreakConstrainedForcedTable);
			p1.m000a36("w:doNotVertAlignInTxbx", p0.DoNotVertAlignInTxbx);
			p1.m000a36("w:useAnsiKerningPairs", p0.UseAnsiKerningPairs);
			p1.m000a36("w:cachedColBalance", p0.CachedColBalance);
			p1.m000a36("w:wpSpaceWidth", p0.WPSpaceWidth);
			p1.m000709();
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0005BBE8 File Offset: 0x00059DE8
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
